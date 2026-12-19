#![cfg_attr(not(debug_assertions), windows_subsystem = "windows")]

use std::fs;
use std::path::{Path, PathBuf};
use std::process::Command;

fn find_xenon_root() -> PathBuf {
    let candidates = [".", "..", "../..", "../../.."];
    for c in candidates {
        let p = Path::new(c);
        if p.join("src").join("Xenon.Patcher").exists() {
            return fs::canonicalize(p).unwrap_or_else(|_| p.to_path_buf());
        }
    }
    std::env::current_dir().unwrap_or_else(|_| PathBuf::from("."))
}

fn resolve_path(input: &str) -> PathBuf {
    let p = Path::new(input);
    if p.is_absolute() || p.exists() {
        return p.to_path_buf();
    }
    let root = find_xenon_root();
    let trimmed = input.strip_prefix("../").unwrap_or(input);
    let in_root = root.join(trimmed);
    if in_root.exists() {
        return in_root;
    }
    if let Some(parent) = root.parent() {
        let in_parent = parent.join(trimmed);
        if in_parent.exists() {
            return in_parent;
        }
    }
    in_root
}

#[tauri::command]
fn read_manifest(path: String) -> Result<String, String> {
    let resolved = resolve_path(&path);
    fs::read_to_string(&resolved).map_err(|e| format!("Failed to read {}: {e}", resolved.display()))
}

fn trigger_docs_regen(manifest_path: &Path) {
    let root = find_xenon_root();
    let patcher_proj = root.join("src").join("Xenon.Patcher");
    let docs_path = root.join("docs").join("HOOKS.md");
    let dll_path = resolve_path("../RustDedicated_Data/Managed/Assembly-CSharp.dll");
    let manifest_str = manifest_path.to_string_lossy().to_string();

    tauri::async_runtime::spawn_blocking(move || {
        let _ = Command::new("dotnet")
            .current_dir(&root)
            .args([
                "run", "--no-build", "--project",
                &patcher_proj.to_string_lossy(),
                "--", "generate-docs",
                &manifest_str,
                &docs_path.to_string_lossy(),
                &dll_path.to_string_lossy(),
            ])
            .output();
    });
}

#[tauri::command]
fn save_manifest(path: String, content: String) -> Result<(), String> {
    let resolved = resolve_path(&path);
    fs::write(&resolved, content).map_err(|e| format!("Failed to write {}: {e}", resolved.display()))?;
    trigger_docs_regen(&resolved);
    Ok(())
}

#[tauri::command]
async fn inspect_assembly(dll_path: String, search: String) -> Result<String, String> {
    tauri::async_runtime::spawn_blocking(move || {
        let root = find_xenon_root();
        let patcher_proj = root.join("src").join("Xenon.Patcher");
        let resolved_dll = resolve_path(&dll_path);

        let mut cmd = Command::new("dotnet");
        cmd.current_dir(&root);
        cmd.args([
            "run",
            "--project",
            &patcher_proj.to_string_lossy(),
            "--",
            "inspect",
            &resolved_dll.to_string_lossy(),
        ]);
        if !search.trim().is_empty() {
            cmd.args(["--search", search.trim()]);
        }

        let output = cmd.output().map_err(|e| format!("Failed to run Xenon.Patcher: {e}"))?;
        if output.status.success() {
            Ok(String::from_utf8_lossy(&output.stdout).to_string())
        } else {
            Err(String::from_utf8_lossy(&output.stderr).to_string())
        }
    })
    .await
    .map_err(|e| format!("Task join error: {e}"))?
}

#[tauri::command]
async fn apply_patches(manifest_path: String) -> Result<String, String> {
    tauri::async_runtime::spawn_blocking(move || {
        let root = find_xenon_root();
        let patcher_proj = root.join("src").join("Xenon.Patcher");
        let resolved_manifest = resolve_path(&manifest_path);

        let output = Command::new("dotnet")
            .current_dir(&root)
            .args([
                "run",
                "--project",
                &patcher_proj.to_string_lossy(),
                "--",
                "patch",
                &resolved_manifest.to_string_lossy(),
            ])
            .output()
            .map_err(|e| format!("Failed to run Xenon.Patcher: {e}"))?;

        let stdout = String::from_utf8_lossy(&output.stdout).to_string();
        let stderr = String::from_utf8_lossy(&output.stderr).to_string();

        if output.status.success() {
            Ok(stdout)
        } else {
            Err(format!("{stdout}\n{stderr}"))
        }
    })
    .await
    .map_err(|e| format!("Task join error: {e}"))?
}

#[tauri::command]
async fn add_hook(
    manifest_path: String,
    hook_name: String,
    type_name: String,
    method_name: String,
    injection_index: Option<i32>,
) -> Result<String, String> {
    tauri::async_runtime::spawn_blocking(move || {
        let root = find_xenon_root();
        let patcher_proj = root.join("src").join("Xenon.Patcher");
        let resolved_manifest = resolve_path(&manifest_path);

        let mut cmd = Command::new("dotnet");
        cmd.current_dir(&root);
        cmd.args([
            "run",
            "--project",
            &patcher_proj.to_string_lossy(),
            "--",
            "add-hook",
            &resolved_manifest.to_string_lossy(),
            &hook_name,
            &type_name,
            &method_name,
        ]);
        if let Some(idx) = injection_index {
            if idx >= 0 {
                cmd.args(["--index", &idx.to_string()]);
            }
        }

        let output = cmd
            .output()
            .map_err(|e| format!("Failed to run Xenon.Patcher: {e}"))?;
        let stdout = String::from_utf8_lossy(&output.stdout).to_string();
        let stderr = String::from_utf8_lossy(&output.stderr).to_string();

        if output.status.success() {
            Ok(stdout)
        } else {
            Err(format!("{stdout}\n{stderr}"))
        }
    })
    .await
    .map_err(|e| format!("Task join error: {e}"))?
}

#[tauri::command]
async fn wipe_day_repatch(manifest_path: String, dll_path: String) -> Result<String, String> {
    tauri::async_runtime::spawn_blocking(move || {
        let root = find_xenon_root();
        let patcher_proj = root.join("src").join("Xenon.Patcher");
        let resolved_manifest = resolve_path(&manifest_path);
        let resolved_dll = resolve_path(&dll_path);

        let pop = Command::new("dotnet")
            .current_dir(&root)
            .args([
                "run",
                "--project",
                &patcher_proj.to_string_lossy(),
                "--",
                "populate-patterns",
                &resolved_manifest.to_string_lossy(),
                &resolved_dll.to_string_lossy(),
            ])
            .output()
            .map_err(|e| format!("Failed to run populate-patterns: {e}"))?;

        let pop_out = String::from_utf8_lossy(&pop.stdout).to_string();
        let patch = Command::new("dotnet")
            .current_dir(&root)
            .args([
                "run",
                "--project",
                &patcher_proj.to_string_lossy(),
                "--",
                "patch",
                &resolved_manifest.to_string_lossy(),
            ])
            .output()
            .map_err(|e| format!("Failed to run patch: {e}"))?;

        let patch_out = String::from_utf8_lossy(&patch.stdout).to_string();
        let patch_err = String::from_utf8_lossy(&patch.stderr).to_string();

        if patch.status.success() {
            Ok(format!("{pop_out}\n{patch_out}"))
        } else {
            Err(format!("{pop_out}\n{patch_out}\n{patch_err}"))
        }
    })
    .await
    .map_err(|e| format!("Task join error: {e}"))?
}

#[tauri::command]
fn add_visibility_patch(
    manifest_path: String,
    type_name: String,
    member_kind: String,
    member_name: String,
    accessibility: String,
) -> Result<String, String> {
    let resolved = resolve_path(&manifest_path);
    let text = fs::read_to_string(&resolved)
        .map_err(|e| format!("Failed to read {}: {e}", resolved.display()))?;
    let mut json: serde_json::Value = serde_json::from_str(&text)
        .map_err(|e| format!("Invalid manifest JSON: {e}"))?;

    let arr = json
        .get_mut("VisibilityPatches")
        .and_then(|v| v.as_array_mut())
        .ok_or_else(|| "Manifest missing VisibilityPatches array".to_string())?;

    let already_exists = arr.iter().any(|item| {
        item.get("TypeName").and_then(|v| v.as_str()) == Some(&type_name)
            && item.get("MemberKind").and_then(|v| v.as_str()) == Some(&member_kind)
            && item.get("MemberName").and_then(|v| v.as_str()) == Some(&member_name)
    });

    if already_exists {
        return Ok(format!("Visibility patch already exists for {type_name}.{member_name} ({member_kind})."));
    }

    arr.push(serde_json::json!({
        "TypeName": type_name,
        "MemberKind": member_kind,
        "MemberName": member_name,
        "Accessibility": accessibility
    }));

    let updated = serde_json::to_string_pretty(&json)
        .map_err(|e| format!("Failed to serialize manifest: {e}"))?;
    fs::write(&resolved, updated)
        .map_err(|e| format!("Failed to write {}: {e}", resolved.display()))?;
    trigger_docs_regen(&resolved);

    Ok(format!("Added visibility patch: {type_name}.{member_name} ({member_kind}) -> {accessibility}"))
}

#[tauri::command]
async fn decompile_method(dll_path: String, type_name: String, method_name: String) -> Result<String, String> {
    tauri::async_runtime::spawn_blocking(move || {
        let root = find_xenon_root();
        let patcher_proj = root.join("src").join("Xenon.Patcher");
        let resolved_dll = resolve_path(&dll_path);

        let output = Command::new("dotnet")
            .current_dir(&root)
            .args([
                "run",
                "--project",
                &patcher_proj.to_string_lossy(),
                "--",
                "decompile",
                &resolved_dll.to_string_lossy(),
                &type_name,
                &method_name,
            ])
            .output()
            .map_err(|e| format!("Failed to run Xenon.Patcher: {e}"))?;

        if output.status.success() {
            Ok(String::from_utf8_lossy(&output.stdout).to_string())
        } else {
            Err(String::from_utf8_lossy(&output.stderr).to_string())
        }
    })
    .await
    .map_err(|e| format!("Task join error: {e}"))?
}

#[tauri::command]
async fn check_and_update_rust(manifest_path: String) -> Result<String, String> {
    tauri::async_runtime::spawn_blocking(move || {
        let root = find_xenon_root();
        let game_root = root.parent().unwrap_or(&root);
        let patcher_proj = root.join("src").join("Xenon.Patcher");
        let resolved_manifest = resolve_path(&manifest_path);
        let resolved_dll = game_root.join("RustDedicated_Data").join("Managed").join("Assembly-CSharp.dll");

        let dd_candidates = [
            root.join("tools").join("DepotDownloader"),
            PathBuf::from("DepotDownloader"),
            PathBuf::from("/Users/liam/.gemini/antigravity/brain/d99bdd01-3f6d-4bfb-8e30-de8cfc4359d9/scratch/depotdownloader/DepotDownloader"),
        ];

        let dd_bin = dd_candidates
            .iter()
            .find(|p| p.exists() || Command::new(p).arg("--help").output().is_ok())
            .cloned()
            .ok_or_else(|| "DepotDownloader not found. Place DepotDownloader in Xenon/tools/DepotDownloader or PATH.".to_string())?;

        let filelist_path = std::env::temp_dir().join("xenon_managed_filelist.txt");
        fs::write(&filelist_path, "regex:RustDedicated_Data/Managed/.*\\.dll$\n")
            .map_err(|e| format!("Failed to write filelist: {e}"))?;

        let dd_out = Command::new(&dd_bin)
            .args([
                "-app", "258550",
                "-depot", "258551",
                "-filelist", &filelist_path.to_string_lossy(),
                "-dir", &game_root.to_string_lossy(),
            ])
            .output()
            .map_err(|e| format!("Failed to run DepotDownloader: {e}"))?;

        if !dd_out.status.success() {
            return Err(format!(
                "DepotDownloader failed:\n{}\n{}",
                String::from_utf8_lossy(&dd_out.stdout),
                String::from_utf8_lossy(&dd_out.stderr)
            ));
        }

        let pop = Command::new("dotnet")
            .current_dir(&root)
            .args([
                "run", "--project", &patcher_proj.to_string_lossy(),
                "--", "populate-patterns",
                &resolved_manifest.to_string_lossy(),
                &resolved_dll.to_string_lossy(),
            ])
            .output()
            .map_err(|e| format!("Failed to run populate-patterns: {e}"))?;

        let patch = Command::new("dotnet")
            .current_dir(&root)
            .args([
                "run", "--project", &patcher_proj.to_string_lossy(),
                "--", "patch",
                &resolved_manifest.to_string_lossy(),
            ])
            .output()
            .map_err(|e| format!("Failed to run patch: {e}"))?;

        let summary = format!(
            "DepotDownloader updated Managed/*.dll\n{}\n{}",
            String::from_utf8_lossy(&pop.stdout),
            String::from_utf8_lossy(&patch.stdout)
        );
        if patch.status.success() {
            Ok(summary)
        } else {
            Err(format!("{summary}\n{}", String::from_utf8_lossy(&patch.stderr)))
        }
    })
    .await
    .map_err(|e| format!("Task join error: {e}"))?
}

#[tauri::command]
fn restore_backup(dll_path: String) -> Result<String, String> {
    let resolved = resolve_path(&dll_path);
    let backup = PathBuf::from(format!("{}.bak", resolved.display()));
    if !backup.exists() {
        return Err(format!("No backup found at {}", backup.display()));
    }
    fs::copy(&backup, &resolved)
        .map_err(|e| format!("Failed to restore backup: {e}"))?;
    Ok(format!("Restored {} from {}", resolved.display(), backup.display()))
}

fn main() {
    tauri::Builder::default()
        .invoke_handler(tauri::generate_handler![
            read_manifest,
            save_manifest,
            inspect_assembly,
            decompile_method,
            add_hook,
            add_visibility_patch,
            apply_patches,
            wipe_day_repatch,
            check_and_update_rust,
            restore_backup
        ])
        .run(tauri::generate_context!())
        .expect("error while running Xenon Patcher GUI");
}
