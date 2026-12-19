# Xenon Hooks & Visibility Modifiers Reference

Auto-generated from `xenon.patches.json` against `Assembly-CSharp.dll`.

- **Total Hooks**: 1089
- **Total Visibility Modifiers**: 1518

## Hooks by Category

### _Patches (26)

| Hook | Target | Parameters | Return / Behavior | Injection | Description |
| :--- | :--- | :--- | :--- | :--- | :--- |
| `AllowNpcNonAdminHeliUse` | `CH47HelicopterAIController.AttemptMount` | `BasePlayer player, Boolean doMountChecks` | `Void` (void hook) | `@7` | Notifies when `CH47HelicopterAIController.AttemptMount` runs (`AllowNpcNonAdminHeliUse`). |
| `ConsumptionAmountField` | `AutoTurret.ConsumptionAmount` | `*(none)*` | `Int32` (void hook) | `@0` | Notifies when `AutoTurret.ConsumptionAmount` runs (`ConsumptionAmountField`). |
| `ConsumptionAmountField` | `AutoTurret..ctor` | `*(none)*` | `Void` (void hook) | `@0` | Notifies when `AutoTurret..ctor` runs (`ConsumptionAmountField`). |
| `ContinueTargetScan` | `AutoTurret.TargetScan` | `*(none)*` | `Void` (void hook) | `@183` | Notifies when `AutoTurret.TargetScan` runs (`ContinueTargetScan`). |
| `FixItemKeyId` | `ItemCrafter.CraftItem` | `ItemBlueprint bp, BasePlayer owner, InstanceData instanceData, Int32 amount, Int32 skinID, Item fromTempBlueprint, Boolean free, Int32 attachmentID` | `Boolean` (void hook) | `@92` | Notifies when `ItemCrafter.CraftItem` runs (`FixItemKeyId`). |
| `ItemGiveMsg` | `ConVar.Inventory.give` | `Arg arg` | `Void` (void hook) | `@199` | Notifies when `ConVar.Inventory.give` runs (`ItemGiveMsg`). |
| `ItemGiveMsg` | `ConVar.Inventory.giveall` | `Arg arg` | `Void` (void hook) | `@117` | Notifies when `ConVar.Inventory.giveall` runs (`ItemGiveMsg`). |
| `ItemGiveMsg` | `ConVar.Inventory.giveto` | `Arg arg` | `Void` (void hook) | `@116` | Notifies when `ConVar.Inventory.giveto` runs (`ItemGiveMsg`). |
| `ItemGiveMsg` | `ConVar.Inventory.giveid` | `Arg arg` | `Void` (void hook) | `@95` | Notifies when `ConVar.Inventory.giveid` runs (`ItemGiveMsg`). |
| `ItemGiveMsg` | `ConVar.Inventory.givearm` | `Arg arg` | `Void` (void hook) | `@98` | Notifies when `ConVar.Inventory.givearm` runs (`ItemGiveMsg`). |
| `ItemGiveMsg` | `ConVar.Inventory.copyTo` | `BasePlayer from, BasePlayer toply` | `Void` (void hook) | `@193` | Notifies when `ConVar.Inventory.copyTo` runs (`ItemGiveMsg`). |
| `ItemGiveMsg` | `ConVar.Inventory.giveBp` | `Arg arg` | `Void` (void hook) | `@108` | Notifies when `ConVar.Inventory.giveBp` runs (`ItemGiveMsg`). |
| `LimitNetworkingSignalBroadcast` | `BaseEntity.SignalBroadcast` | `Signal signal, String arg, Connection sourceConnection` | `Void` (void hook) | `@9` | Notifies when `BaseEntity.SignalBroadcast` runs (`LimitNetworkingSignalBroadcast`). |
| `NoLimboGroupForPlayers` | `BaseEntity.UpdateNetworkGroup` | `*(none)*` | `Void` (void hook) | `@126` | Notifies when `BaseEntity.UpdateNetworkGroup` runs (`NoLimboGroupForPlayers`). |
| `OnCargoPlaneSignaled` | `SupplySignal.Explode` | `*(none)*` | `Void` (void hook) | `@15` | Notifies when `SupplySignal.Explode` runs (`OnCargoPlaneSignaled`). |
| `OnFeedbackReported` | `BasePlayer/<OnFeedbackReport>d__829.MoveNext` | `*(none)*` | `void` | `@11` | Notifies when `BasePlayer/<OnFeedbackReport>d__829.MoveNext` runs (`OnFeedbackReported`). |
| `OnLootEntity` | `PlayerLoot.StartLootingEntity` | `BaseEntity targetEntity, Boolean doPositionChecks` | `Boolean` (void hook) | `@29` | Notifies when `PlayerLoot.StartLootingEntity` runs (`OnLootEntity`). |
| `OnLootItem` | `PlayerLoot.StartLootingItem` | `Item item` | `Void` (void hook) | `@39` | Notifies when `PlayerLoot.StartLootingItem` runs (`OnLootItem`). |
| `OnPlayerAttack` | `BaseMelee.DoAttackShared` | `HitInfo info` | `Void` (void hook) | `@2` | Notifies when `BaseMelee.DoAttackShared` runs (`OnPlayerAttack`). |
| `OnPlayerAttack` | `BasePlayer.OnProjectileAttack` | `RPCMessage msg` | `Void` (void hook) | `@1874` | Notifies when `BasePlayer.OnProjectileAttack` runs (`OnPlayerAttack`). |
| `OnRconConnection` | `Facepunch.RCon/RConListener.ProcessConnections` | `*(none)*` | `void` | `@22` | Notifies when `Facepunch.RCon/RConListener.ProcessConnections` runs (`OnRconConnection`). |
| `OnSupplyDropDropped` | `CargoPlane.Update` | `*(none)*` | `Void` (void hook) | `@41` | Notifies when `CargoPlane.Update` runs (`OnSupplyDropDropped`). |
| `OnSupplyDropDropped` | `CargoPlane.Update` | `*(none)*` | `Void` (void hook) | `@41` | Notifies when `CargoPlane.Update` runs (`OnSupplyDropDropped`). |
| `OnSupplyDropDropped` | `CargoPlane.Update` | `*(none)*` | `Void` (void hook) | `@41` | Notifies when `CargoPlane.Update` runs (`OnSupplyDropDropped`). |
| `OnWireClear` | `WireTool.AttemptClearSlot` | `BaseNetworkable clearEnt, BasePlayer ply, Int32 clearIndex, Boolean isInput` | `Boolean` (void hook) | `@9` | Notifies when `WireTool.AttemptClearSlot` runs (`OnWireClear`). |
| `SplashThresholdField` | `SprayCanSpray.WantsSplash` | `ItemDefinition splashType, Int32 amount` | `Boolean` (void hook) | `@1` | Notifies when `SprayCanSpray.WantsSplash` runs (`SplashThresholdField`). |

### AI (2)

| Hook | Target | Parameters | Return / Behavior | Injection | Description |
| :--- | :--- | :--- | :--- | :--- | :--- |
| `OnAICaresAbout` | `AIBrainSenses.AiCaresAbout` | `BaseEntity entity` | `object` (non-null overrides/cancels) | `@0` | Intercepts/can cancel `AIBrainSenses.AiCaresAbout` runs (`OnAICaresAbout`). |
| `OnAIInitialize` | `BaseAIBrain.InitializeAI` | `*(none)*` | `Void` (void hook) | `@131` | Notifies when `BaseAIBrain.InitializeAI` runs (`OnAIInitialize`). |

### Animal (36)

| Hook | Target | Parameters | Return / Behavior | Injection | Description |
| :--- | :--- | :--- | :--- | :--- | :--- |
| `CanLivestockAnimalRefuseTarget` | `Rust.Ai.Gen2.LivestockAnimal.RefusesToTarget` | `BaseEntity entity` | `object` (non-null overrides/cancels) | `@11` | Intercepts/can cancel `Rust.Ai.Gen2.LivestockAnimal.RefusesToTarget` runs (`CanLivestockAnimalRefuseTarget`). |
| `OnAnimalDungProduce` | `RidableHorse.DoDung` | `*(none)*` | `object` (non-null overrides/cancels) | `@6` | Intercepts/can cancel `RidableHorse.DoDung` runs (`OnAnimalDungProduce`). |
| `OnAnimalDungProduced` | `RidableHorse.DoDung` | `*(none)*` | `Void` (void hook) | `@64` | Notifies when `RidableHorse.DoDung` runs (`OnAnimalDungProduced`). |
| `OnAnimalDungProduced` | `RidableHorse.DoDung` | `*(none)*` | `Void` (void hook) | `@64` | Notifies when `RidableHorse.DoDung` runs (`OnAnimalDungProduced`). |
| `OnCowMilk` | `Rust.Ai.Gen2.Cow.TryMilk` | `BasePlayer player` | `Boolean` (void hook) | `@73` | Notifies when `Rust.Ai.Gen2.Cow.TryMilk` runs (`OnCowMilk`). |
| `OnCowMilk` | `Rust.Ai.Gen2.Cow.TryMilk` | `BasePlayer player` | `Boolean` (void hook) | `@73` | Notifies when `Rust.Ai.Gen2.Cow.TryMilk` runs (`OnCowMilk`). |
| `OnCowMilk` | `Rust.Ai.Gen2.Cow.TryMilk` | `BasePlayer player` | `Boolean` (void hook) | `@73` | Notifies when `Rust.Ai.Gen2.Cow.TryMilk` runs (`OnCowMilk`). |
| `OnCowMilked` | `Rust.Ai.Gen2.Cow.TryMilk` | `BasePlayer player` | `Boolean` (void hook) | `@84` | Notifies when `Rust.Ai.Gen2.Cow.TryMilk` runs (`OnCowMilked`). |
| `OnDungProduced` | `BaseRidableAnimal.DoDung` | `*(none)*` | `void` | `@48` | Notifies when `BaseRidableAnimal.DoDung` runs (`OnDungProduced`). |
| `OnDungProduction` | `BaseRidableAnimal.DoDung` | `*(none)*` | `object` (non-null overrides/cancels) | `@6` | Intercepts/can cancel `BaseRidableAnimal.DoDung` runs (`OnDungProduction`). |
| `OnHorseDungUpdate` | `RidableHorse.UpdateDung` | `Single deltaTime` | `Void` (void hook) | `Prefix` | Notifies when `RidableHorse.UpdateDung` runs (`OnHorseDungUpdate`). |
| `OnHorseHitch` | `HitchTrough.AttemptToHitch` | `IHitchable hitchable, HitchSpot spot` | `object` (non-null overrides/cancels) | `@23` | Intercepts/can cancel `HitchTrough.AttemptToHitch` runs (`OnHorseHitch`). |
| `OnHorseLead` | `RidableHorse.SERVER_Lead` | `RPCMessage msg` | `object` (non-null overrides/cancels) | `@24` | Intercepts/can cancel `RidableHorse.SERVER_Lead` runs (`OnHorseLead`). |
| `OnHorseStaminaUpdate` | `RidableHorse.UpdateStamina` | `Single delta` | `Void` (void hook) | `Prefix` | Notifies when `RidableHorse.UpdateStamina` runs (`OnHorseStaminaUpdate`). |
| `OnHorseUnhitch` | `HitchTrough.UnHitch` | `IHitchable hitchable` | `object` (non-null overrides/cancels) | `@16` | Intercepts/can cancel `HitchTrough.UnHitch` runs (`OnHorseUnhitch`). |
| `OnLivestockAnimalClaim` | `Rust.Ai.Gen2.LivestockAnimal.ClaimByTrough` | `HitchTrough trough` | `object` (non-null overrides/cancels) | `@8` | Intercepts/can cancel `Rust.Ai.Gen2.LivestockAnimal.ClaimByTrough` runs (`OnLivestockAnimalClaim`). |
| `OnLivestockAnimalFamiliarityAdd` | `Rust.Ai.Gen2.LivestockAnimal.AddFamiliarity` | `UInt64 userId, Single seconds` | `object` (non-null overrides/cancels) | `@7` | Intercepts/can cancel `Rust.Ai.Gen2.LivestockAnimal.AddFamiliarity` runs (`OnLivestockAnimalFamiliarityAdd`). |
| `OnLivestockAnimalFamiliarityAdded` | `Rust.Ai.Gen2.LivestockAnimal.AddFamiliarity` | `UInt64 userId, Single seconds` | `Void` (void hook) | `@189` | Notifies when `Rust.Ai.Gen2.LivestockAnimal.AddFamiliarity` runs (`OnLivestockAnimalFamiliarityAdded`). |
| `OnLivestockAnimalFamiliarityAdded` | `Rust.Ai.Gen2.LivestockAnimal.AddFamiliarity` | `UInt64 userId, Single seconds` | `Void` (void hook) | `@189` | Notifies when `Rust.Ai.Gen2.LivestockAnimal.AddFamiliarity` runs (`OnLivestockAnimalFamiliarityAdded`). |
| `OnLivestockAnimalFamiliarityAdded` | `Rust.Ai.Gen2.LivestockAnimal.AddFamiliarity` | `UInt64 userId, Single seconds` | `Void` (void hook) | `@189` | Notifies when `Rust.Ai.Gen2.LivestockAnimal.AddFamiliarity` runs (`OnLivestockAnimalFamiliarityAdded`). |
| `OnLivestockAnimalGrown` | `Rust.Ai.Gen2.LivestockAnimal.GrowIntoAdult` | `*(none)*` | `LivestockAnimal` (void hook) | `@16` | Notifies when `Rust.Ai.Gen2.LivestockAnimal.GrowIntoAdult` runs (`OnLivestockAnimalGrown`). |
| `OnRidableAnimalClaim` | `RidableHorse.SERVER_Claim` | `RPCMessage msg` | `object` (non-null overrides/cancels) | `@23` | Intercepts/can cancel `RidableHorse.SERVER_Claim` runs (`OnRidableAnimalClaim`). |
| `OnRidableAnimalClaim` | `RidableHorse2.SERVER_Claim` | `BaseEntity/RPCMessage` | `object` (non-null overrides/cancels) | `@24` | Intercepts/can cancel `RidableHorse2.SERVER_Claim` runs (`OnRidableAnimalClaim`). |
| `OnRidableAnimalClaimed` | `RidableHorse.SERVER_Claim` | `RPCMessage msg` | `Void` (void hook) | `@64` | Notifies when `RidableHorse.SERVER_Claim` runs (`OnRidableAnimalClaimed`). |
| `OnRidableAnimalClaimed` | `RidableHorse2.SERVER_Claim` | `BaseEntity/RPCMessage` | `void` | `@55` | Notifies when `RidableHorse2.SERVER_Claim` runs (`OnRidableAnimalClaimed`). |
| `OnRidableAnimalDetach` | `RidableHorse2.SERVER_RequestDetach` | `BaseEntity/RPCMessage` | `object` (non-null overrides/cancels) | `@22` | Intercepts/can cancel `RidableHorse2.SERVER_RequestDetach` runs (`OnRidableAnimalDetach`). |
| `OnRidableAnimalLead` | `RidableHorse2.SERVER_Lead` | `BaseEntity/RPCMessage` | `object` (non-null overrides/cancels) | `@24` | Intercepts/can cancel `RidableHorse2.SERVER_Lead` runs (`OnRidableAnimalLead`). |
| `OnRidableAnimalTow` | `RidableHorse2.SERVER_RequestTow` | `BaseEntity/RPCMessage` | `object` (non-null overrides/cancels) | `@13` | Intercepts/can cancel `RidableHorse2.SERVER_RequestTow` runs (`OnRidableAnimalTow`). |
| `OnRidableHorseApplyBreed` | `RidableHorse.ApplyBreed` | `Int32 index` | `Void` (void hook) | `@0` | Notifies when `RidableHorse.ApplyBreed` runs (`OnRidableHorseApplyBreed`). |
| `OnRidableHorseApplyBreedInternal` | `RidableHorse.ApplyBreedInternal` | `HorseBreed breed` | `Void` (void hook) | `@0` | Notifies when `RidableHorse.ApplyBreedInternal` runs (`OnRidableHorseApplyBreedInternal`). |
| `OnRidableHorseGetBreed` | `RidableHorse.GetBreed` | `*(none)*` | `HorseBreed` (void hook) | `@0` | Notifies when `RidableHorse.GetBreed` runs (`OnRidableHorseGetBreed`). |
| `OnRidableHorseItemIsSaddle` | `RidableHorse.ItemIsSaddle` | `Item item` | `Boolean` (void hook) | `@0` | Notifies when `RidableHorse.ItemIsSaddle` runs (`OnRidableHorseItemIsSaddle`). |
| `OnRidableHorseSetBreed` | `RidableHorse.SetBreed` | `Int32 index` | `Void` (void hook) | `@0` | Notifies when `RidableHorse.SetBreed` runs (`OnRidableHorseSetBreed`). |
| `OnSaddleSwap` | `RidableHorse2.SERVER_RequestSaddleSwap` | `BaseEntity/RPCMessage` | `object` (non-null overrides/cancels) | `@32` | Intercepts/can cancel `RidableHorse2.SERVER_RequestSaddleSwap` runs (`OnSaddleSwap`). |
| `OnSheepShear` | `Rust.Ai.Gen2.Sheep.GiveShearItems` | `BasePlayer player, Single woolYieldScale` | `Void` (void hook) | `@47` | Notifies when `Rust.Ai.Gen2.Sheep.GiveShearItems` runs (`OnSheepShear`). |
| `OnSheepSheared` | `Rust.Ai.Gen2.Sheep.GiveShearItems` | `BasePlayer player, Single woolYieldScale` | `Void` (void hook) | `@16` | Notifies when `Rust.Ai.Gen2.Sheep.GiveShearItems` runs (`OnSheepSheared`). |

### Apartments (18)

| Hook | Target | Parameters | Return / Behavior | Injection | Description |
| :--- | :--- | :--- | :--- | :--- | :--- |
| `CanAffordApartmentMasterKey` | `NPCApartmentSecurity.Conversation_CanAffordMasterKey` | `BasePlayer player` | `object` (non-null overrides/cancels) | `@0` | Intercepts/can cancel `NPCApartmentSecurity.Conversation_CanAffordMasterKey` runs (`CanAffordApartmentMasterKey`). |
| `OnApartmentMasterKeyPurchase` | `NPCApartmentSecurity.OnPurchaseKey` | `BasePlayer player, Vector3 position` | `object` (non-null overrides/cancels) | `@0` | Intercepts/can cancel `NPCApartmentSecurity.OnPurchaseKey` runs (`OnApartmentMasterKeyPurchase`). |
| `OnApartmentMasterKeyPurchased` | `NPCApartmentSecurity.OnPurchaseKey` | `BasePlayer player, Vector3 position` | `Void` (void hook) | `@39` | Notifies when `NPCApartmentSecurity.OnPurchaseKey` runs (`OnApartmentMasterKeyPurchased`). |
| `OnApartmentMasterKeyPurchased` | `NPCApartmentSecurity.OnPurchaseKey` | `BasePlayer player, Vector3 position` | `Void` (void hook) | `@39` | Notifies when `NPCApartmentSecurity.OnPurchaseKey` runs (`OnApartmentMasterKeyPurchased`). |
| `OnApartmentRoomBreakInComplete` | `ApartmentDoor.CompleteBreakIn` | `BasePlayer player` | `object` (non-null overrides/cancels) | `@31` | Intercepts/can cancel `ApartmentDoor.CompleteBreakIn` runs (`OnApartmentRoomBreakInComplete`). |
| `OnApartmentRoomBreakInCompleted` | `ApartmentDoor.CompleteBreakIn` | `BasePlayer player` | `Void` (void hook) | `@108` | Notifies when `ApartmentDoor.CompleteBreakIn` runs (`OnApartmentRoomBreakInCompleted`). |
| `OnApartmentRoomCheckedout` | `ApartmentBuilding.TryCheckout` | `BasePlayer player` | `Boolean` (void hook) | `@26` | Notifies when `ApartmentBuilding.TryCheckout` runs (`OnApartmentRoomCheckedout`). |
| `OnApartmentRoomCheckout` | `ApartmentBuilding.TryCheckout` | `BasePlayer player` | `Boolean` (void hook) | `@10` | Notifies when `ApartmentBuilding.TryCheckout` runs (`OnApartmentRoomCheckout`). |
| `OnApartmentRoomPurchase` | `ApartmentBuilding.PurchaseRoom` | `BasePlayer player, ApartmentSize size` | `object` (non-null overrides/cancels) | `@14` | Intercepts/can cancel `ApartmentBuilding.PurchaseRoom` runs (`OnApartmentRoomPurchase`). |
| `OnApartmentRoomPurchased` | `ApartmentBuilding.PurchaseRoom` | `BasePlayer player, ApartmentSize size` | `Void` (void hook) | `@51` | Notifies when `ApartmentBuilding.PurchaseRoom` runs (`OnApartmentRoomPurchased`). |
| `OnApartmentRoomUpgrade` | `ApartmentBuilding.TryUpgradeRoom` | `BasePlayer player, ApartmentSize size` | `object` (non-null overrides/cancels) | `@21` | Intercepts/can cancel `ApartmentBuilding.TryUpgradeRoom` runs (`OnApartmentRoomUpgrade`). |
| `OnApartmentRoomUpgraded` | `ApartmentBuilding.TryUpgradeRoom` | `BasePlayer player, ApartmentSize size` | `Void` (void hook) | `@94` | Notifies when `ApartmentBuilding.TryUpgradeRoom` runs (`OnApartmentRoomUpgraded`). |
| `OnRentableShopBreakInComplete` | `RentableShop.CompleteBreakIn` | `BasePlayer player` | `object` (non-null overrides/cancels) | `@21` | Intercepts/can cancel `RentableShop.CompleteBreakIn` runs (`OnRentableShopBreakInComplete`). |
| `OnRentableShopBreakInCompleted` | `RentableShop.CompleteBreakIn` | `BasePlayer player` | `Void` (void hook) | `@95` | Notifies when `RentableShop.CompleteBreakIn` runs (`OnRentableShopBreakInCompleted`). |
| `OnRentableShopClose` | `RentableShop.CloseStore` | `Boolean notify` | `object` (non-null overrides/cancels) | `@0` | Intercepts/can cancel `RentableShop.CloseStore` runs (`OnRentableShopClose`). |
| `OnRentableShopClosed` | `RentableShop.OnShopClosed` | `Boolean notify` | `Void` (void hook) | `@96` | Notifies when `RentableShop.OnShopClosed` runs (`OnRentableShopClosed`). |
| `OnRentableShopOpen` | `RentableShop.Server_OpenStore` | `RPCMessage msg` | `object` (non-null overrides/cancels) | `@6` | Intercepts/can cancel `RentableShop.Server_OpenStore` runs (`OnRentableShopOpen`). |
| `OnRentableShopOpened` | `RentableShop.OnShopOpened` | `BasePlayer byPlayer` | `Void` (void hook) | `@151` | Notifies when `RentableShop.OnShopOpened` runs (`OnRentableShopOpened`). |

### Bookmark (10)

| Hook | Target | Parameters | Return / Behavior | Injection | Description |
| :--- | :--- | :--- | :--- | :--- | :--- |
| `OnBookmarkAdd` | `ComputerStation.AddBookmark` | `RPCMessage msg` | `object` (non-null overrides/cancels) | `@40` | Intercepts/can cancel `ComputerStation.AddBookmark` runs (`OnBookmarkAdd`). |
| `OnBookmarkControl` | `ComputerStation.BeginControllingBookmark` | `RPCMessage msg` | `object` (non-null overrides/cancels) | `@60` | Intercepts/can cancel `ComputerStation.BeginControllingBookmark` runs (`OnBookmarkControl`). |
| `OnBookmarkControlEnd` | `ComputerStation.StopControl` | `BasePlayer ply` | `object` (non-null overrides/cancels) | `@8` | Intercepts/can cancel `ComputerStation.StopControl` runs (`OnBookmarkControlEnd`). |
| `OnBookmarkControlEnded` | `ComputerStation.StopControl` | `BasePlayer ply` | `Void` (void hook) | `@62` | Notifies when `ComputerStation.StopControl` runs (`OnBookmarkControlEnded`). |
| `OnBookmarkControlEnded` | `ComputerStation.BeginControllingBookmark` | `RPCMessage msg` | `Void` (void hook) | `@76` | Notifies when `ComputerStation.BeginControllingBookmark` runs (`OnBookmarkControlEnded`). |
| `OnBookmarkControlEnded` | `ComputerStation.BeginControllingBookmark` | `RPCMessage msg` | `Void` (void hook) | `@76` | Notifies when `ComputerStation.BeginControllingBookmark` runs (`OnBookmarkControlEnded`). |
| `OnBookmarkControlStarted` | `ComputerStation.BeginControllingBookmark` | `RPCMessage msg` | `Void` (void hook) | `@144` | Notifies when `ComputerStation.BeginControllingBookmark` runs (`OnBookmarkControlStarted`). |
| `OnBookmarkDelete` | `ComputerStation.RemoveBookmark` | `String identifier, BasePlayer mountedPlayer` | `object` (non-null overrides/cancels) | `@9` | Intercepts/can cancel `ComputerStation.RemoveBookmark` runs (`OnBookmarkDelete`). |
| `OnBookmarkInput` | `ComputerStation.PlayerServerInput` | `InputState inputState, BasePlayer player` | `object` (non-null overrides/cancels) | `@36` | Intercepts/can cancel `ComputerStation.PlayerServerInput` runs (`OnBookmarkInput`). |
| `OnBookmarksSendControl` | `ComputerStation.SendControlBookmarks` | `BasePlayer player` | `object` (non-null overrides/cancels) | `@8` | Intercepts/can cancel `ComputerStation.SendControlBookmarks` runs (`OnBookmarksSendControl`). |

### Clans (5)

| Hook | Target | Parameters | Return / Behavior | Injection | Description |
| :--- | :--- | :--- | :--- | :--- | :--- |
| `OnClanManagerServer_CreateClan` | `ClanManager.Server_CreateClan` | `RPCMessage msg` | `UniTaskVoid` (void hook) | `@0` | Notifies when `ClanManager.Server_CreateClan` runs (`OnClanManagerServer_CreateClan`). |
| `OnClanManagerServer_GetClan` | `ClanManager.Server_GetClan` | `RPCMessage msg` | `UniTaskVoid` (void hook) | `@0` | Notifies when `ClanManager.Server_GetClan` runs (`OnClanManagerServer_GetClan`). |
| `OnClanManagerServer_GetInvitations` | `ClanManager.Server_GetInvitations` | `RPCMessage msg` | `UniTaskVoid` (void hook) | `@0` | Notifies when `ClanManager.Server_GetInvitations` runs (`OnClanManagerServer_GetInvitations`). |
| `OnClanManagerServer_GetLogs` | `ClanManager.Server_GetLogs` | `RPCMessage msg` | `UniTaskVoid` (void hook) | `@0` | Notifies when `ClanManager.Server_GetLogs` runs (`OnClanManagerServer_GetLogs`). |
| `OnClanManagerServer_GetScoreEvents` | `ClanManager.Server_GetScoreEvents` | `RPCMessage msg` | `UniTaskVoid` (void hook) | `@0` | Notifies when `ClanManager.Server_GetScoreEvents` runs (`OnClanManagerServer_GetScoreEvents`). |

### Combat (20)

| Hook | Target | Parameters | Return / Behavior | Injection | Description |
| :--- | :--- | :--- | :--- | :--- | :--- |
| `OnAutoTurretPeacekeeperMode` | `AutoTurret.PeacekeeperMode` | `*(none)*` | `Boolean` (void hook) | `@0` | Notifies when `AutoTurret.PeacekeeperMode` runs (`OnAutoTurretPeacekeeperMode`). |
| `OnAutoTurretPostServerLoad_Interference` | `AutoTurret.PostServerLoad_Interference` | `*(none)*` | `Void` (void hook) | `@0` | Notifies when `AutoTurret.PostServerLoad_Interference` runs (`OnAutoTurretPostServerLoad_Interference`). |
| `OnAutoTurretServerDestroy_Interference` | `AutoTurret.ServerDestroy_Interference` | `*(none)*` | `Void` (void hook) | `@0` | Notifies when `AutoTurret.ServerDestroy_Interference` runs (`OnAutoTurretServerDestroy_Interference`). |
| `OnAutoTurretServerInit_Interference` | `AutoTurret.ServerInit_Interference` | `*(none)*` | `Void` (void hook) | `@0` | Notifies when `AutoTurret.ServerInit_Interference` runs (`OnAutoTurretServerInit_Interference`). |
| `OnAutoTurretShouldApplyInterference` | `AutoTurret.ShouldApplyInterference` | `*(none)*` | `Boolean` (void hook) | `@0` | Notifies when `AutoTurret.ShouldApplyInterference` runs (`OnAutoTurretShouldApplyInterference`). |
| `OnBradleyAPCCheckForSplineStart` | `BradleyAPC.CheckForSplineStart` | `*(none)*` | `Void` (void hook) | `@0` | Notifies when `BradleyAPC.CheckForSplineStart` runs (`OnBradleyAPCCheckForSplineStart`). |
| `OnBradleyAPCIsOnSpline` | `BradleyAPC.IsOnSpline` | `*(none)*` | `Boolean` (void hook) | `@0` | Notifies when `BradleyAPC.IsOnSpline` runs (`OnBradleyAPCIsOnSpline`). |
| `OnBradleyAPCOnBasePathTrigger` | `BradleyAPC.OnBasePathTrigger` | `Int32 pathId, BasePath path` | `Void` (void hook) | `@0` | Notifies when `BradleyAPC.OnBasePathTrigger` runs (`OnBradleyAPCOnBasePathTrigger`). |
| `OnBradleyAPCOnSplinePathTrigger` | `BradleyAPC.OnSplinePathTrigger` | `Int32 pathId, WorldSpline spline, Int32 direction` | `Void` (void hook) | `@0` | Notifies when `BradleyAPC.OnSplinePathTrigger` runs (`OnBradleyAPCOnSplinePathTrigger`). |
| `OnBradleyAPCShouldJoinSpline` | `BradleyAPC.ShouldJoinSpline` | `WorldSpline spline` | `Boolean` (void hook) | `@0` | Notifies when `BradleyAPC.ShouldJoinSpline` runs (`OnBradleyAPCShouldJoinSpline`). |
| `OnPatrolHelicopterAntiHackVelocity` | `PatrolHelicopter.AntiHackVelocity` | `*(none)*` | `Single` (void hook) | `@0` | Notifies when `PatrolHelicopter.AntiHackVelocity` runs (`OnPatrolHelicopterAntiHackVelocity`). |
| `OnPatrolHelicopterInitalizeWeakspots` | `PatrolHelicopter.InitalizeWeakspots` | `*(none)*` | `Void` (void hook) | `@0` | Notifies when `PatrolHelicopter.InitalizeWeakspots` runs (`OnPatrolHelicopterInitalizeWeakspots`). |
| `OnPatrolHelicopterInitShared` | `PatrolHelicopter.InitShared` | `*(none)*` | `Void` (void hook) | `@0` | Notifies when `PatrolHelicopter.InitShared` runs (`OnPatrolHelicopterInitShared`). |
| `OnPatrolHelicopterOnAttacked` | `PatrolHelicopter.OnAttacked` | `HitInfo info` | `Void` (void hook) | `@0` | Notifies when `PatrolHelicopter.OnAttacked` runs (`OnPatrolHelicopterOnAttacked`). |
| `OnPatrolHelicopterRadarLock` | `PatrolHelicopter.RadarLock` | `SeekingServerProjectile incoming` | `Void` (void hook) | `@0` | Notifies when `PatrolHelicopter.RadarLock` runs (`OnPatrolHelicopterRadarLock`). |
| `OnSamSiteConsumptionAmount` | `SamSite.ConsumptionAmount` | `*(none)*` | `Int32` (void hook) | `@0` | Notifies when `SamSite.ConsumptionAmount` runs (`OnSamSiteConsumptionAmount`). |
| `OnSamSiteIsInDefenderMode` | `SamSite.IsInDefenderMode` | `*(none)*` | `Boolean` (void hook) | `@0` | Notifies when `SamSite.IsInDefenderMode` runs (`OnSamSiteIsInDefenderMode`). |
| `OnSamSiteIsPowered` | `SamSite.IsPowered` | `*(none)*` | `Boolean` (void hook) | `@0` | Notifies when `SamSite.IsPowered` runs (`OnSamSiteIsPowered`). |
| `OnSamSiteMarkIODirty` | `SamSite.MarkIODirty` | `*(none)*` | `Void` (void hook) | `@0` | Notifies when `SamSite.MarkIODirty` runs (`OnSamSiteMarkIODirty`). |
| `OnSamSiteSetTarget` | `SamSite.SetTarget` | `ISamSiteTarget target` | `Void` (void hook) | `@0` | Notifies when `SamSite.SetTarget` runs (`OnSamSiteSetTarget`). |

### CommunityUI (2)

| Hook | Target | Parameters | Return / Behavior | Injection | Description |
| :--- | :--- | :--- | :--- | :--- | :--- |
| `OnCuiDraggableDrag` | `CommunityEntity.Hook_DragRPC` | `BasePlayer player, String name, Vector3 position, DraggablePositionSendType type` | `Void` (void hook) | `@0` | Notifies when `CommunityEntity.Hook_DragRPC` runs (`OnCuiDraggableDrag`). |
| `OnCuiDraggableDrop` | `CommunityEntity.Hook_DropRPC` | `BasePlayer player, String draggedName, String draggedSlot, String swappedName, String swappedSlot` | `Void` (void hook) | `@0` | Notifies when `CommunityEntity.Hook_DropRPC` runs (`OnCuiDraggableDrop`). |

### Crafting (23)

| Hook | Target | Parameters | Return / Behavior | Injection | Description |
| :--- | :--- | :--- | :--- | :--- | :--- |
| `CanBeRecycled` | `Recycler.CanBeRecycled` | `Item item` | `object` (non-null overrides/cancels) | `@0` | Intercepts/can cancel `Recycler.CanBeRecycled` runs (`CanBeRecycled`). |
| `CanCraft` | `ItemCrafter.CanCraft` | `ItemBlueprint bp, Int32 amount, Boolean free` | `object` (non-null overrides/cancels) | `@71` | Intercepts/can cancel `ItemCrafter.CanCraft` runs (`CanCraft`). |
| `CanCraft` | `PlayerBlueprints.CanCraft` | `Int32 itemid, Int32 skinItemId, BasePlayer player` | `object` (non-null overrides/cancels) | `@9` | Intercepts/can cancel `PlayerBlueprints.CanCraft` runs (`CanCraft`). |
| `CanRecycle` | `Recycler.HasRecyclable` | `*(none)*` | `object` (non-null overrides/cancels) | `@8` | Intercepts/can cancel `Recycler.HasRecyclable` runs (`CanRecycle`). |
| `OnEntityReskin` | `SprayCan.ChangeItemSkin` | `RPCMessage msg` | `object` (non-null overrides/cancels) | `@49` | Intercepts/can cancel `SprayCan.ChangeItemSkin` runs (`OnEntityReskin`). |
| `OnEntityReskinned` | `SprayCan.ChangeItemSkin` | `RPCMessage msg` | `Void` (void hook) | `@118` | Notifies when `SprayCan.ChangeItemSkin` runs (`OnEntityReskinned`). |
| `OnIngredientsCollect` | `ItemCrafter.CollectIngredients` | `ItemBlueprint bp, ItemCraftTask task, Int32 amount, BasePlayer player, Boolean takeBroken` | `object` (non-null overrides/cancels) | `@0` | Intercepts/can cancel `ItemCrafter.CollectIngredients` runs (`OnIngredientsCollect`). |
| `OnMixingTableCanAcceptItem` | `MixingTable.CanAcceptItem` | `BasePlayer player, Item item, Int32 targetSlot` | `Boolean` (void hook) | `@0` | Notifies when `MixingTable.CanAcceptItem` runs (`OnMixingTableCanAcceptItem`). |
| `OnMixingTableOnInventoryDirty` | `MixingTable.OnInventoryDirty` | `*(none)*` | `Void` (void hook) | `@0` | Notifies when `MixingTable.OnInventoryDirty` runs (`OnMixingTableOnInventoryDirty`). |
| `OnMixingTableReturnInventory` | `MixingTable.ReturnInventory` | `BasePlayer player` | `Void` (void hook) | `@0` | Notifies when `MixingTable.ReturnInventory` runs (`OnMixingTableReturnInventory`). |
| `OnMixingTableSV_FillInventoryForRecipe` | `MixingTable.SV_FillInventoryForRecipe` | `RPCMessage msg` | `Void` (void hook) | `@0` | Notifies when `MixingTable.SV_FillInventoryForRecipe` runs (`OnMixingTableSV_FillInventoryForRecipe`). |
| `OnMixingTableTryFillInventoryForRecipe` | `MixingTable.TryFillInventoryForRecipe` | `Recipe recipe, BasePlayer player, Int32 amount` | `Void` (void hook) | `@0` | Notifies when `MixingTable.TryFillInventoryForRecipe` runs (`OnMixingTableTryFillInventoryForRecipe`). |
| `OnResearchTableGetBlueprintStacksize` | `ResearchTable.GetBlueprintStacksize` | `Item sourceItem` | `Int32` (void hook) | `@0` | Notifies when `ResearchTable.GetBlueprintStacksize` runs (`OnResearchTableGetBlueprintStacksize`). |
| `OnResearchTableGetIdealSlot` | `ResearchTable.GetIdealSlot` | `BasePlayer player, ItemContainer container, Item item` | `Int32` (void hook) | `@0` | Notifies when `ResearchTable.GetIdealSlot` runs (`OnResearchTableGetIdealSlot`). |
| `OnResearchTableIsItemResearchable` | `ResearchTable.IsItemResearchable` | `Item item` | `Boolean` (void hook) | `@0` | Notifies when `ResearchTable.IsItemResearchable` runs (`OnResearchTableIsItemResearchable`). |
| `OnResearchTableIsResearching` | `ResearchTable.IsResearching` | `*(none)*` | `Boolean` (void hook) | `@0` | Notifies when `ResearchTable.IsResearching` runs (`OnResearchTableIsResearching`). |
| `OnResearchTableRarityMultiplier` | `ResearchTable.RarityMultiplier` | `Rarity rarity` | `Int32` (void hook) | `@0` | Notifies when `ResearchTable.RarityMultiplier` runs (`OnResearchTableRarityMultiplier`). |
| `OnSprayCreate` | `SprayCan.CreateSpray` | `RPCMessage msg` | `object` (non-null overrides/cancels) | `@91` | Intercepts/can cancel `SprayCan.CreateSpray` runs (`OnSprayCreate`). |
| `OnWorkbenchGetTechTreeCostMultiplier` | `Workbench.GetTechTreeCostMultiplier` | `*(none)*` | `Single` (void hook) | `@0` | Notifies when `Workbench.GetTechTreeCostMultiplier` runs (`OnWorkbenchGetTechTreeCostMultiplier`). |
| `OnWorkbenchIsUpgradeBlockedByClearanceZone` | `Workbench.IsUpgradeBlockedByClearanceZone` | `ItemDefinition upgradeDef` | `Boolean` (void hook) | `@0` | Notifies when `Workbench.IsUpgradeBlockedByClearanceZone` runs (`OnWorkbenchIsUpgradeBlockedByClearanceZone`). |
| `OnWorkbenchIsUpgradeBlockedByClearanceZoneInternal` | `Workbench.IsUpgradeBlockedByClearanceZoneInternal` | `ItemDefinition upgradeDef` | `Boolean` (void hook) | `@0` | Notifies when `Workbench.IsUpgradeBlockedByClearanceZoneInternal` runs (`OnWorkbenchIsUpgradeBlockedByClearanceZoneInternal`). |
| `OnWorkbenchIsUpgradeSlot` | `Workbench.IsUpgradeSlot` | `Int32 slot` | `Boolean` (void hook) | `@0` | Notifies when `Workbench.IsUpgradeSlot` runs (`OnWorkbenchIsUpgradeSlot`). |
| `OnWorkbenchRefreshPreventBuildingZones` | `Workbench.RefreshPreventBuildingZones` | `HashSet`1 installedUpgrades` | `Void` (void hook) | `@0` | Notifies when `Workbench.RefreshPreventBuildingZones` runs (`OnWorkbenchRefreshPreventBuildingZones`). |

### Economy (5)

| Hook | Target | Parameters | Return / Behavior | Injection | Description |
| :--- | :--- | :--- | :--- | :--- | :--- |
| `OnVendingMachineAddPurchaseHistory` | `VendingMachine.AddPurchaseHistory` | `Int32 itemId, Int32 amount, Int32 priceId, Int32 price, Boolean itemIsBp, Boolean priceIsBp` | `Void` (void hook) | `@0` | Notifies when `VendingMachine.AddPurchaseHistory` runs (`OnVendingMachineAddPurchaseHistory`). |
| `OnVendingMachineClearAllVendingCustomerHistory` | `VendingMachine.ClearAllVendingCustomerHistory` | `*(none)*` | `Void` (void hook) | `@0` | Notifies when `VendingMachine.ClearAllVendingCustomerHistory` runs (`OnVendingMachineClearAllVendingCustomerHistory`). |
| `OnVendingMachineClearAllVendingHistory` | `VendingMachine.ClearAllVendingHistory` | `*(none)*` | `Void` (void hook) | `@0` | Notifies when `VendingMachine.ClearAllVendingHistory` runs (`OnVendingMachineClearAllVendingHistory`). |
| `OnVendingMachineSV_RequestLongTermData` | `VendingMachine.SV_RequestLongTermData` | `RPCMessage msg` | `Void` (void hook) | `@0` | Notifies when `VendingMachine.SV_RequestLongTermData` runs (`OnVendingMachineSV_RequestLongTermData`). |
| `OnVendingMachineSV_RequestPurchaseData` | `VendingMachine.SV_RequestPurchaseData` | `RPCMessage msg` | `Void` (void hook) | `@0` | Notifies when `VendingMachine.SV_RequestPurchaseData` runs (`OnVendingMachineSV_RequestPurchaseData`). |

### Electrical (35)

| Hook | Target | Parameters | Return / Behavior | Injection | Description |
| :--- | :--- | :--- | :--- | :--- | :--- |
| `OnBoomBoxClearRadioByUser` | `BoomBox.ClearRadioByUser` | `Arg arg` | `Void` (void hook) | `@0` | Notifies when `BoomBox.ClearRadioByUser` runs (`OnBoomBoxClearRadioByUser`). |
| `OnBoomBoxClearRadioByUserId` | `BoomBox.ClearRadioByUserId` | `UInt64 id` | `Boolean` (void hook) | `@0` | Notifies when `BoomBox.ClearRadioByUserId` runs (`OnBoomBoxClearRadioByUserId`). |
| `OnBoomBoxGetStationData` | `BoomBox.GetStationData` | `*(none)*` | `Dictionary`2` (void hook) | `@0` | Notifies when `BoomBox.GetStationData` runs (`OnBoomBoxGetStationData`). |
| `OnBoomBoxLoadStations` | `BoomBox.LoadStations` | `*(none)*` | `Void` (void hook) | `@0` | Notifies when `BoomBox.LoadStations` runs (`OnBoomBoxLoadStations`). |
| `OnBoomBoxParseServerUrlList` | `BoomBox.ParseServerUrlList` | `*(none)*` | `Void` (void hook) | `@0` | Notifies when `BoomBox.ParseServerUrlList` runs (`OnBoomBoxParseServerUrlList`). |
| `OnElectricSwitchCalculateCurrentEnergy` | `ElectricSwitch.CalculateCurrentEnergy` | `Int32 inputAmount, Int32 inputSlot` | `Int32` (void hook) | `@0` | Notifies when `ElectricSwitch.CalculateCurrentEnergy` runs (`OnElectricSwitchCalculateCurrentEnergy`). |
| `OnElectricSwitchConsumptionAmount` | `ElectricSwitch.ConsumptionAmount` | `*(none)*` | `Int32` (void hook) | `@0` | Notifies when `ElectricSwitch.ConsumptionAmount` runs (`OnElectricSwitchConsumptionAmount`). |
| `OnElectricSwitchGetPassthroughAmount` | `ElectricSwitch.GetPassthroughAmount` | `Int32 outputSlot` | `Int32` (void hook) | `@0` | Notifies when `ElectricSwitch.GetPassthroughAmount` runs (`OnElectricSwitchGetPassthroughAmount`). |
| `OnElectricSwitchResetIOState` | `ElectricSwitch.ResetIOState` | `*(none)*` | `Void` (void hook) | `@0` | Notifies when `ElectricSwitch.ResetIOState` runs (`OnElectricSwitchResetIOState`). |
| `OnElectricSwitchWantsPower` | `ElectricSwitch.WantsPower` | `Int32 inputIndex` | `Boolean` (void hook) | `@0` | Notifies when `ElectricSwitch.WantsPower` runs (`OnElectricSwitchWantsPower`). |
| `OnElevatorCallElevator` | `Elevator.CallElevator` | `*(none)*` | `Void` (void hook) | `@0` | Notifies when `Elevator.CallElevator` runs (`OnElevatorCallElevator`). |
| `OnElevatorConsumptionAmount` | `Elevator.ConsumptionAmount` | `*(none)*` | `Int32` (void hook) | `@0` | Notifies when `Elevator.ConsumptionAmount` runs (`OnElevatorConsumptionAmount`). |
| `OnElevatorOnDeployed` | `Elevator.OnDeployed` | `BaseEntity parent, BasePlayer deployedBy, Item fromItem` | `Void` (void hook) | `@0` | Notifies when `Elevator.OnDeployed` runs (`OnElevatorOnDeployed`). |
| `OnElevatorOpenLiftDoors` | `Elevator.OpenLiftDoors` | `*(none)*` | `Void` (void hook) | `@0` | Notifies when `Elevator.OpenLiftDoors` runs (`OnElevatorOpenLiftDoors`). |
| `OnElevatorServer_RaiseLowerElevator` | `Elevator.Server_RaiseLowerElevator` | `Int32 targetFloor, Boolean relative, Boolean& wantsMoveUp` | `Void` (void hook) | `@0` | Notifies when `Elevator.Server_RaiseLowerElevator` runs (`OnElevatorServer_RaiseLowerElevator`). |
| `OnNeonSignConsumptionAmount` | `NeonSign.ConsumptionAmount` | `*(none)*` | `Int32` (void hook) | `@0` | Notifies when `NeonSign.ConsumptionAmount` runs (`OnNeonSignConsumptionAmount`). |
| `OnNeonSignDesiredPower` | `NeonSign.DesiredPower` | `Int32 inputIndex` | `Int32` (void hook) | `@0` | Notifies when `NeonSign.DesiredPower` runs (`OnNeonSignDesiredPower`). |
| `OnNeonSignSwitchToFrame` | `NeonSign.SwitchToFrame` | `Int32 index` | `Void` (void hook) | `@0` | Notifies when `NeonSign.SwitchToFrame` runs (`OnNeonSignSwitchToFrame`). |
| `OnNeonSignUpdateFromInput` | `NeonSign.UpdateFromInput` | `Int32 inputAmount, Int32 inputSlot` | `Void` (void hook) | `@0` | Notifies when `NeonSign.UpdateFromInput` runs (`OnNeonSignUpdateFromInput`). |
| `OnNeonSignUpdateHasPower` | `NeonSign.UpdateHasPower` | `Int32 inputAmount, Int32 inputSlot` | `Void` (void hook) | `@0` | Notifies when `NeonSign.UpdateHasPower` runs (`OnNeonSignUpdateHasPower`). |
| `OnRFBroadcasterCanChangeFrequency` | `RFBroadcaster.CanChangeFrequency` | `BasePlayer player` | `Boolean` (void hook) | `@0` | Notifies when `RFBroadcaster.CanChangeFrequency` runs (`OnRFBroadcasterCanChangeFrequency`). |
| `OnRFBroadcasterGetFrequency` | `RFBroadcaster.GetFrequency` | `*(none)*` | `Int32` (void hook) | `@0` | Notifies when `RFBroadcaster.GetFrequency` runs (`OnRFBroadcasterGetFrequency`). |
| `OnRFBroadcasterGetMaxRange` | `RFBroadcaster.GetMaxRange` | `*(none)*` | `Single` (void hook) | `@0` | Notifies when `RFBroadcaster.GetMaxRange` runs (`OnRFBroadcasterGetMaxRange`). |
| `OnRFBroadcasterGetPosition` | `RFBroadcaster.GetPosition` | `*(none)*` | `Vector3` (void hook) | `@0` | Notifies when `RFBroadcaster.GetPosition` runs (`OnRFBroadcasterGetPosition`). |
| `OnRFBroadcasterRFSignalUpdate` | `RFBroadcaster.RFSignalUpdate` | `Boolean on` | `Void` (void hook) | `@0` | Notifies when `RFBroadcaster.RFSignalUpdate` runs (`OnRFBroadcasterRFSignalUpdate`). |
| `OnRFReceiverCanChangeFrequency` | `RFReceiver.CanChangeFrequency` | `BasePlayer player` | `Boolean` (void hook) | `@0` | Notifies when `RFReceiver.CanChangeFrequency` runs (`OnRFReceiverCanChangeFrequency`). |
| `OnRFReceiverGetFrequency` | `RFReceiver.GetFrequency` | `*(none)*` | `Int32` (void hook) | `@0` | Notifies when `RFReceiver.GetFrequency` runs (`OnRFReceiverGetFrequency`). |
| `OnRFReceiverGetMaxRange` | `RFReceiver.GetMaxRange` | `*(none)*` | `Single` (void hook) | `@0` | Notifies when `RFReceiver.GetMaxRange` runs (`OnRFReceiverGetMaxRange`). |
| `OnRFReceiverGetPosition` | `RFReceiver.GetPosition` | `*(none)*` | `Vector3` (void hook) | `@0` | Notifies when `RFReceiver.GetPosition` runs (`OnRFReceiverGetPosition`). |
| `OnRFReceiverRFSignalUpdate` | `RFReceiver.RFSignalUpdate` | `Boolean on` | `Void` (void hook) | `@0` | Notifies when `RFReceiver.RFSignalUpdate` runs (`OnRFReceiverRFSignalUpdate`). |
| `OnTelephoneAnswerPhone` | `Telephone.AnswerPhone` | `RPCMessage msg` | `Void` (void hook) | `@0` | Notifies when `Telephone.AnswerPhone` runs (`OnTelephoneAnswerPhone`). |
| `OnTelephoneClearCurrentUser` | `Telephone.ClearCurrentUser` | `RPCMessage msg` | `Void` (void hook) | `@0` | Notifies when `Telephone.ClearCurrentUser` runs (`OnTelephoneClearCurrentUser`). |
| `OnTelephoneDoServerDestroy` | `Telephone.DoServerDestroy` | `*(none)*` | `Void` (void hook) | `@0` | Notifies when `Telephone.DoServerDestroy` runs (`OnTelephoneDoServerDestroy`). |
| `OnTelephoneInitiateCall` | `Telephone.InitiateCall` | `RPCMessage msg` | `Void` (void hook) | `@0` | Notifies when `Telephone.InitiateCall` runs (`OnTelephoneInitiateCall`). |
| `OnTelephoneSetCurrentUser` | `Telephone.SetCurrentUser` | `RPCMessage msg` | `Void` (void hook) | `@0` | Notifies when `Telephone.SetCurrentUser` runs (`OnTelephoneSetCurrentUser`). |

### Electronic (28)

| Hook | Target | Parameters | Return / Behavior | Injection | Description |
| :--- | :--- | :--- | :--- | :--- | :--- |
| `OnButtonPress` | `PressButton.RPC_Press` | `RPCMessage msg` | `object` (non-null overrides/cancels) | `@0` | Intercepts/can cancel `PressButton.RPC_Press` runs (`OnButtonPress`). |
| `OnCardSwipe` | `CardReader.ServerCardSwiped` | `RPCMessage msg` | `object` (non-null overrides/cancels) | `@64` | Intercepts/can cancel `CardReader.ServerCardSwiped` runs (`OnCardSwipe`). |
| `OnCCTVDirectionChange` | `CCTV_RC.Server_SetDir` | `RPCMessage msg` | `object` (non-null overrides/cancels) | `@14` | Intercepts/can cancel `CCTV_RC.Server_SetDir` runs (`OnCCTVDirectionChange`). |
| `OnCounterModeToggle` | `PowerCounter.ToggleDisplayMode` | `RPCMessage msg` | `Void` (void hook) | `@20` | Notifies when `PowerCounter.ToggleDisplayMode` runs (`OnCounterModeToggle`). |
| `OnCounterModeToggle` | `PowerCounter.ToggleDisplayMode` | `RPCMessage msg` | `Void` (void hook) | `@20` | Notifies when `PowerCounter.ToggleDisplayMode` runs (`OnCounterModeToggle`). |
| `OnCounterTargetChange` | `PowerCounter.SERVER_SetTarget` | `RPCMessage msg` | `Void` (void hook) | `@20` | Notifies when `PowerCounter.SERVER_SetTarget` runs (`OnCounterTargetChange`). |
| `OnCounterTargetChange` | `PowerCounter.SERVER_SetTarget` | `RPCMessage msg` | `Void` (void hook) | `@20` | Notifies when `PowerCounter.SERVER_SetTarget` runs (`OnCounterTargetChange`). |
| `OnDigitalClockAlarmsSet` | `DigitalClock.RPC_SetAlarms` | `RPCMessage msg` | `object` (non-null overrides/cancels) | `@11` | Intercepts/can cancel `DigitalClock.RPC_SetAlarms` runs (`OnDigitalClockAlarmsSet`). |
| `OnDigitalClockRing` | `DigitalClock.Ring` | `*(none)*` | `object` (non-null overrides/cancels) | `@0` | Intercepts/can cancel `DigitalClock.Ring` runs (`OnDigitalClockRing`). |
| `OnDigitalClockRingStop` | `DigitalClock.StopRinging` | `*(none)*` | `object` (non-null overrides/cancels) | `@0` | Intercepts/can cancel `DigitalClock.StopRinging` runs (`OnDigitalClockRingStop`). |
| `OnDigitalClockSetAlarms` | `DigitalClock.RPC_SetAlarms` | `RPCMessage msg` | `object` (non-null overrides/cancels) | `@0` | Intercepts/can cancel `DigitalClock.RPC_SetAlarms` runs (`OnDigitalClockSetAlarms`). |
| `OnDigitalClockStopRinging` | `DigitalClock.StopRinging` | `*(none)*` | `object` (non-null overrides/cancels) | `@0` | Intercepts/can cancel `DigitalClock.StopRinging` runs (`OnDigitalClockStopRinging`). |
| `OnEntityControl` | `AutoTurret.CanControl` | `UInt64 playerID` | `object` (non-null overrides/cancels) | `@0` | Intercepts/can cancel `AutoTurret.CanControl` runs (`OnEntityControl`). |
| `OnEntityControl` | `PoweredRemoteControlEntity.CanControl` | `UInt64 playerID` | `object` (non-null overrides/cancels) | `@0` | Intercepts/can cancel `PoweredRemoteControlEntity.CanControl` runs (`OnEntityControl`). |
| `OnEntityControl` | `RemoteControlEntity.CanControl` | `UInt64 playerID` | `object` (non-null overrides/cancels) | `@0` | Intercepts/can cancel `RemoteControlEntity.CanControl` runs (`OnEntityControl`). |
| `OnExcavatorSuppliesRequest` | `ExcavatorSignalComputer.RequestSupplies` | `RPCMessage rpc` | `object` (non-null overrides/cancels) | `@15` | Intercepts/can cancel `ExcavatorSignalComputer.RequestSupplies` runs (`OnExcavatorSuppliesRequest`). |
| `OnExcavatorSuppliesRequested` | `ExcavatorSignalComputer.RequestSupplies` | `RPCMessage rpc` | `Void` (void hook) | `@69` | Notifies when `ExcavatorSignalComputer.RequestSupplies` runs (`OnExcavatorSuppliesRequested`). |
| `OnInputUpdate` | `IOEntity.UpdateFromInput` | `Int32 inputAmount, Int32 inputSlot` | `object` (non-null overrides/cancels) | `@0` | Intercepts/can cancel `IOEntity.UpdateFromInput` runs (`OnInputUpdate`). |
| `OnIORefCleared` | `IOEntity/IORef.Clear` | `*(none)*` | `void` | `@10` | Notifies when `IOEntity/IORef.Clear` runs (`OnIORefCleared`). |
| `OnIORefCleared` | `IOEntity/IORef.Clear` | `*(none)*` | `void` | `@10` | Notifies when `IOEntity/IORef.Clear` runs (`OnIORefCleared`). |
| `OnOutputUpdate` | `IOEntity.UpdateOutputs` | `*(none)*` | `object` (non-null overrides/cancels) | `@0` | Intercepts/can cancel `IOEntity.UpdateOutputs` runs (`OnOutputUpdate`). |
| `OnPhoneNameUpdate` | `PhoneController.UpdatePhoneName` | `String newName` | `object` (non-null overrides/cancels) | `@9` | Intercepts/can cancel `PhoneController.UpdatePhoneName` runs (`OnPhoneNameUpdate`). |
| `OnPhoneNameUpdated` | `PhoneController.UpdatePhoneName` | `String newName` | `Void` (void hook) | `@25` | Notifies when `PhoneController.UpdatePhoneName` runs (`OnPhoneNameUpdated`). |
| `OnPowergridStageChange` | `PowergridManager.ServerTick` | `*(none)*` | `Void` (void hook) | `@39` | Notifies when `PowergridManager.ServerTick` runs (`OnPowergridStageChange`). |
| `OnPowergridStageChange` | `PowergridManager.ServerTick` | `*(none)*` | `Void` (void hook) | `@39` | Notifies when `PowergridManager.ServerTick` runs (`OnPowergridStageChange`). |
| `OnPowergridStageChanged` | `PowergridManager.ServerTick` | `*(none)*` | `Void` (void hook) | `@36` | Notifies when `PowergridManager.ServerTick` runs (`OnPowergridStageChanged`). |
| `OnSensorDetect` | `HBHFSensor.CountDetectedPlayers` | `*(none)*` | `Int32` (void hook) | `@44` | Notifies when `HBHFSensor.CountDetectedPlayers` runs (`OnSensorDetect`). |
| `OnSolarPanelSunUpdate` | `SolarPanel.SunUpdate` | `*(none)*` | `object` (non-null overrides/cancels) | `@58` | Intercepts/can cancel `SolarPanel.SunUpdate` runs (`OnSolarPanelSunUpdate`). |

### Elevator (6)

| Hook | Target | Parameters | Return / Behavior | Injection | Description |
| :--- | :--- | :--- | :--- | :--- | :--- |
| `CanElevatorLiftMove` | `ElevatorLift.CanMove` | `*(none)*` | `object` (non-null overrides/cancels) | `@0` | Intercepts/can cancel `ElevatorLift.CanMove` runs (`CanElevatorLiftMove`). |
| `OnElevatorButtonPress` | `ElevatorLift.Server_RaiseLowerFloor` | `RPCMessage msg` | `object` (non-null overrides/cancels) | `@8` | Intercepts/can cancel `ElevatorLift.Server_RaiseLowerFloor` runs (`OnElevatorButtonPress`). |
| `OnElevatorCall` | `Elevator.<CallElevator>b__26_0` | `Elevator elevatorEnt` | `object` (non-null overrides/cancels) | `@3` | Intercepts/can cancel `Elevator.<CallElevator>b__26_0` runs (`OnElevatorCall`). |
| `OnElevatorMove` | `Elevator.RequestMoveLiftTo` | `Int32 targetFloor, Single& timeToTravel, Elevator fromElevator` | `Boolean` (void hook) | `@3` | Notifies when `Elevator.RequestMoveLiftTo` runs (`OnElevatorMove`). |
| `OnLiftUse` | `Lift.RPC_UseLift` | `RPCMessage rpc` | `object` (non-null overrides/cancels) | `@5` | Intercepts/can cancel `Lift.RPC_UseLift` runs (`OnLiftUse`). |
| `OnLiftUse` | `ProceduralLift.RPC_UseLift` | `RPCMessage rpc` | `object` (non-null overrides/cancels) | `@5` | Intercepts/can cancel `ProceduralLift.RPC_UseLift` runs (`OnLiftUse`). |

### Entity (128)

| Hook | Target | Parameters | Return / Behavior | Injection | Description |
| :--- | :--- | :--- | :--- | :--- | :--- |
| `CanEntityBeHostile` | `BaseCombatEntity.IsHostile` | `*(none)*` | `object` (non-null overrides/cancels) | `@0` | Intercepts/can cancel `BaseCombatEntity.IsHostile` runs (`CanEntityBeHostile`). |
| `CanEntityBeHostile` | `BasePlayer.IsHostile` | `*(none)*` | `object` (non-null overrides/cancels) | `@0` | Intercepts/can cancel `BasePlayer.IsHostile` runs (`CanEntityBeHostile`). |
| `CanExplosiveStick` | `TimedExplosive.CanStickTo` | `BaseEntity entity` | `object` (non-null overrides/cancels) | `@0` | Intercepts/can cancel `TimedExplosive.CanStickTo` runs (`CanExplosiveStick`). |
| `CanLootEntity` | `WorldItem.RPC_OpenLoot` | `RPCMessage rpc` | `object` (non-null overrides/cancels) | `@41` | Intercepts/can cancel `WorldItem.RPC_OpenLoot` runs (`CanLootEntity`). |
| `CanMannequinChangePose` | `Mannequin.Server_ChangePose` | `RPCMessage msg` | `object` (non-null overrides/cancels) | `@12` | Intercepts/can cancel `Mannequin.Server_ChangePose` runs (`CanMannequinChangePose`). |
| `CanMannequinSwap` | `Mannequin.Server_RequestSwap` | `RPCMessage msg` | `object` (non-null overrides/cancels) | `@15` | Intercepts/can cancel `Mannequin.Server_RequestSwap` runs (`CanMannequinSwap`). |
| `CanSamSiteShoot` | `SamSite.WeaponTick` | `*(none)*` | `object` (non-null overrides/cancels) | `@39` | Intercepts/can cancel `SamSite.WeaponTick` runs (`CanSamSiteShoot`). |
| `CanSeeStash` | `BasePlayer.CheckStashRevealInvoke` | `*(none)*` | `object` (non-null overrides/cancels) | `@43` | Intercepts/can cancel `BasePlayer.CheckStashRevealInvoke` runs (`CanSeeStash`). |
| `CanWaterBallSplash` | `WaterBall.DoSplash` | `Vector3 position, Single radius, ItemDefinition liquidDef, Int32 amount, Boolean funWater` | `object` (non-null overrides/cancels) | `@0` | Intercepts/can cancel `WaterBall.DoSplash` runs (`CanWaterBallSplash`). |
| `IOnBaseCombatEntityHurt` | `BaseCombatEntity.Hurt` | `Single amount` | `object` (non-null overrides/cancels) | `@225` | Intercepts/can cancel `BaseCombatEntity.Hurt` runs (`IOnBaseCombatEntityHurt`). |
| `IOnEntitySaved` | `BaseNetworkable.ToStream` | `Stream stream, SaveInfo saveInfo` | `Void` (void hook) | `@38` | Notifies when `BaseNetworkable.ToStream` runs (`IOnEntitySaved`). |
| `OnAirdrop` | `CargoPlane.UpdateDropPosition` | `Vector3 newDropPosition` | `Void` (void hook) | `@90` | Notifies when `CargoPlane.UpdateDropPosition` runs (`OnAirdrop`). |
| `OnAnalysisComplete` | `SurveyCrater.AnalysisComplete` | `RPCMessage msg` | `Void` (void hook) | `@0` | Notifies when `SurveyCrater.AnalysisComplete` runs (`OnAnalysisComplete`). |
| `OnArcadeAddScore` | `BaseArcadeMachine.AddScore` | `BasePlayer player, Int32 score` | `Void` (void hook) | `@36` | Notifies when `BaseArcadeMachine.AddScore` runs (`OnArcadeAddScore`). |
| `OnArcadeScoreAdded` | `BaseArcadeMachine.AddScore` | `BasePlayer player, Int32 score` | `Void` (void hook) | `@63` | Notifies when `BaseArcadeMachine.AddScore` runs (`OnArcadeScoreAdded`). |
| `OnBedMade` | `SleepingBag.RPC_MakeBed` | `RPCMessage msg` | `Void` (void hook) | `@80` | Notifies when `SleepingBag.RPC_MakeBed` runs (`OnBedMade`). |
| `OnBigWheelLoss` | `BigWheelGame.Payout` | `*(none)*` | `Void` (void hook) | `@94` | Notifies when `BigWheelGame.Payout` runs (`OnBigWheelLoss`). |
| `OnBigWheelWin` | `BigWheelGame.Payout` | `*(none)*` | `Void` (void hook) | `@43` | Notifies when `BigWheelGame.Payout` runs (`OnBigWheelWin`). |
| `OnBuildingPrivilege` | `BaseEntity.GetBuildingPrivilege` | `OBB obb, Boolean cached, Single cacheDuration, BuildingPrivlidge exclude, Boolean ignorePosition` | `object` (non-null overrides/cancels) | `@0` | Intercepts/can cancel `BaseEntity.GetBuildingPrivilege` runs (`OnBuildingPrivilege`). |
| `OnCargoPlaneSignaled` | `SupplySignal.Explode` | `*(none)*` | `Void` (void hook) | `@15` | Notifies when `SupplySignal.Explode` runs (`OnCargoPlaneSignaled`). |
| `OnCargoShipApproachingHarbor` | `CargoShip.StartHarborApproach` | `*(none)*` | `void` | `@23` | Notifies when `CargoShip.StartHarborApproach` runs (`OnCargoShipApproachingHarbor`). |
| `OnCargoShipArrivedAtHarbor` | `CargoShip.OnArrivedAtHarbor` | `*(none)*` | `Void` (void hook) | `@147` | Notifies when `CargoShip.OnArrivedAtHarbor` runs (`OnCargoShipArrivedAtHarbor`). |
| `OnCargoShipEgress` | `CargoShip.StartEgress` | `*(none)*` | `object` (non-null overrides/cancels) | `@11` | Intercepts/can cancel `CargoShip.StartEgress` runs (`OnCargoShipEgress`). |
| `OnCargoShipHarborApproach` | `CargoShip.StartHarborApproach` | `CargoNotifier cn` | `object` (non-null overrides/cancels) | `@0` | Intercepts/can cancel `CargoShip.StartHarborApproach` runs (`OnCargoShipHarborApproach`). |
| `OnCargoShipHarborArrived` | `CargoShip.OnArrivedAtHarbor` | `*(none)*` | `Void` (void hook) | `@130` | Notifies when `CargoShip.OnArrivedAtHarbor` runs (`OnCargoShipHarborArrived`). |
| `OnCargoShipHarborLeave` | `CargoShip.LeaveHarbor` | `*(none)*` | `Void` (void hook) | `@31` | Notifies when `CargoShip.LeaveHarbor` runs (`OnCargoShipHarborLeave`). |
| `OnCargoShipLeavingHarbor` | `CargoShip.LeaveHarbor` | `*(none)*` | `Void` (void hook) | `@18` | Notifies when `CargoShip.LeaveHarbor` runs (`OnCargoShipLeavingHarbor`). |
| `OnCargoShipSpawnCrate` | `CargoShip.RespawnLoot` | `*(none)*` | `object` (non-null overrides/cancels) | `@0` | Intercepts/can cancel `CargoShip.RespawnLoot` runs (`OnCargoShipSpawnCrate`). |
| `OnContainerDropItems` | `DropUtil.DropItems` | `ItemContainer container, Vector3 position, Boolean scatter` | `object` (non-null overrides/cancels) | `@10` | Intercepts/can cancel `DropUtil.DropItems` runs (`OnContainerDropItems`). |
| `OnCrateDropped` | `HackableLockedCrate.SetWasDropped` | `*(none)*` | `Void` (void hook) | `@3` | Notifies when `HackableLockedCrate.SetWasDropped` runs (`OnCrateDropped`). |
| `OnCrateHack` | `HackableLockedCrate.StartHacking` | `*(none)*` | `Void` (void hook) | `@0` | Notifies when `HackableLockedCrate.StartHacking` runs (`OnCrateHack`). |
| `OnCrateHackEnd` | `HackableLockedCrate.HackProgress` | `*(none)*` | `Void` (void hook) | `@10` | Notifies when `HackableLockedCrate.HackProgress` runs (`OnCrateHackEnd`). |
| `OnCrateLanded` | `HackableLockedCrate.LandCheck` | `*(none)*` | `Void` (void hook) | `@33` | Notifies when `HackableLockedCrate.LandCheck` runs (`OnCrateLanded`). |
| `OnCrateLaptopAttack` | `HackableLockedCrate.OnAttacked` | `HitInfo info` | `object` (non-null overrides/cancels) | `@9` | Intercepts/can cancel `HackableLockedCrate.OnAttacked` runs (`OnCrateLaptopAttack`). |
| `OnCrateSpawned` | `PatrolHelicopter.OnDied` | `HitInfo info` | `Void` (void hook) | `@284` | Notifies when `PatrolHelicopter.OnDied` runs (`OnCrateSpawned`). |
| `OnCrateSpawned` | `BradleyAPC.OnDied` | `HitInfo info` | `Void` (void hook) | `@283` | Notifies when `BradleyAPC.OnDied` runs (`OnCrateSpawned`). |
| `OnDebrisSpawn` | `DecayEntity.SpawnDebris` | `Vector3 localPos, Quaternion rot, Boolean dropToTerrain` | `object` (non-null overrides/cancels) | `@0` | Intercepts/can cancel `DecayEntity.SpawnDebris` runs (`OnDebrisSpawn`). |
| `OnDecayDamage` | `DecayEntity.OnDecay` | `Decay decay, Single decayDeltaTime` | `object` (non-null overrides/cancels) | `@166` | Intercepts/can cancel `DecayEntity.OnDecay` runs (`OnDecayDamage`). |
| `OnDecayHeal` | `DecayEntity.OnDecay` | `Decay decay, Single decayDeltaTime` | `object` (non-null overrides/cancels) | `@84` | Intercepts/can cancel `DecayEntity.OnDecay` runs (`OnDecayHeal`). |
| `OnDieselEngineToggle` | `DieselEngine.EngineSwitch` | `RPCMessage msg` | `object` (non-null overrides/cancels) | `@0` | Intercepts/can cancel `DieselEngine.EngineSwitch` runs (`OnDieselEngineToggle`). |
| `OnDieselEngineToggled` | `DieselEngine.EngineOff` | `*(none)*` | `Void` (void hook) | `@19` | Notifies when `DieselEngine.EngineOff` runs (`OnDieselEngineToggled`). |
| `OnDieselEngineToggled` | `DieselEngine.EngineOn` | `*(none)*` | `Void` (void hook) | `@19` | Notifies when `DieselEngine.EngineOn` runs (`OnDieselEngineToggled`). |
| `OnEntityActiveCheck` | `BaseEntity/RPC_Server/IsActiveItem.Test` | `System.UInt32, System.String, BaseEntity, BasePlayer` | `object` (non-null overrides/cancels) | `@18` | Intercepts/can cancel `BaseEntity/RPC_Server/IsActiveItem.Test` runs (`OnEntityActiveCheck`). |
| `OnEntityCrateSpawned` | `PatrolHelicopter.OnDied` | `HitInfo info` | `Void` (void hook) | `@286` | Notifies when `PatrolHelicopter.OnDied` runs (`OnEntityCrateSpawned`). |
| `OnEntityDeath` | `ResourceEntity.OnDied` | `HitInfo info` | `Void` (void hook) | `@3` | Notifies when `ResourceEntity.OnDied` runs (`OnEntityDeath`). |
| `OnEntityDeath` | `MonumentBlocker.OnDied` | `HitInfo info` | `Void` (void hook) | `@3` | Notifies when `MonumentBlocker.OnDied` runs (`OnEntityDeath`). |
| `OnEntityDeath` | `BaseCombatEntity.Die` | `HitInfo info` | `Void` (void hook) | `@15` | Notifies when `BaseCombatEntity.Die` runs (`OnEntityDeath`). |
| `OnEntityDestroy` | `CH47HelicopterAIController.OnDied` | `HitInfo info` | `object` (non-null overrides/cancels) | `@0` | Intercepts/can cancel `CH47HelicopterAIController.OnDied` runs (`OnEntityDestroy`). |
| `OnEntityDestroy` | `BradleyAPC.OnDied` | `HitInfo info` | `object` (non-null overrides/cancels) | `@4` | Intercepts/can cancel `BradleyAPC.OnDied` runs (`OnEntityDestroy`). |
| `OnEntityDismounted` | `BaseMountable.DismountPlayer` | `BasePlayer player, Boolean lite` | `Void` (void hook) | `@60` | Notifies when `BaseMountable.DismountPlayer` runs (`OnEntityDismounted`). |
| `OnEntityDismounted` | `BaseMountable.DismountPlayer` | `BasePlayer player, Boolean lite` | `Void` (void hook) | `@60` | Notifies when `BaseMountable.DismountPlayer` runs (`OnEntityDismounted`). |
| `OnEntityDistanceCheck` | `BaseEntity/RPC_Server/MaxDistance.Test` | `System.UInt32, System.String, BaseEntity, BasePlayer, System.Single, System.Boolean` | `object` (non-null overrides/cancels) | `@10` | Intercepts/can cancel `BaseEntity/RPC_Server/MaxDistance.Test` runs (`OnEntityDistanceCheck`). |
| `OnEntityEnter` | `TriggerBase.OnEntityEnter` | `BaseEntity ent` | `object` (non-null overrides/cancels) | `@11` | Intercepts/can cancel `TriggerBase.OnEntityEnter` runs (`OnEntityEnter`). |
| `OnEntityEnter` | `TriggerComfort.OnEntityEnter` | `BaseEntity ent` | `object` (non-null overrides/cancels) | `@10` | Intercepts/can cancel `TriggerComfort.OnEntityEnter` runs (`OnEntityEnter`). |
| `OnEntityFlagsChanged` | `BaseEntity.OnFlagsChanged` | `Flags old, Flags next` | `Void` (void hook) | `@0` | Notifies when `BaseEntity.OnFlagsChanged` runs (`OnEntityFlagsChanged`). |
| `OnEntityFlagsNetworkUpdate` | `BaseEntity.SendNetworkUpdate_Flags` | `*(none)*` | `object` (non-null overrides/cancels) | `@27` | Intercepts/can cancel `BaseEntity.SendNetworkUpdate_Flags` runs (`OnEntityFlagsNetworkUpdate`). |
| `OnEntityFromOwnerCheck` | `BaseEntity/RPC_Server/FromOwner.Test` | `System.UInt32, System.String, BaseEntity, BasePlayer` | `object` (non-null overrides/cancels) | `@18` | Intercepts/can cancel `BaseEntity/RPC_Server/FromOwner.Test` runs (`OnEntityFromOwnerCheck`). |
| `OnEntityGibsCreated` | `ServerGib.CreateGibs` | `String entityToCreatePath, GameObject creator, GameObject gibSource, Vector3 inheritVelocity, Single spreadVelocity` | `List`1` (void hook) | `@166` | Notifies when `ServerGib.CreateGibs` runs (`OnEntityGibsCreated`). |
| `OnEntityGroundMissing` | `DestroyOnGroundMissing.OnGroundMissing` | `*(none)*` | `object` (non-null overrides/cancels) | `@9` | Intercepts/can cancel `DestroyOnGroundMissing.OnGroundMissing` runs (`OnEntityGroundMissing`). |
| `OnEntityKill` | `BaseNetworkable.Kill` | `DestroyMode mode, Boolean callOnKilled` | `object` (non-null overrides/cancels) | `@14` | Intercepts/can cancel `BaseNetworkable.Kill` runs (`OnEntityKill`). |
| `OnEntityLeave` | `TriggerBase.OnEntityLeave` | `BaseEntity ent` | `object` (non-null overrides/cancels) | `@4` | Intercepts/can cancel `TriggerBase.OnEntityLeave` runs (`OnEntityLeave`). |
| `OnEntityLeave` | `TriggerComfort.OnEntityLeave` | `BaseEntity ent` | `object` (non-null overrides/cancels) | `@10` | Intercepts/can cancel `TriggerComfort.OnEntityLeave` runs (`OnEntityLeave`). |
| `OnEntityLoaded` | `BaseNetworkable.Load` | `LoadInfo info` | `Void` (void hook) | `@5` | Notifies when `BaseNetworkable.Load` runs (`OnEntityLoaded`). |
| `OnEntityMarkHostile` | `BaseCombatEntity.MarkHostileFor` | `Single duration` | `object` (non-null overrides/cancels) | `@0` | Intercepts/can cancel `BaseCombatEntity.MarkHostileFor` runs (`OnEntityMarkHostile`). |
| `OnEntityMarkHostile` | `BasePlayer.MarkHostileFor` | `Single duration` | `object` (non-null overrides/cancels) | `@0` | Intercepts/can cancel `BasePlayer.MarkHostileFor` runs (`OnEntityMarkHostile`). |
| `OnEntityPickedUp` | `BaseCombatEntity.OnPickedUp` | `Item createdItem, BasePlayer player` | `Void` (void hook) | `@0` | Notifies when `BaseCombatEntity.OnPickedUp` runs (`OnEntityPickedUp`). |
| `OnEntitySnapshot` | `BaseNetworkable.SendAsSnapshot` | `Connection connection, Boolean ordered` | `object` (non-null overrides/cancels) | `@0` | Intercepts/can cancel `BaseNetworkable.SendAsSnapshot` runs (`OnEntitySnapshot`). |
| `OnEntitySnapshot` | `BasePlayer.SendEntitySnapshot` | `BaseNetworkable ent` | `object` (non-null overrides/cancels) | `@0` | Intercepts/can cancel `BasePlayer.SendEntitySnapshot` runs (`OnEntitySnapshot`). |
| `OnEntitySnapshot` | `BaseNetworkable.SendAsSnapshot` | `Connection connection, NetWrite write, ThreadSafeTime& time, Boolean ordered` | `object` (non-null overrides/cancels) | `@16` | Intercepts/can cancel `BaseNetworkable.SendAsSnapshot` runs (`OnEntitySnapshot`). |
| `OnEntitySpawned` | `BaseNetworkable.Spawn` | `*(none)*` | `Void` (void hook) | `@36` | Notifies when `BaseNetworkable.Spawn` runs (`OnEntitySpawned`). |
| `OnEntityStabilityCheck` | `StabilityEntity.StabilityCheck` | `*(none)*` | `object` (non-null overrides/cancels) | `@4` | Intercepts/can cancel `StabilityEntity.StabilityCheck` runs (`OnEntityStabilityCheck`). |
| `OnEntityTakeDamage` | `ResourceEntity.OnAttacked` | `HitInfo info` | `object` (non-null overrides/cancels) | `@6` | Intercepts/can cancel `ResourceEntity.OnAttacked` runs (`OnEntityTakeDamage`). |
| `OnEntityTakeDamage` | `MonumentBlocker.OnAttacked` | `HitInfo info` | `object` (non-null overrides/cancels) | `@7` | Intercepts/can cancel `MonumentBlocker.OnAttacked` runs (`OnEntityTakeDamage`). |
| `OnEntityTakeDamage` | `Rust.Ai.Gen2.LivestockAnimal.Hurt` | `HitInfo info` | `object` (non-null overrides/cancels) | `@0` | Intercepts/can cancel `Rust.Ai.Gen2.LivestockAnimal.Hurt` runs (`OnEntityTakeDamage`). |
| `OnEntityVisibilityCheck` | `BaseEntity/RPC_Server/IsVisible.Test` | `System.UInt32, System.String, BaseEntity, BasePlayer, System.Single` | `object` (non-null overrides/cancels) | `@10` | Intercepts/can cancel `BaseEntity/RPC_Server/IsVisible.Test` runs (`OnEntityVisibilityCheck`). |
| `OnEventTrigger` | `TriggeredEventPrefab.RunEvent` | `*(none)*` | `object` (non-null overrides/cancels) | `@0` | Intercepts/can cancel `TriggeredEventPrefab.RunEvent` runs (`OnEventTrigger`). |
| `OnFreeableContainerRelease` | `FreeableLootContainer.Release` | `BasePlayer ply` | `object` (non-null overrides/cancels) | `@0` | Intercepts/can cancel `FreeableLootContainer.Release` runs (`OnFreeableContainerRelease`). |
| `OnFreeableContainerReleased` | `FreeableLootContainer.Release` | `BasePlayer ply` | `Void` (void hook) | `@76` | Notifies when `FreeableLootContainer.Release` runs (`OnFreeableContainerReleased`). |
| `OnFreeableContainerReleaseStarted` | `FreeableLootContainer.RPC_FreeCrateTimer` | `RPCMessage msg` | `Void` (void hook) | `@7` | Notifies when `FreeableLootContainer.RPC_FreeCrateTimer` runs (`OnFreeableContainerReleaseStarted`). |
| `OnGibsSpawned` | `ServerGib.CreateGibs` | `String entityToCreatePath, GameObject creator, GameObject gibSource, Vector3 inheritVelocity, Single spreadVelocity` | `List`1` (void hook) | `@169` | Notifies when `ServerGib.CreateGibs` runs (`OnGibsSpawned`). |
| `OnHotAirBalloonToggle` | `HotAirBalloon.EngineSwitch` | `RPCMessage msg` | `object` (non-null overrides/cancels) | `@0` | Intercepts/can cancel `HotAirBalloon.EngineSwitch` runs (`OnHotAirBalloonToggle`). |
| `OnHotAirBalloonToggled` | `HotAirBalloon.EngineSwitch` | `RPCMessage msg` | `Void` (void hook) | `@64` | Notifies when `HotAirBalloon.EngineSwitch` runs (`OnHotAirBalloonToggled`). |
| `OnHotAirBalloonToggled` | `HotAirBalloon.EngineSwitch` | `RPCMessage msg` | `Void` (void hook) | `@64` | Notifies when `HotAirBalloon.EngineSwitch` runs (`OnHotAirBalloonToggled`). |
| `OnLiquidVesselFill` | `BaseLiquidVessel.FillCheck` | `*(none)*` | `object` (non-null overrides/cancels) | `@31` | Intercepts/can cancel `BaseLiquidVessel.FillCheck` runs (`OnLiquidVesselFill`). |
| `OnMixingTableFinished` | `MixingTable.ProduceItem` | `Recipe recipe, Int32 quantity` | `Void` (void hook) | `@15` | Notifies when `MixingTable.ProduceItem` runs (`OnMixingTableFinished`). |
| `OnMixingTableToggle` | `MixingTable.SVSwitch` | `RPCMessage msg` | `object` (non-null overrides/cancels) | `@0` | Intercepts/can cancel `MixingTable.SVSwitch` runs (`OnMixingTableToggle`). |
| `OnNoGoZoneAdded` | `PatrolHelicopterAI.NoGoZoneAdded` | `DangerZone zone` | `object` (non-null overrides/cancels) | `@3` | Intercepts/can cancel `PatrolHelicopterAI.NoGoZoneAdded` runs (`OnNoGoZoneAdded`). |
| `OnOvenCook` | `BaseOven.Cook` | `Single deltaTime` | `object` (non-null overrides/cancels) | `@8` | Intercepts/can cancel `BaseOven.Cook` runs (`OnOvenCook`). |
| `OnOvenCooked` | `BaseOven.Cook` | `Single deltaTime` | `Void` (void hook) | `@119` | Notifies when `BaseOven.Cook` runs (`OnOvenCooked`). |
| `OnOvenStart` | `BaseOven.StartCooking` | `*(none)*` | `object` (non-null overrides/cancels) | `@0` | Intercepts/can cancel `BaseOven.StartCooking` runs (`OnOvenStart`). |
| `OnOvenStarted` | `BaseOven.StartCooking` | `*(none)*` | `Void` (void hook) | `@45` | Notifies when `BaseOven.StartCooking` runs (`OnOvenStarted`). |
| `OnOvenTemperature` | `BaseOven.GetTemperature` | `Int32 slot` | `object` (non-null overrides/cancels) | `@0` | Intercepts/can cancel `BaseOven.GetTemperature` runs (`OnOvenTemperature`). |
| `OnOvenToggle` | `BaseOven.SVSwitch` | `RPCMessage msg` | `object` (non-null overrides/cancels) | `@4` | Intercepts/can cancel `BaseOven.SVSwitch` runs (`OnOvenToggle`). |
| `OnPatrolHelicopterKill` | `PatrolHelicopter.Hurt` | `HitInfo info` | `object` (non-null overrides/cancels) | `@15` | Intercepts/can cancel `PatrolHelicopter.Hurt` runs (`OnPatrolHelicopterKill`). |
| `OnPatrolHelicopterTakeDamage` | `PatrolHelicopter.Hurt` | `HitInfo info` | `object` (non-null overrides/cancels) | `@0` | Intercepts/can cancel `PatrolHelicopter.Hurt` runs (`OnPatrolHelicopterTakeDamage`). |
| `OnPhotoCapture` | `InstantCameraTool.TakePhoto` | `RPCMessage msg` | `object` (non-null overrides/cancels) | `@96` | Intercepts/can cancel `InstantCameraTool.TakePhoto` runs (`OnPhotoCapture`). |
| `OnPhotoCaptured` | `InstantCameraTool.TakePhoto` | `RPCMessage msg` | `Void` (void hook) | `@250` | Notifies when `InstantCameraTool.TakePhoto` runs (`OnPhotoCaptured`). |
| `OnPlanterBoxFertilize` | `PlanterBox.FertilizeGrowables` | `*(none)*` | `object` (non-null overrides/cancels) | `@0` | Intercepts/can cancel `PlanterBox.FertilizeGrowables` runs (`OnPlanterBoxFertilize`). |
| `OnReactiveTargetReset` | `ReactiveTarget.ResetTarget` | `*(none)*` | `Void` (void hook) | `@39` | Notifies when `ReactiveTarget.ResetTarget` runs (`OnReactiveTargetReset`). |
| `OnRecyclerToggle` | `Recycler.SVSwitch` | `RPCMessage msg` | `object` (non-null overrides/cancels) | `@15` | Intercepts/can cancel `Recycler.SVSwitch` runs (`OnRecyclerToggle`). |
| `OnRemoteIdentifierUpdate` | `PoweredRemoteControlEntity.UpdateIdentifier` | `String newID, Boolean clientSend` | `object` (non-null overrides/cancels) | `@0` | Intercepts/can cancel `PoweredRemoteControlEntity.UpdateIdentifier` runs (`OnRemoteIdentifierUpdate`). |
| `OnSamSiteModeToggle` | `SamSite.ToggleDefenderMode` | `RPCMessage msg` | `object` (non-null overrides/cancels) | `@24` | Intercepts/can cancel `SamSite.ToggleDefenderMode` runs (`OnSamSiteModeToggle`). |
| `OnSamSiteTarget` | `SamSite.TargetScan` | `*(none)*` | `Void` (void hook) | `@117` | Notifies when `SamSite.TargetScan` runs (`OnSamSiteTarget`). |
| `OnSamSiteTargetScan` | `SamSite.TargetScan` | `*(none)*` | `Void` (void hook) | `@66` | Notifies when `SamSite.TargetScan` runs (`OnSamSiteTargetScan`). |
| `OnSleepingBagDestroy` | `SleepingBag.DestroyBag` | `UInt64 userID, NetworkableId sleepingBag` | `Boolean` (void hook) | `@37` | Notifies when `SleepingBag.DestroyBag` runs (`OnSleepingBagDestroy`). |
| `OnSleepingBagDestroyed` | `SleepingBag.DestroyBag` | `UInt64 userID, NetworkableId sleepingBag` | `Boolean` (void hook) | `@75` | Notifies when `SleepingBag.DestroyBag` runs (`OnSleepingBagDestroyed`). |
| `OnSleepingBagValidCheck` | `SleepingBag.ValidForPlayer` | `UInt64 playerID, Boolean ignoreTimers` | `object` (non-null overrides/cancels) | `@0` | Intercepts/can cancel `SleepingBag.ValidForPlayer` runs (`OnSleepingBagValidCheck`). |
| `OnSpawnDebris` | `DecayEntity.SpawnDebris` | `Vector3 localPos, Quaternion rot, Boolean dropToTerrain` | `object` (non-null overrides/cancels) | `@0` | Intercepts/can cancel `DecayEntity.SpawnDebris` runs (`OnSpawnDebris`). |
| `OnSprayRemove` | `SprayCanSpray.Server_RequestWaterClear` | `RPCMessage msg` | `object` (non-null overrides/cancels) | `@13` | Intercepts/can cancel `SprayCanSpray.Server_RequestWaterClear` runs (`OnSprayRemove`). |
| `OnSprinklerSplashed` | `Sprinkler.DoSplash` | `*(none)*` | `Void` (void hook) | `@363` | Notifies when `Sprinkler.DoSplash` runs (`OnSprinklerSplashed`). |
| `OnStashExposed` | `BasePlayer.CheckStashRevealInvoke` | `*(none)*` | `Void` (void hook) | `@59` | Notifies when `BasePlayer.CheckStashRevealInvoke` runs (`OnStashExposed`). |
| `OnStashHidden` | `StashContainer.RPC_HideStash` | `RPCMessage rpc` | `Void` (void hook) | `@15` | Notifies when `StashContainer.RPC_HideStash` runs (`OnStashHidden`). |
| `OnStashOcclude` | `StashContainer.DoOccludedCheck` | `*(none)*` | `object` (non-null overrides/cancels) | `@14` | Intercepts/can cancel `StashContainer.DoOccludedCheck` runs (`OnStashOcclude`). |
| `OnSupplyDropDropped` | `CargoPlane.Update` | `*(none)*` | `Void` (void hook) | `@41` | Notifies when `CargoPlane.Update` runs (`OnSupplyDropDropped`). |
| `OnSupplyDropLanded` | `SupplyDrop.OnCollisionEnter` | `Collision collision` | `Void` (void hook) | `@81` | Notifies when `SupplyDrop.OnCollisionEnter` runs (`OnSupplyDropLanded`). |
| `OnSwitchToggle` | `ElectricSwitch.RPC_Switch` | `RPCMessage msg` | `object` (non-null overrides/cancels) | `@0` | Intercepts/can cancel `ElectricSwitch.RPC_Switch` runs (`OnSwitchToggle`). |
| `OnSwitchToggle` | `FuelGenerator.RPC_EngineSwitch` | `RPCMessage msg` | `object` (non-null overrides/cancels) | `@0` | Intercepts/can cancel `FuelGenerator.RPC_EngineSwitch` runs (`OnSwitchToggle`). |
| `OnSwitchToggle` | `IndustrialConveyor.SvSwitch` | `RPCMessage msg` | `object` (non-null overrides/cancels) | `@0` | Intercepts/can cancel `IndustrialConveyor.SvSwitch` runs (`OnSwitchToggle`). |
| `OnSwitchToggled` | `ElectricSwitch.RPC_Switch` | `RPCMessage msg` | `Void` (void hook) | `@15` | Notifies when `ElectricSwitch.RPC_Switch` runs (`OnSwitchToggled`). |
| `OnSwitchToggled` | `FuelGenerator.RPC_EngineSwitch` | `RPCMessage msg` | `Void` (void hook) | `@15` | Notifies when `FuelGenerator.RPC_EngineSwitch` runs (`OnSwitchToggled`). |
| `OnSwitchToggled` | `IndustrialConveyor.SvSwitch` | `RPCMessage msg` | `Void` (void hook) | `@14` | Notifies when `IndustrialConveyor.SvSwitch` runs (`OnSwitchToggled`). |
| `OnTreeMarkerHit` | `TreeEntity.DidHitMarker` | `HitInfo info` | `object` (non-null overrides/cancels) | `@7` | Intercepts/can cancel `TreeEntity.DidHitMarker` runs (`OnTreeMarkerHit`). |
| `OnWaterCollect` | `WaterCatcher.CollectWater` | `*(none)*` | `object` (non-null overrides/cancels) | `@72` | Intercepts/can cancel `WaterCatcher.CollectWater` runs (`OnWaterCollect`). |
| `OnWaterCollect` | `WaterPump.CreateWater` | `*(none)*` | `object` (non-null overrides/cancels) | `@13` | Intercepts/can cancel `WaterPump.CreateWater` runs (`OnWaterCollect`). |
| `OnWaterPurified` | `WaterPurifier.ConvertWater` | `Single timeCooked` | `Void` (void hook) | `@178` | Notifies when `WaterPurifier.ConvertWater` runs (`OnWaterPurified`). |
| `OnWaterPurify` | `WaterPurifier.ConvertWater` | `Single timeCooked` | `object` (non-null overrides/cancels) | `@17` | Intercepts/can cancel `WaterPurifier.ConvertWater` runs (`OnWaterPurify`). |
| `OnWindmillUpdate` | `ElectricWindmill.WindUpdate` | `*(none)*` | `object` (non-null overrides/cancels) | `@0` | Intercepts/can cancel `ElectricWindmill.WindUpdate` runs (`OnWindmillUpdate`). |
| `OnWindmillUpdated` | `ElectricWindmill.WindUpdate` | `*(none)*` | `Void` (void hook) | `@38` | Notifies when `ElectricWindmill.WindUpdate` runs (`OnWindmillUpdated`). |

### Event (10)

| Hook | Target | Parameters | Return / Behavior | Injection | Description |
| :--- | :--- | :--- | :--- | :--- | :--- |
| `OnCargoShipdebug_cargo_status` | `CargoShip.debug_cargo_status` | `Arg arg` | `Void` (void hook) | `@0` | Notifies when `CargoShip.debug_cargo_status` runs (`OnCargoShipdebug_cargo_status`). |
| `OnCargoShipdebug_info` | `CargoShip.debug_info` | `Arg arg` | `Void` (void hook) | `@0` | Notifies when `CargoShip.debug_info` runs (`OnCargoShipdebug_info`). |
| `OnCargoShipegress` | `CargoShip.egress` | `Arg arg` | `Void` (void hook) | `@0` | Notifies when `CargoShip.egress` runs (`OnCargoShipegress`). |
| `OnCargoShipGetCargoApproachPath` | `CargoShip.GetCargoApproachPath` | `Int32 index` | `List`1` (void hook) | `@0` | Notifies when `CargoShip.GetCargoApproachPath` runs (`OnCargoShipGetCargoApproachPath`). |
| `OnCargoShipGetNetworkTime` | `CargoShip.GetNetworkTime` | `*(none)*` | `Single` (void hook) | `@0` | Notifies when `CargoShip.GetNetworkTime` runs (`OnCargoShipGetNetworkTime`). |
| `OnHackableLockedCrateCreateMapMarker` | `HackableLockedCrate.CreateMapMarker` | `Single durationMinutes` | `Void` (void hook) | `@0` | Notifies when `HackableLockedCrate.CreateMapMarker` runs (`OnHackableLockedCrateCreateMapMarker`). |
| `OnHackableLockedCrateHasBeenLooted` | `HackableLockedCrate.HasBeenLooted` | `*(none)*` | `Boolean` (void hook) | `@0` | Notifies when `HackableLockedCrate.HasBeenLooted` runs (`OnHackableLockedCrateHasBeenLooted`). |
| `OnHackableLockedCrateIsBeingHacked` | `HackableLockedCrate.IsBeingHacked` | `*(none)*` | `Boolean` (void hook) | `@0` | Notifies when `HackableLockedCrate.IsBeingHacked` runs (`OnHackableLockedCrateIsBeingHacked`). |
| `OnHackableLockedCrateIsFullyHacked` | `HackableLockedCrate.IsFullyHacked` | `*(none)*` | `Boolean` (void hook) | `@0` | Notifies when `HackableLockedCrate.IsFullyHacked` runs (`OnHackableLockedCrateIsFullyHacked`). |
| `OnHackableLockedCrateRefreshDecay` | `HackableLockedCrate.RefreshDecay` | `*(none)*` | `Void` (void hook) | `@0` | Notifies when `HackableLockedCrate.RefreshDecay` runs (`OnHackableLockedCrateRefreshDecay`). |

### Farming (20)

| Hook | Target | Parameters | Return / Behavior | Injection | Description |
| :--- | :--- | :--- | :--- | :--- | :--- |
| `OnGrowableEntityCalculateLightQuality` | `GrowableEntity.CalculateLightQuality` | `Boolean forceArtificalUpdate` | `Void` (void hook) | `@0` | Notifies when `GrowableEntity.CalculateLightQuality` runs (`OnGrowableEntityCalculateLightQuality`). |
| `OnGrowableEntityCalculateQualities` | `GrowableEntity.CalculateQualities` | `Boolean firstTime, Boolean forceArtificialLightUpdates, Boolean forceArtificialTemperatureUpdates` | `Void` (void hook) | `@0` | Notifies when `GrowableEntity.CalculateQualities` runs (`OnGrowableEntityCalculateQualities`). |
| `OnGrowableEntityCalculateQualities_Water` | `GrowableEntity.CalculateQualities_Water` | `*(none)*` | `Void` (void hook) | `@0` | Notifies when `GrowableEntity.CalculateQualities_Water` runs (`OnGrowableEntityCalculateQualities_Water`). |
| `OnGrowableEntityQueueForQualityUpdate` | `GrowableEntity.QueueForQualityUpdate` | `*(none)*` | `Void` (void hook) | `@0` | Notifies when `GrowableEntity.QueueForQualityUpdate` runs (`OnGrowableEntityQueueForQualityUpdate`). |
| `OnGrowableEntitySetGodQuality` | `GrowableEntity.SetGodQuality` | `Boolean qual` | `Void` (void hook) | `@0` | Notifies when `GrowableEntity.SetGodQuality` runs (`OnGrowableEntitySetGodQuality`). |
| `OnPlanterBoxDoServerDestroy` | `PlanterBox.DoServerDestroy` | `*(none)*` | `Void` (void hook) | `@0` | Notifies when `PlanterBox.DoServerDestroy` runs (`OnPlanterBoxDoServerDestroy`). |
| `OnPlanterBoxOnDeployed` | `PlanterBox.OnDeployed` | `BaseEntity parent, BasePlayer deployedBy, Item fromItem` | `Void` (void hook) | `@0` | Notifies when `PlanterBox.OnDeployed` runs (`OnPlanterBoxOnDeployed`). |
| `OnPlanterBoxOnItemAddedOrRemoved` | `PlanterBox.OnItemAddedOrRemoved` | `Item item, Boolean added, BasePlayer sourcePlayer` | `Void` (void hook) | `@0` | Notifies when `PlanterBox.OnItemAddedOrRemoved` runs (`OnPlanterBoxOnItemAddedOrRemoved`). |
| `OnPlanterBoxOnParentChanging` | `PlanterBox.OnParentChanging` | `BaseEntity oldParent, BaseEntity newParent` | `Void` (void hook) | `@0` | Notifies when `PlanterBox.OnParentChanging` runs (`OnPlanterBoxOnParentChanging`). |
| `OnPlanterBoxSetupTimeCaches` | `PlanterBox.SetupTimeCaches` | `*(none)*` | `Void` (void hook) | `@0` | Notifies when `PlanterBox.SetupTimeCaches` runs (`OnPlanterBoxSetupTimeCaches`). |
| `OnSprinklerCalculateCurrentEnergy` | `Sprinkler.CalculateCurrentEnergy` | `Int32 inputAmount, Int32 inputSlot` | `Int32` (void hook) | `@0` | Notifies when `Sprinkler.CalculateCurrentEnergy` runs (`OnSprinklerCalculateCurrentEnergy`). |
| `OnSprinklerConsumptionAmount` | `Sprinkler.ConsumptionAmount` | `*(none)*` | `Int32` (void hook) | `@0` | Notifies when `Sprinkler.ConsumptionAmount` runs (`OnSprinklerConsumptionAmount`). |
| `OnSprinklerDesiredPower` | `Sprinkler.DesiredPower` | `Int32 inputIndex` | `Int32` (void hook) | `@0` | Notifies when `Sprinkler.DesiredPower` runs (`OnSprinklerDesiredPower`). |
| `OnSprinklerIOStateChanged` | `Sprinkler.IOStateChanged` | `Int32 inputAmount, Int32 inputSlot` | `Void` (void hook) | `@0` | Notifies when `Sprinkler.IOStateChanged` runs (`OnSprinklerIOStateChanged`). |
| `OnSprinklerUpdateHasPower` | `Sprinkler.UpdateHasPower` | `Int32 inputAmount, Int32 inputSlot` | `Void` (void hook) | `@0` | Notifies when `Sprinkler.UpdateHasPower` runs (`OnSprinklerUpdateHasPower`). |
| `OnWaterPurifierDoServerDestroy` | `WaterPurifier.DoServerDestroy` | `*(none)*` | `Void` (void hook) | `@0` | Notifies when `WaterPurifier.DoServerDestroy` runs (`OnWaterPurifierDoServerDestroy`). |
| `OnWaterPurifierIChildIOEntityProvider.get_ChildIOEntityAnchor` | `WaterPurifier.IChildIOEntityProvider.get_ChildIOEntityAnchor` | `*(none)*` | `Transform` (void hook) | `@0` | Notifies when `WaterPurifier.IChildIOEntityProvider.get_ChildIOEntityAnchor` runs (`OnWaterPurifierIChildIOEntityProvider.get_ChildIOEntityAnchor`). |
| `OnWaterPurifierIChildIOEntityProvider.get_ChildIOEntityPrefab` | `WaterPurifier.IChildIOEntityProvider.get_ChildIOEntityPrefab` | `*(none)*` | `GameObjectRef` (void hook) | `@0` | Notifies when `WaterPurifier.IChildIOEntityProvider.get_ChildIOEntityPrefab` runs (`OnWaterPurifierIChildIOEntityProvider.get_ChildIOEntityPrefab`). |
| `OnWaterPurifierIsBoiling` | `WaterPurifier.IsBoiling` | `*(none)*` | `Boolean` (void hook) | `@0` | Notifies when `WaterPurifier.IsBoiling` runs (`OnWaterPurifierIsBoiling`). |
| `OnWaterPurifierSpawnStorageEnt` | `WaterPurifier.SpawnStorageEnt` | `Boolean load` | `Void` (void hook) | `@0` | Notifies when `WaterPurifier.SpawnStorageEnt` runs (`OnWaterPurifierSpawnStorageEnt`). |

### Firework (6)

| Hook | Target | Parameters | Return / Behavior | Injection | Description |
| :--- | :--- | :--- | :--- | :--- | :--- |
| `CanDesignFirework` | `PatternFirework.PlayerCanModify` | `BasePlayer player` | `object` (non-null overrides/cancels) | `@9` | Intercepts/can cancel `PatternFirework.PlayerCanModify` runs (`CanDesignFirework`). |
| `OnFireworkDamage` | `BaseFirework.OnAttacked` | `HitInfo info` | `object` (non-null overrides/cancels) | `@7` | Intercepts/can cancel `BaseFirework.OnAttacked` runs (`OnFireworkDamage`). |
| `OnFireworkDesignChange` | `PatternFirework.ServerSetFireworkDesign` | `RPCMessage rpc` | `object` (non-null overrides/cancels) | `@11` | Intercepts/can cancel `PatternFirework.ServerSetFireworkDesign` runs (`OnFireworkDesignChange`). |
| `OnFireworkDesignChanged` | `PatternFirework.ServerSetFireworkDesign` | `RPCMessage rpc` | `Void` (void hook) | `@120` | Notifies when `PatternFirework.ServerSetFireworkDesign` runs (`OnFireworkDesignChanged`). |
| `OnFireworkExhausted` | `BaseFirework.OnExhausted` | `*(none)*` | `Void` (void hook) | `@29` | Notifies when `BaseFirework.OnExhausted` runs (`OnFireworkExhausted`). |
| `OnFireworkStarted` | `BaseFirework.Begin` | `*(none)*` | `Void` (void hook) | `@19` | Notifies when `BaseFirework.Begin` runs (`OnFireworkStarted`). |

### Fishing (6)

| Hook | Target | Parameters | Return / Behavior | Injection | Description |
| :--- | :--- | :--- | :--- | :--- | :--- |
| `CanCastFishingRod` | `BaseFishingRod.Server_RequestCast` | `RPCMessage msg` | `Void` (void hook) | `@28` | Notifies when `BaseFishingRod.Server_RequestCast` runs (`CanCastFishingRod`). |
| `CanCatchFish` | `BaseFishingRod.CatchProcessBudgeted` | `*(none)*` | `Void` (void hook) | `@527` | Notifies when `BaseFishingRod.CatchProcessBudgeted` runs (`CanCatchFish`). |
| `OnFishCatch` | `BaseFishingRod.CatchProcessBudgeted` | `*(none)*` | `Void` (void hook) | `@540` | Notifies when `BaseFishingRod.CatchProcessBudgeted` runs (`OnFishCatch`). |
| `OnFishCaught` | `BaseFishingRod.CatchProcessBudgeted` | `*(none)*` | `Void` (void hook) | `@641` | Notifies when `BaseFishingRod.CatchProcessBudgeted` runs (`OnFishCaught`). |
| `OnFishingRodCast` | `BaseFishingRod.Server_RequestCast` | `RPCMessage msg` | `Void` (void hook) | `@234` | Notifies when `BaseFishingRod.Server_RequestCast` runs (`OnFishingRodCast`). |
| `OnFishingStopped` | `BaseFishingRod.Server_Cancel` | `RPCMessage msg` | `Void` (void hook) | `@78` | Notifies when `BaseFishingRod.Server_Cancel` runs (`OnFishingStopped`). |

### Fuel (7)

| Hook | Target | Parameters | Return / Behavior | Injection | Description |
| :--- | :--- | :--- | :--- | :--- | :--- |
| `CanCheckFuel` | `EntityFuelSystem.IsInFuelInteractionRange` | `BasePlayer player` | `object` (non-null overrides/cancels) | `@3` | Intercepts/can cancel `EntityFuelSystem.IsInFuelInteractionRange` runs (`CanCheckFuel`). |
| `CanUseFuel` | `EntityFuelSystem.TryUseFuel` | `Single seconds, Single fuelUsedPerSecond` | `object` (non-null overrides/cancels) | `@3` | Intercepts/can cancel `EntityFuelSystem.TryUseFuel` runs (`CanUseFuel`). |
| `OnFuelAmountCheck` | `EntityFuelSystem.GetFuelAmount` | `*(none)*` | `object` (non-null overrides/cancels) | `@3` | Intercepts/can cancel `EntityFuelSystem.GetFuelAmount` runs (`OnFuelAmountCheck`). |
| `OnFuelCheck` | `EntityFuelSystem.HasFuel` | `Boolean forceCheck` | `object` (non-null overrides/cancels) | `@7` | Intercepts/can cancel `EntityFuelSystem.HasFuel` runs (`OnFuelCheck`). |
| `OnFuelConsume` | `BaseOven.ConsumeFuel` | `Item fuel, ItemModBurnable burnable` | `object` (non-null overrides/cancels) | `@0` | Intercepts/can cancel `BaseOven.ConsumeFuel` runs (`OnFuelConsume`). |
| `OnFuelConsumed` | `BaseOven.ConsumeFuel` | `Item fuel, ItemModBurnable burnable` | `Void` (void hook) | `@127` | Notifies when `BaseOven.ConsumeFuel` runs (`OnFuelConsumed`). |
| `OnFuelItemCheck` | `EntityFuelSystem.GetFuelItem` | `*(none)*` | `object` (non-null overrides/cancels) | `@3` | Intercepts/can cancel `EntityFuelSystem.GetFuelItem` runs (`OnFuelItemCheck`). |

### General (2)

| Hook | Target | Parameters | Return / Behavior | Injection | Description |
| :--- | :--- | :--- | :--- | :--- | :--- |
| `ModificationID` | `BaseEntity.Save` | `SaveInfo info` | `Void` (void hook) | `@139` | Notifies when `BaseEntity.Save` runs (`ModificationID`). |
| `ModificationID` | `BaseEntity.Load` | `LoadInfo info` | `Void` (void hook) | `@40` | Notifies when `BaseEntity.Load` runs (`ModificationID`). |

### Industrial (10)

| Hook | Target | Parameters | Return / Behavior | Injection | Description |
| :--- | :--- | :--- | :--- | :--- | :--- |
| `OnConveyorFiltersChange` | `IndustrialConveyor.RPC_ChangeFilters` | `RPCMessage msg` | `object` (non-null overrides/cancels) | `@27` | Intercepts/can cancel `IndustrialConveyor.RPC_ChangeFilters` runs (`OnConveyorFiltersChange`). |
| `OnIndustrialConveyorFiltersSet` | `IndustrialConveyor.SetFilters` | `List`1 newFilter` | `Void` (void hook) | `Prefix` | Notifies when `IndustrialConveyor.SetFilters` runs (`OnIndustrialConveyorFiltersSet`). |
| `OnIndustrialConveyorRun` | `IndustrialConveyor.RunConveyor` | `*(none)*` | `Void` (void hook) | `Prefix` | Notifies when `IndustrialConveyor.RunConveyor` runs (`OnIndustrialConveyorRun`). |
| `OnIndustrialConveyorSwitch` | `IndustrialConveyor.SetSwitch` | `Boolean wantsOn` | `Void` (void hook) | `Prefix` | Notifies when `IndustrialConveyor.SetSwitch` runs (`OnIndustrialConveyorSwitch`). |
| `OnIndustrialCrafterIItemContainerEntity.get_DestroyLootPercent` | `IndustrialCrafter.IItemContainerEntity.get_DestroyLootPercent` | `*(none)*` | `Single` (void hook) | `@0` | Notifies when `IndustrialCrafter.IItemContainerEntity.get_DestroyLootPercent` runs (`OnIndustrialCrafterIItemContainerEntity.get_DestroyLootPercent`). |
| `OnIndustrialCrafterIItemContainerEntity.get_DropsLoot` | `IndustrialCrafter.IItemContainerEntity.get_DropsLoot` | `*(none)*` | `Boolean` (void hook) | `@0` | Notifies when `IndustrialCrafter.IItemContainerEntity.get_DropsLoot` runs (`OnIndustrialCrafterIItemContainerEntity.get_DropsLoot`). |
| `OnIndustrialCrafterIItemContainerEntity.get_inventory` | `IndustrialCrafter.IItemContainerEntity.get_inventory` | `*(none)*` | `ItemContainer` (void hook) | `@0` | Notifies when `IndustrialCrafter.IItemContainerEntity.get_inventory` runs (`OnIndustrialCrafterIItemContainerEntity.get_inventory`). |
| `OnIndustrialCrafterIItemContainerEntity.get_Transform` | `IndustrialCrafter.IItemContainerEntity.get_Transform` | `*(none)*` | `Transform` (void hook) | `@0` | Notifies when `IndustrialCrafter.IItemContainerEntity.get_Transform` runs (`OnIndustrialCrafterIItemContainerEntity.get_Transform`). |
| `OnIndustrialCrafterOnFlagsChanged` | `IndustrialCrafter.OnFlagsChanged` | `Flags old, Flags next` | `Void` (void hook) | `@0` | Notifies when `IndustrialCrafter.OnFlagsChanged` runs (`OnIndustrialCrafterOnFlagsChanged`). |
| `OnItemCraft` | `IndustrialCrafter.RunJob` | `*(none)*` | `object` (non-null overrides/cancels) | `@42` | Intercepts/can cancel `IndustrialCrafter.RunJob` runs (`OnItemCraft`). |

### Item (77)

| Hook | Target | Parameters | Return / Behavior | Injection | Description |
| :--- | :--- | :--- | :--- | :--- | :--- |
| `CanAcceptItem` | `ItemContainer.CanAcceptItem` | `BasePlayer player, Item item, Int32 targetPos` | `object` (non-null overrides/cancels) | `@117` | Intercepts/can cancel `ItemContainer.CanAcceptItem` runs (`CanAcceptItem`). |
| `CanCombineDroppedItem` | `DroppedItem.OnDroppedOn` | `DroppedItem di` | `object` (non-null overrides/cancels) | `@4` | Intercepts/can cancel `DroppedItem.OnDroppedOn` runs (`CanCombineDroppedItem`). |
| `CanDeployItem` | `Deployer.DoDeploy` | `RPCMessage msg` | `object` (non-null overrides/cancels) | `@21` | Intercepts/can cancel `Deployer.DoDeploy` runs (`CanDeployItem`). |
| `CanEquipItem` | `PlayerInventory.CanEquipItem` | `BasePlayer player, Item item, Int32 targetSlot` | `object` (non-null overrides/cancels) | `@0` | Intercepts/can cancel `PlayerInventory.CanEquipItem` runs (`CanEquipItem`). |
| `CanFastTrackCraftTask` | `ItemCrafter.FastTrackTask` | `Int32 taskID` | `object` (non-null overrides/cancels) | `@47` | Intercepts/can cancel `ItemCrafter.FastTrackTask` runs (`CanFastTrackCraftTask`). |
| `CanLockerAcceptItem` | `Locker.ItemFilter` | `BasePlayer player, Item item, Int32 targetSlot` | `object` (non-null overrides/cancels) | `@0` | Intercepts/can cancel `Locker.ItemFilter` runs (`CanLockerAcceptItem`). |
| `CanMoveItem` | `PlayerInventory.MoveItem` | `RPCMessage msg` | `object` (non-null overrides/cancels) | `@49` | Intercepts/can cancel `PlayerInventory.MoveItem` runs (`CanMoveItem`). |
| `CanStackItem` | `Item.CanStack` | `Item item` | `object` (non-null overrides/cancels) | `@0` | Intercepts/can cancel `Item.CanStack` runs (`CanStackItem`). |
| `CanWearItem` | `PlayerInventory.CanWearItem` | `BasePlayer player, Item item, Int32 targetSlot` | `object` (non-null overrides/cancels) | `@0` | Intercepts/can cancel `PlayerInventory.CanWearItem` runs (`CanWearItem`). |
| `IOnLoseCondition` | `Item.LoseCondition` | `Single amount` | `object` (non-null overrides/cancels) | `@7` | Intercepts/can cancel `Item.LoseCondition` runs (`IOnLoseCondition`). |
| `OnBackpackDrop` | `PlayerInventory.TryDropBackpack` | `*(none)*` | `object` (non-null overrides/cancels) | `@9` | Intercepts/can cancel `PlayerInventory.TryDropBackpack` runs (`OnBackpackDrop`). |
| `OnBonusItemDrop` | `LootContainer.DropBonusItems` | `BaseEntity initiator, ItemContainer container` | `object` (non-null overrides/cancels) | `@101` | Intercepts/can cancel `LootContainer.DropBonusItems` runs (`OnBonusItemDrop`). |
| `OnBonusItemDropped` | `LootContainer.DropBonusItems` | `BaseEntity initiator, ItemContainer container` | `Void` (void hook) | `@100` | Notifies when `LootContainer.DropBonusItems` runs (`OnBonusItemDropped`). |
| `OnBonusItemDropped` | `LootContainer.DropBonusItems` | `BaseEntity initiator, ItemContainer container` | `Void` (void hook) | `@100` | Notifies when `LootContainer.DropBonusItems` runs (`OnBonusItemDropped`). |
| `OnBonusItemDropped` | `LootContainer.DropBonusItems` | `BaseEntity initiator, ItemContainer container` | `Void` (void hook) | `@100` | Notifies when `LootContainer.DropBonusItems` runs (`OnBonusItemDropped`). |
| `OnBonusItemDropped` | `LootContainer.DropBonusItems` | `BaseEntity initiator, ItemContainer container` | `Void` (void hook) | `@100` | Notifies when `LootContainer.DropBonusItems` runs (`OnBonusItemDropped`). |
| `OnBonusItemDropped` | `LootContainer.DropBonusItems` | `BaseEntity initiator, ItemContainer container` | `Void` (void hook) | `@100` | Notifies when `LootContainer.DropBonusItems` runs (`OnBonusItemDropped`). |
| `OnBonusItemDropped` | `LootContainer.DropBonusItems` | `BaseEntity initiator, ItemContainer container` | `Void` (void hook) | `@100` | Notifies when `LootContainer.DropBonusItems` runs (`OnBonusItemDropped`). |
| `OnDroppedItemCombined` | `DroppedItem.OnDroppedOn` | `DroppedItem di` | `Void` (void hook) | `@25` | Notifies when `DroppedItem.OnDroppedOn` runs (`OnDroppedItemCombined`). |
| `OnFindBurnable` | `BaseOven.FindBurnable` | `*(none)*` | `object` (non-null overrides/cancels) | `@0` | Intercepts/can cancel `BaseOven.FindBurnable` runs (`OnFindBurnable`). |
| `OnHealingItemUse` | `MedicalTool.GiveEffectsTo` | `BasePlayer fromPlayer, IMedicalToolTarget toTarget` | `object` (non-null overrides/cancels) | `@31` | Intercepts/can cancel `MedicalTool.GiveEffectsTo` runs (`OnHealingItemUse`). |
| `OnInventoryAmmoFind` | `PlayerInventory.FindAmmo` | `List`1 list, AmmoTypes ammoType` | `object` (non-null overrides/cancels) | `@0` | Intercepts/can cancel `PlayerInventory.FindAmmo` runs (`OnInventoryAmmoFind`). |
| `OnInventoryAmmoItemFind` | `Chainsaw.GetAmmo` | `*(none)*` | `object` (non-null overrides/cancels) | `@8` | Intercepts/can cancel `Chainsaw.GetAmmo` runs (`OnInventoryAmmoItemFind`). |
| `OnInventoryAmmoItemFind` | `FlameThrower.GetAmmo` | `*(none)*` | `object` (non-null overrides/cancels) | `@8` | Intercepts/can cancel `FlameThrower.GetAmmo` runs (`OnInventoryAmmoItemFind`). |
| `OnInventoryAmmoItemFind` | `PlayerInventory.FindAmmo` | `AmmoTypes ammoType` | `object` (non-null overrides/cancels) | `@0` | Intercepts/can cancel `PlayerInventory.FindAmmo` runs (`OnInventoryAmmoItemFind`). |
| `OnInventoryItemFind` | `PlayerInventory.FindItemByItemID` | `String itemName, Boolean includeBackpack` | `object` (non-null overrides/cancels) | `@0` | Intercepts/can cancel `PlayerInventory.FindItemByItemID` runs (`OnInventoryItemFind`). |
| `OnInventoryItemFind` | `PlayerInventory.FindItemByItemID` | `System.Int32` | `object` (non-null overrides/cancels) | `@0` | Intercepts/can cancel `PlayerInventory.FindItemByItemID` runs (`OnInventoryItemFind`). |
| `OnInventoryItemsCount` | `PlayerInventory.GetAmount` | `Int32 itemid, Boolean includeBackpack, Boolean redirectAllowed` | `object` (non-null overrides/cancels) | `@4` | Intercepts/can cancel `PlayerInventory.GetAmount` runs (`OnInventoryItemsCount`). |
| `OnInventoryItemsFind` | `PlayerInventory.FindItemsByItemID` | `List`1 list, Int32 id, Boolean includeBackpack` | `object` (non-null overrides/cancels) | `@0` | Intercepts/can cancel `PlayerInventory.FindItemsByItemID` runs (`OnInventoryItemsFind`). |
| `OnInventoryItemsTake` | `PlayerInventory.Take` | `List`1 collect, Int32 itemid, Int32 amount, Boolean includeBackpack` | `object` (non-null overrides/cancels) | `@0` | Intercepts/can cancel `PlayerInventory.Take` runs (`OnInventoryItemsTake`). |
| `OnItemAction` | `PlayerInventory.ItemCmd` | `RPCMessage msg` | `object` (non-null overrides/cancels) | `@32` | Intercepts/can cancel `PlayerInventory.ItemCmd` runs (`OnItemAction`). |
| `OnItemAddedToContainer` | `ItemContainer.Insert` | `Item item, BasePlayer sourcePlayer` | `Boolean` (void hook) | `@71` | Notifies when `ItemContainer.Insert` runs (`OnItemAddedToContainer`). |
| `OnItemCraft` | `ItemCrafter.CraftItem` | `ItemBlueprint bp, BasePlayer owner, InstanceData instanceData, Int32 amount, Int32 skinID, Item fromTempBlueprint, Boolean free, Int32 attachmentID` | `object` (non-null overrides/cancels) | `@84` | Intercepts/can cancel `ItemCrafter.CraftItem` runs (`OnItemCraft`). |
| `OnItemCraftCancelled` | `ItemCrafter.CancelTask` | `Int32 iID` | `Boolean` (void hook) | `@38` | Notifies when `ItemCrafter.CancelTask` runs (`OnItemCraftCancelled`). |
| `OnItemCraftFinished` | `ItemCrafter.FinishCrafting` | `ItemCraftTask task` | `Void` (void hook) | `@216` | Notifies when `ItemCrafter.FinishCrafting` runs (`OnItemCraftFinished`). |
| `OnItemDeployed` | `Deployer.DoDeploy_Regular` | `Deployable deployable, Ray ray` | `Void` (void hook) | `@141` | Notifies when `Deployer.DoDeploy_Regular` runs (`OnItemDeployed`). |
| `OnItemDeployed` | `Deployer.DoDeploy_Slot` | `Deployable deployable, Ray ray, NetworkableId entityID` | `Void` (void hook) | `@206` | Notifies when `Deployer.DoDeploy_Slot` runs (`OnItemDeployed`). |
| `OnItemDespawn` | `DroppedItem.IdleDestroy` | `*(none)*` | `Void` (void hook) | `@0` | Notifies when `DroppedItem.IdleDestroy` runs (`OnItemDespawn`). |
| `OnItemDropped` | `Item.Drop` | `Vector3 vPos, Vector3 vVelocity, Quaternion rotation` | `BaseEntity` (void hook) | `@94` | Notifies when `Item.Drop` runs (`OnItemDropped`). |
| `OnItemFilter` | `StorageContainer.ItemFilter` | `BasePlayer player, Item item, Int32 targetSlot` | `object` (non-null overrides/cancels) | `@0` | Intercepts/can cancel `StorageContainer.ItemFilter` runs (`OnItemFilter`). |
| `OnItemFilter` | `StorageContainer.ItemFilter` | `Item, System.Int32` | `void` | `Prefix` | Notifies when `StorageContainer.ItemFilter` runs (`OnItemFilter`). |
| `OnItemLock` | `Item.LockUnlock` | `Boolean bNewState` | `Void` (void hook) | `@6` | Notifies when `Item.LockUnlock` runs (`OnItemLock`). |
| `OnItemPainted` | `PaintedItemStorageEntity.Server_UpdateImage` | `RPCMessage msg` | `Void` (void hook) | `@128` | Notifies when `PaintedItemStorageEntity.Server_UpdateImage` runs (`OnItemPainted`). |
| `OnItemPickup` | `WorldItem.Pickup` | `RPCMessage msg` | `object` (non-null overrides/cancels) | `@13` | Intercepts/can cancel `WorldItem.Pickup` runs (`OnItemPickup`). |
| `OnItemRecycle` | `Recycler.RecycleThink` | `*(none)*` | `Void` (void hook) | `@23` | Notifies when `Recycler.RecycleThink` runs (`OnItemRecycle`). |
| `OnItemRecycle` | `Recycler.RecycleThink` | `*(none)*` | `Void` (void hook) | `@23` | Notifies when `Recycler.RecycleThink` runs (`OnItemRecycle`). |
| `OnItemRecycleAmount` | `Recycler.RecycleThink` | `*(none)*` | `object` (non-null overrides/cancels) | `@61` | Intercepts/can cancel `Recycler.RecycleThink` runs (`OnItemRecycleAmount`). |
| `OnItemRefill` | `ItemModRepair.ServerCommand` | `Item item, String command, BasePlayer player` | `object` (non-null overrides/cancels) | `@18` | Intercepts/can cancel `ItemModRepair.ServerCommand` runs (`OnItemRefill`). |
| `OnItemRemove` | `Item.Remove` | `Single fTime` | `object` (non-null overrides/cancels) | `@5` | Intercepts/can cancel `Item.Remove` runs (`OnItemRemove`). |
| `OnItemRemovedFromContainer` | `ItemContainer.Remove` | `Item item, BasePlayer sourcePlayer` | `Boolean` (void hook) | `@82` | Notifies when `ItemContainer.Remove` runs (`OnItemRemovedFromContainer`). |
| `OnItemRepair` | `RepairBench.RepairAnItem` | `Item itemToRepair, BasePlayer player, BaseEntity repairBenchEntity, Single maxConditionLostOnRepair, Boolean mustKnowBlueprint` | `object` (non-null overrides/cancels) | `@78` | Intercepts/can cancel `RepairBench.RepairAnItem` runs (`OnItemRepair`). |
| `OnItemResearch` | `ResearchTable.DoResearch` | `RPCMessage msg` | `Void` (void hook) | `@42` | Notifies when `ResearchTable.DoResearch` runs (`OnItemResearch`). |
| `OnItemResearched` | `ResearchTable.ResearchAttemptFinished` | `*(none)*` | `object` (non-null overrides/cancels) | `@13` | Intercepts/can cancel `ResearchTable.ResearchAttemptFinished` runs (`OnItemResearched`). |
| `OnItemSkinChange` | `RepairBench.ChangeSkin` | `RPCMessage msg` | `object` (non-null overrides/cancels) | `@43` | Intercepts/can cancel `RepairBench.ChangeSkin` runs (`OnItemSkinChange`). |
| `OnItemSplit` | `Item.SplitItem` | `Int32 split_Amount` | `object` (non-null overrides/cancels) | `@16` | Intercepts/can cancel `Item.SplitItem` runs (`OnItemSplit`). |
| `OnItemStacked` | `Item.MoveToContainer` | `ItemContainer newcontainer, Int32 iTargetPos, Boolean allowStack, Boolean ignoreStackLimit, BasePlayer sourcePlayer, Boolean allowSwap` | `Boolean` (void hook) | `@621` | Notifies when `Item.MoveToContainer` runs (`OnItemStacked`). |
| `OnItemStacked` | `Item.MoveToContainer` | `ItemContainer newcontainer, Int32 iTargetPos, Boolean allowStack, Boolean ignoreStackLimit, BasePlayer sourcePlayer, Boolean allowSwap` | `Boolean` (void hook) | `@621` | Notifies when `Item.MoveToContainer` runs (`OnItemStacked`). |
| `OnItemSubmit` | `Mailbox.SubmitInputItems` | `BasePlayer fromPlayer` | `Void` (void hook) | `@16` | Notifies when `Mailbox.SubmitInputItems` runs (`OnItemSubmit`). |
| `OnItemSubmit` | `Mailbox.SubmitInputItems` | `BasePlayer fromPlayer` | `Void` (void hook) | `@16` | Notifies when `Mailbox.SubmitInputItems` runs (`OnItemSubmit`). |
| `OnItemUnlock` | `Item.LockUnlock` | `Boolean bNewState` | `Void` (void hook) | `@14` | Notifies when `Item.LockUnlock` runs (`OnItemUnlock`). |
| `OnItemUnwrap` | `ItemModUnwrap.ServerCommand` | `Item item, String command, BasePlayer player` | `object` (non-null overrides/cancels) | `@9` | Intercepts/can cancel `ItemModUnwrap.ServerCommand` runs (`OnItemUnwrap`). |
| `OnItemUpgrade` | `ItemModUpgrade.ServerCommand` | `Item item, String command, BasePlayer player` | `Void` (void hook) | `@31` | Notifies when `ItemModUpgrade.ServerCommand` runs (`OnItemUpgrade`). |
| `OnItemUse` | `Item.UseItem` | `Int32 amountToConsume` | `object` (non-null overrides/cancels) | `@4` | Intercepts/can cancel `Item.UseItem` runs (`OnItemUse`). |
| `OnMapImageUpdated` | `MapEntity.ImageUpdate` | `RPCMessage msg` | `Void` (void hook) | `@75` | Notifies when `MapEntity.ImageUpdate` runs (`OnMapImageUpdated`). |
| `OnMaxStackable` | `Item.MaxStackable` | `*(none)*` | `object` (non-null overrides/cancels) | `@29` | Intercepts/can cancel `Item.MaxStackable` runs (`OnMaxStackable`). |
| `OnRackedWeaponLoad` | `WeaponRack.LoadWeaponAmmo` | `RPCMessage msg` | `object` (non-null overrides/cancels) | `@59` | Intercepts/can cancel `WeaponRack.LoadWeaponAmmo` runs (`OnRackedWeaponLoad`). |
| `OnRackedWeaponLoaded` | `WeaponRack.LoadWeaponAmmo` | `RPCMessage msg` | `Void` (void hook) | `@158` | Notifies when `WeaponRack.LoadWeaponAmmo` runs (`OnRackedWeaponLoaded`). |
| `OnRackedWeaponMount` | `WeaponRack.MountWeapon` | `Item item, BasePlayer player, Int32 gridCellIndex, Int32 rotation, Boolean sendUpdate` | `object` (non-null overrides/cancels) | `@10` | Intercepts/can cancel `WeaponRack.MountWeapon` runs (`OnRackedWeaponMount`). |
| `OnRackedWeaponMounted` | `WeaponRack.MountWeapon` | `Item item, BasePlayer player, Int32 gridCellIndex, Int32 rotation, Boolean sendUpdate` | `Boolean` (void hook) | `@109` | Notifies when `WeaponRack.MountWeapon` runs (`OnRackedWeaponMounted`). |
| `OnRackedWeaponSwap` | `WeaponRack.SwapPlayerWeapon` | `BasePlayer player, Int32 gridCellIndex, Int32 takeFromBeltIndex, Int32 rotation` | `object` (non-null overrides/cancels) | `@48` | Intercepts/can cancel `WeaponRack.SwapPlayerWeapon` runs (`OnRackedWeaponSwap`). |
| `OnRackedWeaponSwapped` | `WeaponRack.SwapPlayerWeapon` | `BasePlayer player, Int32 gridCellIndex, Int32 takeFromBeltIndex, Int32 rotation` | `Void` (void hook) | `@79` | Notifies when `WeaponRack.SwapPlayerWeapon` runs (`OnRackedWeaponSwapped`). |
| `OnRackedWeaponTake` | `WeaponRack.GivePlayerWeapon` | `BasePlayer player, Int32 mountSlotIndex, Int32 playerBeltIndex, Boolean tryHold, Boolean sendUpdate` | `object` (non-null overrides/cancels) | `@21` | Intercepts/can cancel `WeaponRack.GivePlayerWeapon` runs (`OnRackedWeaponTake`). |
| `OnRackedWeaponTaken` | `WeaponRack.GivePlayerWeapon` | `BasePlayer player, Int32 mountSlotIndex, Int32 playerBeltIndex, Boolean tryHold, Boolean sendUpdate` | `Void` (void hook) | `@136` | Notifies when `WeaponRack.GivePlayerWeapon` runs (`OnRackedWeaponTaken`). |
| `OnRackedWeaponUnload` | `WeaponRack.UnloadWeapon` | `BasePlayer player, Int32 mountSlotIndex` | `object` (non-null overrides/cancels) | `@25` | Intercepts/can cancel `WeaponRack.UnloadWeapon` runs (`OnRackedWeaponUnload`). |
| `OnRackedWeaponUnloaded` | `WeaponRack.UnloadWeapon` | `BasePlayer player, Int32 mountSlotIndex` | `Void` (void hook) | `@71` | Notifies when `WeaponRack.UnloadWeapon` runs (`OnRackedWeaponUnloaded`). |
| `OnResearchCostDetermine` | `ResearchTable.ScrapForResearch` | `Item item` | `object` (non-null overrides/cancels) | `@0` | Intercepts/can cancel `ResearchTable.ScrapForResearch` runs (`OnResearchCostDetermine`). |
| `OnResearchCostDetermine` | `ResearchTable.ScrapForResearch` | `Item item` | `object` (non-null overrides/cancels) | `@0` | Intercepts/can cancel `ResearchTable.ScrapForResearch` runs (`OnResearchCostDetermine`). |

### Mission (6)

| Hook | Target | Parameters | Return / Behavior | Injection | Description |
| :--- | :--- | :--- | :--- | :--- | :--- |
| `CanAssignMission` | `BaseMission.AssignMission` | `BasePlayer assignee, IMissionProvider provider, BaseMission mission` | `object` (non-null overrides/cancels) | `@12` | Intercepts/can cancel `BaseMission.AssignMission` runs (`CanAssignMission`). |
| `OnMissionAssigned` | `BaseMission.AssignMission` | `BasePlayer assignee, IMissionProvider provider, BaseMission mission` | `Boolean` (void hook) | `@207` | Notifies when `BaseMission.AssignMission` runs (`OnMissionAssigned`). |
| `OnMissionFailed` | `BaseMission.MissionFailed` | `MissionInstance instance, BasePlayer assignee, MissionFailReason failReason, Boolean saveImmediately` | `Void` (void hook) | `@29` | Notifies when `BaseMission.MissionFailed` runs (`OnMissionFailed`). |
| `OnMissionStart` | `BaseMission.MissionStart` | `MissionInstance instance, BasePlayer assignee` | `object` (non-null overrides/cancels) | `@0` | Intercepts/can cancel `BaseMission.MissionStart` runs (`OnMissionStart`). |
| `OnMissionStarted` | `BaseMission.MissionStart` | `MissionInstance instance, BasePlayer assignee` | `Void` (void hook) | `@71` | Notifies when `BaseMission.MissionStart` runs (`OnMissionStarted`). |
| `OnMissionSucceeded` | `BaseMission.MissionSuccess` | `MissionInstance instance, BasePlayer assignee` | `Void` (void hook) | `@11` | Notifies when `BaseMission.MissionSuccess` runs (`OnMissionSucceeded`). |

### Monument (10)

| Hook | Target | Parameters | Return / Behavior | Injection | Description |
| :--- | :--- | :--- | :--- | :--- | :--- |
| `OnExcavatorArmFixedUpdate` | `ExcavatorArm.FixedUpdate` | `*(none)*` | `Void` (void hook) | `@0` | Notifies when `ExcavatorArm.FixedUpdate` runs (`OnExcavatorArmFixedUpdate`). |
| `OnExcavatorArmGetNetworkTime` | `ExcavatorArm.GetNetworkTime` | `*(none)*` | `Single` (void hook) | `@0` | Notifies when `ExcavatorArm.GetNetworkTime` runs (`OnExcavatorArmGetNetworkTime`). |
| `OnExcavatorArmIsMining` | `ExcavatorArm.IsMining` | `*(none)*` | `Boolean` (void hook) | `@0` | Notifies when `ExcavatorArm.IsMining` runs (`OnExcavatorArmIsMining`). |
| `OnExcavatorArmIsPowered` | `ExcavatorArm.IsPowered` | `*(none)*` | `Boolean` (void hook) | `@0` | Notifies when `ExcavatorArm.IsPowered` runs (`OnExcavatorArmIsPowered`). |
| `OnExcavatorArmOnEntityMessage` | `ExcavatorArm.OnEntityMessage` | `BaseEntity from, String msg` | `Void` (void hook) | `@0` | Notifies when `ExcavatorArm.OnEntityMessage` runs (`OnExcavatorArmOnEntityMessage`). |
| `OnRecyclerIPowergridEntity.Server_OnPowergridStageChanged` | `Recycler.IPowergridEntity.Server_OnPowergridStageChanged` | `Int32 newStage` | `Void` (void hook) | `@0` | Notifies when `Recycler.IPowergridEntity.Server_OnPowergridStageChanged` runs (`OnRecyclerIPowergridEntity.Server_OnPowergridStageChanged`). |
| `OnRecyclerIPowergridEntity.Server_ShouldConnectToPowergrid` | `Recycler.IPowergridEntity.Server_ShouldConnectToPowergrid` | `*(none)*` | `Boolean` (void hook) | `@0` | Notifies when `Recycler.IPowergridEntity.Server_ShouldConnectToPowergrid` runs (`OnRecyclerIPowergridEntity.Server_ShouldConnectToPowergrid`). |
| `OnRecyclerOnItemAddedRemoved` | `Recycler.OnItemAddedRemoved` | `Item item, Boolean added, BasePlayer sourcePlayer` | `Void` (void hook) | `@0` | Notifies when `Recycler.OnItemAddedRemoved` runs (`OnRecyclerOnItemAddedRemoved`). |
| `OnRecyclerRecyclerItemFilter` | `Recycler.RecyclerItemFilter` | `BasePlayer player, Item item, Int32 targetSlot` | `Boolean` (void hook) | `@0` | Notifies when `Recycler.RecyclerItemFilter` runs (`OnRecyclerRecyclerItemFilter`). |
| `OnRecyclerServer_RefreshPowergridState` | `Recycler.Server_RefreshPowergridState` | `*(none)*` | `Void` (void hook) | `@0` | Notifies when `Recycler.Server_RefreshPowergridState` runs (`OnRecyclerServer_RefreshPowergridState`). |

### Naval (19)

| Hook | Target | Parameters | Return / Behavior | Injection | Description |
| :--- | :--- | :--- | :--- | :--- | :--- |
| `CanEditPlayerBoat` | `PlayerBoat.CanStartEditing` | `BasePlayer player, Boolean sendErrorToasts` | `object` (non-null overrides/cancels) | `@0` | Intercepts/can cancel `PlayerBoat.CanStartEditing` runs (`CanEditPlayerBoat`). |
| `CanLightCannonFuse` | `Cannon.CanLightFuse` | `*(none)*` | `object` (non-null overrides/cancels) | `@0` | Intercepts/can cancel `Cannon.CanLightFuse` runs (`CanLightCannonFuse`). |
| `CanLowerSail` | `Sail.CanBeLowered` | `BasePlayer player` | `object` (non-null overrides/cancels) | `@0` | Intercepts/can cancel `Sail.CanBeLowered` runs (`CanLowerSail`). |
| `CanRaiseSail` | `Sail.CanBeRaised` | `BasePlayer player` | `object` (non-null overrides/cancels) | `@0` | Intercepts/can cancel `Sail.CanBeRaised` runs (`CanRaiseSail`). |
| `CanRotateSail` | `Sail.CanRotate` | `BasePlayer player` | `object` (non-null overrides/cancels) | `@0` | Intercepts/can cancel `Sail.CanRotate` runs (`CanRotateSail`). |
| `CanTeleportDeepSea` | `TriggerDeepSeaPortal.CanEntityTeleport` | `BaseEntity entity` | `object` (non-null overrides/cancels) | `@0` | Intercepts/can cancel `TriggerDeepSeaPortal.CanEntityTeleport` runs (`CanTeleportDeepSea`). |
| `OnBoatGroupSpawn` | `BoatGroupSpawner.SpawnBoatGroup` | `HashSet`1 list, AILoadMode loadMode, Boolean spawnsPT` | `object` (non-null overrides/cancels) | `@40` | Intercepts/can cancel `BoatGroupSpawner.SpawnBoatGroup` runs (`OnBoatGroupSpawn`). |
| `OnBoatGroupSpawned` | `BoatGroupSpawner.SpawnBoatGroup` | `HashSet`1 list, AILoadMode loadMode, Boolean spawnsPT` | `Void` (void hook) | `@15` | Notifies when `BoatGroupSpawner.SpawnBoatGroup` runs (`OnBoatGroupSpawned`). |
| `OnBoatGroupSpawned` | `BoatGroupSpawner.SpawnBoatGroup` | `HashSet`1 list, AILoadMode loadMode, Boolean spawnsPT` | `Void` (void hook) | `@15` | Notifies when `BoatGroupSpawner.SpawnBoatGroup` runs (`OnBoatGroupSpawned`). |
| `OnDeepSeaClose` | `DeepSeaManager/<CloseDeepSeaAsync>d__80.MoveNext` | `*(none)*` | `void` | `@16` | Notifies when `DeepSeaManager/<CloseDeepSeaAsync>d__80.MoveNext` runs (`OnDeepSeaClose`). |
| `OnDeepSeaClosed` | `DeepSeaManager/<CloseDeepSeaAsync>d__80.MoveNext` | `*(none)*` | `void` | `@154` | Notifies when `DeepSeaManager/<CloseDeepSeaAsync>d__80.MoveNext` runs (`OnDeepSeaClosed`). |
| `OnDeepSeaOpen` | `DeepSeaManager/<OpenDeepSeaAsync>d__78.MoveNext` | `*(none)*` | `void` | `@13` | Notifies when `DeepSeaManager/<OpenDeepSeaAsync>d__78.MoveNext` runs (`OnDeepSeaOpen`). |
| `OnDeepSeaOpened` | `DeepSeaManager/<OpenDeepSeaAsync>d__78.MoveNext` | `*(none)*` | `void` | `@109` | Notifies when `DeepSeaManager/<OpenDeepSeaAsync>d__78.MoveNext` runs (`OnDeepSeaOpened`). |
| `OnDeepSeaTeleport` | `TriggerDeepSeaPortal.OnEntityEnter` | `BaseEntity ent` | `object` (non-null overrides/cancels) | `@121` | Intercepts/can cancel `TriggerDeepSeaPortal.OnEntityEnter` runs (`OnDeepSeaTeleport`). |
| `OnEngineReverse` | `SmallEngine.SV_ToggleReverse` | `RPCMessage msg` | `object` (non-null overrides/cancels) | `@0` | Intercepts/can cancel `SmallEngine.SV_ToggleReverse` runs (`OnEngineReverse`). |
| `OnEngineStart` | `SmallEngine.TurnOn` | `RPCMessage msg` | `object` (non-null overrides/cancels) | `@0` | Intercepts/can cancel `SmallEngine.TurnOn` runs (`OnEngineStart`). |
| `OnEngineStop` | `SmallEngine.TurnOff` | `RPCMessage msg` | `object` (non-null overrides/cancels) | `@0` | Intercepts/can cancel `SmallEngine.TurnOff` runs (`OnEngineStop`). |
| `OnPlayerBoatCollide` | `PlayerBoat.ProcessCollision` | `Collision collision` | `object` (non-null overrides/cancels) | `@21` | Intercepts/can cancel `PlayerBoat.ProcessCollision` runs (`OnPlayerBoatCollide`). |
| `OnPlayerBoatEditStarted` | `BoatBuildingStation.ConvertPlayerBoatToConstruction` | `*(none)*` | `Void` (void hook) | `@70` | Notifies when `BoatBuildingStation.ConvertPlayerBoatToConstruction` runs (`OnPlayerBoatEditStarted`). |

### Network (4)

| Hook | Target | Parameters | Return / Behavior | Injection | Description |
| :--- | :--- | :--- | :--- | :--- | :--- |
| `CanNetworkTo` | `BaseNetworkable.ShouldNetworkTo` | `BasePlayer player` | `object` (non-null overrides/cancels) | `@0` | Intercepts/can cancel `BaseNetworkable.ShouldNetworkTo` runs (`CanNetworkTo`). |
| `OnNetworkGroupEntered` | `BaseNetworkable.OnNetworkGroupEnter` | `Group group` | `Void` (void hook) | `@0` | Notifies when `BaseNetworkable.OnNetworkGroupEnter` runs (`OnNetworkGroupEntered`). |
| `OnNetworkGroupLeft` | `BaseNetworkable.OnNetworkGroupLeave` | `Group group` | `Void` (void hook) | `@0` | Notifies when `BaseNetworkable.OnNetworkGroupLeave` runs (`OnNetworkGroupLeft`). |
| `OnNetworkSubscriptionsGather` | `NetworkVisibilityGrid.GetVisibleFrom` | `Group group, ListHashSet`1 groups, Int32 radius` | `object` (non-null overrides/cancels) | `@0` | Intercepts/can cancel `NetworkVisibilityGrid.GetVisibleFrom` runs (`OnNetworkSubscriptionsGather`). |

### NPC (30)

| Hook | Target | Parameters | Return / Behavior | Injection | Description |
| :--- | :--- | :--- | :--- | :--- | :--- |
| `CanBradleyDeployScientists` | `BradleyAPC.CanDeployScientists` | `BaseEntity attacker, List`1 scientistPrefabs, List`1 spawnPositions` | `object` (non-null overrides/cancels) | `@0` | Intercepts/can cancel `BradleyAPC.CanDeployScientists` runs (`CanBradleyDeployScientists`). |
| `CanDeployScientists` | `BradleyAPC.CanDeployScientists` | `BaseEntity attacker, List`1 scientistPrefabs, List`1 spawnPositions` | `object` (non-null overrides/cancels) | `@0` | Intercepts/can cancel `BradleyAPC.CanDeployScientists` runs (`CanDeployScientists`). |
| `CanNpcEat` | `BaseNpc.WantsToEat` | `BaseEntity best` | `object` (non-null overrides/cancels) | `@0` | Intercepts/can cancel `BaseNpc.WantsToEat` runs (`CanNpcEat`). |
| `IOnNpcTarget` | `Rust.Ai.Gen2.SenseComponent.CanTarget` | `BaseEntity entity` | `object` (non-null overrides/cancels) | `@67` | Intercepts/can cancel `Rust.Ai.Gen2.SenseComponent.CanTarget` runs (`IOnNpcTarget`). |
| `IOnNpcTarget` | `WildlifeHazard.ShouldStartHazard` | `BasePlayer player` | `object` (non-null overrides/cancels) | `@51` | Intercepts/can cancel `WildlifeHazard.ShouldStartHazard` runs (`IOnNpcTarget`). |
| `IOnNpcTarget` | `BoatAI.IsPlayerTargetValid` | `BasePlayer ply` | `object` (non-null overrides/cancels) | `@82` | Intercepts/can cancel `BoatAI.IsPlayerTargetValid` runs (`IOnNpcTarget`). |
| `OnAIBrainStateSwitch` | `BaseAIBrain.SwitchToState` | `AIState newState, Int32 stateContainerID` | `object` (non-null overrides/cancels) | `@25` | Intercepts/can cancel `BaseAIBrain.SwitchToState` runs (`OnAIBrainStateSwitch`). |
| `OnAIBrainStateSwitched` | `BaseAIBrain.SwitchToState` | `AIState newState, Int32 stateContainerID` | `Boolean` (void hook) | `@63` | Notifies when `BaseAIBrain.SwitchToState` runs (`OnAIBrainStateSwitched`). |
| `OnBradleyScientistInitialized` | `BradleyAPC.InitScientist` | `ScientistNPC scientist, Vector3 spawnPos, BasePlayer triggerPlayer, Boolean roadSpawned, Boolean startChasing` | `Void` (void hook) | `@122` | Notifies when `BradleyAPC.InitScientist` runs (`OnBradleyScientistInitialized`). |
| `OnBradleyScientistRecalled` | `BradleyAPC.OnScientistMounted` | `ScientistNPC scientist` | `Void` (void hook) | `@27` | Notifies when `BradleyAPC.OnScientistMounted` runs (`OnBradleyScientistRecalled`). |
| `OnCorpsePopulate` | `NPCPlayer.CreateCorpse` | `PlayerFlags flagsOnDeath, Vector3 posOnDeath, Quaternion rotOnDeath, List`1 triggersOnDeath, Boolean forceServerSide` | `object` (non-null overrides/cancels) | `@120` | Intercepts/can cancel `NPCPlayer.CreateCorpse` runs (`OnCorpsePopulate`). |
| `OnCorpsePopulate` | `Rust.Ai.Gen2.State_Dead.StartRagdoll` | `*(none)*` | `Void` (void hook) | `@57` | Notifies when `Rust.Ai.Gen2.State_Dead.StartRagdoll` runs (`OnCorpsePopulate`). |
| `OnCorpsePopulate` | `Rust.Ai.Gen2.State_Dead.StartRagdoll` | `*(none)*` | `Void` (void hook) | `@57` | Notifies when `Rust.Ai.Gen2.State_Dead.StartRagdoll` runs (`OnCorpsePopulate`). |
| `OnLivestockVendorOfferAccept` | `LivestockVendor.Server_AcceptOffer` | `BasePlayer player` | `object` (non-null overrides/cancels) | `@22` | Intercepts/can cancel `LivestockVendor.Server_AcceptOffer` runs (`OnLivestockVendorOfferAccept`). |
| `OnNpcAlert` | `ScientistNPC.Alert` | `*(none)*` | `object` (non-null overrides/cancels) | `@0` | Intercepts/can cancel `ScientistNPC.Alert` runs (`OnNpcAlert`). |
| `OnNpcConversationEnded` | `NPCTalking.OnConversationEnded` | `BasePlayer player` | `Void` (void hook) | `@0` | Notifies when `NPCTalking.OnConversationEnded` runs (`OnNpcConversationEnded`). |
| `OnNpcConversationRespond` | `NPCTalking.HandleResponse` | `BasePlayer ply, Int32 speechNodeIndex, Int32 responseIndex, UInt32 previewingMissionId, UInt32 selectedMissionId, NetworkableId selectedAnimalId` | `object` (non-null overrides/cancels) | `@150` | Intercepts/can cancel `NPCTalking.HandleResponse` runs (`OnNpcConversationRespond`). |
| `OnNpcConversationResponded` | `NPCTalking.HandleResponse` | `BasePlayer ply, Int32 speechNodeIndex, Int32 responseIndex, UInt32 previewingMissionId, UInt32 selectedMissionId, NetworkableId selectedAnimalId` | `Void` (void hook) | `@176` | Notifies when `NPCTalking.HandleResponse` runs (`OnNpcConversationResponded`). |
| `OnNpcConversationStart` | `NPCTalking.Server_BeginTalking` | `RPCMessage msg` | `object` (non-null overrides/cancels) | `@51` | Intercepts/can cancel `NPCTalking.Server_BeginTalking` runs (`OnNpcConversationStart`). |
| `OnNpcDuck` | `HumanNPC.SetDucked` | `Boolean flag` | `object` (non-null overrides/cancels) | `@0` | Intercepts/can cancel `HumanNPC.SetDucked` runs (`OnNpcDuck`). |
| `OnNpcEquipWeapon` | `NPCPlayer.EquipWeapon` | `Boolean skipDeployDelay` | `object` (non-null overrides/cancels) | `@14` | Intercepts/can cancel `NPCPlayer.EquipWeapon` runs (`OnNpcEquipWeapon`). |
| `OnNpcEquipWeapon` | `ScientistNPC.EquipWeapon` | `Boolean skipDeployDelay` | `object` (non-null overrides/cancels) | `@18` | Intercepts/can cancel `ScientistNPC.EquipWeapon` runs (`OnNpcEquipWeapon`). |
| `OnNpcGetBestRoamPoint` | `HumanPathFinder.GetBestRoamPoint` | `Vector3 anchorPos, Vector3 currentPos, Vector3 currentDirection, Single anchorClampDistance, Single lookupMaxRange` | `object` (non-null overrides/cancels) | `@0` | Intercepts/can cancel `HumanPathFinder.GetBestRoamPoint` runs (`OnNpcGetBestRoamPoint`). |
| `OnNpcGiveSoldItem` | `NPCVendingMachine.GiveSoldItem` | `Item soldItem, BasePlayer buyer` | `object` (non-null overrides/cancels) | `@0` | Intercepts/can cancel `NPCVendingMachine.GiveSoldItem` runs (`OnNpcGiveSoldItem`). |
| `OnNpcRadioChatter` | `ScientistNPC.PlayRadioChatter` | `*(none)*` | `object` (non-null overrides/cancels) | `@21` | Intercepts/can cancel `ScientistNPC.PlayRadioChatter` runs (`OnNpcRadioChatter`). |
| `OnNpcTarget` | `AIBrainSenses.GetNearest` | `List`1 entities, Single rangeFraction` | `BaseEntity` (void hook) | `@26` | Notifies when `AIBrainSenses.GetNearest` runs (`OnNpcTarget`). |
| `OnNpcTarget` | `HumanNPC.GetBestTarget` | `*(none)*` | `BaseEntity` (void hook) | `@22` | Notifies when `HumanNPC.GetBestTarget` runs (`OnNpcTarget`). |
| `OnNpcTargetSense` | `Rust.Ai.SimpleAIMemory.SetKnown` | `BaseEntity ent, BaseEntity owner, AIBrainSenses brainSenses` | `object` (non-null overrides/cancels) | `@0` | Intercepts/can cancel `Rust.Ai.SimpleAIMemory.SetKnown` runs (`OnNpcTargetSense`). |
| `OnScientistInitialized` | `BradleyAPC.InitScientist` | `ScientistNPC scientist, Vector3 spawnPos, BasePlayer triggerPlayer, Boolean roadSpawned, Boolean startChasing` | `Void` (void hook) | `@123` | Notifies when `BradleyAPC.InitScientist` runs (`OnScientistInitialized`). |
| `OnScientistRecalled` | `BradleyAPC.OnScientistMounted` | `ScientistNPC scientist` | `Void` (void hook) | `@27` | Notifies when `BradleyAPC.OnScientistMounted` runs (`OnScientistRecalled`). |

### Pet (4)

| Hook | Target | Parameters | Return / Behavior | Injection | Description |
| :--- | :--- | :--- | :--- | :--- | :--- |
| `OnFrankensteinPetSleep` | `FrankensteinTable.SleepFrankenstein` | `BasePlayer owner` | `object` (non-null overrides/cancels) | `@41` | Intercepts/can cancel `FrankensteinTable.SleepFrankenstein` runs (`OnFrankensteinPetSleep`). |
| `OnFrankensteinPetWake` | `FrankensteinTable.WakeFrankenstein` | `BasePlayer owner` | `object` (non-null overrides/cancels) | `@10` | Intercepts/can cancel `FrankensteinTable.WakeFrankenstein` runs (`OnFrankensteinPetWake`). |
| `OnSleepFrankenstein` | `FrankensteinTable.SleepFrankenstein` | `BasePlayer owner` | `object` (non-null overrides/cancels) | `@34` | Intercepts/can cancel `FrankensteinTable.SleepFrankenstein` runs (`OnSleepFrankenstein`). |
| `OnWakeFrankenstein` | `FrankensteinTable.WakeFrankenstein` | `BasePlayer owner` | `object` (non-null overrides/cancels) | `@10` | Intercepts/can cancel `FrankensteinTable.WakeFrankenstein` runs (`OnWakeFrankenstein`). |

### Phone (10)

| Hook | Target | Parameters | Return / Behavior | Injection | Description |
| :--- | :--- | :--- | :--- | :--- | :--- |
| `CanReceiveCall` | `PhoneController.CanReceiveCall` | `*(none)*` | `object` (non-null overrides/cancels) | `@0` | Intercepts/can cancel `PhoneController.CanReceiveCall` runs (`CanReceiveCall`). |
| `OnPhoneAnswer` | `PhoneController.AnswerPhone` | `RPCMessage msg` | `object` (non-null overrides/cancels) | `@42` | Intercepts/can cancel `PhoneController.AnswerPhone` runs (`OnPhoneAnswer`). |
| `OnPhoneAnswered` | `PhoneController.AnswerPhone` | `RPCMessage msg` | `Void` (void hook) | `@58` | Notifies when `PhoneController.AnswerPhone` runs (`OnPhoneAnswered`). |
| `OnPhoneCallStart` | `PhoneController.BeginCall` | `*(none)*` | `object` (non-null overrides/cancels) | `@0` | Intercepts/can cancel `PhoneController.BeginCall` runs (`OnPhoneCallStart`). |
| `OnPhoneCallStarted` | `PhoneController.BeginCall` | `*(none)*` | `Void` (void hook) | `@37` | Notifies when `PhoneController.BeginCall` runs (`OnPhoneCallStarted`). |
| `OnPhoneDial` | `PhoneController.CallPhone` | `Int32 number` | `object` (non-null overrides/cancels) | `@28` | Intercepts/can cancel `PhoneController.CallPhone` runs (`OnPhoneDial`). |
| `OnPhoneDialFail` | `PhoneController.OnDialFailed` | `DialFailReason reason` | `object` (non-null overrides/cancels) | `@0` | Intercepts/can cancel `PhoneController.OnDialFailed` runs (`OnPhoneDialFail`). |
| `OnPhoneDialFailed` | `PhoneController.OnDialFailed` | `DialFailReason reason` | `Void` (void hook) | `@57` | Notifies when `PhoneController.OnDialFailed` runs (`OnPhoneDialFailed`). |
| `OnPhoneDialTimedOut` | `PhoneController.TimeOutDialing` | `*(none)*` | `Void` (void hook) | `@20` | Notifies when `PhoneController.TimeOutDialing` runs (`OnPhoneDialTimedOut`). |
| `OnPhoneDialTimeout` | `PhoneController.TimeOutDialing` | `*(none)*` | `object` (non-null overrides/cancels) | `@0` | Intercepts/can cancel `PhoneController.TimeOutDialing` runs (`OnPhoneDialTimeout`). |

### Player (182)

| Hook | Target | Parameters | Return / Behavior | Injection | Description |
| :--- | :--- | :--- | :--- | :--- | :--- |
| `CanAssignBed` | `SleepingBag.AssignToFriend` | `RPCMessage msg` | `object` (non-null overrides/cancels) | `@23` | Intercepts/can cancel `SleepingBag.AssignToFriend` runs (`CanAssignBed`). |
| `CanBeSplashed` | `BasePlayer.WantsSplash` | `ItemDefinition splashType, Int32 amount` | `object` (non-null overrides/cancels) | `@0` | Intercepts/can cancel `BasePlayer.WantsSplash` runs (`CanBeSplashed`). |
| `CanBeTargeted` | `AutoTurret.ObjectVisible` | `BaseCombatEntity obj` | `object` (non-null overrides/cancels) | `@0` | Intercepts/can cancel `AutoTurret.ObjectVisible` runs (`CanBeTargeted`). |
| `CanBeTargeted` | `HelicopterTurret.InFiringArc` | `BaseCombatEntity potentialtarget` | `object` (non-null overrides/cancels) | `@0` | Intercepts/can cancel `HelicopterTurret.InFiringArc` runs (`CanBeTargeted`). |
| `CanBeTargeted` | `FlameTurret.CheckTrigger` | `*(none)*` | `Boolean` (void hook) | `@71` | Notifies when `FlameTurret.CheckTrigger` runs (`CanBeTargeted`). |
| `CanBeTargeted` | `GunTrap.CheckTrigger` | `*(none)*` | `Boolean` (void hook) | `@52` | Notifies when `GunTrap.CheckTrigger` runs (`CanBeTargeted`). |
| `CanBeTargeted` | `FlameTurret.CheckTrigger` | `*(none)*` | `Boolean` (void hook) | `@71` | Notifies when `FlameTurret.CheckTrigger` runs (`CanBeTargeted`). |
| `CanBeTargeted` | `GunTrap.CheckTrigger` | `*(none)*` | `Boolean` (void hook) | `@52` | Notifies when `GunTrap.CheckTrigger` runs (`CanBeTargeted`). |
| `CanBeTargeted` | `GunTrap.CheckTrigger` | `*(none)*` | `Boolean` (void hook) | `@52` | Notifies when `GunTrap.CheckTrigger` runs (`CanBeTargeted`). |
| `CanBeWounded` | `BasePlayer.EligibleForWounding` | `HitInfo info` | `object` (non-null overrides/cancels) | `@0` | Intercepts/can cancel `BasePlayer.EligibleForWounding` runs (`CanBeWounded`). |
| `CanBypassQueue` | `ConnectionQueue.CanJumpQueue` | `Connection connection` | `object` (non-null overrides/cancels) | `@0` | Intercepts/can cancel `ConnectionQueue.CanJumpQueue` runs (`CanBypassQueue`). |
| `CanChangeCode` | `CodeLock.RPC_ChangeCode` | `RPCMessage rpc` | `object` (non-null overrides/cancels) | `@36` | Intercepts/can cancel `CodeLock.RPC_ChangeCode` runs (`CanChangeCode`). |
| `CanDismountEntity` | `BaseMountable.DismountPlayer` | `BasePlayer player, Boolean lite` | `object` (non-null overrides/cancels) | `@12` | Intercepts/can cancel `BaseMountable.DismountPlayer` runs (`CanDismountEntity`). |
| `CanDropActiveItem` | `BasePlayer.ShouldDropActiveItem` | `*(none)*` | `object` (non-null overrides/cancels) | `@0` | Intercepts/can cancel `BasePlayer.ShouldDropActiveItem` runs (`CanDropActiveItem`). |
| `CanHackCrate` | `HackableLockedCrate.RPC_Hack` | `RPCMessage msg` | `object` (non-null overrides/cancels) | `@7` | Intercepts/can cancel `HackableLockedCrate.RPC_Hack` runs (`CanHackCrate`). |
| `CanHideStash` | `StashContainer.RPC_HideStash` | `RPCMessage rpc` | `object` (non-null overrides/cancels) | `@0` | Intercepts/can cancel `StashContainer.RPC_HideStash` runs (`CanHideStash`). |
| `CanLock` | `CodeLock.TryLock` | `RPCMessage rpc` | `object` (non-null overrides/cancels) | `@15` | Intercepts/can cancel `CodeLock.TryLock` runs (`CanLock`). |
| `CanLock` | `KeyLock.Lock` | `BasePlayer player` | `object` (non-null overrides/cancels) | `@13` | Intercepts/can cancel `KeyLock.Lock` runs (`CanLock`). |
| `CanLootEntity` | `LootableCorpse.RPC_LootCorpse` | `RPCMessage rpc` | `object` (non-null overrides/cancels) | `@19` | Intercepts/can cancel `LootableCorpse.RPC_LootCorpse` runs (`CanLootEntity`). |
| `CanLootEntity` | `ResourceContainer.StartLootingContainer` | `RPCMessage msg` | `object` (non-null overrides/cancels) | `@14` | Intercepts/can cancel `ResourceContainer.StartLootingContainer` runs (`CanLootEntity`). |
| `CanLootEntity` | `DroppedItemContainer.PlayerOpenLoot` | `BasePlayer player` | `object` (non-null overrides/cancels) | `@7` | Intercepts/can cancel `DroppedItemContainer.PlayerOpenLoot` runs (`CanLootEntity`). |
| `CanLootEntity` | `RidableHorse.SERVER_OpenLoot` | `RPCMessage rpc` | `object` (non-null overrides/cancels) | `@33` | Intercepts/can cancel `RidableHorse.SERVER_OpenLoot` runs (`CanLootEntity`). |
| `CanLootEntity` | `StorageContainer.PlayerOpenLoot` | `BasePlayer player, String panelToOpen, Boolean doPositionChecks` | `Boolean` (void hook) | `@0` | Notifies when `StorageContainer.PlayerOpenLoot` runs (`CanLootEntity`). |
| `CanLootEntity` | `ContainerIOEntity.PlayerOpenLoot` | `BasePlayer player, String panelToOpen, Boolean doPositionChecks` | `Boolean` (void hook) | `@0` | Notifies when `ContainerIOEntity.PlayerOpenLoot` runs (`CanLootEntity`). |
| `CanLootEntity` | `IndustrialCrafter.PlayerOpenLoot` | `BasePlayer player, String panelToOpen, Boolean doPositionChecks` | `Boolean` (void hook) | `@0` | Notifies when `IndustrialCrafter.PlayerOpenLoot` runs (`CanLootEntity`). |
| `CanLootPlayer` | `BasePlayer.CanBeLooted` | `BasePlayer player` | `object` (non-null overrides/cancels) | `@0` | Intercepts/can cancel `BasePlayer.CanBeLooted` runs (`CanLootPlayer`). |
| `CanMountEntity` | `BaseMountable.MountPlayer` | `BasePlayer player` | `object` (non-null overrides/cancels) | `@12` | Intercepts/can cancel `BaseMountable.MountPlayer` runs (`CanMountEntity`). |
| `CanNetworkTo` | `BasePlayer.ShouldNetworkTo` | `BasePlayer player` | `object` (non-null overrides/cancels) | `@0` | Intercepts/can cancel `BasePlayer.ShouldNetworkTo` runs (`CanNetworkTo`). |
| `CanPickupEntity` | `BaseCombatEntity.CanCompletePickup` | `BasePlayer player` | `object` (non-null overrides/cancels) | `@0` | Intercepts/can cancel `BaseCombatEntity.CanCompletePickup` runs (`CanPickupEntity`). |
| `CanPickupLock` | `BaseLock.RPC_TakeLock` | `RPCMessage rpc` | `object` (non-null overrides/cancels) | `@9` | Intercepts/can cancel `BaseLock.RPC_TakeLock` runs (`CanPickupLock`). |
| `CanRagdollDismount` | `BaseRagdoll.AllowPlayerInstigatedDismount` | `BasePlayer player` | `object` (non-null overrides/cancels) | `@0` | Intercepts/can cancel `BaseRagdoll.AllowPlayerInstigatedDismount` runs (`CanRagdollDismount`). |
| `CanRenameBed` | `SleepingBag.Rename` | `RPCMessage msg` | `object` (non-null overrides/cancels) | `@12` | Intercepts/can cancel `SleepingBag.Rename` runs (`CanRenameBed`). |
| `CanResearchItem` | `ResearchTable.DoResearch` | `RPCMessage msg` | `object` (non-null overrides/cancels) | `@13` | Intercepts/can cancel `ResearchTable.DoResearch` runs (`CanResearchItem`). |
| `CanSetBedPublic` | `SleepingBag.RPC_MakePublic` | `RPCMessage msg` | `object` (non-null overrides/cancels) | `@30` | Intercepts/can cancel `SleepingBag.RPC_MakePublic` runs (`CanSetBedPublic`). |
| `CanSetRelationship` | `RelationshipManager.SetRelationship` | `BasePlayer player, BasePlayer otherPlayer, RelationshipType type, Int32 weight, Boolean sendImmediate` | `object` (non-null overrides/cancels) | `@25` | Intercepts/can cancel `RelationshipManager.SetRelationship` runs (`CanSetRelationship`). |
| `CanSpectateTarget` | `BasePlayer.UpdateSpectateTarget` | `String strName, Boolean invalidateIfNone, Boolean announce` | `object` (non-null overrides/cancels) | `@0` | Intercepts/can cancel `BasePlayer.UpdateSpectateTarget` runs (`CanSpectateTarget`). |
| `CanStartTattooSession` | `BasePlayer.StartTattooSession` | `BasePlayer artist` | `object` (non-null overrides/cancels) | `@7` | Intercepts/can cancel `BasePlayer.StartTattooSession` runs (`CanStartTattooSession`). |
| `CanSwapToSeat` | `BaseMountable.CanSwapToThis` | `BasePlayer player` | `object` (non-null overrides/cancels) | `@0` | Intercepts/can cancel `BaseMountable.CanSwapToThis` runs (`CanSwapToSeat`). |
| `CanSwapToSeat` | `ModularCarSeat.CanSwapToThis` | `BasePlayer player` | `object` (non-null overrides/cancels) | `@0` | Intercepts/can cancel `ModularCarSeat.CanSwapToThis` runs (`CanSwapToSeat`). |
| `CanTakeCutting` | `GrowableEntity.TakeClones` | `BasePlayer player` | `object` (non-null overrides/cancels) | `@10` | Intercepts/can cancel `GrowableEntity.TakeClones` runs (`CanTakeCutting`). |
| `CanUnlock` | `CodeLock.TryUnlock` | `RPCMessage rpc` | `object` (non-null overrides/cancels) | `@9` | Intercepts/can cancel `CodeLock.TryUnlock` runs (`CanUnlock`). |
| `CanUnlock` | `KeyLock.RPC_Unlock` | `RPCMessage rpc` | `object` (non-null overrides/cancels) | `@9` | Intercepts/can cancel `KeyLock.RPC_Unlock` runs (`CanUnlock`). |
| `CanUnlock` | `ModularCarCodeLock.TryOpenWithCode` | `BasePlayer player, String codeEntered` | `object` (non-null overrides/cancels) | `@0` | Intercepts/can cancel `ModularCarCodeLock.TryOpenWithCode` runs (`CanUnlock`). |
| `CanUpdateSign` | `Signage.CanUpdateSign` | `BasePlayer player` | `object` (non-null overrides/cancels) | `@0` | Intercepts/can cancel `Signage.CanUpdateSign` runs (`CanUpdateSign`). |
| `CanUpdateSign` | `PhotoFrame.CanUpdateSign` | `BasePlayer player` | `object` (non-null overrides/cancels) | `@0` | Intercepts/can cancel `PhotoFrame.CanUpdateSign` runs (`CanUpdateSign`). |
| `CanUpdateSign` | `CarvablePumpkin.CanUpdateSign` | `BasePlayer player` | `object` (non-null overrides/cancels) | `@0` | Intercepts/can cancel `CarvablePumpkin.CanUpdateSign` runs (`CanUpdateSign`). |
| `CanUseGesture` | `GestureConfig.IsOwnedBy` | `BasePlayer player, Boolean allowCinematic` | `object` (non-null overrides/cancels) | `@0` | Intercepts/can cancel `GestureConfig.IsOwnedBy` runs (`CanUseGesture`). |
| `CanUseHBHFSensor` | `HBHFSensor.CanUse` | `BasePlayer player` | `object` (non-null overrides/cancels) | `@0` | Intercepts/can cancel `HBHFSensor.CanUse` runs (`CanUseHBHFSensor`). |
| `CanUseLockedEntity` | `CodeLock.OnTryToOpen` | `BasePlayer player` | `object` (non-null overrides/cancels) | `@0` | Intercepts/can cancel `CodeLock.OnTryToOpen` runs (`CanUseLockedEntity`). |
| `CanUseLockedEntity` | `CodeLock.OnTryToClose` | `BasePlayer player` | `object` (non-null overrides/cancels) | `@0` | Intercepts/can cancel `CodeLock.OnTryToClose` runs (`CanUseLockedEntity`). |
| `CanUseLockedEntity` | `KeyLock.OnTryToClose` | `BasePlayer player` | `object` (non-null overrides/cancels) | `@0` | Intercepts/can cancel `KeyLock.OnTryToClose` runs (`CanUseLockedEntity`). |
| `CanUseLockedEntity` | `KeyLock.OnTryToOpen` | `BasePlayer player` | `object` (non-null overrides/cancels) | `@0` | Intercepts/can cancel `KeyLock.OnTryToOpen` runs (`CanUseLockedEntity`). |
| `CanUseMailbox` | `Mailbox.PlayerIsOwner` | `BasePlayer player` | `object` (non-null overrides/cancels) | `@0` | Intercepts/can cancel `Mailbox.PlayerIsOwner` runs (`CanUseMailbox`). |
| `CanUseWires` | `WireTool.CanPlayerUseWires` | `BasePlayer player, Boolean cached, Single cacheDuration, IOEntity targetIoEnt` | `object` (non-null overrides/cancels) | `@0` | Intercepts/can cancel `WireTool.CanPlayerUseWires` runs (`CanUseWires`). |
| `ICanPickupEntity` | `DoorCloser.RPC_Take` | `RPCMessage rpc` | `object` (non-null overrides/cancels) | `@0` | Intercepts/can cancel `DoorCloser.RPC_Take` runs (`ICanPickupEntity`). |
| `ICanPickupEntity` | `RFTimedExplosive.Pickup` | `RPCMessage msg` | `object` (non-null overrides/cancels) | `@0` | Intercepts/can cancel `RFTimedExplosive.Pickup` runs (`ICanPickupEntity`). |
| `IOnBasePlayerAttacked` | `BasePlayer.OnAttacked` | `HitInfo info` | `object` (non-null overrides/cancels) | `@0` | Intercepts/can cancel `BasePlayer.OnAttacked` runs (`IOnBasePlayerAttacked`). |
| `IOnBasePlayerHurt` | `BasePlayer.Hurt` | `HitInfo info` | `object` (non-null overrides/cancels) | `@18` | Intercepts/can cancel `BasePlayer.Hurt` runs (`IOnBasePlayerHurt`). |
| `IOnPlayerBanned` | `ServerMgr.OnValidateAuthTicketResponse` | `UInt64 SteamId, UInt64 OwnerId, AuthResponse Status` | `Void` (void hook) | `@50` | Notifies when `ServerMgr.OnValidateAuthTicketResponse` runs (`IOnPlayerBanned`). |
| `IOnPlayerChat` | `ConVar.Chat/<sayAs>d__22.MoveNext` | `*(none)*` | `void` | `@109` | Notifies when `ConVar.Chat/<sayAs>d__22.MoveNext` runs (`IOnPlayerChat`). |
| `IOnPlayerChat` | `ConVar.Chat/<sayAs>d__22.MoveNext` | `*(none)*` | `void` | `@109` | Notifies when `ConVar.Chat/<sayAs>d__22.MoveNext` runs (`IOnPlayerChat`). |
| `IOnPlayerChat` | `ConVar.Chat/<sayAs>d__22.MoveNext` | `*(none)*` | `void` | `@109` | Notifies when `ConVar.Chat/<sayAs>d__22.MoveNext` runs (`IOnPlayerChat`). |
| `IOnPlayerConnected` | `BasePlayer.PlayerInit` | `Connection c` | `Void` (void hook) | `@224` | Notifies when `BasePlayer.PlayerInit` runs (`IOnPlayerConnected`). |
| `IOnUserApprove` | `ConnectionAuth.OnNewConnection` | `Connection connection` | `object` (non-null overrides/cancels) | `@153` | Intercepts/can cancel `ConnectionAuth.OnNewConnection` runs (`IOnUserApprove`). |
| `OnActiveItemChange` | `BasePlayer.UpdateActiveItem` | `ItemId itemID` | `object` (non-null overrides/cancels) | `@30` | Intercepts/can cancel `BasePlayer.UpdateActiveItem` runs (`OnActiveItemChange`). |
| `OnActiveItemChanged` | `BasePlayer.UpdateActiveItem` | `ItemId itemID` | `Void` (void hook) | `@116` | Notifies when `BasePlayer.UpdateActiveItem` runs (`OnActiveItemChanged`). |
| `OnActiveTelephoneUpdated` | `BasePlayer.SetActiveTelephone` | `PhoneController t` | `Void` (void hook) | `@3` | Notifies when `BasePlayer.SetActiveTelephone` runs (`OnActiveTelephoneUpdated`). |
| `OnCentralizedBanCheck` | `Auth_CentralizedBans/<Run>d__0.MoveNext` | `*(none)*` | `void` | `@0` | Notifies when `Auth_CentralizedBans/<Run>d__0.MoveNext` runs (`OnCentralizedBanCheck`). |
| `OnClientAuth` | `ServerMgr.OnGiveUserInformation` | `Message packet` | `Void` (void hook) | `@134` | Notifies when `ServerMgr.OnGiveUserInformation` runs (`OnClientAuth`). |
| `OnClientCommand` | `ConsoleNetwork.OnClientCommand` | `Message packet` | `object` (non-null overrides/cancels) | `@28` | Intercepts/can cancel `ConsoleNetwork.OnClientCommand` runs (`OnClientCommand`). |
| `OnClientDisconnect` | `ServerMgr.ReadDisconnectReason` | `Message packet` | `Void` (void hook) | `@16` | Notifies when `ServerMgr.ReadDisconnectReason` runs (`OnClientDisconnect`). |
| `OnClientProjectileEffectCreate` | `BaseProjectile.CreateProjectileEffectClientside` | `String prefabName, Vector3 pos, Vector3 velocity, Int32 seed, Connection sourceConnection, Boolean silenced, Boolean forceClientsideEffects, List`1 targets, Single distanceOverride` | `object` (non-null overrides/cancels) | `@0` | Intercepts/can cancel `BaseProjectile.CreateProjectileEffectClientside` runs (`OnClientProjectileEffectCreate`). |
| `OnClothingItemChanged` | `PlayerInventory.OnClothingChanged` | `Item item, Boolean bAdded, BasePlayer sourcePlayer` | `Void` (void hook) | `@67` | Notifies when `PlayerInventory.OnClothingChanged` runs (`OnClothingItemChanged`). |
| `OnCuttingTake` | `GrowableEntity.TakeClones` | `BasePlayer player` | `Void` (void hook) | `@58` | Notifies when `GrowableEntity.TakeClones` runs (`OnCuttingTake`). |
| `OnCuttingTake` | `GrowableEntity.TakeClones` | `BasePlayer player` | `Void` (void hook) | `@58` | Notifies when `GrowableEntity.TakeClones` runs (`OnCuttingTake`). |
| `OnCuttingTaken` | `GrowableEntity.TakeClones` | `BasePlayer player` | `Void` (void hook) | `@100` | Notifies when `GrowableEntity.TakeClones` runs (`OnCuttingTaken`). |
| `OnDefaultItemsReceive` | `PlayerInventory.GiveDefaultItems` | `*(none)*` | `object` (non-null overrides/cancels) | `@0` | Intercepts/can cancel `PlayerInventory.GiveDefaultItems` runs (`OnDefaultItemsReceive`). |
| `OnDefaultItemsReceived` | `PlayerInventory.GiveDefaultItems` | `*(none)*` | `Void` (void hook) | `@84` | Notifies when `PlayerInventory.GiveDefaultItems` runs (`OnDefaultItemsReceived`). |
| `OnDemoRecordingStart` | `BasePlayer.StartServerDemoRecording` | `*(none)*` | `object` (non-null overrides/cancels) | `@21` | Intercepts/can cancel `BasePlayer.StartServerDemoRecording` runs (`OnDemoRecordingStart`). |
| `OnDemoRecordingStarted` | `BasePlayer.StartServerDemoRecording` | `*(none)*` | `Void` (void hook) | `@90` | Notifies when `BasePlayer.StartServerDemoRecording` runs (`OnDemoRecordingStarted`). |
| `OnDemoRecordingStop` | `BasePlayer.StopServerDemoRecording` | `*(none)*` | `object` (non-null overrides/cancels) | `@14` | Intercepts/can cancel `BasePlayer.StopServerDemoRecording` runs (`OnDemoRecordingStop`). |
| `OnDemoRecordingStopped` | `BasePlayer.StopServerDemoRecording` | `*(none)*` | `Void` (void hook) | `@41` | Notifies when `BasePlayer.StopServerDemoRecording` runs (`OnDemoRecordingStopped`). |
| `OnEntityMounted` | `BaseMountable.MountPlayer` | `BasePlayer player` | `Void` (void hook) | `@94` | Notifies when `BaseMountable.MountPlayer` runs (`OnEntityMounted`). |
| `OnEyePosValidate` | `AttackEntity.ValidateEyePos` | `BasePlayer player, Vector3 eyePos, Boolean checkLineOfSight` | `object` (non-null overrides/cancels) | `@0` | Intercepts/can cancel `AttackEntity.ValidateEyePos` runs (`OnEyePosValidate`). |
| `OnFeedbackReported` | `BasePlayer/<OnFeedbackReport>d__829.MoveNext` | `*(none)*` | `void` | `@11` | Notifies when `BasePlayer/<OnFeedbackReport>d__829.MoveNext` runs (`OnFeedbackReported`). |
| `OnFindSpawnPoint` | `ServerMgr.FindSpawnPoint` | `BasePlayer forPlayer, UInt64 teamId` | `object` (non-null overrides/cancels) | `@0` | Intercepts/can cancel `ServerMgr.FindSpawnPoint` runs (`OnFindSpawnPoint`). |
| `OnFogOfWarCleared` | `BasePlayer.ServerClearFog` | `Boolean mainland, Boolean deepSea` | `Void` (void hook) | `@10` | Notifies when `BasePlayer.ServerClearFog` runs (`OnFogOfWarCleared`). |
| `OnFogOfWarImageUpdate` | `BasePlayer.FogImageUpdate` | `RPCMessage msg` | `object` (non-null overrides/cancels) | `@31` | Intercepts/can cancel `BasePlayer.FogImageUpdate` runs (`OnFogOfWarImageUpdate`). |
| `OnFogOfWarStale` | `BasePlayer.OnFogOfWarStale` | `*(none)*` | `Void` (void hook) | `@10` | Notifies when `BasePlayer.OnFogOfWarStale` runs (`OnFogOfWarStale`). |
| `OnInventoryNetworkUpdate` | `PlayerInventory.SendUpdatedInventoryInternal` | `Type type, ItemContainer container, NetworkInventoryMode mode` | `object` (non-null overrides/cancels) | `@47` | Intercepts/can cancel `PlayerInventory.SendUpdatedInventoryInternal` runs (`OnInventoryNetworkUpdate`). |
| `OnLootEntity` | `PlayerLoot.StartLootingEntity` | `BaseEntity targetEntity, Boolean doPositionChecks` | `Boolean` (void hook) | `@29` | Notifies when `PlayerLoot.StartLootingEntity` runs (`OnLootEntity`). |
| `OnLootEntityEnd` | `LootableCorpse.PlayerStoppedLooting` | `BasePlayer player` | `Void` (void hook) | `@0` | Notifies when `LootableCorpse.PlayerStoppedLooting` runs (`OnLootEntityEnd`). |
| `OnLootEntityEnd` | `StorageContainer.PlayerStoppedLooting` | `BasePlayer player` | `Void` (void hook) | `@0` | Notifies when `StorageContainer.PlayerStoppedLooting` runs (`OnLootEntityEnd`). |
| `OnLootEntityEnd` | `ContainerIOEntity.PlayerStoppedLooting` | `BasePlayer player` | `Void` (void hook) | `@0` | Notifies when `ContainerIOEntity.PlayerStoppedLooting` runs (`OnLootEntityEnd`). |
| `OnLootEntityEnd` | `DroppedItemContainer.PlayerStoppedLooting` | `BasePlayer player` | `Void` (void hook) | `@0` | Notifies when `DroppedItemContainer.PlayerStoppedLooting` runs (`OnLootEntityEnd`). |
| `OnLootEntityEnd` | `ItemBasedFlowRestrictor.PlayerStoppedLooting` | `BasePlayer player` | `Void` (void hook) | `@0` | Notifies when `ItemBasedFlowRestrictor.PlayerStoppedLooting` runs (`OnLootEntityEnd`). |
| `OnLootItem` | `PlayerLoot.StartLootingItem` | `Item item` | `Void` (void hook) | `@39` | Notifies when `PlayerLoot.StartLootingItem` runs (`OnLootItem`). |
| `OnLootNetworkUpdate` | `PlayerLoot.SendUpdate` | `*(none)*` | `object` (non-null overrides/cancels) | `@8` | Intercepts/can cancel `PlayerLoot.SendUpdate` runs (`OnLootNetworkUpdate`). |
| `OnLootPlayer` | `BasePlayer.RPC_LootPlayer` | `RPCMessage msg` | `Void` (void hook) | `@43` | Notifies when `BasePlayer.RPC_LootPlayer` runs (`OnLootPlayer`). |
| `OnMapMarkerAdd` | `BasePlayer.Server_AddMarker` | `RPCMessage msg` | `Void` (void hook) | `@43` | Notifies when `BasePlayer.Server_AddMarker` runs (`OnMapMarkerAdd`). |
| `OnMapMarkerAdd` | `BasePlayer.Server_AddMarker` | `RPCMessage msg` | `Void` (void hook) | `@43` | Notifies when `BasePlayer.Server_AddMarker` runs (`OnMapMarkerAdd`). |
| `OnMapMarkerAdded` | `BasePlayer.Server_AddMarker` | `RPCMessage msg` | `Void` (void hook) | `@81` | Notifies when `BasePlayer.Server_AddMarker` runs (`OnMapMarkerAdded`). |
| `OnMapMarkerRemove` | `BasePlayer.Server_RemovePointOfInterest` | `RPCMessage msg` | `object` (non-null overrides/cancels) | `@17` | Intercepts/can cancel `BasePlayer.Server_RemovePointOfInterest` runs (`OnMapMarkerRemove`). |
| `OnMapMarkersClear` | `BasePlayer.Server_ClearMapMarkers` | `RPCMessage msg` | `object` (non-null overrides/cancels) | `@0` | Intercepts/can cancel `BasePlayer.Server_ClearMapMarkers` runs (`OnMapMarkersClear`). |
| `OnMapMarkersCleared` | `BasePlayer.Server_ClearMapMarkers` | `RPCMessage msg` | `Void` (void hook) | `@52` | Notifies when `BasePlayer.Server_ClearMapMarkers` runs (`OnMapMarkersCleared`). |
| `OnMeleeAttack` | `BaseMelee.PlayerAttack` | `RPCMessage msg` | `object` (non-null overrides/cancels) | `@47` | Intercepts/can cancel `BaseMelee.PlayerAttack` runs (`OnMeleeAttack`). |
| `OnMetalDetectorFlagRequest` | `BaseMetalDetector.RPC_RequestFlag` | `RPCMessage rpc` | `Void` (void hook) | `@20` | Notifies when `BaseMetalDetector.RPC_RequestFlag` runs (`OnMetalDetectorFlagRequest`). |
| `OnPayForPlacement` | `Planner.PayForPlacement` | `BasePlayer player, Construction component` | `object` (non-null overrides/cancels) | `@0` | Intercepts/can cancel `Planner.PayForPlacement` runs (`OnPayForPlacement`). |
| `OnPayForPlacement` | `WallpaperPlanner.PayForPlacement` | `BasePlayer player, Construction component` | `object` (non-null overrides/cancels) | `@0` | Intercepts/can cancel `WallpaperPlanner.PayForPlacement` runs (`OnPayForPlacement`). |
| `OnPayForUpgrade` | `BuildingBlock.PayForUpgrade` | `ConstructionGrade g, BasePlayer player` | `object` (non-null overrides/cancels) | `@0` | Intercepts/can cancel `BuildingBlock.PayForUpgrade` runs (`OnPayForUpgrade`). |
| `OnPlayerActiveShieldDrop` | `PlayerBelt.DropActive` | `Vector3 position, Vector3 velocity` | `object` (non-null overrides/cancels) | `@5` | Intercepts/can cancel `PlayerBelt.DropActive` runs (`OnPlayerActiveShieldDrop`). |
| `OnPlayerAddModifiers` | `ItemModConsume.DoAction` | `Item item, BasePlayer player` | `Void` (void hook) | `@192` | Notifies when `ItemModConsume.DoAction` runs (`OnPlayerAddModifiers`). |
| `OnPlayerAssist` | `BasePlayer.RPC_Assist` | `RPCMessage msg` | `object` (non-null overrides/cancels) | `@15` | Intercepts/can cancel `BasePlayer.RPC_Assist` runs (`OnPlayerAssist`). |
| `OnPlayerAttack` | `BaseMelee.DoAttackShared` | `HitInfo info` | `Void` (void hook) | `@2` | Notifies when `BaseMelee.DoAttackShared` runs (`OnPlayerAttack`). |
| `OnPlayerAttack` | `BasePlayer.OnProjectileAttack` | `RPCMessage msg` | `Void` (void hook) | `@1874` | Notifies when `BasePlayer.OnProjectileAttack` runs (`OnPlayerAttack`). |
| `OnPlayerBanned` | `EACServer.OnClientActionRequired` | `OnClientActionRequiredCallbackInfo& data` | `Void` (void hook) | `@69` | Notifies when `EACServer.OnClientActionRequired` runs (`OnPlayerBanned`). |
| `OnPlayerColliderEnable` | `BasePlayer.EnablePlayerCollider` | `*(none)*` | `object` (non-null overrides/cancels) | `@5` | Intercepts/can cancel `BasePlayer.EnablePlayerCollider` runs (`OnPlayerColliderEnable`). |
| `OnPlayerCorpseSpawn` | `BasePlayer.CreateCorpse` | `PlayerFlags flagsOnDeath, Vector3 posOnDeath, Quaternion rotOnDeath, List`1 triggersOnDeath, Boolean forceServerSide` | `BaseCorpse` (void hook) | `@0` | Notifies when `BasePlayer.CreateCorpse` runs (`OnPlayerCorpseSpawn`). |
| `OnPlayerCorpseSpawned` | `BasePlayer.CreateCorpse` | `PlayerFlags flagsOnDeath, Vector3 posOnDeath, Quaternion rotOnDeath, List`1 triggersOnDeath, Boolean forceServerSide` | `BaseCorpse` (void hook) | `@212` | Notifies when `BasePlayer.CreateCorpse` runs (`OnPlayerCorpseSpawned`). |
| `OnPlayerDeath` | `BasePlayer.Die` | `HitInfo info` | `object` (non-null overrides/cancels) | `@58` | Intercepts/can cancel `BasePlayer.Die` runs (`OnPlayerDeath`). |
| `OnPlayerDig` | `BaseDiggableEntity.Dig` | `BasePlayer player` | `object` (non-null overrides/cancels) | `@0` | Intercepts/can cancel `BaseDiggableEntity.Dig` runs (`OnPlayerDig`). |
| `OnPlayerDigComplete` | `BaseDiggableEntity.OnFullyDug` | `BasePlayer player` | `object` (non-null overrides/cancels) | `@0` | Intercepts/can cancel `BaseDiggableEntity.OnFullyDug` runs (`OnPlayerDigComplete`). |
| `OnPlayerDigComplete` | `MetalDetectorFlag.OnFullyDug` | `BasePlayer player` | `object` (non-null overrides/cancels) | `@0` | Intercepts/can cancel `MetalDetectorFlag.OnFullyDug` runs (`OnPlayerDigComplete`). |
| `OnPlayerDisconnected` | `ServerMgr.OnDisconnected` | `String strReason, Connection connection` | `Void` (void hook) | `@40` | Notifies when `ServerMgr.OnDisconnected` runs (`OnPlayerDisconnected`). |
| `OnPlayerDismountFailed` | `BaseMountable.RPC_WantsDismount` | `RPCMessage msg` | `Void` (void hook) | `@11` | Notifies when `BaseMountable.RPC_WantsDismount` runs (`OnPlayerDismountFailed`). |
| `OnPlayerDrink` | `LiquidContainer.SVDrink` | `RPCMessage rpc` | `object` (non-null overrides/cancels) | `@6` | Intercepts/can cancel `LiquidContainer.SVDrink` runs (`OnPlayerDrink`). |
| `OnPlayerDropActiveItem` | `PlayerBelt.DropActive` | `Vector3 position, Vector3 velocity` | `object` (non-null overrides/cancels) | `@51` | Intercepts/can cancel `PlayerBelt.DropActive` runs (`OnPlayerDropActiveItem`). |
| `OnPlayerHandcuff` | `Handcuffs.SV_HandcuffVictim` | `BasePlayer victim, BasePlayer handcuffer` | `object` (non-null overrides/cancels) | `@37` | Intercepts/can cancel `Handcuffs.SV_HandcuffVictim` runs (`OnPlayerHandcuff`). |
| `OnPlayerHandcuffed` | `Handcuffs.SV_HandcuffVictim` | `BasePlayer victim, BasePlayer handcuffer` | `Void` (void hook) | `@164` | Notifies when `Handcuffs.SV_HandcuffVictim` runs (`OnPlayerHandcuffed`). |
| `OnPlayerHealthChange` | `BasePlayer.OnHealthChanged` | `Single oldvalue, Single newvalue` | `object` (non-null overrides/cancels) | `@0` | Intercepts/can cancel `BasePlayer.OnHealthChanged` runs (`OnPlayerHealthChange`). |
| `OnPlayerInput` | `BasePlayer.OnReceiveTick` | `PlayerTick msg, Boolean wasPlayerStalled` | `object` (non-null overrides/cancels) | `@28` | Intercepts/can cancel `BasePlayer.OnReceiveTick` runs (`OnPlayerInput`). |
| `OnPlayerKeepAlive` | `BasePlayer.RPC_KeepAlive` | `RPCMessage msg` | `object` (non-null overrides/cancels) | `@15` | Intercepts/can cancel `BasePlayer.RPC_KeepAlive` runs (`OnPlayerKeepAlive`). |
| `OnPlayerKicked` | `BasePlayer.Kick` | `String reason, Boolean reserveSlot` | `Void` (void hook) | `@16` | Notifies when `BasePlayer.Kick` runs (`OnPlayerKicked`). |
| `OnPlayerKicked` | `EACServer.OnClientActionRequired` | `OnClientActionRequiredCallbackInfo& data` | `Void` (void hook) | `@56` | Notifies when `EACServer.OnClientActionRequired` runs (`OnPlayerKicked`). |
| `OnPlayerLand` | `BasePlayer.ApplyFallDamageFromVelocity` | `Single velocity` | `object` (non-null overrides/cancels) | `@13` | Intercepts/can cancel `BasePlayer.ApplyFallDamageFromVelocity` runs (`OnPlayerLand`). |
| `OnPlayerLanded` | `BasePlayer.ApplyFallDamageFromVelocity` | `Single velocity` | `Void` (void hook) | `@83` | Notifies when `BasePlayer.ApplyFallDamageFromVelocity` runs (`OnPlayerLanded`). |
| `OnPlayerLootEnd` | `PlayerLoot.Clear` | `*(none)*` | `Void` (void hook) | `@4` | Notifies when `PlayerLoot.Clear` runs (`OnPlayerLootEnd`). |
| `OnPlayerMarkersSend` | `BasePlayer.SendMarkersToClient` | `*(none)*` | `Void` (void hook) | `@23` | Notifies when `BasePlayer.SendMarkersToClient` runs (`OnPlayerMarkersSend`). |
| `OnPlayerMetabolize` | `PlayerMetabolism.ServerUpdate` | `BaseCombatEntity ownerEntity, Single delta` | `Boolean` (void hook) | `@4` | Notifies when `PlayerMetabolism.ServerUpdate` runs (`OnPlayerMetabolize`). |
| `OnPlayerPingsSend` | `BasePlayer.SendPingsToClient` | `*(none)*` | `Void` (void hook) | `@15` | Notifies when `BasePlayer.SendPingsToClient` runs (`OnPlayerPingsSend`). |
| `OnPlayerRecover` | `BasePlayer.RecoverFromWounded` | `*(none)*` | `object` (non-null overrides/cancels) | `@0` | Intercepts/can cancel `BasePlayer.RecoverFromWounded` runs (`OnPlayerRecover`). |
| `OnPlayerRecovered` | `BasePlayer.RecoverFromWounded` | `*(none)*` | `Void` (void hook) | `@39` | Notifies when `BasePlayer.RecoverFromWounded` runs (`OnPlayerRecovered`). |
| `OnPlayerReported` | `BasePlayer/<OnPlayerReported>d__828.MoveNext` | `*(none)*` | `void` | `@96` | Notifies when `BasePlayer/<OnPlayerReported>d__828.MoveNext` runs (`OnPlayerReported`). |
| `OnPlayerRespawn` | `BasePlayer.Respawn` | `*(none)*` | `object` (non-null overrides/cancels) | `@50` | Intercepts/can cancel `BasePlayer.Respawn` runs (`OnPlayerRespawn`). |
| `OnPlayerRespawn` | `SleepingBag.SpawnPlayer` | `BasePlayer player, NetworkableId sleepingBag` | `object` (non-null overrides/cancels) | `@51` | Intercepts/can cancel `SleepingBag.SpawnPlayer` runs (`OnPlayerRespawn`). |
| `OnPlayerRespawned` | `BasePlayer.RespawnAt` | `Vector3 position, Quaternion rotation, BaseEntity spawnPointEntity` | `Void` (void hook) | `@209` | Notifies when `BasePlayer.RespawnAt` runs (`OnPlayerRespawned`). |
| `OnPlayerRevive` | `BasePlayer.OnMedicalToolApplied` | `BasePlayer fromPlayer, ItemDefinition itemDef, ItemModConsumable consumable, MedicalTool medicalToolEntity, Boolean canRevive` | `object` (non-null overrides/cancels) | `@11` | Intercepts/can cancel `BasePlayer.OnMedicalToolApplied` runs (`OnPlayerRevive`). |
| `OnPlayerSetInfo` | `ServerMgr.ClientReady` | `Message packet` | `Void` (void hook) | `@30` | Notifies when `ServerMgr.ClientReady` runs (`OnPlayerSetInfo`). |
| `OnPlayerSetInfo` | `BasePlayer.SetInfo` | `String key, String val` | `Void` (void hook) | `@4` | Notifies when `BasePlayer.SetInfo` runs (`OnPlayerSetInfo`). |
| `OnPlayerSleep` | `BasePlayer.StartSleeping` | `*(none)*` | `Void` (void hook) | `@4` | Notifies when `BasePlayer.StartSleeping` runs (`OnPlayerSleep`). |
| `OnPlayerSleepEnd` | `BasePlayer.EndSleeping` | `*(none)*` | `object` (non-null overrides/cancels) | `@4` | Intercepts/can cancel `BasePlayer.EndSleeping` runs (`OnPlayerSleepEnd`). |
| `OnPlayerSleepEnded` | `BasePlayer.EndSleeping` | `*(none)*` | `Void` (void hook) | `@129` | Notifies when `BasePlayer.EndSleeping` runs (`OnPlayerSleepEnded`). |
| `OnPlayerSpawn` | `ServerMgr.SpawnNewPlayer` | `Connection connection` | `BasePlayer` (void hook) | `@15` | Notifies when `ServerMgr.SpawnNewPlayer` runs (`OnPlayerSpawn`). |
| `OnPlayerSpectate` | `BasePlayer.StartSpectating` | `*(none)*` | `object` (non-null overrides/cancels) | `@4` | Intercepts/can cancel `BasePlayer.StartSpectating` runs (`OnPlayerSpectate`). |
| `OnPlayerSpectateEnd` | `BasePlayer.StopSpectating` | `*(none)*` | `object` (non-null overrides/cancels) | `@4` | Intercepts/can cancel `BasePlayer.StopSpectating` runs (`OnPlayerSpectateEnd`). |
| `OnPlayerStudyBlueprint` | `ItemModStudyBlueprint.ServerCommand` | `Item item, String command, BasePlayer player` | `object` (non-null overrides/cancels) | `@63` | Intercepts/can cancel `ItemModStudyBlueprint.ServerCommand` runs (`OnPlayerStudyBlueprint`). |
| `OnPlayerTick` | `BasePlayer.OnReceiveTick` | `PlayerTick msg, Boolean wasPlayerStalled` | `object` (non-null overrides/cancels) | `@8` | Intercepts/can cancel `BasePlayer.OnReceiveTick` runs (`OnPlayerTick`). |
| `OnPlayerUnvanish` | `ConVar.Debugging.invis` | `Arg arg` | `object` (non-null overrides/cancels) | `@91` | Intercepts/can cancel `ConVar.Debugging.invis` runs (`OnPlayerUnvanish`). |
| `OnPlayerUnvanished` | `ConVar.Debugging.invis` | `Arg arg` | `Void` (void hook) | `@85` | Notifies when `ConVar.Debugging.invis` runs (`OnPlayerUnvanished`). |
| `OnPlayerUnvanished` | `ConVar.Debugging.invis` | `Arg arg` | `Void` (void hook) | `@85` | Notifies when `ConVar.Debugging.invis` runs (`OnPlayerUnvanished`). |
| `OnPlayerVanish` | `ConVar.Debugging.invis` | `Arg arg` | `object` (non-null overrides/cancels) | `@21` | Intercepts/can cancel `ConVar.Debugging.invis` runs (`OnPlayerVanish`). |
| `OnPlayerVanished` | `ConVar.Debugging.invis` | `Arg arg` | `Void` (void hook) | `@81` | Notifies when `ConVar.Debugging.invis` runs (`OnPlayerVanished`). |
| `OnPlayerViolation` | `AntiHack.AddViolation` | `BasePlayer ply, AntiHackType type, Single amount, GameObject gameObject` | `object` (non-null overrides/cancels) | `@0` | Intercepts/can cancel `AntiHack.AddViolation` runs (`OnPlayerViolation`). |
| `OnPlayerVoice` | `ServerMgr.OnPlayerVoice` | `Message packet` | `object` (non-null overrides/cancels) | `@22` | Intercepts/can cancel `ServerMgr.OnPlayerVoice` runs (`OnPlayerVoice`). |
| `OnPlayerWantsDismount` | `BaseMountable.RPC_WantsDismount` | `RPCMessage msg` | `object` (non-null overrides/cancels) | `@18` | Intercepts/can cancel `BaseMountable.RPC_WantsDismount` runs (`OnPlayerWantsDismount`). |
| `OnPlayerWantsMount` | `BaseMountable.WantsMount` | `BasePlayer player` | `object` (non-null overrides/cancels) | `@7` | Intercepts/can cancel `BaseMountable.WantsMount` runs (`OnPlayerWantsMount`). |
| `OnPlayerWound` | `BasePlayer.BecomeWounded` | `HitInfo info` | `object` (non-null overrides/cancels) | `@4` | Intercepts/can cancel `BasePlayer.BecomeWounded` runs (`OnPlayerWound`). |
| `OnPortalUse` | `BasePortal.UsePortal` | `BasePlayer player` | `object` (non-null overrides/cancels) | `@0` | Intercepts/can cancel `BasePortal.UsePortal` runs (`OnPortalUse`). |
| `OnPortalUsed` | `BasePortal.UsePortal` | `BasePlayer player` | `Void` (void hook) | `@148` | Notifies when `BasePortal.UsePortal` runs (`OnPortalUsed`). |
| `OnRequestFlag` | `BaseMetalDetector.RPC_RequestFlag` | `RPCMessage rpc` | `Void` (void hook) | `Prefix` | Notifies when `BaseMetalDetector.RPC_RequestFlag` runs (`OnRequestFlag`). |
| `OnRespawnInformationGiven` | `BasePlayer.SendRespawnOptions` | `*(none)*` | `Void` (void hook) | `@16` | Notifies when `BasePlayer.SendRespawnOptions` runs (`OnRespawnInformationGiven`). |
| `OnRunPlayerMetabolism` | `PlayerMetabolism.RunMetabolism` | `BaseCombatEntity ownerEntity, Single delta` | `object` (non-null overrides/cancels) | `@0` | Intercepts/can cancel `PlayerMetabolism.RunMetabolism` runs (`OnRunPlayerMetabolism`). |
| `OnSendMarkersToClient` | `BasePlayer.SendMarkersToClient` | `*(none)*` | `Void` (void hook) | `Postfix` | Notifies when `BasePlayer.SendMarkersToClient` runs (`OnSendMarkersToClient`). |
| `OnSendModelState` | `BasePlayer.SendModelState` | `Boolean force` | `Void` (void hook) | `@23` | Notifies when `BasePlayer.SendModelState` runs (`OnSendModelState`). |
| `OnSignalBroadcast` | `BaseEntity.SignalBroadcast` | `Signal signal, String arg, Connection sourceConnection` | `object` (non-null overrides/cancels) | `@9` | Intercepts/can cancel `BaseEntity.SignalBroadcast` runs (`OnSignalBroadcast`). |
| `OnSpinWheel` | `SpinnerWheel.RPC_Spin` | `RPCMessage rpc` | `object` (non-null overrides/cancels) | `@16` | Intercepts/can cancel `SpinnerWheel.RPC_Spin` runs (`OnSpinWheel`). |
| `OnSteamInventoryUpdated` | `SteamInventory/<UpdateSteamInventory>d__12.MoveNext` | `*(none)*` | `void` | `@93` | Notifies when `SteamInventory/<UpdateSteamInventory>d__12.MoveNext` runs (`OnSteamInventoryUpdated`). |
| `OnTattooApplied` | `BasePlayer.ApplyTattoo` | `BasePlayer artist, Byte[] headPng, Byte[] bodyPng, Byte[] headOriginal, Byte[] bodyOriginal, Boolean moderate` | `Void` (void hook) | `@84` | Notifies when `BasePlayer.ApplyTattoo` runs (`OnTattooApplied`). |
| `OnThreatLevelUpdate` | `BasePlayer.EnsureUpdated` | `*(none)*` | `object` (non-null overrides/cancels) | `@16` | Intercepts/can cancel `BasePlayer.EnsureUpdated` runs (`OnThreatLevelUpdate`). |
| `OnTryLootEntity` | `RidableHorse2.SERVER_OpenLoot` | `BaseEntity/RPCMessage` | `object` (non-null overrides/cancels) | `@33` | Intercepts/can cancel `RidableHorse2.SERVER_OpenLoot` runs (`OnTryLootEntity`). |
| `OnWireClear` | `WireTool.AttemptClearSlot` | `BaseNetworkable clearEnt, BasePlayer ply, Int32 clearIndex, Boolean isInput` | `Boolean` (void hook) | `@9` | Notifies when `WireTool.AttemptClearSlot` runs (`OnWireClear`). |
| `OnWireConnect` | `WireTool.RPC_MakeConnection` | `RPCMessage rpc` | `object` (non-null overrides/cancels) | `@303` | Intercepts/can cancel `WireTool.RPC_MakeConnection` runs (`OnWireConnect`). |

### Primitive (7)

| Hook | Target | Parameters | Return / Behavior | Injection | Description |
| :--- | :--- | :--- | :--- | :--- | :--- |
| `OnCatapultFireForce` | `Catapult.Fire` | `BasePlayer shooter, Single force` | `object` (non-null overrides/cancels) | `@23` | Intercepts/can cancel `Catapult.Fire` runs (`OnCatapultFireForce`). |
| `OnMountedWeaponReload` | `BaseMountedWeapon.ServerStartReload` | `BasePlayer player` | `object` (non-null overrides/cancels) | `@25` | Intercepts/can cancel `BaseMountedWeapon.ServerStartReload` runs (`OnMountedWeaponReload`). |
| `OnSiegeWeaponDoorClose` | `BatteringRam.RPC_CloseDoor` | `RPCMessage rpc` | `object` (non-null overrides/cancels) | `@10` | Intercepts/can cancel `BatteringRam.RPC_CloseDoor` runs (`OnSiegeWeaponDoorClose`). |
| `OnSiegeWeaponDoorOpen` | `BatteringRam.RPC_OpenDoor` | `RPCMessage rpc` | `object` (non-null overrides/cancels) | `@10` | Intercepts/can cancel `BatteringRam.RPC_OpenDoor` runs (`OnSiegeWeaponDoorOpen`). |
| `OnSiegeWeaponFire` | `Catapult.SERVER_WantsFire` | `RPCMessage msg` | `object` (non-null overrides/cancels) | `@7` | Intercepts/can cancel `Catapult.SERVER_WantsFire` runs (`OnSiegeWeaponFire`). |
| `OnSiegeWeaponFire` | `BatteringRam.SERVER_WantsAttack` | `RPCMessage msg` | `object` (non-null overrides/cancels) | `@36` | Intercepts/can cancel `BatteringRam.SERVER_WantsAttack` runs (`OnSiegeWeaponFire`). |
| `OnSiegeWeaponPull` | `BaseSiegeWeapon.SERVER_StartPulling` | `RPCMessage msg` | `object` (non-null overrides/cancels) | `@14` | Intercepts/can cancel `BaseSiegeWeapon.SERVER_StartPulling` runs (`OnSiegeWeaponPull`). |

### Queue (4)

| Hook | Target | Parameters | Return / Behavior | Injection | Description |
| :--- | :--- | :--- | :--- | :--- | :--- |
| `OnConnectionDequeue` | `ConnectionQueue.RemoveConnection` | `Connection connection` | `object` (non-null overrides/cancels) | `@0` | Intercepts/can cancel `ConnectionQueue.RemoveConnection` runs (`OnConnectionDequeue`). |
| `OnConnectionQueue` | `ConnectionQueue.Join` | `Connection connection` | `object` (non-null overrides/cancels) | `@0` | Intercepts/can cancel `ConnectionQueue.Join` runs (`OnConnectionQueue`). |
| `OnQueueCycle` | `ConnectionQueue.Cycle` | `Int32 availableSlots` | `object` (non-null overrides/cancels) | `@0` | Intercepts/can cancel `ConnectionQueue.Cycle` runs (`OnQueueCycle`). |
| `OnQueueUpdate` | `ConnectionQueue.SendQueueUpdate` | `Connection c, Int32 position` | `object` (non-null overrides/cancels) | `@0` | Intercepts/can cancel `ConnectionQueue.SendQueueUpdate` runs (`OnQueueUpdate`). |

### Radio (24)

| Hook | Target | Parameters | Return / Behavior | Injection | Description |
| :--- | :--- | :--- | :--- | :--- | :--- |
| `OnBoomboxIsStationValid` | `BoomBox.IsStationValid` | `String url` | `Boolean` (void hook) | `Prefix` | Notifies when `BoomBox.IsStationValid` runs (`OnBoomboxIsStationValid`). |
| `OnBoomboxPlayToggle` | `BoomBox.ServerTogglePlay` | `Boolean play` | `Void` (void hook) | `Postfix` | Notifies when `BoomBox.ServerTogglePlay` runs (`OnBoomboxPlayToggle`). |
| `OnBoomboxRadioIPUpdate` | `BoomBox.Server_UpdateRadioIP` | `RPCMessage msg` | `Void` (void hook) | `Postfix` | Notifies when `BoomBox.Server_UpdateRadioIP` runs (`OnBoomboxRadioIPUpdate`). |
| `OnBoomboxStationUpdate` | `BoomBox.Server_UpdateRadioIP` | `RPCMessage msg` | `object` (non-null overrides/cancels) | `@6` | Intercepts/can cancel `BoomBox.Server_UpdateRadioIP` runs (`OnBoomboxStationUpdate`). |
| `OnBoomboxStationUpdated` | `BoomBox.Server_UpdateRadioIP` | `RPCMessage msg` | `Void` (void hook) | `@38` | Notifies when `BoomBox.Server_UpdateRadioIP` runs (`OnBoomboxStationUpdated`). |
| `OnBoomboxStationValidate` | `BoomBox.IsStationValid` | `String url` | `object` (non-null overrides/cancels) | `@1` | Intercepts/can cancel `BoomBox.IsStationValid` runs (`OnBoomboxStationValidate`). |
| `OnBoomboxToggle` | `BoomBox.ServerTogglePlay` | `RPCMessage msg, Boolean bypassPower` | `object` (non-null overrides/cancels) | `@15` | Intercepts/can cancel `BoomBox.ServerTogglePlay` runs (`OnBoomboxToggle`). |
| `OnRfBroadcasterAdd` | `RFManager.AddBroadcaster` | `Int32 frequency, IRFObject obj` | `object` (non-null overrides/cancels) | `@3` | Intercepts/can cancel `RFManager.AddBroadcaster` runs (`OnRfBroadcasterAdd`). |
| `OnRfBroadcasterAdded` | `RFManager.AddBroadcaster` | `Int32 frequency, IRFObject obj` | `Void` (void hook) | `@34` | Notifies when `RFManager.AddBroadcaster` runs (`OnRfBroadcasterAdded`). |
| `OnRfBroadcasterRemove` | `RFManager.RemoveBroadcaster` | `Int32 frequency, IRFObject obj` | `object` (non-null overrides/cancels) | `@3` | Intercepts/can cancel `RFManager.RemoveBroadcaster` runs (`OnRfBroadcasterRemove`). |
| `OnRfBroadcasterRemoved` | `RFManager.RemoveBroadcaster` | `Int32 frequency, IRFObject obj` | `Void` (void hook) | `@36` | Notifies when `RFManager.RemoveBroadcaster` runs (`OnRfBroadcasterRemoved`). |
| `OnRfFrequencyChange` | `RFBroadcaster.ServerSetFrequency` | `RPCMessage msg` | `object` (non-null overrides/cancels) | `@28` | Intercepts/can cancel `RFBroadcaster.ServerSetFrequency` runs (`OnRfFrequencyChange`). |
| `OnRfFrequencyChange` | `RFReceiver.ServerSetFrequency` | `RPCMessage msg` | `object` (non-null overrides/cancels) | `@15` | Intercepts/can cancel `RFReceiver.ServerSetFrequency` runs (`OnRfFrequencyChange`). |
| `OnRfFrequencyChange` | `Detonator.ServerSetFrequency` | `BasePlayer player, Int32 freq` | `object` (non-null overrides/cancels) | `@27` | Intercepts/can cancel `Detonator.ServerSetFrequency` runs (`OnRfFrequencyChange`). |
| `OnRfFrequencyChange` | `PagerEntity.ServerSetFrequency` | `RPCMessage msg` | `object` (non-null overrides/cancels) | `@24` | Intercepts/can cancel `PagerEntity.ServerSetFrequency` runs (`OnRfFrequencyChange`). |
| `OnRfFrequencyChanged` | `RFBroadcaster.ServerSetFrequency` | `RPCMessage msg` | `Void` (void hook) | `@50` | Notifies when `RFBroadcaster.ServerSetFrequency` runs (`OnRfFrequencyChanged`). |
| `OnRfFrequencyChanged` | `RFReceiver.ServerSetFrequency` | `RPCMessage msg` | `Void` (void hook) | `@28` | Notifies when `RFReceiver.ServerSetFrequency` runs (`OnRfFrequencyChanged`). |
| `OnRfFrequencyChanged` | `Detonator.ServerSetFrequency` | `BasePlayer player, Int32 freq` | `Void` (void hook) | `@83` | Notifies when `Detonator.ServerSetFrequency` runs (`OnRfFrequencyChanged`). |
| `OnRfFrequencyChanged` | `PagerEntity.ServerSetFrequency` | `RPCMessage msg` | `Void` (void hook) | `@46` | Notifies when `PagerEntity.ServerSetFrequency` runs (`OnRfFrequencyChanged`). |
| `OnRfListenerAdd` | `RFManager.AddListener` | `Int32 frequency, IRFObject obj` | `object` (non-null overrides/cancels) | `@3` | Intercepts/can cancel `RFManager.AddListener` runs (`OnRfListenerAdd`). |
| `OnRfListenerAdded` | `RFManager.AddListener` | `Int32 frequency, IRFObject obj` | `Void` (void hook) | `@27` | Notifies when `RFManager.AddListener` runs (`OnRfListenerAdded`). |
| `OnRfListenerRemove` | `RFManager.RemoveListener` | `Int32 frequency, IRFObject obj` | `object` (non-null overrides/cancels) | `@3` | Intercepts/can cancel `RFManager.RemoveListener` runs (`OnRfListenerRemove`). |
| `OnRfListenerRemoved` | `RFManager.RemoveListener` | `Int32 frequency, IRFObject obj` | `Void` (void hook) | `@15` | Notifies when `RFManager.RemoveListener` runs (`OnRfListenerRemoved`). |
| `OnRfListenerRemoved` | `RFManager.RemoveListener` | `Int32 frequency, IRFObject obj` | `Void` (void hook) | `@15` | Notifies when `RFManager.RemoveListener` runs (`OnRfListenerRemoved`). |

### Resource (29)

| Hook | Target | Parameters | Return / Behavior | Injection | Description |
| :--- | :--- | :--- | :--- | :--- | :--- |
| `OnCoalingTowerGather` | `CoalingTower.EmptyTenPercent` | `*(none)*` | `Void` (void hook) | `@123` | Notifies when `CoalingTower.EmptyTenPercent` runs (`OnCoalingTowerGather`). |
| `OnCoalingTowerStart` | `CoalingTower.RPC_Unload` | `RPCMessage msg` | `object` (non-null overrides/cancels) | `@0` | Intercepts/can cancel `CoalingTower.RPC_Unload` runs (`OnCoalingTowerStart`). |
| `OnCollectiblePickedup` | `CollectibleEntity.DoPickup` | `BasePlayer reciever, Boolean eat` | `Void` (void hook) | `@128` | Notifies when `CollectibleEntity.DoPickup` runs (`OnCollectiblePickedup`). |
| `OnCollectiblePickup` | `CollectibleEntity.DoPickup` | `BasePlayer reciever, Boolean eat` | `object` (non-null overrides/cancels) | `@4` | Intercepts/can cancel `CollectibleEntity.DoPickup` runs (`OnCollectiblePickup`). |
| `OnDispenserBonus` | `ResourceDispenser.AssignFinishBonus` | `BasePlayer player, Single fraction, AttackEntity weapon` | `object` (non-null overrides/cancels) | `@57` | Intercepts/can cancel `ResourceDispenser.AssignFinishBonus` runs (`OnDispenserBonus`). |
| `OnDispenserBonusReceived` | `ResourceDispenser.AssignFinishBonus` | `BasePlayer player, Single fraction, AttackEntity weapon` | `Void` (void hook) | `@84` | Notifies when `ResourceDispenser.AssignFinishBonus` runs (`OnDispenserBonusReceived`). |
| `OnDispenserGather` | `ResourceDispenser.GiveResourceFromItem` | `BasePlayer entity, ItemAmount itemAmt, Single gatherDamage, Single destroyFraction, AttackEntity attackWeapon` | `object` (non-null overrides/cancels) | `@122` | Intercepts/can cancel `ResourceDispenser.GiveResourceFromItem` runs (`OnDispenserGather`). |
| `OnDispenserGathered` | `ResourceDispenser.GiveResourceFromItem` | `BasePlayer entity, ItemAmount itemAmt, Single gatherDamage, Single destroyFraction, AttackEntity attackWeapon` | `Void` (void hook) | `@152` | Notifies when `ResourceDispenser.GiveResourceFromItem` runs (`OnDispenserGathered`). |
| `OnExcavatorGather` | `ExcavatorArm.ProduceResources` | `*(none)*` | `object` (non-null overrides/cancels) | `@82` | Intercepts/can cancel `ExcavatorArm.ProduceResources` runs (`OnExcavatorGather`). |
| `OnExcavatorMiningToggled` | `ExcavatorArm.BeginMining` | `*(none)*` | `Void` (void hook) | `@48` | Notifies when `ExcavatorArm.BeginMining` runs (`OnExcavatorMiningToggled`). |
| `OnExcavatorMiningToggled` | `ExcavatorArm.StopMining` | `*(none)*` | `Void` (void hook) | `@16` | Notifies when `ExcavatorArm.StopMining` runs (`OnExcavatorMiningToggled`). |
| `OnExcavatorResourceSet` | `ExcavatorArm.RPC_SetResourceTarget` | `RPCMessage msg` | `object` (non-null overrides/cancels) | `@6` | Intercepts/can cancel `ExcavatorArm.RPC_SetResourceTarget` runs (`OnExcavatorResourceSet`). |
| `OnGrowableGather` | `GrowableEntity.PickFruit` | `BasePlayer player, Boolean eat` | `object` (non-null overrides/cancels) | `@5` | Intercepts/can cancel `GrowableEntity.PickFruit` runs (`OnGrowableGather`). |
| `OnGrowableGathered` | `GrowableEntity.GiveFruit` | `BasePlayer player, Int32 amount, Boolean applyCondition, Boolean eat` | `Void` (void hook) | `@52` | Notifies when `GrowableEntity.GiveFruit` runs (`OnGrowableGathered`). |
| `OnGrowableStateChange` | `GrowableEntity.ChangeState` | `State state, Boolean resetAge, Boolean loading` | `object` (non-null overrides/cancels) | `@0` | Intercepts/can cancel `GrowableEntity.ChangeState` runs (`OnGrowableStateChange`). |
| `OnLootSpawn` | `LootContainer.SpawnLoot` | `*(none)*` | `object` (non-null overrides/cancels) | `@15` | Intercepts/can cancel `LootContainer.SpawnLoot` runs (`OnLootSpawn`). |
| `OnLootSpawn` | `LootFill.DelayFill` | `*(none)*` | `object` (non-null overrides/cancels) | `@6` | Intercepts/can cancel `LootFill.DelayFill` runs (`OnLootSpawn`). |
| `OnQuarryConsumeFuel` | `MiningQuarry.FuelCheck` | `*(none)*` | `object` (non-null overrides/cancels) | `@14` | Intercepts/can cancel `MiningQuarry.FuelCheck` runs (`OnQuarryConsumeFuel`). |
| `OnQuarryGather` | `MiningQuarry.ProcessResources` | `*(none)*` | `Void` (void hook) | `@107` | Notifies when `MiningQuarry.ProcessResources` runs (`OnQuarryGather`). |
| `OnQuarryToggle` | `EngineSwitch.StartEngine` | `RPCMessage msg` | `object` (non-null overrides/cancels) | `@7` | Intercepts/can cancel `EngineSwitch.StartEngine` runs (`OnQuarryToggle`). |
| `OnQuarryToggle` | `EngineSwitch.StopEngine` | `RPCMessage msg` | `object` (non-null overrides/cancels) | `@7` | Intercepts/can cancel `EngineSwitch.StopEngine` runs (`OnQuarryToggle`). |
| `OnQuarryToggled` | `EngineSwitch.StopEngine` | `RPCMessage msg` | `Void` (void hook) | `@18` | Notifies when `EngineSwitch.StopEngine` runs (`OnQuarryToggled`). |
| `OnQuarryToggled` | `EngineSwitch.StopEngine` | `RPCMessage msg` | `Void` (void hook) | `@18` | Notifies when `EngineSwitch.StopEngine` runs (`OnQuarryToggled`). |
| `OnQuarryToggled` | `EngineSwitch.StartEngine` | `RPCMessage msg` | `Void` (void hook) | `@6` | Notifies when `EngineSwitch.StartEngine` runs (`OnQuarryToggled`). |
| `OnQuarryToggled` | `EngineSwitch.StartEngine` | `RPCMessage msg` | `Void` (void hook) | `@6` | Notifies when `EngineSwitch.StartEngine` runs (`OnQuarryToggled`). |
| `OnRandomItemAward` | `RandomItemDispenser.TryAward` | `RandomItemChance itemChance, BasePlayer forPlayer, Vector3 distributorPosition` | `Boolean` (void hook) | `@0` | Notifies when `RandomItemDispenser.TryAward` runs (`OnRandomItemAward`). |
| `OnRemoveDying` | `GrowableEntity.RemoveDying` | `BasePlayer receiver` | `object` (non-null overrides/cancels) | `@12` | Intercepts/can cancel `GrowableEntity.RemoveDying` runs (`OnRemoveDying`). |
| `OnResourceDepositCreated` | `ResourceDepositManager.CreateFromPosition` | `Vector3 pos` | `ResourceDeposit` (void hook) | `@255` | Notifies when `ResourceDepositManager.CreateFromPosition` runs (`OnResourceDepositCreated`). |
| `OnSurveyGather` | `SurveyCharge.Explode` | `*(none)*` | `Void` (void hook) | `@118` | Notifies when `SurveyCharge.Explode` runs (`OnSurveyGather`). |

### Seasonal (9)

| Hook | Target | Parameters | Return / Behavior | Injection | Description |
| :--- | :--- | :--- | :--- | :--- | :--- |
| `CanBeAwardedAdventGift` | `AdventCalendar.WasAwardedTodaysGift` | `BasePlayer player` | `Boolean` (void hook) | `@0` | Notifies when `AdventCalendar.WasAwardedTodaysGift` runs (`CanBeAwardedAdventGift`). |
| `OnAdventGiftAward` | `AdventCalendar.AwardGift` | `BasePlayer player` | `object` (non-null overrides/cancels) | `@0` | Intercepts/can cancel `AdventCalendar.AwardGift` runs (`OnAdventGiftAward`). |
| `OnAdventGiftAwarded` | `AdventCalendar.AwardGift` | `BasePlayer player` | `Void` (void hook) | `@163` | Notifies when `AdventCalendar.AwardGift` runs (`OnAdventGiftAwarded`). |
| `OnEventCollectablePickup` | `CollectableEasterEgg.RPC_PickUp` | `RPCMessage msg` | `object` (non-null overrides/cancels) | `@32` | Intercepts/can cancel `CollectableEasterEgg.RPC_PickUp` runs (`OnEventCollectablePickup`). |
| `OnHuntEventEnd` | `EggHuntEvent.Update` | `*(none)*` | `object` (non-null overrides/cancels) | `@44` | Intercepts/can cancel `EggHuntEvent.Update` runs (`OnHuntEventEnd`). |
| `OnHuntEventStart` | `EggHuntEvent.StartEvent` | `*(none)*` | `object` (non-null overrides/cancels) | `@0` | Intercepts/can cancel `EggHuntEvent.StartEvent` runs (`OnHuntEventStart`). |
| `OnXmasGiftsDistribute` | `XMasRefill.DistributeGiftsForPlayer` | `BasePlayer player` | `Boolean` (void hook) | `@0` | Notifies when `XMasRefill.DistributeGiftsForPlayer` runs (`OnXmasGiftsDistribute`). |
| `OnXmasLootDistribute` | `XMasRefill.ServerInit` | `*(none)*` | `object` (non-null overrides/cancels) | `@34` | Intercepts/can cancel `XMasRefill.ServerInit` runs (`OnXmasLootDistribute`). |
| `OnXmasStockingFill` | `Stocking.SpawnLoot` | `*(none)*` | `object` (non-null overrides/cancels) | `@12` | Intercepts/can cancel `Stocking.SpawnLoot` runs (`OnXmasStockingFill`). |

### Server (25)

| Hook | Target | Parameters | Return / Behavior | Injection | Description |
| :--- | :--- | :--- | :--- | :--- | :--- |
| `InitLogging` | `Bootstrap.StartupShared` | `*(none)*` | `Void` (void hook) | `@0` | Notifies when `Bootstrap.StartupShared` runs (`InitLogging`). |
| `IOnRconInitialize` | `Facepunch.RCon.Initialize` | `*(none)*` | `object` (non-null overrides/cancels) | `@0` | Intercepts/can cancel `Facepunch.RCon.Initialize` runs (`IOnRconInitialize`). |
| `IOnServerInitialized` | `ServerMgr.OpenConnection` | `Boolean useSteamServer` | `Void` (void hook) | `@119` | Notifies when `ServerMgr.OpenConnection` runs (`IOnServerInitialized`). |
| `IOnServerShutdown` | `ServerMgr.Shutdown` | `*(none)*` | `Void` (void hook) | `@0` | Notifies when `ServerMgr.Shutdown` runs (`IOnServerShutdown`). |
| `OnBroadcastCommand` | `ConsoleNetwork.BroadcastToAllClients` | `String strCommand, Object[] args` | `object` (non-null overrides/cancels) | `@4` | Intercepts/can cancel `ConsoleNetwork.BroadcastToAllClients` runs (`OnBroadcastCommand`). |
| `OnMessagePlayer` | `BasePlayer.ChatMessage` | `String msg` | `object` (non-null overrides/cancels) | `@3` | Intercepts/can cancel `BasePlayer.ChatMessage` runs (`OnMessagePlayer`). |
| `OnNewSave` | `SaveRestore.Load` | `String strFilename, Boolean allowOutOfDateSaves` | `Boolean` (void hook) | `@16` | Notifies when `SaveRestore.Load` runs (`OnNewSave`). |
| `OnPlayerActionBroadcast` | `ConVar.Chat.BroadcastPlayerAction` | `BasePlayer subject, String action` | `object` (non-null overrides/cancels) | `@0` | Intercepts/can cancel `ConVar.Chat.BroadcastPlayerAction` runs (`OnPlayerActionBroadcast`). |
| `OnPlayerActionBroadcast` | `ConVar.Chat.BroadcastPlayerAction` | `BasePlayer subjectA, String middle, BasePlayer subjectB, String suffix` | `object` (non-null overrides/cancels) | `@0` | Intercepts/can cancel `ConVar.Chat.BroadcastPlayerAction` runs (`OnPlayerActionBroadcast`). |
| `OnRconConnection` | `Facepunch.RCon/RConListener.ProcessConnections` | `*(none)*` | `void` | `@22` | Notifies when `Facepunch.RCon/RConListener.ProcessConnections` runs (`OnRconConnection`). |
| `OnSaveLoad` | `SaveRestore.Load` | `String strFilename, Boolean allowOutOfDateSaves` | `object` (non-null overrides/cancels) | `@383` | Intercepts/can cancel `SaveRestore.Load` runs (`OnSaveLoad`). |
| `OnSendCommand` | `ConsoleNetwork.SendClientCommand` | `Connection cn, String strCommand, Object[] args` | `object` (non-null overrides/cancels) | `@4` | Intercepts/can cancel `ConsoleNetwork.SendClientCommand` runs (`OnSendCommand`). |
| `OnSendCommand` | `ConsoleNetwork.SendClientCommand` | `Connection cn, String strCommand, Object[] args` | `object` (non-null overrides/cancels) | `@4` | Intercepts/can cancel `ConsoleNetwork.SendClientCommand` runs (`OnSendCommand`). |
| `OnServerInformationUpdated` | `ServerMgr.UpdateServerInformation` | `*(none)*` | `Void` (void hook) | `@454` | Notifies when `ServerMgr.UpdateServerInformation` runs (`OnServerInformationUpdated`). |
| `OnServerInitialize` | `ServerMgr.Initialize` | `Boolean loadSave, String saveFile, Boolean allowOutOfDateSaves, Boolean skipInitialSpawn` | `Boolean` (void hook) | `@0` | Notifies when `ServerMgr.Initialize` runs (`OnServerInitialize`). |
| `OnServerMessage` | `ConVar.Chat.Broadcast` | `String message, String username, String color, UInt64 userid` | `object` (non-null overrides/cancels) | `@0` | Intercepts/can cancel `ConVar.Chat.Broadcast` runs (`OnServerMessage`). |
| `OnServerRestart` | `ServerMgr.RestartServer` | `String strNotice, Int32 iSeconds` | `object` (non-null overrides/cancels) | `@25` | Intercepts/can cancel `ServerMgr.RestartServer` runs (`OnServerRestart`). |
| `OnServerRestartInterrupt` | `ServerMgr.RestartServer` | `String strNotice, Int32 iSeconds` | `object` (non-null overrides/cancels) | `@8` | Intercepts/can cancel `ServerMgr.RestartServer` runs (`OnServerRestartInterrupt`). |
| `OnServerSave` | `SaveRestore.DoAutomatedSave` | `Boolean AndWait` | `IEnumerator` (void hook) | `@0` | Notifies when `SaveRestore.DoAutomatedSave` runs (`OnServerSave`). |
| `OnServerUserRemove` | `ServerUsers.Remove` | `UInt64 uid` | `Void` (void hook) | `@0` | Notifies when `ServerUsers.Remove` runs (`OnServerUserRemove`). |
| `OnServerUserSet` | `ServerUsers.Set` | `UInt64 uid, UserGroup group, String username, String notes, Int64 expiry` | `Void` (void hook) | `@19` | Notifies when `ServerUsers.Set` runs (`OnServerUserSet`). |
| `OnShutdown` | `ServerMgr.Shutdown` | `*(none)*` | `Void` (void hook) | `Prefix` | Notifies when `ServerMgr.Shutdown` runs (`OnShutdown`). |
| `OnStartup` | `ServerMgr.OpenConnection` | `Boolean useSteamServer` | `Void` (void hook) | `Postfix` | Notifies when `ServerMgr.OpenConnection` runs (`OnStartup`). |
| `OnTick` | `ServerMgr.Update` | `*(none)*` | `Void` (void hook) | `Prefix` | Notifies when `ServerMgr.Update` runs (`OnTick`). |
| `OnTick` | `ServerMgr.DoTick` | `*(none)*` | `Void` (void hook) | `Prefix` | Notifies when `ServerMgr.DoTick` runs (`OnTick`). |

### Shop (3)

| Hook | Target | Parameters | Return / Behavior | Injection | Description |
| :--- | :--- | :--- | :--- | :--- | :--- |
| `OnShopAcceptClick` | `ShopFront.AcceptClicked` | `RPCMessage msg` | `object` (non-null overrides/cancels) | `@17` | Intercepts/can cancel `ShopFront.AcceptClicked` runs (`OnShopAcceptClick`). |
| `OnShopCancelClick` | `ShopFront.CancelClicked` | `RPCMessage msg` | `object` (non-null overrides/cancels) | `@6` | Intercepts/can cancel `ShopFront.CancelClicked` runs (`OnShopCancelClick`). |
| `OnShopCompleteTrade` | `ShopFront.CompleteTrade` | `*(none)*` | `object` (non-null overrides/cancels) | `@18` | Intercepts/can cancel `ShopFront.CompleteTrade` runs (`OnShopCompleteTrade`). |

### Structure (42)

| Hook | Target | Parameters | Return / Behavior | Injection | Description |
| :--- | :--- | :--- | :--- | :--- | :--- |
| `CanAffordToPlace` | `Planner.CanAffordToPlace` | `Construction component` | `object` (non-null overrides/cancels) | `@13` | Intercepts/can cancel `Planner.CanAffordToPlace` runs (`CanAffordToPlace`). |
| `CanAffordUpgrade` | `BuildingBlock.CanAffordUpgrade` | `Enum iGrade, UInt64 iSkin, BasePlayer player` | `object` (non-null overrides/cancels) | `@0` | Intercepts/can cancel `BuildingBlock.CanAffordUpgrade` runs (`CanAffordUpgrade`). |
| `CanBuild` | `Planner.DoBuild` | `CreateBuilding msg` | `object` (non-null overrides/cancels) | `@324` | Intercepts/can cancel `Planner.DoBuild` runs (`CanBuild`). |
| `CanChangeGrade` | `BuildingBlock.CanChangeToGrade` | `Enum iGrade, UInt64 iSkin, BasePlayer player` | `object` (non-null overrides/cancels) | `@0` | Intercepts/can cancel `BuildingBlock.CanChangeToGrade` runs (`CanChangeGrade`). |
| `CanDemolish` | `DecayEntity.CanDemolish` | `BasePlayer player` | `object` (non-null overrides/cancels) | `@0` | Intercepts/can cancel `DecayEntity.CanDemolish` runs (`CanDemolish`). |
| `IOnCupboardAuthorize` | `BuildingPrivlidge.AddAuthorize` | `RPCMessage rpc` | `object` (non-null overrides/cancels) | `@15` | Intercepts/can cancel `BuildingPrivlidge.AddAuthorize` runs (`IOnCupboardAuthorize`). |
| `OnBuildingMerge` | `ServerBuildingManager.Merge` | `Building building1, Building building2` | `Void` (void hook) | `@0` | Notifies when `ServerBuildingManager.Merge` runs (`OnBuildingMerge`). |
| `OnBuildingSplit` | `ServerBuildingManager.Split` | `Building oldBuilding, DecayEntity removed, List`1 pieces` | `Void` (void hook) | `@16` | Notifies when `ServerBuildingManager.Split` runs (`OnBuildingSplit`). |
| `OnCodeChanged` | `CodeLock.RPC_ChangeCode` | `RPCMessage rpc` | `Void` (void hook) | `@120` | Notifies when `CodeLock.RPC_ChangeCode` runs (`OnCodeChanged`). |
| `OnCodeEntered` | `CodeLock.UnlockWithCode` | `RPCMessage rpc` | `object` (non-null overrides/cancels) | `@19` | Intercepts/can cancel `CodeLock.UnlockWithCode` runs (`OnCodeEntered`). |
| `OnConstructionPlace` | `Planner.DoPlacement` | `Target placement, Construction component` | `GameObject` (void hook) | `@18` | Notifies when `Planner.DoPlacement` runs (`OnConstructionPlace`). |
| `OnCupboardAuthorize` | `ItemModDeployable.OnDeployed` | `BaseEntity ent, BasePlayer player` | `object` (non-null overrides/cancels) | `@18` | Intercepts/can cancel `ItemModDeployable.OnDeployed` runs (`OnCupboardAuthorize`). |
| `OnCupboardAuthorize` | `BuildingPrivlidge.AddAuthorize` | `RPCMessage rpc` | `Void` (void hook) | `@15` | Notifies when `BuildingPrivlidge.AddAuthorize` runs (`OnCupboardAuthorize`). |
| `OnCupboardClearList` | `BuildingPrivlidge.ClearList` | `RPCMessage rpc` | `object` (non-null overrides/cancels) | `@11` | Intercepts/can cancel `BuildingPrivlidge.ClearList` runs (`OnCupboardClearList`). |
| `OnCupboardDeauthorize` | `BuildingPrivlidge.RemoveSelfAuthorize` | `RPCMessage rpc` | `object` (non-null overrides/cancels) | `@11` | Intercepts/can cancel `BuildingPrivlidge.RemoveSelfAuthorize` runs (`OnCupboardDeauthorize`). |
| `OnCupboardProtectionCalculated` | `BuildingPrivlidge.GetProtectedMinutes` | `Boolean force` | `Single` (void hook) | `@21` | Notifies when `BuildingPrivlidge.GetProtectedMinutes` runs (`OnCupboardProtectionCalculated`). |
| `OnDoorClosed` | `Door.RPC_CloseDoor` | `RPCMessage rpc` | `Void` (void hook) | `@81` | Notifies when `Door.RPC_CloseDoor` runs (`OnDoorClosed`). |
| `OnDoorKnocked` | `Door.RPC_KnockDoor` | `RPCMessage rpc` | `Void` (void hook) | `@53` | Notifies when `Door.RPC_KnockDoor` runs (`OnDoorKnocked`). |
| `OnDoorKnocked` | `DoorKnocker.Knock` | `BasePlayer player` | `Void` (void hook) | `@7` | Notifies when `DoorKnocker.Knock` runs (`OnDoorKnocked`). |
| `OnDoorOpened` | `Door.RPC_OpenDoor` | `RPCMessage rpc` | `Void` (void hook) | `@154` | Notifies when `Door.RPC_OpenDoor` runs (`OnDoorOpened`). |
| `OnEntityBuilt` | `Planner.DoBuild` | `Target target, Construction component` | `BaseEntity` (void hook) | `@199` | Notifies when `Planner.DoBuild` runs (`OnEntityBuilt`). |
| `OnHammerHit` | `Hammer.DoAttackShared` | `HitInfo info` | `object` (non-null overrides/cancels) | `@37` | Intercepts/can cancel `Hammer.DoAttackShared` runs (`OnHammerHit`). |
| `OnLockerSwap` | `Locker.RPC_Equip` | `RPCMessage msg` | `object` (non-null overrides/cancels) | `@12` | Intercepts/can cancel `Locker.RPC_Equip` runs (`OnLockerSwap`). |
| `OnPlayerPveDamage` | `BuildingBlock.Hurt` | `HitInfo info` | `object` (non-null overrides/cancels) | `@10` | Intercepts/can cancel `BuildingBlock.Hurt` runs (`OnPlayerPveDamage`). |
| `OnPoweredLightsPointAdd` | `StringLights.SERVER_AddPoint` | `RPCMessage msg` | `object` (non-null overrides/cancels) | `@69` | Intercepts/can cancel `StringLights.SERVER_AddPoint` runs (`OnPoweredLightsPointAdd`). |
| `OnPvePlayerDamage` | `BuildingBlock.Hurt` | `HitInfo info` | `object` (non-null overrides/cancels) | `@10` | Intercepts/can cancel `BuildingBlock.Hurt` runs (`OnPvePlayerDamage`). |
| `OnRemoveWallpaper` | `BuildingBlock.RemoveWallpaper` | `*(none)*` | `object` (non-null overrides/cancels) | `@0` | Intercepts/can cancel `BuildingBlock.RemoveWallpaper` runs (`OnRemoveWallpaper`). |
| `OnSetWallpaper` | `BuildingBlock.SetWallpaper` | `System.UInt64` | `object` (non-null overrides/cancels) | `@0` | Intercepts/can cancel `BuildingBlock.SetWallpaper` runs (`OnSetWallpaper`). |
| `OnSignContentCopied` | `SignContent.CopyInfoToSign` | `ISignage s, IUGCBrowserEntity b` | `Void` (void hook) | `@56` | Notifies when `SignContent.CopyInfoToSign` runs (`OnSignContentCopied`). |
| `OnSignLocked` | `Signage.LockSign` | `RPCMessage msg` | `Void` (void hook) | `@24` | Notifies when `Signage.LockSign` runs (`OnSignLocked`). |
| `OnSignLocked` | `PhotoFrame.LockSign` | `RPCMessage msg` | `Void` (void hook) | `@24` | Notifies when `PhotoFrame.LockSign` runs (`OnSignLocked`). |
| `OnSignUpdated` | `Signage.UpdateSign` | `RPCMessage msg` | `Void` (void hook) | `@135` | Notifies when `Signage.UpdateSign` runs (`OnSignUpdated`). |
| `OnSignUpdated` | `PhotoFrame.UpdateSign` | `RPCMessage msg` | `Void` (void hook) | `@64` | Notifies when `PhotoFrame.UpdateSign` runs (`OnSignUpdated`). |
| `OnSignUpdated` | `CarvablePumpkin.UpdateSign` | `RPCMessage msg` | `Void` (void hook) | `@117` | Notifies when `CarvablePumpkin.UpdateSign` runs (`OnSignUpdated`). |
| `OnStructureDemolish` | `DecayEntity.DoImmediateDemolish` | `RPCMessage msg` | `object` (non-null overrides/cancels) | `@10` | Intercepts/can cancel `DecayEntity.DoImmediateDemolish` runs (`OnStructureDemolish`). |
| `OnStructureDemolish` | `DecayEntity.DoDemolish` | `RPCMessage msg` | `object` (non-null overrides/cancels) | `@11` | Intercepts/can cancel `DecayEntity.DoDemolish` runs (`OnStructureDemolish`). |
| `OnStructureRepair` | `BaseCombatEntity.DoRepair` | `BasePlayer player` | `object` (non-null overrides/cancels) | `@10` | Intercepts/can cancel `BaseCombatEntity.DoRepair` runs (`OnStructureRepair`). |
| `OnStructureRotate` | `BuildingBlock.DoRotation` | `RPCMessage msg` | `object` (non-null overrides/cancels) | `@16` | Intercepts/can cancel `BuildingBlock.DoRotation` runs (`OnStructureRotate`). |
| `OnStructureUpgrade` | `BuildingBlock.TryUpgradeToGrade` | `ConstructionGrade g, BasePlayer player, Boolean requireOwnedSkin` | `object` (non-null overrides/cancels) | `@52` | Intercepts/can cancel `BuildingBlock.TryUpgradeToGrade` runs (`OnStructureUpgrade`). |
| `OnStructureUpgraded` | `BuildingBlock.TryUpgradeToGrade` | `ConstructionGrade g, BasePlayer player, Boolean requireOwnedSkin` | `Void` (void hook) | `@240` | Notifies when `BuildingBlock.TryUpgradeToGrade` runs (`OnStructureUpgraded`). |
| `OnWallpaperRemove` | `BuildingBlock.RemoveWallpaper` | `Int32 side` | `object` (non-null overrides/cancels) | `@0` | Intercepts/can cancel `BuildingBlock.RemoveWallpaper` runs (`OnWallpaperRemove`). |
| `OnWallpaperSet` | `BuildingBlock.SetWallpaper` | `UInt64 id, Int32 side, Single rotation` | `object` (non-null overrides/cancels) | `@0` | Intercepts/can cancel `BuildingBlock.SetWallpaper` runs (`OnWallpaperSet`). |

### Team (13)

| Hook | Target | Parameters | Return / Behavior | Injection | Description |
| :--- | :--- | :--- | :--- | :--- | :--- |
| `OnTeamAcceptInvite` | `RelationshipManager.acceptinvite` | `Arg arg` | `object` (non-null overrides/cancels) | `@27` | Intercepts/can cancel `RelationshipManager.acceptinvite` runs (`OnTeamAcceptInvite`). |
| `OnTeamCreate` | `RelationshipManager.TryCreateTeam` | `RPCMessage rpc` | `object` (non-null overrides/cancels) | `@4` | Intercepts/can cancel `RelationshipManager.TryCreateTeam` runs (`OnTeamCreate`). |
| `OnTeamCreated` | `RelationshipManager.TryCreateTeam` | `RPCMessage rpc` | `Void` (void hook) | `@32` | Notifies when `RelationshipManager.TryCreateTeam` runs (`OnTeamCreated`). |
| `OnTeamDisband` | `RelationshipManager.DisbandTeam` | `PlayerTeam teamToDisband` | `object` (non-null overrides/cancels) | `@0` | Intercepts/can cancel `RelationshipManager.DisbandTeam` runs (`OnTeamDisband`). |
| `OnTeamDisbanded` | `RelationshipManager.DisbandTeam` | `PlayerTeam teamToDisband` | `Void` (void hook) | `@12` | Notifies when `RelationshipManager.DisbandTeam` runs (`OnTeamDisbanded`). |
| `OnTeamKick` | `RelationshipManager.kickmember` | `Arg arg` | `object` (non-null overrides/cancels) | `@33` | Intercepts/can cancel `RelationshipManager.kickmember` runs (`OnTeamKick`). |
| `OnTeamLeave` | `RelationshipManager.leaveteam` | `Arg arg` | `object` (non-null overrides/cancels) | `@19` | Intercepts/can cancel `RelationshipManager.leaveteam` runs (`OnTeamLeave`). |
| `OnTeamMemberInvite` | `RelationshipManager.sendofflineinvite` | `Arg arg` | `object` (non-null overrides/cancels) | `@61` | Intercepts/can cancel `RelationshipManager.sendofflineinvite` runs (`OnTeamMemberInvite`). |
| `OnTeamMemberInvite` | `RelationshipManager.sendinvite` | `Arg arg` | `Void` (void hook) | `@63` | Notifies when `RelationshipManager.sendinvite` runs (`OnTeamMemberInvite`). |
| `OnTeamMemberPromote` | `RelationshipManager/PlayerTeam.SetTeamLeader` | `System.UInt64` | `object` (non-null overrides/cancels) | `@0` | Intercepts/can cancel `RelationshipManager/PlayerTeam.SetTeamLeader` runs (`OnTeamMemberPromote`). |
| `OnTeamRejectInvite` | `RelationshipManager.rejectinvite` | `Arg arg` | `object` (non-null overrides/cancels) | `@27` | Intercepts/can cancel `RelationshipManager.rejectinvite` runs (`OnTeamRejectInvite`). |
| `OnTeamUpdate` | `BasePlayer.UpdateTeam` | `UInt64 newTeam` | `object` (non-null overrides/cancels) | `@0` | Intercepts/can cancel `BasePlayer.UpdateTeam` runs (`OnTeamUpdate`). |
| `OnTeamUpdated` | `BasePlayer.TeamUpdate` | `Boolean fullTeamUpdate` | `object` (non-null overrides/cancels) | `@277` | Intercepts/can cancel `BasePlayer.TeamUpdate` runs (`OnTeamUpdated`). |

### TechTree (2)

| Hook | Target | Parameters | Return / Behavior | Injection | Description |
| :--- | :--- | :--- | :--- | :--- | :--- |
| `OnTechTreeNodeUnlock` | `Workbench.RPC_TechTreeUnlock` | `RPCMessage msg` | `object` (non-null overrides/cancels) | `@53` | Intercepts/can cancel `Workbench.RPC_TechTreeUnlock` runs (`OnTechTreeNodeUnlock`). |
| `OnTechTreeNodeUnlocked` | `Workbench.RPC_TechTreeUnlock` | `RPCMessage msg` | `Void` (void hook) | `@311` | Notifies when `Workbench.RPC_TechTreeUnlock` runs (`OnTechTreeNodeUnlocked`). |

### Traps (7)

| Hook | Target | Parameters | Return / Behavior | Injection | Description |
| :--- | :--- | :--- | :--- | :--- | :--- |
| `OnTrapArm` | `BearTrap.RPC_Arm` | `RPCMessage rpc` | `object` (non-null overrides/cancels) | `@4` | Intercepts/can cancel `BearTrap.RPC_Arm` runs (`OnTrapArm`). |
| `OnTrapDisarm` | `Landmine.RPC_Disarm` | `RPCMessage rpc` | `object` (non-null overrides/cancels) | `@10` | Intercepts/can cancel `Landmine.RPC_Disarm` runs (`OnTrapDisarm`). |
| `OnTrapSnapped` | `BaseTrapTrigger.OnObjectAdded` | `GameObject obj, Collider col` | `Void` (void hook) | `@0` | Notifies when `BaseTrapTrigger.OnObjectAdded` runs (`OnTrapSnapped`). |
| `OnTrapTrigger` | `BearTrap.ObjectEntered` | `GameObject obj` | `object` (non-null overrides/cancels) | `@4` | Intercepts/can cancel `BearTrap.ObjectEntered` runs (`OnTrapTrigger`). |
| `OnTrapTrigger` | `Landmine.ObjectEntered` | `GameObject obj` | `object` (non-null overrides/cancels) | `@17` | Intercepts/can cancel `Landmine.ObjectEntered` runs (`OnTrapTrigger`). |
| `OnWildlifeTrap` | `WildlifeTrap.TrapWildlife` | `TrappableWildlife trapped` | `object` (non-null overrides/cancels) | `@0` | Intercepts/can cancel `WildlifeTrap.TrapWildlife` runs (`OnWildlifeTrap`). |
| `OnWildlifeTrap` | `SurvivalFishTrap.TrapThink` | `*(none)*` | `object` (non-null overrides/cancels) | `@72` | Intercepts/can cancel `SurvivalFishTrap.TrapThink` runs (`OnWildlifeTrap`). |

### Turret (18)

| Hook | Target | Parameters | Return / Behavior | Injection | Description |
| :--- | :--- | :--- | :--- | :--- | :--- |
| `OnInterferenceUpdate` | `AutoTurret.RecalculateInterference` | `*(none)*` | `object` (non-null overrides/cancels) | `@0` | Intercepts/can cancel `AutoTurret.RecalculateInterference` runs (`OnInterferenceUpdate`). |
| `OnNearbyTurretsScan` | `AutoTurret.AddNearbyTurrets` | `*(none)*` | `Void` (void hook) | `@5` | Notifies when `AutoTurret.AddNearbyTurrets` runs (`OnNearbyTurretsScan`). |
| `OnTurretAssign` | `AutoTurret.AssignToFriend` | `RPCMessage msg` | `object` (non-null overrides/cancels) | `@32` | Intercepts/can cancel `AutoTurret.AssignToFriend` runs (`OnTurretAssign`). |
| `OnTurretAssigned` | `AutoTurret.AssignToFriend` | `RPCMessage msg` | `Void` (void hook) | `@60` | Notifies when `AutoTurret.AssignToFriend` runs (`OnTurretAssigned`). |
| `OnTurretAuthorize` | `AutoTurret.AddSelfAuthorize` | `RPCMessage rpc` | `object` (non-null overrides/cancels) | `@11` | Intercepts/can cancel `AutoTurret.AddSelfAuthorize` runs (`OnTurretAuthorize`). |
| `OnTurretCheckHostile` | `AutoTurret.IsEntityHostile` | `BaseCombatEntity ent` | `object` (non-null overrides/cancels) | `@0` | Intercepts/can cancel `AutoTurret.IsEntityHostile` runs (`OnTurretCheckHostile`). |
| `OnTurretCheckHostile` | `NPCAutoTurret.IsEntityHostile` | `BaseCombatEntity ent` | `object` (non-null overrides/cancels) | `@0` | Intercepts/can cancel `NPCAutoTurret.IsEntityHostile` runs (`OnTurretCheckHostile`). |
| `OnTurretClearList` | `AutoTurret.ClearList` | `RPCMessage rpc` | `object` (non-null overrides/cancels) | `@18` | Intercepts/can cancel `AutoTurret.ClearList` runs (`OnTurretClearList`). |
| `OnTurretDeauthorize` | `AutoTurret.RemoveSelfAuthorize` | `RPCMessage rpc` | `object` (non-null overrides/cancels) | `@12` | Intercepts/can cancel `AutoTurret.RemoveSelfAuthorize` runs (`OnTurretDeauthorize`). |
| `OnTurretIdentifierSet` | `AutoTurret.SetID` | `BasePlayer player, String oldID, String newID, Boolean bypassChecks` | `object` (non-null overrides/cancels) | `@23` | Intercepts/can cancel `AutoTurret.SetID` runs (`OnTurretIdentifierSet`). |
| `OnTurretModeToggle` | `AutoTurret.SERVER_Peacekeeper` | `RPCMessage rpc` | `object` (non-null overrides/cancels) | `@5` | Intercepts/can cancel `AutoTurret.SERVER_Peacekeeper` runs (`OnTurretModeToggle`). |
| `OnTurretModeToggle` | `AutoTurret.SERVER_AttackAll` | `RPCMessage rpc` | `object` (non-null overrides/cancels) | `@5` | Intercepts/can cancel `AutoTurret.SERVER_AttackAll` runs (`OnTurretModeToggle`). |
| `OnTurretRotate` | `AutoTurret.FlipAim` | `RPCMessage rpc` | `object` (non-null overrides/cancels) | `@12` | Intercepts/can cancel `AutoTurret.FlipAim` runs (`OnTurretRotate`). |
| `OnTurretShouldTarget` | `AutoTurret.ShouldTarget` | `BaseCombatEntity targ` | `object` (non-null overrides/cancels) | `@0` | Intercepts/can cancel `AutoTurret.ShouldTarget` runs (`OnTurretShouldTarget`). |
| `OnTurretShutdown` | `AutoTurret.InitiateShutdown` | `*(none)*` | `object` (non-null overrides/cancels) | `@7` | Intercepts/can cancel `AutoTurret.InitiateShutdown` runs (`OnTurretShutdown`). |
| `OnTurretStartup` | `AutoTurret.InitiateStartup` | `*(none)*` | `object` (non-null overrides/cancels) | `@7` | Intercepts/can cancel `AutoTurret.InitiateStartup` runs (`OnTurretStartup`). |
| `OnTurretTarget` | `AutoTurret.SetTarget` | `BaseCombatEntity targ` | `object` (non-null overrides/cancels) | `@0` | Intercepts/can cancel `AutoTurret.SetTarget` runs (`OnTurretTarget`). |
| `OnTurretToggle` | `AutoTurret.SetIsOnline` | `Boolean online` | `object` (non-null overrides/cancels) | `@19` | Intercepts/can cancel `AutoTurret.SetIsOnline` runs (`OnTurretToggle`). |

### Vehicle (98)

| Hook | Target | Parameters | Return / Behavior | Injection | Description |
| :--- | :--- | :--- | :--- | :--- | :--- |
| `CanBradleyApcTarget` | `BradleyAPC.VisibilityTest` | `BaseEntity ent` | `object` (non-null overrides/cancels) | `@107` | Intercepts/can cancel `BradleyAPC.VisibilityTest` runs (`CanBradleyApcTarget`). |
| `CanDestroyLock` | `ModularCar.PlayerCanDestroyLock` | `BasePlayer player, BaseVehicleModule viaModule` | `object` (non-null overrides/cancels) | `@0` | Intercepts/can cancel `ModularCar.PlayerCanDestroyLock` runs (`CanDestroyLock`). |
| `CanHelicopterDropCrate` | `CH47HelicopterAIController.CanDropCrate` | `*(none)*` | `object` (non-null overrides/cancels) | `@0` | Intercepts/can cancel `CH47HelicopterAIController.CanDropCrate` runs (`CanHelicopterDropCrate`). |
| `CanHelicopterStrafe` | `PatrolHelicopterAI.CanStrafe` | `*(none)*` | `object` (non-null overrides/cancels) | `@0` | Intercepts/can cancel `PatrolHelicopterAI.CanStrafe` runs (`CanHelicopterStrafe`). |
| `CanHelicopterStrafeTarget` | `PatrolHelicopterAI.ValidRocketTarget` | `BasePlayer ply` | `object` (non-null overrides/cancels) | `@0` | Intercepts/can cancel `PatrolHelicopterAI.ValidRocketTarget` runs (`CanHelicopterStrafeTarget`). |
| `CanHelicopterTarget` | `PatrolHelicopterAI.PlayerVisible` | `BasePlayer ply` | `object` (non-null overrides/cancels) | `@0` | Intercepts/can cancel `PatrolHelicopterAI.PlayerVisible` runs (`CanHelicopterTarget`). |
| `CanHelicopterUseNapalm` | `PatrolHelicopterAI.CanUseNapalm` | `*(none)*` | `object` (non-null overrides/cancels) | `@0` | Intercepts/can cancel `PatrolHelicopterAI.CanUseNapalm` runs (`CanHelicopterUseNapalm`). |
| `CanLock` | `ModularCarCodeLock.HasLockPermission` | `UInt64 steamId` | `object` (non-null overrides/cancels) | `@8` | Intercepts/can cancel `ModularCarCodeLock.HasLockPermission` runs (`CanLock`). |
| `CanTrainCarCouple` | `TrainCoupling.TryCouple` | `TrainCoupling theirCoupling, Boolean reflect` | `object` (non-null overrides/cancels) | `@16` | Intercepts/can cancel `TrainCoupling.TryCouple` runs (`CanTrainCarCouple`). |
| `CanUseHelicopter` | `CH47HelicopterAIController.AttemptMount` | `BasePlayer player, Boolean doMountChecks` | `object` (non-null overrides/cancels) | `@0` | Intercepts/can cancel `CH47HelicopterAIController.AttemptMount` runs (`CanUseHelicopter`). |
| `OnBaseSubmarineAntiHackVelocity` | `BaseSubmarine.AntiHackVelocity` | `*(none)*` | `Single` (void hook) | `@0` | Notifies when `BaseSubmarine.AntiHackVelocity` runs (`OnBaseSubmarineAntiHackVelocity`). |
| `OnBaseSubmarineDoServerDestroy` | `BaseSubmarine.DoServerDestroy` | `*(none)*` | `Void` (void hook) | `@0` | Notifies when `BaseSubmarine.DoServerDestroy` runs (`OnBaseSubmarineDoServerDestroy`). |
| `OnBaseSubmarineOnChildAdded` | `BaseSubmarine.OnChildAdded` | `BaseEntity child` | `Void` (void hook) | `@0` | Notifies when `BaseSubmarine.OnChildAdded` runs (`OnBaseSubmarineOnChildAdded`). |
| `OnBaseSubmarineOnCollisionEnter` | `BaseSubmarine.OnCollisionEnter` | `Collision collision` | `Void` (void hook) | `@0` | Notifies when `BaseSubmarine.OnCollisionEnter` runs (`OnBaseSubmarineOnCollisionEnter`). |
| `OnBaseSubmarineServerFlagsChanged` | `BaseSubmarine.ServerFlagsChanged` | `Flags old, Flags next` | `Void` (void hook) | `@0` | Notifies when `BaseSubmarine.ServerFlagsChanged` runs (`OnBaseSubmarineServerFlagsChanged`). |
| `OnBoatPathGenerate` | `BaseBoat.GenerateOceanPatrolPath` | `Single minDistanceFromShore, Single minWaterDepth` | `object` (non-null overrides/cancels) | `@0` | Intercepts/can cancel `BaseBoat.GenerateOceanPatrolPath` runs (`OnBoatPathGenerate`). |
| `OnBradleyApcHunt` | `BradleyAPC.UpdateMovement_Hunt` | `*(none)*` | `object` (non-null overrides/cancels) | `@0` | Intercepts/can cancel `BradleyAPC.UpdateMovement_Hunt` runs (`OnBradleyApcHunt`). |
| `OnBradleyApcInitialize` | `BradleyAPC.Initialize` | `*(none)*` | `object` (non-null overrides/cancels) | `@0` | Intercepts/can cancel `BradleyAPC.Initialize` runs (`OnBradleyApcInitialize`). |
| `OnBradleyApcPatrol` | `BradleyAPC.UpdateMovement_Patrol` | `*(none)*` | `object` (non-null overrides/cancels) | `@21` | Intercepts/can cancel `BradleyAPC.UpdateMovement_Patrol` runs (`OnBradleyApcPatrol`). |
| `OnBradleyApcThink` | `BradleyAPC.DoSimpleAI` | `*(none)*` | `object` (non-null overrides/cancels) | `@19` | Intercepts/can cancel `BradleyAPC.DoSimpleAI` runs (`OnBradleyApcThink`). |
| `OnCatapultFire` | `Catapult.Fire` | `BasePlayer shooter, Single force` | `object` (non-null overrides/cancels) | `@23` | Intercepts/can cancel `Catapult.Fire` runs (`OnCatapultFire`). |
| `OnCodeChange` | `ModularCarGarage.RPC_RequestNewCode` | `RPCMessage msg` | `object` (non-null overrides/cancels) | `@24` | Intercepts/can cancel `ModularCarGarage.RPC_RequestNewCode` runs (`OnCodeChange`). |
| `OnCupboardAuthorize` | `VehiclePrivilege.AddSelfAuthorize` | `RPCMessage rpc` | `object` (non-null overrides/cancels) | `@11` | Intercepts/can cancel `VehiclePrivilege.AddSelfAuthorize` runs (`OnCupboardAuthorize`). |
| `OnCupboardClearList` | `VehiclePrivilege.ClearList` | `RPCMessage rpc` | `object` (non-null overrides/cancels) | `@11` | Intercepts/can cancel `VehiclePrivilege.ClearList` runs (`OnCupboardClearList`). |
| `OnCupboardDeauthorize` | `VehiclePrivilege.RemoveSelfAuthorize` | `RPCMessage rpc` | `object` (non-null overrides/cancels) | `@11` | Intercepts/can cancel `VehiclePrivilege.RemoveSelfAuthorize` runs (`OnCupboardDeauthorize`). |
| `OnEngineLoadoutRefresh` | `Rust.Modular.EngineStorage.RefreshLoadoutData` | `*(none)*` | `object` (non-null overrides/cancels) | `@0` | Intercepts/can cancel `Rust.Modular.EngineStorage.RefreshLoadoutData` runs (`OnEngineLoadoutRefresh`). |
| `OnEngineStart` | `MotorRowboat.EngineToggle` | `Boolean wantsOn` | `Void` (void hook) | `@6` | Notifies when `MotorRowboat.EngineToggle` runs (`OnEngineStart`). |
| `OnEngineStart` | `VehicleEngineController`1.TryStartEngine` | `BasePlayer player` | `Void` (void hook) | `@26` | Notifies when `VehicleEngineController`1.TryStartEngine` runs (`OnEngineStart`). |
| `OnEngineStarted` | `VehicleEngineController`1.TryStartEngine` | `BasePlayer player` | `Void` (void hook) | `@65` | Notifies when `VehicleEngineController`1.TryStartEngine` runs (`OnEngineStarted`). |
| `OnEngineStarted` | `MotorRowboat.EngineToggle` | `Boolean wantsOn` | `Void` (void hook) | `@33` | Notifies when `MotorRowboat.EngineToggle` runs (`OnEngineStarted`). |
| `OnEngineStartFinished` | `VehicleEngineController`1.FinishStartingEngine` | `*(none)*` | `Void` (void hook) | `@36` | Notifies when `VehicleEngineController`1.FinishStartingEngine` runs (`OnEngineStartFinished`). |
| `OnEngineStatsRefresh` | `VehicleModuleEngine.RefreshPerformanceStats` | `EngineStorage engineStorage` | `object` (non-null overrides/cancels) | `@0` | Intercepts/can cancel `VehicleModuleEngine.RefreshPerformanceStats` runs (`OnEngineStatsRefresh`). |
| `OnEngineStatsRefreshed` | `VehicleModuleEngine.RefreshPerformanceStats` | `EngineStorage engineStorage` | `Void` (void hook) | `@58` | Notifies when `VehicleModuleEngine.RefreshPerformanceStats` runs (`OnEngineStatsRefreshed`). |
| `OnEngineStop` | `VehicleEngineController`1.StopEngine` | `*(none)*` | `Void` (void hook) | `@8` | Notifies when `VehicleEngineController`1.StopEngine` runs (`OnEngineStop`). |
| `OnEngineStopped` | `VehicleEngineController`1.StopEngine` | `*(none)*` | `Void` (void hook) | `@39` | Notifies when `VehicleEngineController`1.StopEngine` runs (`OnEngineStopped`). |
| `OnHelicopterAttack` | `CH47HelicopterAIController.OnAttacked` | `HitInfo info` | `object` (non-null overrides/cancels) | `@0` | Intercepts/can cancel `CH47HelicopterAIController.OnAttacked` runs (`OnHelicopterAttack`). |
| `OnHelicopterDropCrate` | `CH47HelicopterAIController.DropCrate` | `*(none)*` | `Void` (void hook) | `@32` | Notifies when `CH47HelicopterAIController.DropCrate` runs (`OnHelicopterDropCrate`). |
| `OnHelicopterDropDoorOpen` | `CH47HelicopterAIController.SetDropDoorOpen` | `Boolean open` | `object` (non-null overrides/cancels) | `@0` | Intercepts/can cancel `CH47HelicopterAIController.SetDropDoorOpen` runs (`OnHelicopterDropDoorOpen`). |
| `OnHelicopterOutOfCrates` | `CH47HelicopterAIController.OutOfCrates` | `*(none)*` | `object` (non-null overrides/cancels) | `@0` | Intercepts/can cancel `CH47HelicopterAIController.OutOfCrates` runs (`OnHelicopterOutOfCrates`). |
| `OnHelicopterRetire` | `PatrolHelicopterAI.Retire` | `*(none)*` | `object` (non-null overrides/cancels) | `@4` | Intercepts/can cancel `PatrolHelicopterAI.Retire` runs (`OnHelicopterRetire`). |
| `OnHelicopterStrafeEnter` | `PatrolHelicopterAI.StartStrafe` | `BasePlayer strafeTarget, Boolean shouldUseNapalm` | `object` (non-null overrides/cancels) | `@0` | Intercepts/can cancel `PatrolHelicopterAI.StartStrafe` runs (`OnHelicopterStrafeEnter`). |
| `OnHelicopterTarget` | `HelicopterTurret.SetTarget` | `BaseCombatEntity newTarget` | `object` (non-null overrides/cancels) | `@0` | Intercepts/can cancel `HelicopterTurret.SetTarget` runs (`OnHelicopterTarget`). |
| `OnHotAirBalloonCanModifyEquipment` | `HotAirBalloon.CanModifyEquipment` | `*(none)*` | `Boolean` (void hook) | `@0` | Notifies when `HotAirBalloon.CanModifyEquipment` runs (`OnHotAirBalloonCanModifyEquipment`). |
| `OnHotAirBalloonDelayNextUpgrade` | `HotAirBalloon.DelayNextUpgrade` | `Single delay` | `Void` (void hook) | `@0` | Notifies when `HotAirBalloon.DelayNextUpgrade` runs (`OnHotAirBalloonDelayNextUpgrade`). |
| `OnHotAirBalloonGetEquipmentCount` | `HotAirBalloon.GetEquipmentCount` | `ItemModHABEquipment item` | `Int32` (void hook) | `@0` | Notifies when `HotAirBalloon.GetEquipmentCount` runs (`OnHotAirBalloonGetEquipmentCount`). |
| `OnHotAirBalloonInitShared` | `HotAirBalloon.InitShared` | `*(none)*` | `Void` (void hook) | `@0` | Notifies when `HotAirBalloon.InitShared` runs (`OnHotAirBalloonInitShared`). |
| `OnHotAirBalloonRemoveItemsOfType` | `HotAirBalloon.RemoveItemsOfType` | `ItemModHABEquipment item` | `Void` (void hook) | `@0` | Notifies when `HotAirBalloon.RemoveItemsOfType` runs (`OnHotAirBalloonRemoveItemsOfType`). |
| `OnLockRemove` | `ModularCarGarage.RPC_RequestRemoveLock` | `RPCMessage msg` | `object` (non-null overrides/cancels) | `@10` | Intercepts/can cancel `ModularCarGarage.RPC_RequestRemoveLock` runs (`OnLockRemove`). |
| `OnMlrsFire` | `MLRS.Fire` | `BasePlayer owner` | `object` (non-null overrides/cancels) | `@33` | Intercepts/can cancel `MLRS.Fire` runs (`OnMlrsFire`). |
| `OnMlrsFired` | `MLRS.Fire` | `BasePlayer owner` | `Void` (void hook) | `@81` | Notifies when `MLRS.Fire` runs (`OnMlrsFired`). |
| `OnMlrsFiringEnded` | `MLRS.EndFiring` | `*(none)*` | `Void` (void hook) | `@41` | Notifies when `MLRS.EndFiring` runs (`OnMlrsFiringEnded`). |
| `OnMlrsRocketFired` | `MLRS.FireNextRocket` | `*(none)*` | `Void` (void hook) | `@118` | Notifies when `MLRS.FireNextRocket` runs (`OnMlrsRocketFired`). |
| `OnMlrsTarget` | `MLRS.SetUserTargetHitPos` | `Vector3 worldPos` | `object` (non-null overrides/cancels) | `@38` | Intercepts/can cancel `MLRS.SetUserTargetHitPos` runs (`OnMlrsTarget`). |
| `OnMlrsTargetSet` | `MLRS.SetUserTargetHitPos` | `Vector3 worldPos` | `Void` (void hook) | `@124` | Notifies when `MLRS.SetUserTargetHitPos` runs (`OnMlrsTargetSet`). |
| `OnModularCarDoServerDestroy` | `ModularCar.DoServerDestroy` | `*(none)*` | `Void` (void hook) | `@0` | Notifies when `ModularCar.DoServerDestroy` runs (`OnModularCarDoServerDestroy`). |
| `OnModularCarGetHandbrakeInput` | `ModularCar.GetHandbrakeInput` | `*(none)*` | `Boolean` (void hook) | `@0` | Notifies when `ModularCar.GetHandbrakeInput` runs (`OnModularCarGetHandbrakeInput`). |
| `OnModularCarGetSteerInput` | `ModularCar.GetSteerInput` | `*(none)*` | `Single` (void hook) | `@0` | Notifies when `ModularCar.GetSteerInput` runs (`OnModularCarGetSteerInput`). |
| `OnModularCarGetSteerMaxMult` | `ModularCar.GetSteerMaxMult` | `Single speed` | `Single` (void hook) | `@0` | Notifies when `ModularCar.GetSteerMaxMult` runs (`OnModularCarGetSteerMaxMult`). |
| `OnModularCarGetSteerSpeedMod` | `ModularCar.GetSteerSpeedMod` | `Single speed` | `Boolean` (void hook) | `@0` | Notifies when `ModularCar.GetSteerSpeedMod` runs (`OnModularCarGetSteerSpeedMod`). |
| `OnMotorRowboatDoServerDestroy` | `MotorRowboat.DoServerDestroy` | `*(none)*` | `Void` (void hook) | `@0` | Notifies when `MotorRowboat.DoServerDestroy` runs (`OnMotorRowboatDoServerDestroy`). |
| `OnMotorRowboatGetFuelSystem` | `MotorRowboat.GetFuelSystem` | `*(none)*` | `IFuelSystem` (void hook) | `@0` | Notifies when `MotorRowboat.GetFuelSystem` runs (`OnMotorRowboatGetFuelSystem`). |
| `OnMotorRowboatInitShared` | `MotorRowboat.InitShared` | `*(none)*` | `Void` (void hook) | `@0` | Notifies when `MotorRowboat.InitShared` runs (`OnMotorRowboatInitShared`). |
| `OnMotorRowboatOnChildAdded` | `MotorRowboat.OnChildAdded` | `BaseEntity child` | `Void` (void hook) | `@0` | Notifies when `MotorRowboat.OnChildAdded` runs (`OnMotorRowboatOnChildAdded`). |
| `OnMotorRowboatStartingFuelUnits` | `MotorRowboat.StartingFuelUnits` | `*(none)*` | `Int32` (void hook) | `@0` | Notifies when `MotorRowboat.StartingFuelUnits` runs (`OnMotorRowboatStartingFuelUnits`). |
| `OnRHIBDriverInput` | `RHIB.DriverInput` | `InputState inputState, BasePlayer player` | `Void` (void hook) | `@0` | Notifies when `RHIB.DriverInput` runs (`OnRHIBDriverInput`). |
| `OnRHIBEngineOn` | `RHIB.EngineOn` | `*(none)*` | `Boolean` (void hook) | `@0` | Notifies when `RHIB.EngineOn` runs (`OnRHIBEngineOn`). |
| `OnRHIBLightToggle` | `RHIB.LightToggle` | `BasePlayer player` | `Void` (void hook) | `@0` | Notifies when `RHIB.LightToggle` runs (`OnRHIBLightToggle`). |
| `OnRHIBServer_Release` | `RHIB.Server_Release` | `RPCMessage msg` | `Void` (void hook) | `@0` | Notifies when `RHIB.Server_Release` runs (`OnRHIBServer_Release`). |
| `OnRHIBVehicleFixedUpdate` | `RHIB.VehicleFixedUpdate` | `*(none)*` | `Void` (void hook) | `@0` | Notifies when `RHIB.VehicleFixedUpdate` runs (`OnRHIBVehicleFixedUpdate`). |
| `OnScrapTransportHelicopterDelayedNetworking` | `ScrapTransportHelicopter.DelayedNetworking` | `*(none)*` | `Void` (void hook) | `@0` | Notifies when `ScrapTransportHelicopter.DelayedNetworking` runs (`OnScrapTransportHelicopterDelayedNetworking`). |
| `OnScrapTransportHelicopterGetDamageMultiplier` | `ScrapTransportHelicopter.GetDamageMultiplier` | `BaseEntity ent` | `Single` (void hook) | `@0` | Notifies when `ScrapTransportHelicopter.GetDamageMultiplier` runs (`OnScrapTransportHelicopterGetDamageMultiplier`). |
| `OnScrapTransportHelicopterOnFlagsChanged` | `ScrapTransportHelicopter.OnFlagsChanged` | `Flags old, Flags next` | `Void` (void hook) | `@0` | Notifies when `ScrapTransportHelicopter.OnFlagsChanged` runs (`OnScrapTransportHelicopterOnFlagsChanged`). |
| `OnScrapTransportHelicopterOnHealthChanged` | `ScrapTransportHelicopter.OnHealthChanged` | `Single oldvalue, Single newvalue` | `Void` (void hook) | `@0` | Notifies when `ScrapTransportHelicopter.OnHealthChanged` runs (`OnScrapTransportHelicopterOnHealthChanged`). |
| `OnScrapTransportHelicopterOnHurtTriggerOccupant` | `ScrapTransportHelicopter.OnHurtTriggerOccupant` | `BaseEntity hurtEntity, DamageType damageType, Single damageTotal` | `Void` (void hook) | `@0` | Notifies when `ScrapTransportHelicopter.OnHurtTriggerOccupant` runs (`OnScrapTransportHelicopterOnHurtTriggerOccupant`). |
| `OnTrainCarUncouple` | `TrainCar.RPC_WantsUncouple` | `RPCMessage msg` | `object` (non-null overrides/cancels) | `@19` | Intercepts/can cancel `TrainCar.RPC_WantsUncouple` runs (`OnTrainCarUncouple`). |
| `OnTrainEngineGetFuelSystem` | `TrainEngine.GetFuelSystem` | `*(none)*` | `IFuelSystem` (void hook) | `@0` | Notifies when `TrainEngine.GetFuelSystem` runs (`OnTrainEngineGetFuelSystem`). |
| `OnTrainEngineLightToggle` | `TrainEngine.LightToggle` | `BasePlayer player` | `Void` (void hook) | `@0` | Notifies when `TrainEngine.LightToggle` runs (`OnTrainEngineLightToggle`). |
| `OnTrainEngineOnAttacked` | `TrainEngine.OnAttacked` | `HitInfo info` | `Void` (void hook) | `@0` | Notifies when `TrainEngine.OnAttacked` runs (`OnTrainEngineOnAttacked`). |
| `OnTrainEngineOnChildAdded` | `TrainEngine.OnChildAdded` | `BaseEntity child` | `Void` (void hook) | `@0` | Notifies when `TrainEngine.OnChildAdded` runs (`OnTrainEngineOnChildAdded`). |
| `OnTrainEngineVehicleFixedUpdate` | `TrainEngine.VehicleFixedUpdate` | `*(none)*` | `Void` (void hook) | `@0` | Notifies when `TrainEngine.VehicleFixedUpdate` runs (`OnTrainEngineVehicleFixedUpdate`). |
| `OnTugboatAntiHackVelocity` | `Tugboat.AntiHackVelocity` | `*(none)*` | `Single` (void hook) | `@0` | Notifies when `Tugboat.AntiHackVelocity` runs (`OnTugboatAntiHackVelocity`). |
| `OnTugboatBoatDecay` | `Tugboat.BoatDecay` | `*(none)*` | `Void` (void hook) | `@0` | Notifies when `Tugboat.BoatDecay` runs (`OnTugboatBoatDecay`). |
| `OnTugboatLightToggle` | `Tugboat.LightToggle` | `BasePlayer player` | `Void` (void hook) | `@0` | Notifies when `Tugboat.LightToggle` runs (`OnTugboatLightToggle`). |
| `OnTugboatStartingFuelUnits` | `Tugboat.StartingFuelUnits` | `*(none)*` | `Int32` (void hook) | `@0` | Notifies when `Tugboat.StartingFuelUnits` runs (`OnTugboatStartingFuelUnits`). |
| `OnTugboatVehicleFixedUpdate` | `Tugboat.VehicleFixedUpdate` | `*(none)*` | `Void` (void hook) | `@0` | Notifies when `Tugboat.VehicleFixedUpdate` runs (`OnTugboatVehicleFixedUpdate`). |
| `OnVehicleHornPressed` | `VehicleModuleSeating.PlayerServerInput` | `InputState inputState, BasePlayer player` | `Void` (void hook) | `@38` | Notifies when `VehicleModuleSeating.PlayerServerInput` runs (`OnVehicleHornPressed`). |
| `OnVehicleLockableCheck` | `ModularCarCodeLock.CanHaveALock` | `*(none)*` | `object` (non-null overrides/cancels) | `@0` | Intercepts/can cancel `ModularCarCodeLock.CanHaveALock` runs (`OnVehicleLockableCheck`). |
| `OnVehicleLockRequest` | `ModularCarGarage.RPC_RequestAddLock` | `RPCMessage msg` | `object` (non-null overrides/cancels) | `@24` | Intercepts/can cancel `ModularCarGarage.RPC_RequestAddLock` runs (`OnVehicleLockRequest`). |
| `OnVehicleModuleDeselected` | `ModularCarGarage.RPC_DeselectedLootItem` | `RPCMessage msg` | `Void` (void hook) | `@26` | Notifies when `ModularCarGarage.RPC_DeselectedLootItem` runs (`OnVehicleModuleDeselected`). |
| `OnVehicleModuleMove` | `BaseModularVehicle.CanMoveFrom` | `BasePlayer player, Item item` | `object` (non-null overrides/cancels) | `@17` | Intercepts/can cancel `BaseModularVehicle.CanMoveFrom` runs (`OnVehicleModuleMove`). |
| `OnVehicleModulesAssign` | `ModularCar.SpawnPreassignedModules` | `*(none)*` | `object` (non-null overrides/cancels) | `@23` | Intercepts/can cancel `ModularCar.SpawnPreassignedModules` runs (`OnVehicleModulesAssign`). |
| `OnVehicleModulesAssigned` | `ModularCar.SpawnPreassignedModules` | `*(none)*` | `Void` (void hook) | `@92` | Notifies when `ModularCar.SpawnPreassignedModules` runs (`OnVehicleModulesAssigned`). |
| `OnVehicleModuleSelect` | `ModularCarGarage.RPC_SelectedLootItem` | `RPCMessage msg` | `object` (non-null overrides/cancels) | `@35` | Intercepts/can cancel `ModularCarGarage.RPC_SelectedLootItem` runs (`OnVehicleModuleSelect`). |
| `OnVehicleModuleSelected` | `ModularCarGarage.RPC_SelectedLootItem` | `RPCMessage msg` | `Void` (void hook) | `@99` | Notifies when `ModularCarGarage.RPC_SelectedLootItem` runs (`OnVehicleModuleSelected`). |
| `OnVehicleModuleSelectedFix` | `ModularCarGarage.RPC_SelectedLootItem` | `RPCMessage msg` | `Void` (void hook) | `@34` | Notifies when `ModularCarGarage.RPC_SelectedLootItem` runs (`OnVehicleModuleSelectedFix`). |
| `OnVehicleNewLockRequest` | `ModularCarGarage.RPC_RequestNewCode` | `RPCMessage msg` | `object` (non-null overrides/cancels) | `@24` | Intercepts/can cancel `ModularCarGarage.RPC_RequestNewCode` runs (`OnVehicleNewLockRequest`). |
| `OnVehiclePush` | `BaseVehicle.RPC_WantsPush` | `RPCMessage msg` | `object` (non-null overrides/cancels) | `@31` | Intercepts/can cancel `BaseVehicle.RPC_WantsPush` runs (`OnVehiclePush`). |
| `OnVehicleRemoveLockRequest` | `ModularCarGarage.RPC_RequestRemoveLock` | `RPCMessage msg` | `object` (non-null overrides/cancels) | `@10` | Intercepts/can cancel `ModularCarGarage.RPC_RequestRemoveLock` runs (`OnVehicleRemoveLockRequest`). |

### Vending (24)

| Hook | Target | Parameters | Return / Behavior | Injection | Description |
| :--- | :--- | :--- | :--- | :--- | :--- |
| `CanAccessVendingMachine` | `MarketTerminal.<GetDeliveryEligibleVendingMachines>g__IsEligible|27_0` | `VendingMachine vendingMachine, Vector3 offset, Int32 n` | `object` (non-null overrides/cancels) | `@0` | Intercepts/can cancel `MarketTerminal.<GetDeliveryEligibleVendingMachines>g__IsEligible|27_0` runs (`CanAccessVendingMachine`). |
| `CanAdministerVending` | `VendingMachine.CanPlayerAdmin` | `BasePlayer player` | `object` (non-null overrides/cancels) | `@0` | Intercepts/can cancel `VendingMachine.CanPlayerAdmin` runs (`CanAdministerVending`). |
| `CanAdministerVending` | `NPCVendingMachine.CanPlayerAdmin` | `BasePlayer player` | `object` (non-null overrides/cancels) | `@0` | Intercepts/can cancel `NPCVendingMachine.CanPlayerAdmin` runs (`CanAdministerVending`). |
| `CanPurchaseItem` | `VendingMachine.DoTransaction` | `BasePlayer buyer, Int32 sellOrderId, Int32 numberOfTransactions, ItemContainer targetContainer, Action`2 onCurrencyRemoved, Action`2 onItemPurchased, MarketTerminal droneMarketTerminal` | `object` (non-null overrides/cancels) | `@327` | Intercepts/can cancel `VendingMachine.DoTransaction` runs (`CanPurchaseItem`). |
| `CanUseVending` | `VendingMachine.CanOpenLootPanel` | `BasePlayer player, String panelName` | `object` (non-null overrides/cancels) | `@0` | Intercepts/can cancel `VendingMachine.CanOpenLootPanel` runs (`CanUseVending`). |
| `CanVendingAcceptItem` | `VendingMachine.CanAcceptItem` | `BasePlayer player, Item item, Int32 targetSlot` | `object` (non-null overrides/cancels) | `@0` | Intercepts/can cancel `VendingMachine.CanAcceptItem` runs (`CanVendingAcceptItem`). |
| `OnAddVendingOffer` | `VendingMachine.AddSellOrder` | `Int32 itemToSellID, Int32 itemToSellAmount, Int32 currencyToUseID, Int32 currencyAmount, Byte bpState, UInt64 sellSkinId, UInt64 costSkinId` | `Void` (void hook) | `@69` | Notifies when `VendingMachine.AddSellOrder` runs (`OnAddVendingOffer`). |
| `OnBuyVendingItem` | `VendingMachine.BuyItem` | `RPCMessage rpc` | `object` (non-null overrides/cancels) | `@25` | Intercepts/can cancel `VendingMachine.BuyItem` runs (`OnBuyVendingItem`). |
| `OnDeleteVendingOffer` | `VendingMachine.RPC_DeleteSellOrder` | `RPCMessage msg` | `Void` (void hook) | `@12` | Notifies when `VendingMachine.RPC_DeleteSellOrder` runs (`OnDeleteVendingOffer`). |
| `OnGiveSoldItem` | `VendingMachine.GiveSoldItem` | `Item soldItem, BasePlayer buyer` | `object` (non-null overrides/cancels) | `@0` | Intercepts/can cancel `VendingMachine.GiveSoldItem` runs (`OnGiveSoldItem`). |
| `OnOpenVendingAdmin` | `VendingMachine.RPC_OpenAdmin` | `RPCMessage msg` | `Void` (void hook) | `@17` | Notifies when `VendingMachine.RPC_OpenAdmin` runs (`OnOpenVendingAdmin`). |
| `OnRefreshVendingStock` | `VendingMachine.RefreshSellOrderStockLevel` | `ItemDefinition itemDef` | `Void` (void hook) | `@62` | Notifies when `VendingMachine.RefreshSellOrderStockLevel` runs (`OnRefreshVendingStock`). |
| `OnRotateVendingMachine` | `VendingMachine.RPC_RotateVM` | `RPCMessage msg` | `object` (non-null overrides/cancels) | `@0` | Intercepts/can cancel `VendingMachine.RPC_RotateVM` runs (`OnRotateVendingMachine`). |
| `OnTakeCurrencyItem` | `VendingMachine.TakeCurrencyItem` | `Item takenCurrencyItem` | `object` (non-null overrides/cancels) | `@0` | Intercepts/can cancel `VendingMachine.TakeCurrencyItem` runs (`OnTakeCurrencyItem`). |
| `OnTakeCurrencyItem` | `NPCVendingMachine.TakeCurrencyItem` | `Item takenCurrencyItem` | `object` (non-null overrides/cancels) | `@0` | Intercepts/can cancel `NPCVendingMachine.TakeCurrencyItem` runs (`OnTakeCurrencyItem`). |
| `OnToggleVendingBroadcast` | `VendingMachine.RPC_Broadcast` | `RPCMessage msg` | `Void` (void hook) | `@25` | Notifies when `VendingMachine.RPC_Broadcast` runs (`OnToggleVendingBroadcast`). |
| `OnVendingShopOpen` | `VendingMachine.RPC_OpenShop` | `RPCMessage msg` | `object` (non-null overrides/cancels) | `@6` | Intercepts/can cancel `VendingMachine.RPC_OpenShop` runs (`OnVendingShopOpen`). |
| `OnVendingShopOpen` | `NPCTalking.OnConversationAction` | `BasePlayer player, String action` | `object` (non-null overrides/cancels) | `@23` | Intercepts/can cancel `NPCTalking.OnConversationAction` runs (`OnVendingShopOpen`). |
| `OnVendingShopOpen` | `TravellingVendor.SV_OpenMenu` | `RPCMessage msg` | `object` (non-null overrides/cancels) | `@9` | Intercepts/can cancel `TravellingVendor.SV_OpenMenu` runs (`OnVendingShopOpen`). |
| `OnVendingShopOpened` | `VendingMachine.RPC_OpenShop` | `RPCMessage msg` | `Void` (void hook) | `@20` | Notifies when `VendingMachine.RPC_OpenShop` runs (`OnVendingShopOpened`). |
| `OnVendingShopOpened` | `NPCTalking.OnConversationAction` | `BasePlayer player, String action` | `Void` (void hook) | `@36` | Notifies when `NPCTalking.OnConversationAction` runs (`OnVendingShopOpened`). |
| `OnVendingShopOpened` | `TravellingVendor.SV_OpenMenu` | `RPCMessage msg` | `Void` (void hook) | `@26` | Notifies when `TravellingVendor.SV_OpenMenu` runs (`OnVendingShopOpened`). |
| `OnVendingShopRename` | `VendingMachine.RPC_UpdateShopName` | `RPCMessage msg` | `object` (non-null overrides/cancels) | `@13` | Intercepts/can cancel `VendingMachine.RPC_UpdateShopName` runs (`OnVendingShopRename`). |
| `OnVendingTransaction` | `VendingMachine.DoTransaction` | `BasePlayer buyer, Int32 sellOrderId, Int32 numberOfTransactions, ItemContainer targetContainer, Action`2 onCurrencyRemoved, Action`2 onItemPurchased, MarketTerminal droneMarketTerminal` | `object` (non-null overrides/cancels) | `@24` | Intercepts/can cancel `VendingMachine.DoTransaction` runs (`OnVendingTransaction`). |

### Weapon (29)

| Hook | Target | Parameters | Return / Behavior | Injection | Description |
| :--- | :--- | :--- | :--- | :--- | :--- |
| `CanBeHomingTargeted` | `BaseHelicopter.IsValidHomingTarget` | `*(none)*` | `object` (non-null overrides/cancels) | `@0` | Intercepts/can cancel `BaseHelicopter.IsValidHomingTarget` runs (`CanBeHomingTargeted`). |
| `CanBeHomingTargeted` | `CH47Helicopter.IsValidHomingTarget` | `*(none)*` | `object` (non-null overrides/cancels) | `@0` | Intercepts/can cancel `CH47Helicopter.IsValidHomingTarget` runs (`CanBeHomingTargeted`). |
| `CanBeHomingTargeted` | `PlayerHelicopter.IsValidHomingTarget` | `*(none)*` | `object` (non-null overrides/cancels) | `@0` | Intercepts/can cancel `PlayerHelicopter.IsValidHomingTarget` runs (`CanBeHomingTargeted`). |
| `CanBeHomingTargeted` | `PatrolHelicopter.IsValidHomingTarget` | `*(none)*` | `object` (non-null overrides/cancels) | `@0` | Intercepts/can cancel `PatrolHelicopter.IsValidHomingTarget` runs (`CanBeHomingTargeted`). |
| `CanBeHomingTargeted` | `HeliPilotFlare.IsValidHomingTarget` | `*(none)*` | `object` (non-null overrides/cancels) | `@0` | Intercepts/can cancel `HeliPilotFlare.IsValidHomingTarget` runs (`CanBeHomingTargeted`). |
| `CanCreateWorldProjectile` | `BasePlayer.CreateWorldProjectile` | `HitInfo info, ItemDefinition itemDef, ItemModProjectile itemMod, Projectile projectilePrefab, Item recycleItem` | `object` (non-null overrides/cancels) | `@0` | Intercepts/can cancel `BasePlayer.CreateWorldProjectile` runs (`CanCreateWorldProjectile`). |
| `CanFireLiquidWeapon` | `LiquidWeapon.CanFire` | `BasePlayer player` | `object` (non-null overrides/cancels) | `@0` | Intercepts/can cancel `LiquidWeapon.CanFire` runs (`CanFireLiquidWeapon`). |
| `OnAmmoSwitch` | `BaseProjectile.SwitchAmmoTo` | `RPCMessage msg` | `object` (non-null overrides/cancels) | `@38` | Intercepts/can cancel `BaseProjectile.SwitchAmmoTo` runs (`OnAmmoSwitch`). |
| `OnAmmoUnload` | `BaseProjectile.UnloadAmmo` | `Item item, BasePlayer player` | `object` (non-null overrides/cancels) | `@8` | Intercepts/can cancel `BaseProjectile.UnloadAmmo` runs (`OnAmmoUnload`). |
| `OnExplosiveDropped` | `ThrownWeapon.DoDrop` | `RPCMessage msg` | `Void` (void hook) | `@138` | Notifies when `ThrownWeapon.DoDrop` runs (`OnExplosiveDropped`). |
| `OnExplosiveDud` | `DudTimedExplosive.Explode` | `*(none)*` | `Void` (void hook) | `@18` | Notifies when `DudTimedExplosive.Explode` runs (`OnExplosiveDud`). |
| `OnExplosiveFuseSet` | `TimedExplosive.SetFuse` | `Single fuseLength` | `object` (non-null overrides/cancels) | `@3` | Intercepts/can cancel `TimedExplosive.SetFuse` runs (`OnExplosiveFuseSet`). |
| `OnExplosiveThrown` | `ThrownWeapon.DoThrow` | `RPCMessage msg` | `Void` (void hook) | `@55` | Notifies when `ThrownWeapon.DoThrow` runs (`OnExplosiveThrown`). |
| `OnFireBallDamage` | `FireBall.DoRadialDamage` | `*(none)*` | `Void` (void hook) | `@138` | Notifies when `FireBall.DoRadialDamage` runs (`OnFireBallDamage`). |
| `OnFireBallSpread` | `FireBall.TryToSpread` | `*(none)*` | `Void` (void hook) | `@62` | Notifies when `FireBall.TryToSpread` runs (`OnFireBallSpread`). |
| `OnFlameExplosion` | `FlameExplosive.FlameExplode` | `Vector3 surfaceNormal` | `Void` (void hook) | `@90` | Notifies when `FlameExplosive.FlameExplode` runs (`OnFlameExplosion`). |
| `OnFlameThrowerBurn` | `FlameThrower.FlameTick` | `*(none)*` | `Void` (void hook) | `@240` | Notifies when `FlameThrower.FlameTick` runs (`OnFlameThrowerBurn`). |
| `OnImpactEffectCreate` | `Effect/server.ImpactEffect` | `HitInfo, System.String` | `object` (non-null overrides/cancels) | `@0` | Intercepts/can cancel `Effect/server.ImpactEffect` runs (`OnImpactEffectCreate`). |
| `OnLiquidWeaponFired` | `LiquidWeapon.StartFiring` | `RPCMessage msg` | `Void` (void hook) | `@65` | Notifies when `LiquidWeapon.StartFiring` runs (`OnLiquidWeaponFired`). |
| `OnLiquidWeaponFiringStopped` | `LiquidWeapon.StopFiring` | `*(none)*` | `Void` (void hook) | `@31` | Notifies when `LiquidWeapon.StopFiring` runs (`OnLiquidWeaponFiringStopped`). |
| `OnMagazineReload` | `BaseProjectile.TryReloadMagazine` | `IAmmoContainer ammoSource, Int32 desiredAmount, Boolean shouldUpdateShieldState` | `object` (non-null overrides/cancels) | `@0` | Intercepts/can cancel `BaseProjectile.TryReloadMagazine` runs (`OnMagazineReload`). |
| `OnMeleeThrown` | `BaseMelee.CLProject` | `RPCMessage msg` | `Void` (void hook) | `@330` | Notifies when `BaseMelee.CLProject` runs (`OnMeleeThrown`). |
| `OnProjectileRicochet` | `BasePlayer.OnProjectileRicochet` | `RPCMessage msg` | `object` (non-null overrides/cancels) | `@75` | Intercepts/can cancel `BasePlayer.OnProjectileRicochet` runs (`OnProjectileRicochet`). |
| `OnRocketLaunched` | `BaseLauncher.SV_Launch` | `RPCMessage msg` | `Void` (void hook) | `@236` | Notifies when `BaseLauncher.SV_Launch` runs (`OnRocketLaunched`). |
| `OnTimedExplosiveExplode` | `TimedExplosive.Explode` | `Vector3 explosionFxPos` | `object` (non-null overrides/cancels) | `@127` | Intercepts/can cancel `TimedExplosive.Explode` runs (`OnTimedExplosiveExplode`). |
| `OnWeaponFired` | `BaseProjectile.ProcessCLProject` | `RPCMessage msg, Boolean verified, BaseMountable mount` | `Void` (void hook) | `@146` | Notifies when `BaseProjectile.ProcessCLProject` runs (`OnWeaponFired`). |
| `OnWeaponModChange` | `BaseProjectile.DelayedModsChanged` | `*(none)*` | `object` (non-null overrides/cancels) | `@0` | Intercepts/can cancel `BaseProjectile.DelayedModsChanged` runs (`OnWeaponModChange`). |
| `OnWeaponReload` | `BaseProjectile.ProcessStartReload` | `RPCMessage msg, Boolean verified` | `object` (non-null overrides/cancels) | `@15` | Intercepts/can cancel `BaseProjectile.ProcessStartReload` runs (`OnWeaponReload`). |
| `OnWorldProjectileCreate` | `BasePlayer.CreateWorldProjectile` | `HitInfo info, ItemDefinition itemDef, ItemModProjectile itemMod, Projectile projectilePrefab, Item recycleItem` | `object` (non-null overrides/cancels) | `@23` | Intercepts/can cancel `BasePlayer.CreateWorldProjectile` runs (`OnWorldProjectileCreate`). |

### World (8)

| Hook | Target | Parameters | Return / Behavior | Injection | Description |
| :--- | :--- | :--- | :--- | :--- | :--- |
| `OnTerrainCreate` | `TerrainGenerator.CreateTerrain` | `Int32 heightmapResolution, Int32 alphamapResolution` | `GameObject` (void hook) | `@0` | Notifies when `TerrainGenerator.CreateTerrain` runs (`OnTerrainCreate`). |
| `OnTerrainInitialized` | `TerrainMeta.PostSetupComponents` | `*(none)*` | `Void` (void hook) | `@19` | Notifies when `TerrainMeta.PostSetupComponents` runs (`OnTerrainInitialized`). |
| `OnWorldPrefabSpawned` | `World.SpawnPrefab` | `String category, Prefab prefab, Vector3 position, Quaternion rotation, Vector3 scale` | `Void` (void hook) | `@31` | Notifies when `World.SpawnPrefab` runs (`OnWorldPrefabSpawned`). |
| `OnZiplineMountableAntiHackVelocity` | `ZiplineMountable.AntiHackVelocity` | `*(none)*` | `Single` (void hook) | `@0` | Notifies when `ZiplineMountable.AntiHackVelocity` runs (`OnZiplineMountableAntiHackVelocity`). |
| `OnZiplineMountableGetLineEndPoint` | `ZiplineMountable.GetLineEndPoint` | `Boolean applyDismountOffset` | `Vector3` (void hook) | `@0` | Notifies when `ZiplineMountable.GetLineEndPoint` runs (`OnZiplineMountableGetLineEndPoint`). |
| `OnZiplineMountableGetNextLinePoint` | `ZiplineMountable.GetNextLinePoint` | `Transform forTransform` | `Vector3` (void hook) | `@0` | Notifies when `ZiplineMountable.GetNextLinePoint` runs (`OnZiplineMountableGetNextLinePoint`). |
| `OnZiplineMountableProcessBezierMovement` | `ZiplineMountable.ProcessBezierMovement` | `Single distanceToTravel` | `Vector3` (void hook) | `@0` | Notifies when `ZiplineMountable.ProcessBezierMovement` runs (`OnZiplineMountableProcessBezierMovement`). |
| `OnZiplineMountableSetDestination` | `ZiplineMountable.SetDestination` | `List`1 targetLinePoints, Vector3 lineStartPos, Quaternion lineStartRot` | `Void` (void hook) | `@0` | Notifies when `ZiplineMountable.SetDestination` runs (`OnZiplineMountableSetDestination`). |

## Visibility Modifiers

| Type | Kind | Member | Accessibility |
| :--- | :--- | :--- | :--- |
| `AIBrainSenses` | Field | `checkLOS` | `Public` |
| `AIBrainSenses` | Field | `checkVision` | `Public` |
| `AIBrainSenses` | Field | `hostileTargetsOnly` | `Public` |
| `AIBrainSenses` | Field | `ignoreNonVisionSneakers` | `Public` |
| `AIBrainSenses` | Property | `ignoreSafeZonePlayers` | `Public` |
| `AIBrainSenses` | Field | `knownPlayersLOSUpdateInterval` | `Public` |
| `AIBrainSenses` | Field | `listenRange` | `Public` |
| `AIBrainSenses` | Field | `maxRange` | `Public` |
| `AIBrainSenses` | Property | `Memory` | `Public` |
| `AIBrainSenses` | Field | `nextKnownPlayersLOSUpdateTime` | `Public` |
| `AIBrainSenses` | Field | `nextUpdateTime` | `Public` |
| `AIBrainSenses` | Field | `owner` | `Public` |
| `AIBrainSenses` | Field | `ownerAttack` | `Public` |
| `AIBrainSenses` | Field | `ownerSenses` | `Public` |
| `AIBrainSenses` | Field | `playerOwner` | `Public` |
| `AIBrainSenses` | Field | `playerQueryResults` | `Public` |
| `AIBrainSenses` | Field | `queryResults` | `Public` |
| `AIBrainSenses` | Field | `refreshKnownLOS` | `Public` |
| `AIBrainSenses` | Field | `senseFriendlies` | `Public` |
| `AIBrainSenses` | Field | `senseTypes` | `Public` |
| `AIBrainSenses` | Field | `targetLostRange` | `Public` |
| `AIBrainSenses` | Field | `visionCone` | `Public` |
| `AIEvents` | Method | `Add` | `Public` |
| `AIEvents` | Method | `AddStateEvents` | `Public` |
| `AIEvents` | Field | `events` | `Public` |
| `AIEvents` | Method | `RemoveAll` | `Public` |
| `AIEvents` | Field | `senses` | `Public` |
| `ArcadeNetworkTrigger` | Method | `InterestedInObject` | `Public` |
| `AttackEntity` | Method | `StartAttackCooldownRaw` | `Public` |
| `AttackHelicopter` | Method | `FlareFireFailed` | `Public` |
| `AttackHelicopter` | Field | `flareFireFX` | `Public` |
| `AttackHelicopter` | Field | `flareLaunchVel` | `Public` |
| `AttackHelicopter` | Field | `gunnerInputState` | `Public` |
| `AttackHelicopter` | Field | `IN_GUNNER_VIEW_FLAG` | `Public` |
| `AttackHelicopter` | Field | `IN_SAFE_ZONE_FLAG` | `Public` |
| `AttackHelicopter` | Field | `leftFlareLaunchPos` | `Public` |
| `AttackHelicopter` | Method | `MarkAllMountedPlayersAsHostile` | `Public` |
| `AttackHelicopter` | Field | `pilotFlare` | `Public` |
| `AttackHelicopter` | Field | `rightFlareLaunchPos` | `Public` |
| `AttackHelicopter` | Field | `rocketsInstance` | `Public` |
| `AttackHelicopter` | Field | `timeSinceFailedFlareRPC` | `Public` |
| `AttackHelicopter` | Field | `timeSinceFailedWeaponFireRPC` | `Public` |
| `AttackHelicopter` | Field | `timeSinceLastGunnerInput` | `Public` |
| `AttackHelicopter` | Field | `turretInstance` | `Public` |
| `AttackHelicopter` | Method | `WeaponFireFailed` | `Public` |
| `AttackHelicopterRockets` | Field | `reloadTime` | `Public` |
| `AttackHelicopterRockets` | Field | `rocketsPerReload` | `Public` |
| `AttackHelicopterRockets` | Field | `timeBetweenRockets` | `Public` |
| `AttackHelicopterRockets` | Field | `timeSinceRocketFired` | `Public` |
| `AttackHelicopterTurret` | Field | `attachedHeldEntity` | `Public` |
| `AttackHelicopterTurret` | Method | `ClampEyeAngle` | `Public` |
| `AttackHelicopterTurret` | Property | `GunState` | `Public` |
| `AttackHelicopterTurret` | Property | `HasOwner` | `Public` |
| `AttackHelicopterTurret` | Method | `IsValidWeapon` | `Public` |
| `AttackHelicopterTurret` | Field | `lastSentX` | `Public` |
| `AttackHelicopterTurret` | Field | `lastSentY` | `Public` |
| `AttackHelicopterTurret` | Field | `muzzleYOffset` | `Public` |
| `AttackHelicopterTurret` | Method | `RefreshGunState` | `Public` |
| `AttackHelicopterTurret` | Method | `SetGunRotation` | `Public` |
| `AttackHelicopterTurret` | Method | `TryFireWeapon` | `Public` |
| `AttackHelicopterTurret` | Field | `turretHorizontal` | `Public` |
| `AttackHelicopterTurret` | Field | `turretSocket` | `Public` |
| `AttackHelicopterTurret` | Field | `turretVertical` | `Public` |
| `AttackHelicopterTurret` | Method | `UpdateAttachedWeapon` | `Public` |
| `AttackHelicopterTurret` | Field | `WEAPON_Z_OFFSET_SCALE` | `Public` |
| `AutoTurret` | Method | `AddSelfAuthorize` | `Public` |
| `AutoTurret` | Method | `ApplyDamage` | `Public` |
| `AutoTurret` | Field | `AttachedWeapon` | `Public` |
| `AutoTurret` | Field | `authDirty` | `Public` |
| `AutoTurret` | Field | `booting` | `Public` |
| `AutoTurret` | Field | `bulletDamage` | `Public` |
| `AutoTurret` | Method | `CanChangeID` | `Public` |
| `AutoTurret` | Property | `ControllingViewerId` | `Public` |
| `AutoTurret` | Field | `currentAmmoGravity` | `Public` |
| `AutoTurret` | Field | `currentAmmoVelocity` | `Public` |
| `AutoTurret` | Method | `GetAngle` | `Public` |
| `AutoTurret` | Method | `Ignore` | `Public` |
| `AutoTurret` | Field | `interferenceUpdateList` | `Public` |
| `AutoTurret` | Field | `lastSentAimDir` | `Public` |
| `AutoTurret` | Field | `lastTargetSeenTime` | `Public` |
| `AutoTurret` | Field | `nearbyTurrets` | `Public` |
| `AutoTurret` | Field | `nextAmmoCheckTime` | `Public` |
| `AutoTurret` | Field | `nextVisCheck` | `Public` |
| `AutoTurret` | Field | `numConsecutiveMisses` | `Public` |
| `AutoTurret` | Method | `OnEntityEnterTrigger` | `Public` |
| `AutoTurret` | Field | `peekIndex` | `Public` |
| `AutoTurret` | Property | `PreventDuplicatesInQueue` | `Public` |
| `AutoTurret` | Method | `ScheduleForTargetScan` | `Public` |
| `AutoTurret` | Field | `targetAimDir` | `Public` |
| `AutoTurret` | Field | `targetVisible` | `Public` |
| `AutoTurret` | Field | `timeSinceLastServerTick` | `Public` |
| `AutoTurret` | Field | `totalAmmo` | `Public` |
| `AutoTurret` | Field | `totalAmmoDirty` | `Public` |
| `AutoTurret` | Method | `UpdateManualAim` | `Public` |
| `AutoTurret` | Property | `ViewerCount` | `Public` |
| `AutoTurret` | Field | `visibilityOffsets` | `Public` |
| `BaseAIBrain` | Property | `Age` | `Public` |
| `BaseAIBrain` | Property | `AIDesign` | `Public` |
| `BaseAIBrain` | Type | `BaseAIBrain` | `Public` |
| `BaseAIBrain` | Property | `CurrentState` | `Public` |
| `BaseAIBrain` | Field | `currentStateContainerID` | `Public` |
| `BaseAIBrain` | Property | `DesigningPlayer` | `Public` |
| `BaseAIBrain` | Property | `Events` | `Public` |
| `BaseAIBrain` | Property | `GroupLeader` | `Public` |
| `BaseAIBrain` | Field | `groupMembers` | `Public` |
| `BaseAIBrain` | Method | `IAIDesign.LoadAIDesign` | `Public` |
| `BaseAIBrain` | Method | `IAIDesign.StopDesigning` | `Public` |
| `BaseAIBrain` | Property | `IsGrouped` | `Public` |
| `BaseAIBrain` | Property | `IsGroupLeader` | `Public` |
| `BaseAIBrain` | Property | `Navigator` | `Public` |
| `BaseAIBrain` | Property | `OwningPlayer` | `Public` |
| `BaseAIBrain` | Property | `PathFinder` | `Public` |
| `BaseAIBrain` | Property | `Senses` | `Public` |
| `BaseAIBrain` | Field | `sleeping` | `Public` |
| `BaseAIBrain` | Field | `states` | `Public` |
| `BaseAIBrain` | Property | `ThinkMode` | `Public` |
| `BaseAnimalNPC` | Field | `brain` | `Public` |
| `BaseBoat` | Field | `secondsBetweenShoreDrift` | `Public` |
| `BaseBoat` | Field | `secondsUntilShoreDrift` | `Public` |
| `BaseBoat` | Method | `UpdateShoreDriftInvokeOnAll` | `Public` |
| `BaseCardGameEntity` | Property | `CanSwapSeats` | `Public` |
| `BaseCombatEntity` | Field | `_health` | `Public` |
| `BaseCombatEntity` | Field | `_maxHealth` | `Public` |
| `BaseCombatEntity` | Field | `lastNoiseTime` | `Public` |
| `BaseCombatEntity` | Field | `lastNotifyFrame` | `Public` |
| `BaseCombatEntity` | Field | `propDirection` | `Public` |
| `BaseCombatEntity` | Field | `unHostileTime` | `Public` |
| `BaseCorpse` | Field | `resourceDispenser` | `Public` |
| `BaseDiggableEntity` | Field | `digsRemaining` | `Public` |
| `BaseEntity` | Field | `_name` | `Public` |
| `BaseEntity` | Field | `_spawnable` | `Public` |
| `BaseEntity` | Field | `isCallingUpdateNetworkGroup` | `Public` |
| `BaseEntity` | Field | `links` | `Public` |
| `BaseEntity` | Method | `NetworkPositionTick` | `Public` |
| `BaseEntity` | Property | `PositionTickFixedTime` | `Public` |
| `BaseEntity` | Property | `PositionTickRate` | `Public` |
| `BaseEntity` | Method | `SendChildrenNetworkUpdate` | `Public` |
| `BaseEntity` | Method | `SendChildrenNetworkUpdateImmediate` | `Public` |
| `BaseEntity` | Method | `SendNetworkUpdate_Flags` | `Public` |
| `BaseEntity` | Field | `ticksSinceStopped` | `Public` |
| `BaseEntity/Query/EntityTree` | Field | `BrainGrid` | `Public` |
| `BaseEntity/Query/EntityTree` | Field | `Grid` | `Public` |
| `BaseEntity/Query/EntityTree` | Field | `PlayerGrid` | `Public` |
| `BaseFirework` | Method | `OnAttacked` | `Public` |
| `BaseHelicopter` | Field | `altForceDotMin` | `Public` |
| `BaseHelicopter` | Property | `autoHover` | `Public` |
| `BaseHelicopter` | Field | `avgTerrainHeight` | `Public` |
| `BaseHelicopter` | Field | `avgThrust` | `Public` |
| `BaseHelicopter` | Type | `BaseHelicopter` | `Public` |
| `BaseHelicopter` | Field | `crashEffect` | `Public` |
| `BaseHelicopter` | Field | `currentInputState` | `Public` |
| `BaseHelicopter` | Field | `currentThrottle` | `Public` |
| `BaseHelicopter` | Field | `damageTorque` | `Public` |
| `BaseHelicopter` | Field | `engineThrustMax` | `Public` |
| `BaseHelicopter` | Field | `explosionEffect` | `Public` |
| `BaseHelicopter` | Field | `fireBall` | `Public` |
| `BaseHelicopter` | Property | `ForceMovementHandling` | `Public` |
| `BaseHelicopter` | Field | `hoverForceScale` | `Public` |
| `BaseHelicopter` | Field | `killTriggers` | `Public` |
| `BaseHelicopter` | Field | `lastPlayerInputTime` | `Public` |
| `BaseHelicopter` | Field | `liftDotMax` | `Public` |
| `BaseHelicopter` | Field | `liftFraction` | `Public` |
| `BaseHelicopter` | Field | `nextDamageTime` | `Public` |
| `BaseHelicopter` | Field | `nextEffectTime` | `Public` |
| `BaseHelicopter` | Method | `OnCollisionEnter` | `Public` |
| `BaseHelicopter` | Field | `pendingImpactDamage` | `Public` |
| `BaseHelicopter` | Field | `serverGibs` | `Public` |
| `BaseHelicopter` | Field | `thrustLerpSpeed` | `Public` |
| `BaseHelicopter` | Field | `torqueScale` | `Public` |
| `BaseHelicopter/HelicopterInputState` | Type | `HelicopterInputState` | `Public` |
| `BaseMetalDetector` | Field | `nearestSource` | `Public` |
| `BaseModularVehicle` | Property | `AssociatedItemDef` | `Public` |
| `BaseModularVehicle` | Method | `CanPushNow` | `Public` |
| `BaseModularVehicle` | Field | `centreOfMassTransform` | `Public` |
| `BaseModularVehicle` | Field | `disablePhysics` | `Public` |
| `BaseModularVehicle` | Method | `DoServerDestroy` | `Public` |
| `BaseModularVehicle` | Field | `immuneToDecay` | `Public` |
| `BaseModularVehicle` | Field | `inEditableLocation` | `Public` |
| `BaseModularVehicle` | Property | `Inventory` | `Public` |
| `BaseModularVehicle` | Field | `lodGroup` | `Public` |
| `BaseModularVehicle` | Field | `moduleAddActions` | `Public` |
| `BaseModularVehicle` | Method | `ModuleEntityAdded` | `Public` |
| `BaseModularVehicle` | Method | `ModuleEntityRemoved` | `Public` |
| `BaseModularVehicle` | Field | `moduleSockets` | `Public` |
| `BaseModularVehicle` | Method | `OnChildAdded` | `Public` |
| `BaseModularVehicle` | Method | `OnChildRemoved` | `Public` |
| `BaseModularVehicle` | Field | `prevEditable` | `Public` |
| `BaseModularVehicle` | Field | `realLocalCOM` | `Public` |
| `BaseModularVehicle` | Method | `RefreshModulesExcept` | `Public` |
| `BaseModularVehicle` | Method | `SetCOM` | `Public` |
| `BaseModularVehicle` | Method | `SetMass` | `Public` |
| `BaseModularVehicle` | Property | `TotalMass` | `Public` |
| `BaseModularVehicle` | Field | `waterSample` | `Public` |
| `BaseMountable` | Field | `_mounted` | `Public` |
| `BaseNavigator` | Field | `defaultAreaMask` | `Public` |
| `BaseNavigator` | Property | `Destination` | `Public` |
| `BaseNavigator` | Field | `navMeshQueryFilter` | `Public` |
| `BaseNavigator` | Method | `SetCustomDestination` | `Public` |
| `BaseNavigator` | Field | `stuckCheckPosition` | `Public` |
| `BaseNavigator` | Field | `stuckTimer` | `Public` |
| `BaseNavigator` | Field | `stuckTriggerDuration` | `Public` |
| `BaseNavigator` | Method | `Warp` | `Public` |
| `BaseNetworkable` | Field | `_limitedNetworking` | `Public` |
| `BaseNetworkable` | Field | `_NetworkCache` | `Public` |
| `BaseNetworkable` | Field | `connectionsInSphereList` | `Public` |
| `BaseNetworkable` | Field | `creationFrame` | `Public` |
| `BaseNetworkable` | Method | `EntityDestroy` | `Public` |
| `BaseNetworkable` | Method | `GetSubscribers` | `Public` |
| `BaseNetworkable` | Field | `isSpawned` | `Public` |
| `BaseNetworkable` | Method | `SendNetworkGroupChange` | `Public` |
| `BaseNetworkable` | Method | `SendNetworkUpdate_Position` | `Public` |
| `BaseNetworkable` | Method | `TerminateOnClient` | `Public` |
| `BaseNetworkable` | Method | `TerminateOnServer` | `Public` |
| `BaseNetworkable` | Method | `ToStream` | `Public` |
| `BaseNetworkable/EntityRealm` | Field | `entityList` | `Public` |
| `BaseNpc` | Field | `nextAttackTime` | `Public` |
| `BaseOven` | Field | `_activeCookingSlot` | `Public` |
| `BaseOven` | Field | `_inputSlotIndex` | `Public` |
| `BaseOven` | Field | `_outputSlotIndex` | `Public` |
| `BaseOven` | Property | `CanRunWithNoFuel` | `Public` |
| `BaseOven` | Method | `ConsumeFuel` | `Public` |
| `BaseOven` | Property | `cookingTemperature` | `Public` |
| `BaseOven` | Method | `GetAllowedSlots` | `Public` |
| `BaseOven` | Method | `GetCharcoalRate` | `Public` |
| `BaseOven` | Method | `GetFuelRate` | `Public` |
| `BaseOven` | Method | `IncreaseCookTime` | `Public` |
| `BaseOven` | Method | `IsBurnableByproduct` | `Public` |
| `BaseOven` | Method | `IsBurnableItem` | `Public` |
| `BaseOven` | Method | `IsMaterialInput` | `Public` |
| `BaseOven` | Method | `IsMaterialOutput` | `Public` |
| `BaseOven` | Method | `IsOutputItem` | `Public` |
| `BaseOven` | Field | `UpdateRate` | `Public` |
| `BaseOven/OvenItemType` | Type | `OvenItemType` | `Public` |
| `BasePlayer` | Field | `_lastSetName` | `Public` |
| `BasePlayer` | Field | `<desyncTimeClamped>k__BackingField` | `Public` |
| `BasePlayer` | Field | `<desyncTimeRaw>k__BackingField` | `Public` |
| `BasePlayer` | Field | `activeTelephone` | `Public` |
| `BasePlayer` | Method | `AddPlayerRigidbody` | `Public` |
| `BasePlayer` | Field | `blockHeldInputTimer` | `Public` |
| `BasePlayer` | Field | `cachedCraftLevel` | `Public` |
| `BasePlayer` | Field | `cachedPersistantPlayer` | `Public` |
| `BasePlayer` | Field | `cachedProtection` | `Public` |
| `BasePlayer` | Field | `cachedThreatLevel` | `Public` |
| `BasePlayer` | Field | `currentGesture` | `Public` |
| `BasePlayer` | Property | `desyncTimeClamped` | `Public` |
| `BasePlayer` | Property | `desyncTimeRaw` | `Public` |
| `BasePlayer` | Field | `drinkMovementSpeed` | `Public` |
| `BasePlayer` | Field | `drinkRange` | `Public` |
| `BasePlayer` | Field | `fallTickRate` | `Public` |
| `BasePlayer` | Field | `fallVelocity` | `Public` |
| `BasePlayer` | Method | `FindByNameOrIP` | `Public` |
| `BasePlayer` | Field | `gestureFinishedTime` | `Public` |
| `BasePlayer` | Method | `GoToCrawling` | `Public` |
| `BasePlayer` | Field | `healingWhileCrawling` | `Public` |
| `BasePlayer` | Field | `lastFallTime` | `Public` |
| `BasePlayer` | Field | `lastInputTime` | `Public` |
| `BasePlayer` | Field | `lastPlayerTick` | `Public` |
| `BasePlayer` | Field | `lastReceivedTick` | `Public` |
| `BasePlayer` | Field | `lastStallTime` | `Public` |
| `BasePlayer` | Field | `lastSubscriptionTick` | `Public` |
| `BasePlayer` | Field | `lastTickTime` | `Public` |
| `BasePlayer` | Field | `lastUpdateTime` | `Public` |
| `BasePlayer` | Field | `lastValidUnderwearSkin` | `Public` |
| `BasePlayer` | Field | `lastWoundedStartTime` | `Public` |
| `BasePlayer` | Method | `LifeStoryEnd` | `Public` |
| `BasePlayer` | Field | `mounted` | `Public` |
| `BasePlayer` | Field | `nextCheckTime` | `Public` |
| `BasePlayer` | Field | `nextColliderRefreshTime` | `Public` |
| `BasePlayer` | Field | `nextSeatSwapTime` | `Public` |
| `BasePlayer` | Field | `nextSuicideTime` | `Public` |
| `BasePlayer` | Field | `nextTimeCategoryUpdate` | `Public` |
| `BasePlayer` | Field | `nextUnderwearValidationTime` | `Public` |
| `BasePlayer` | Field | `playerColliderCrawling` | `Public` |
| `BasePlayer` | Field | `playerColliderDucked` | `Public` |
| `BasePlayer` | Field | `playerColliderLyingDown` | `Public` |
| `BasePlayer` | Field | `playerColliderStanding` | `Public` |
| `BasePlayer` | Field | `playerRigidbody` | `Public` |
| `BasePlayer` | Method | `RecoverFromWounded` | `Public` |
| `BasePlayer` | Method | `RemovePlayerRigidbody` | `Public` |
| `BasePlayer` | Method | `ResetWoundingVars` | `Public` |
| `BasePlayer` | Method | `SendEntitySnapshot` | `Public` |
| `BasePlayer` | Method | `SendMarkersToClient` | `Public` |
| `BasePlayer` | Method | `SendPingsToClient` | `Public` |
| `BasePlayer` | Method | `Server_StartGesture` | `Public` |
| `BasePlayer` | Field | `sleepStartTime` | `Public` |
| `BasePlayer` | Field | `spectateFilter` | `Public` |
| `BasePlayer` | Field | `SpectateOffset` | `Public` |
| `BasePlayer` | Method | `StartWoundedTick` | `Public` |
| `BasePlayer` | Field | `TattooFilePartOffset` | `Public` |
| `BasePlayer` | Method | `TickPings` | `Public` |
| `BasePlayer` | Field | `TimeCategoryUpdateFrequency` | `Public` |
| `BasePlayer` | Field | `viewAngles` | `Public` |
| `BasePlayer` | Field | `woundedByFallDamage` | `Public` |
| `BasePlayer` | Field | `woundedDuration` | `Public` |
| `BasePlayer` | Method | `WoundedStartSharedCode` | `Public` |
| `BasePlayer` | Method | `WoundingCausingImmortality` | `Public` |
| `BasePlayer` | Method | `WoundingTick` | `Public` |
| `BasePlayer` | Method | `WoundInsteadOfDying` | `Public` |
| `BaseProjectile` | Method | `CreateProjectileEffectClientside` | `Public` |
| `BaseSubmarine` | Field | `aboveWatercollisionEffect` | `Public` |
| `BaseSubmarine` | Field | `buoyancy` | `Public` |
| `BaseSubmarine` | Field | `cachedFuelAmount` | `Public` |
| `BaseSubmarine` | Field | `curSubDepthY` | `Public` |
| `BaseSubmarine` | Field | `depthChangeTargetSpeed` | `Public` |
| `BaseSubmarine` | Field | `engineController` | `Public` |
| `BaseSubmarine` | Field | `engineKW` | `Public` |
| `BaseSubmarine` | Field | `engineStartupTime` | `Public` |
| `BaseSubmarine` | Field | `idleFuelPerSec` | `Public` |
| `BaseSubmarine` | Field | `maxDamageThisTick` | `Public` |
| `BaseSubmarine` | Field | `maxFuelPerSec` | `Public` |
| `BaseSubmarine` | Field | `maxRudderAngle` | `Public` |
| `BaseSubmarine` | Field | `reloadTime` | `Public` |
| `BaseSubmarine` | Method | `SubmarineDecay` | `Public` |
| `BaseSubmarine` | Field | `targetClimbSpeed` | `Public` |
| `BaseSubmarine` | Field | `timeSinceLastUsed` | `Public` |
| `BaseSubmarine` | Field | `timeSinceTorpedoFired` | `Public` |
| `BaseSubmarine` | Field | `timeUntilAutoSurface` | `Public` |
| `BaseSubmarine` | Field | `torpedoFiringPoint` | `Public` |
| `BaseSubmarine` | Field | `torpedoStorageInstance` | `Public` |
| `BaseSubmarine` | Field | `torpedoStoragePrefab` | `Public` |
| `BaseSubmarine` | Field | `turnPower` | `Public` |
| `BaseSubmarine` | Field | `underWatercollisionEffect` | `Public` |
| `BaseSubmarine` | Method | `UpdateClients` | `Public` |
| `BaseSubmarine` | Field | `waterLayerMask` | `Public` |
| `BaseSubmarine` | Field | `waterSurfaceY` | `Public` |
| `BaseTrapTrigger` | Method | `InterestedInObject` | `Public` |
| `BaseTrapTrigger` | Method | `OnEmpty` | `Public` |
| `BaseVehicle` | Method | `CanPushNow` | `Public` |
| `BaseVehicle` | Method | `ClearRecentDriver` | `Public` |
| `BaseVehicle` | Field | `clearRecentDriverAction` | `Public` |
| `BaseVehicle` | Method | `DoPushAction` | `Public` |
| `BaseVehicle` | Method | `GetIdealMountPointFor` | `Public` |
| `BaseVehicle` | Field | `recentDrivers` | `Public` |
| `BaseVehicle` | Field | `safeAreaOrigin` | `Public` |
| `BaseVehicle` | Field | `safeAreaRadius` | `Public` |
| `BaseVehicle` | Method | `SpawnMountPoint` | `Public` |
| `BaseVehicle` | Field | `spawnTime` | `Public` |
| `BasicCar` | Method | `ApplyForceAtWheels` | `Public` |
| `BasicCar` | Field | `brake` | `Public` |
| `BasicCar` | Method | `DoSteering` | `Public` |
| `BasicCar` | Field | `lightsOn` | `Public` |
| `BasicCar` | Field | `throttle` | `Public` |
| `BigWheelGame` | Method | `InitBettingTerminals` | `Public` |
| `BigWheelGame` | Field | `lastPaidSpinNumber` | `Public` |
| `BigWheelGame` | Field | `spinNumber` | `Public` |
| `BigWheelGame` | Field | `terminals` | `Public` |
| `Bike` | Field | `airControlTorquePower` | `Public` |
| `Bike` | Type | `Bike` | `Public` |
| `Bike` | Field | `carPhysics` | `Public` |
| `Bike` | Field | `carSettings` | `Public` |
| `Bike` | Method | `DoCollisionDamage` | `Public` |
| `Bike` | Field | `engineKW` | `Public` |
| `Bike` | Field | `hasSidecar` | `Public` |
| `Bike` | Field | `idleFuelPerSec` | `Public` |
| `Bike` | Field | `lastCrashDamage` | `Public` |
| `Bike` | Field | `maxFuelPerSec` | `Public` |
| `Bike` | Field | `percentFood` | `Public` |
| `Bike` | Field | `playerDamageThreshold` | `Public` |
| `Bike` | Field | `playerDeathThreshold` | `Public` |
| `Bike` | Field | `snowmobileDrivingStyle` | `Public` |
| `Bike` | Field | `sprintBoostPercent` | `Public` |
| `Bike` | Field | `sprintRegenTime` | `Public` |
| `Bike` | Field | `timeSinceLastUsed` | `Public` |
| `BoomBox` | Property | `CurrentRadioIp` | `Public` |
| `BoomBox` | Method | `DeductCondition` | `Public` |
| `BoomBox` | Method | `GetStationData` | `Public` |
| `BoomBox` | Method | `HasFlag` | `Public` |
| `BoomBox` | Method | `IsPowered` | `Public` |
| `BoomBox` | Method | `IsStationValid` | `Public` |
| `BoomBox` | Field | `lastParsedServerList` | `Public` |
| `BoomBox` | Method | `SetFlag` | `Public` |
| `BradleyAPC` | Method | `ApplyDamage` | `Public` |
| `BradleyAPC` | Field | `currentSpeedZoneLimit` | `Public` |
| `BradleyAPC` | Field | `desiredAimVector` | `Public` |
| `BradleyAPC` | Field | `desiredTopTurretAimVector` | `Public` |
| `BradleyAPC` | Field | `finalDestination` | `Public` |
| `BradleyAPC` | Field | `lastAngle` | `Public` |
| `BradleyAPC` | Field | `lastLateUpdate` | `Public` |
| `BradleyAPC` | Field | `lastSpeed` | `Public` |
| `BradleyAPC` | Field | `mainGunTarget` | `Public` |
| `BradleyAPC` | Field | `nextCoaxTime` | `Public` |
| `BradleyAPC` | Field | `nextEngagementPathTime` | `Public` |
| `BradleyAPC` | Field | `nextFireTime` | `Public` |
| `BradleyAPC` | Field | `nextPatrolTime` | `Public` |
| `BradleyAPC` | Field | `nextTopTurretTime` | `Public` |
| `BradleyAPC` | Field | `numBursted` | `Public` |
| `BradleyAPC` | Field | `numCoaxBursted` | `Public` |
| `BradleyAPC` | Field | `topTurretAimVector` | `Public` |
| `BradleyAPC` | Field | `turretAimVector` | `Public` |
| `BuildingBlock` | Method | `CanAffordUpgrade` | `Public` |
| `BuildingBlock` | Method | `CanChangeToGrade` | `Public` |
| `BuildingBlock` | Method | `ChangeSkin` | `Public` |
| `BuildingBlock` | Method | `DoRotation` | `Public` |
| `BuildingBlock` | Method | `DoUpgradeToGrade` | `Public` |
| `BuildingBlock` | Method | `HasRotationPrivilege` | `Public` |
| `BuildingBlock` | Method | `HasUpgradePrivilege` | `Public` |
| `BuildingBlock` | Method | `IsRotatable` | `Public` |
| `BuildingBlock` | Method | `IsRotationBlocked` | `Public` |
| `BuildingBlock` | Method | `IsUpgradeBlocked` | `Public` |
| `BuildingBlock` | Field | `lastGrade` | `Public` |
| `BuildingBlock` | Field | `lastModelState` | `Public` |
| `BuildingBlock` | Property | `modelState` | `Public` |
| `BuildingBlock` | Method | `NeedsSkinChange` | `Public` |
| `BuildingBlock` | Method | `PayForUpgrade` | `Public` |
| `BuildingBlock` | Method | `RefreshNeighbours` | `Public` |
| `BuildingBlock` | Method | `StopBeingRotatable` | `Public` |
| `BuildingBlock` | Method | `UpdateGrade` | `Public` |
| `BuildingPrivlidge` | Method | `ApplyUpkeepPayment` | `Public` |
| `BuildingPrivlidge` | Field | `cachedProtectedMinutes` | `Public` |
| `BuildingPrivlidge` | Method | `CalculateBuildingTaxRate` | `Public` |
| `BuildingPrivlidge` | Method | `CanAffordUpkeepPayment` | `Public` |
| `BuildingPrivlidge` | Method | `ClearList` | `Public` |
| `BuildingPrivlidge` | Method | `EnsurePrimary` | `Public` |
| `BuildingPrivlidge` | Field | `nextProtectedCalcTime` | `Public` |
| `BuildingPrivlidge` | Method | `QueueUpkeepPayment` | `Public` |
| `BuildingPrivlidge` | Method | `RemoveSelfAuthorize` | `Public` |
| `BuildingPrivlidge` | Field | `upkeepBrackets` | `Public` |
| `BuildingPrivlidge` | Field | `upkeepBuffer` | `Public` |
| `BuildingProximity` | Method | `GetProximity` | `Public` |
| `BuildingProximity/ProximityInfo` | Type | `ProximityInfo` | `Public` |
| `Candle` | Field | `burnRate` | `Public` |
| `Candle` | Field | `lifeTimeSeconds` | `Public` |
| `CargoPlane` | Field | `dropped` | `Public` |
| `CargoPlane` | Field | `dropPosition` | `Public` |
| `CargoPlane` | Field | `endPos` | `Public` |
| `CargoPlane` | Field | `secondsTaken` | `Public` |
| `CargoPlane` | Field | `secondsToTake` | `Public` |
| `CargoPlane` | Field | `startPos` | `Public` |
| `CargoShip` | Field | `currentHarborApproachNode` | `Public` |
| `CargoShip` | Field | `currentRadiation` | `Public` |
| `CargoShip` | Field | `currentThrottle` | `Public` |
| `CargoShip` | Field | `currentTurnSpeed` | `Public` |
| `CargoShip` | Field | `currentVelocity` | `Public` |
| `CargoShip` | Field | `egressing` | `Public` |
| `CargoShip` | Field | `harborApproachPath` | `Public` |
| `CargoShip` | Field | `harborIndex` | `Public` |
| `CargoShip` | Field | `harbors` | `Public` |
| `CargoShip` | Field | `hasCalculatedApproaches` | `Public` |
| `CargoShip` | Field | `hasDockedOnce` | `Public` |
| `CargoShip` | Field | `hornCount` | `Public` |
| `CargoShip` | Field | `isDoingHarborApproach` | `Public` |
| `CargoShip` | Field | `lootRoundsPassed` | `Public` |
| `CargoShip` | Field | `mapMarkerInstance` | `Public` |
| `CargoShip` | Field | `proxManager` | `Public` |
| `CargoShip` | Method | `StartHarborApproach` | `Public` |
| `CargoShip` | Field | `startHarborApproachNode` | `Public` |
| `CargoShip` | Field | `turnScale` | `Public` |
| `CargoShip/HarborInfo` | Type | `HarborInfo` | `Public` |
| `CarPhysics`1` | Field | `timeSinceWaterCheck` | `Public` |
| `CarvablePumpkin` | Method | `EnsureInitialized` | `Public` |
| `Cassette` | Method | `ByteToMegabyte` | `Public` |
| `Cassette` | Method | `ClearSavedAudio` | `Public` |
| `Cassette` | Field | `currentCassettePlayer` | `Public` |
| `Cassette` | Method | `DelayedCassetteInserted` | `Public` |
| `Cassette` | Field | `preloadedAudioId` | `Public` |
| `CCTV_RC` | Field | `fovScaleIndex` | `Public` |
| `CCTV_RC` | Field | `fovScaleLerped` | `Public` |
| `CCTV_RC` | Field | `pitchAmount` | `Public` |
| `CCTV_RC` | Field | `timeSinceLastServerTick` | `Public` |
| `CCTV_RC` | Method | `UpdateManualAim` | `Public` |
| `CCTV_RC` | Field | `yawAmount` | `Public` |
| `CH47DropZone` | Field | `dropZones` | `Public` |
| `CH47Helicopter` | Field | `mapMarkerInstance` | `Public` |
| `CH47HelicopterAIController` | Field | `_aimDirection` | `Public` |
| `CH47HelicopterAIController` | Field | `_moveTarget` | `Public` |
| `CH47HelicopterAIController` | Field | `aimDirOverride` | `Public` |
| `CH47HelicopterAIController` | Field | `altOverride` | `Public` |
| `CH47HelicopterAIController` | Method | `CheckSpawnScientists` | `Public` |
| `CH47HelicopterAIController` | Field | `currentDesiredAltitude` | `Public` |
| `CH47HelicopterAIController` | Field | `hoverHeight` | `Public` |
| `CH47HelicopterAIController` | Field | `lastAltitudeCheckFrame` | `Public` |
| `CH47HelicopterAIController` | Field | `numCrates` | `Public` |
| `CH47LandingZone` | Field | `landingZones` | `Public` |
| `Climate` | Method | `CacheWeatherPresets` | `Public` |
| `Climate` | Field | `climateLookup` | `Public` |
| `Climate` | Field | `defaultTemp` | `Public` |
| `Climate` | Field | `fadeAngle` | `Public` |
| `Climate` | Method | `FindBlendParameters` | `Public` |
| `Climate` | Method | `GetSeedFromLong` | `Public` |
| `Climate` | Method | `GetWeatherPreset` | `Public` |
| `Climate` | Method | `OnDestroy` | `Public` |
| `Climate` | Property | `Overrides` | `Public` |
| `Climate` | Field | `presetLookup` | `Public` |
| `Climate` | Method | `Update` | `Public` |
| `Climate` | Field | `weatherDurationHours` | `Public` |
| `Climate` | Field | `weatherFadeHours` | `Public` |
| `Climate` | Property | `WeatherOverrides` | `Public` |
| `Climate` | Property | `WeatherSeedNext` | `Public` |
| `Climate` | Property | `WeatherSeedPrevious` | `Public` |
| `Climate` | Property | `WeatherSeedTarget` | `Public` |
| `Climate` | Property | `WeatherState` | `Public` |
| `Climate` | Property | `WeatherStateBlend` | `Public` |
| `Climate` | Property | `WeatherStateNext` | `Public` |
| `Climate` | Property | `WeatherStatePrevious` | `Public` |
| `Climate` | Property | `WeatherStateTarget` | `Public` |
| `CodeLock` | Field | `hasCode` | `Public` |
| `CodeLock` | Field | `hasGuestCode` | `Public` |
| `CodeLock` | Field | `lastWrongTime` | `Public` |
| `CodeLock` | Field | `wrongCodes` | `Public` |
| `CompanionServer.Server` | Field | `TeamChat` | `Public` |
| `CompleteTrain` | Field | `disposed` | `Public` |
| `CompleteTrain` | Field | `frontCollisionTrigger` | `Public` |
| `CompleteTrain` | Field | `IMPACT_ENERGY_FRACTION` | `Public` |
| `CompleteTrain` | Field | `lastMovingTime` | `Public` |
| `CompleteTrain` | Field | `MIN_COLLISION_FORCE` | `Public` |
| `CompleteTrain` | Field | `prevTrackSpeeds` | `Public` |
| `CompleteTrain` | Property | `PrimaryTrainCar` | `Public` |
| `CompleteTrain` | Field | `ranUpdateTick` | `Public` |
| `CompleteTrain` | Field | `rearCollisionTrigger` | `Public` |
| `CompleteTrain` | Field | `SLEEP_DELAY` | `Public` |
| `CompleteTrain` | Field | `SLEEP_SPEED` | `Public` |
| `CompleteTrain` | Field | `staticCollidingAtFront` | `Public` |
| `CompleteTrain` | Field | `staticCollidingAtRear` | `Public` |
| `CompleteTrain` | Field | `timeSinceLastChange` | `Public` |
| `CompleteTrain` | Property | `TotalForces` | `Public` |
| `CompleteTrain` | Property | `TotalMass` | `Public` |
| `CompleteTrain` | Field | `trackSpeed` | `Public` |
| `CompleteTrain` | Field | `trainCars` | `Public` |
| `CompleteTrain/StaticCollisionState` | Type | `StaticCollisionState` | `Public` |
| `ComputerStation` | Field | `BookmarkSplit` | `Public` |
| `ComputerStation` | Method | `CheckCCTVAchievement` | `Public` |
| `ComputerStation` | Field | `currentPlayerID` | `Public` |
| `ComputerStation` | Field | `nextAddTime` | `Public` |
| `ConnectionQueue` | Field | `joining` | `Public` |
| `ConnectionQueue` | Field | `nextMessageTime` | `Public` |
| `ConnectionQueue` | Field | `queue` | `Public` |
| `ConnectionQueue` | Method | `SendQueueUpdate` | `Public` |
| `ConnectionQueue` | Method | `SendQueueUpdates` | `Public` |
| `ConVar.Chat` | Field | `History` | `Public` |
| `ConVar.Inventory` | Field | `silentGive` | `Public` |
| `DecayEntity` | Method | `CanDemolish` | `Public` |
| `DecayEntity` | Field | `decay` | `Public` |
| `DecayEntity` | Field | `decayPoints` | `Public` |
| `DecayEntity` | Field | `decayTimer` | `Public` |
| `DecayEntity` | Field | `decayVariance` | `Public` |
| `DecayEntity` | Method | `DoDemolish` | `Public` |
| `DecayEntity` | Method | `DoImmediateDemolish` | `Public` |
| `DecayEntity` | Method | `DoServerDestroy` | `Public` |
| `DecayEntity` | Field | `lastDecayTick` | `Public` |
| `DecayEntity` | Method | `StartBeingDemolishable` | `Public` |
| `DecayEntity` | Field | `upkeep` | `Public` |
| `DecayEntity` | Field | `upkeepTimer` | `Public` |
| `DeliveryDrone` | Field | `_goToY` | `Public` |
| `DeliveryDrone` | Field | `_mapMarkerInstance` | `Public` |
| `DeliveryDrone` | Field | `_minimumYLock` | `Public` |
| `DeliveryDrone` | Field | `_pickUpTicks` | `Public` |
| `DeliveryDrone` | Field | `_sinceLastObstacleBlock` | `Public` |
| `DeliveryDrone` | Field | `_sinceLastStateChange` | `Public` |
| `DeliveryDrone` | Field | `_state` | `Public` |
| `DeliveryDrone` | Field | `_stateGoalPosition` | `Public` |
| `DeliveryDrone` | Method | `<Think>g__CalculatePreferredY|24_0` | `Public` |
| `DeliveryDrone` | Method | `<Think>g__GetMinimumHeight|24_1` | `Public` |
| `DeliveryDrone` | Method | `<Think>g__IsAtGoalPosition|24_4` | `Public` |
| `DeliveryDrone` | Method | `<Think>g__IsAtGoToY|24_6` | `Public` |
| `DeliveryDrone` | Method | `<Think>g__LandingPosition|24_2` | `Public` |
| `DeliveryDrone` | Method | `<Think>g__SetGoalPosition|24_3` | `Public` |
| `DeliveryDrone` | Method | `<Think>g__SetGoToY|24_5` | `Public` |
| `DeliveryDrone` | Method | `<Think>g__SetState|24_7` | `Public` |
| `DeliveryDrone` | Method | `ForceRemove` | `Public` |
| `DeliveryDrone` | Method | `Think` | `Public` |
| `DensitySpawnPopulation` | Field | `_targetDensity` | `Public` |
| `DeployableBoomBox` | Method | `Server_UpdateRadioIP` | `Public` |
| `DeployVolumeEntityBounds` | Field | `bounds` | `Public` |
| `DeployVolumeEntityBoundsReverse` | Field | `bounds` | `Public` |
| `DeployVolumeEntityBoundsReverse` | Field | `layer` | `Public` |
| `DieselEngine` | Field | `cachedFuelTime` | `Public` |
| `DirectionalDamageTrigger` | Method | `InterestedInObject` | `Public` |
| `DirectionalDamageTrigger` | Method | `OnEmpty` | `Public` |
| `DirectionalDamageTrigger` | Method | `OnObjects` | `Public` |
| `Drone` | Method | `CanChangeID` | `Public` |
| `Drone` | Field | `currentInput` | `Public` |
| `Drone` | Field | `Flag_ThrottleUp` | `Public` |
| `Drone` | Field | `isGrounded` | `Public` |
| `Drone` | Field | `lastCollision` | `Public` |
| `Drone` | Field | `lastGroundCheck` | `Public` |
| `Drone` | Field | `lastInputTime` | `Public` |
| `Drone` | Field | `lastPlayerCheck` | `Public` |
| `Drone` | Field | `pitch` | `Public` |
| `Drone` | Field | `targetPosition` | `Public` |
| `Drone` | Method | `Update_Server` | `Public` |
| `Drone/DroneInputState` | Type | `DroneInputState` | `Public` |
| `DungeonBaseInfo` | Field | `Floors` | `Public` |
| `DungeonBaseInfo` | Field | `Links` | `Public` |
| `DungeonBaseLink` | Field | `Dungeon` | `Public` |
| `DungeonNavmesh` | Field | `agentTypeId` | `Public` |
| `DungeonNavmesh` | Field | `HasBuildOperationStarted` | `Public` |
| `DynamicNavMesh` | Field | `agentTypeId` | `Public` |
| `DynamicNavMesh` | Field | `HasBuildOperationStarted` | `Public` |
| `EggHuntEvent` | Field | `_eggHunters` | `Public` |
| `ElectricOven` | Property | `CanRunWithNoFuel` | `Public` |
| `ElectricOven` | Field | `spawnedIo` | `Public` |
| `ElectricOven` | Method | `SpawnIOEnt` | `Public` |
| `Elevator` | Method | `CallElevator` | `Public` |
| `Elevator` | Method | `ClearBusy` | `Public` |
| `Elevator` | Method | `FindExistingLiftChild` | `Public` |
| `Elevator` | Property | `FloorHeight` | `Public` |
| `Elevator` | Method | `GetElevatorInDirection` | `Public` |
| `Elevator` | Method | `GetWorldSpaceFloorPosition` | `Public` |
| `Elevator` | Method | `HasFloorSocketConnection` | `Public` |
| `Elevator` | Property | `IsStatic` | `Public` |
| `Elevator` | Property | `IsTop` | `Public` |
| `Elevator` | Method | `IsValidFloor` | `Public` |
| `Elevator` | Field | `liftEntity` | `Public` |
| `Elevator` | Method | `LiftPositionToFloor` | `Public` |
| `Elevator` | Method | `OnMoveBegin` | `Public` |
| `Elevator` | Field | `previousPowerAmount` | `Public` |
| `Elevator` | Method | `RequestMoveLiftTo` | `Public` |
| `Elevator` | Method | `TimeToTravelDistance` | `Public` |
| `ElevatorStatic` | Method | `CallElevator` | `Public` |
| `ElevatorStatic` | Method | `ClearBusy` | `Public` |
| `ElevatorStatic` | Method | `ClearPowerOutput` | `Public` |
| `ElevatorStatic` | Method | `ElevatorAtFloor` | `Public` |
| `ElevatorStatic` | Field | `floorPositions` | `Public` |
| `ElevatorStatic` | Method | `GetWorldSpaceFloorPosition` | `Public` |
| `ElevatorStatic` | Property | `IsStatic` | `Public` |
| `ElevatorStatic` | Method | `IsValidFloor` | `Public` |
| `ElevatorStatic` | Method | `OnLiftArrivedAtFloor` | `Public` |
| `ElevatorStatic` | Method | `OnLiftLeavingFloor` | `Public` |
| `ElevatorStatic` | Method | `OnMoveBegin` | `Public` |
| `ElevatorStatic` | Field | `ownerElevator` | `Public` |
| `EntityComponent`1` | Field | `_baseEntity` | `Public` |
| `EntityComponent`1` | Property | `baseEntity` | `Public` |
| `EntityFuelSystem` | Field | `cachedHasFuel` | `Public` |
| `EntityFuelSystem` | Type | `EntityFuelSystem` | `Public` |
| `EntityFuelSystem` | Field | `fuelStorageInstance` | `Public` |
| `EntityFuelSystem` | Field | `isServer` | `Public` |
| `EntityFuelSystem` | Field | `nextFuelCheckTime` | `Public` |
| `EntityFuelSystem` | Field | `pendingFuel` | `Public` |
| `ExcavatorArm` | Field | `currentTurnThrottle` | `Public` |
| `ExcavatorArm` | Field | `lastMoveYaw` | `Public` |
| `ExcavatorArm` | Field | `movedAmount` | `Public` |
| `ExcavatorArm` | Field | `pendingResources` | `Public` |
| `ExcavatorArm` | Field | `resourceMiningIndex` | `Public` |
| `F15` | Field | `movePosition` | `Public` |
| `Facepunch.CardGames.CardGameController` | Method | `EndRound` | `Public` |
| `Facepunch.CardGames.CardGameController` | Method | `InvokeStartNewRound` | `Public` |
| `Facepunch.CardGames.CardGameController` | Method | `IsAtTable` | `Public` |
| `Facepunch.CardGames.CardGameController` | Method | `JoinTable` | `Public` |
| `Facepunch.CardGames.CardGameController` | Field | `localPlayerCards` | `Public` |
| `Facepunch.CardGames.CardGameController` | Property | `Owner` | `Public` |
| `Facepunch.CardGames.CardGameController` | Property | `PlayerData` | `Public` |
| `Facepunch.CardGames.CardGameController` | Method | `ReceivedInputFromPlayer` | `Public` |
| `Facepunch.CardGames.CardGameController` | Method | `RemoveScrapFromStorage` | `Public` |
| `Facepunch.CardGames.CardGameController` | Property | `ScrapItemID` | `Public` |
| `Facepunch.CardGames.CardGameController` | Method | `ServerPlaySound` | `Public` |
| `Facepunch.CardGames.CardGameController` | Property | `State` | `Public` |
| `Facepunch.CardGames.CardGameController` | Method | `TryStartNewRound` | `Public` |
| `Facepunch.CardGames.CardGameController` | Method | `UpdateAllAvailableInputs` | `Public` |
| `Facepunch.CardGames.CardPlayerData` | Property | `LeftRoundEarly` | `Public` |
| `Facepunch.CardGames.CardPlayerData` | Field | `scrapItemID` | `Public` |
| `Facepunch.CardGames.CardPlayerData` | Property | `SendCardDetails` | `Public` |
| `Facepunch.CardGames.CardPlayerData` | Property | `State` | `Public` |
| `Facepunch.CardGames.CardPlayerData` | Property | `UserID` | `Public` |
| `Facepunch.Output` | Method | `LogHandler` | `Public` |
| `Facepunch.RCon` | Field | `listenerNew` | `Public` |
| `FrankensteinPet` | Field | `nextAttackTime` | `Public` |
| `GameManager` | Field | `Clientside` | `Public` |
| `GameManager` | Field | `pool` | `Public` |
| `GameManager` | Field | `preProcessed` | `Public` |
| `GameManager` | Field | `Serverside` | `Public` |
| `GameManifest` | Field | `guidToObject` | `Public` |
| `GameManifest` | Field | `guidToPath` | `Public` |
| `GameManifest` | Method | `Invalidate` | `Public` |
| `GameManifest` | Field | `loadedManifest` | `Public` |
| `GameManifest` | Field | `pathToGuid` | `Public` |
| `GroundVehicle` | Field | `collisionEffect` | `Public` |
| `GroundVehicle` | Field | `engineController` | `Public` |
| `GroundVehicle` | Field | `engineStartupTime` | `Public` |
| `GroundVehicle` | Field | `waterloggedPoint` | `Public` |
| `GroundWatch` | Field | `fails` | `Public` |
| `GroundWatch` | Method | `OnPhysicsNeighbourChanged` | `Public` |
| `GrowableEntity` | Property | `Age` | `Public` |
| `GrowableEntity` | Method | `ApplyDeathRate` | `Public` |
| `GrowableEntity` | Field | `artificalLightQuality` | `Public` |
| `GrowableEntity` | Field | `artificialLightExposure` | `Public` |
| `GrowableEntity` | Field | `artificialTemperatureExposure` | `Public` |
| `GrowableEntity` | Field | `baseYieldIncreaseMultiplier` | `Public` |
| `GrowableEntity` | Method | `CalculateArtificialLightExposure` | `Public` |
| `GrowableEntity` | Method | `CalculateArtificialTemperature` | `Public` |
| `GrowableEntity` | Method | `CalculateSunExposure` | `Public` |
| `GrowableEntity` | Method | `CalculateTemperatureQuality` | `Public` |
| `GrowableEntity` | Method | `ConsumeWater` | `Public` |
| `GrowableEntity` | Property | `CurrentPickAmountFloat` | `Public` |
| `GrowableEntity` | Property | `currentStage` | `Public` |
| `GrowableEntity` | Field | `deathRatePerQuality` | `Public` |
| `GrowableEntity` | Property | `Fertilized` | `Public` |
| `GrowableEntity` | Field | `fertilizerGroundModifierBonus` | `Public` |
| `GrowableEntity` | Method | `GetArtificialLightExposure` | `Public` |
| `GrowableEntity` | Method | `GetGroundTypeValue` | `Public` |
| `GrowableEntity` | Method | `GetGrowthBonus` | `Public` |
| `GrowableEntity` | Method | `GiveFruit` | `Public` |
| `GrowableEntity` | Property | `GroundQuality` | `Public` |
| `GrowableEntity` | Property | `growDeltaTime` | `Public` |
| `GrowableEntity` | Field | `growthGeneSpeedMultiplier` | `Public` |
| `GrowableEntity` | Field | `hardinessGeneModifierBonus` | `Public` |
| `GrowableEntity` | Field | `hardinessGeneTemperatureModifierBonus` | `Public` |
| `GrowableEntity` | Field | `harvests` | `Public` |
| `GrowableEntity` | Property | `LightQuality` | `Public` |
| `GrowableEntity` | Field | `maxNonPlanterGroundQuality` | `Public` |
| `GrowableEntity` | Property | `OverallQuality` | `Public` |
| `GrowableEntity` | Field | `planter` | `Public` |
| `GrowableEntity` | Field | `planterGroundModifierBase` | `Public` |
| `GrowableEntity` | Method | `RunUpdate` | `Public` |
| `GrowableEntity` | Field | `seasons` | `Public` |
| `GrowableEntity` | Field | `stageAge` | `Public` |
| `GrowableEntity` | Property | `State` | `Public` |
| `GrowableEntity` | Field | `sunExposure` | `Public` |
| `GrowableEntity` | Method | `SunRaycast` | `Public` |
| `GrowableEntity` | Method | `TakeClones` | `Public` |
| `GrowableEntity` | Property | `TemperatureQuality` | `Public` |
| `GrowableEntity` | Field | `terrainTypeValue` | `Public` |
| `GrowableEntity` | Field | `underWater` | `Public` |
| `GrowableEntity` | Method | `UpdateAge` | `Public` |
| `GrowableEntity` | Method | `UpdateHealthAndYield` | `Public` |
| `GrowableEntity` | Method | `UpdateState` | `Public` |
| `GrowableEntity` | Property | `WaterConsumption` | `Public` |
| `GrowableEntity` | Field | `waterGeneRequirementMultiplier` | `Public` |
| `GrowableEntity` | Property | `WaterQuality` | `Public` |
| `GrowableEntity` | Property | `Yield` | `Public` |
| `GrowableEntity` | Field | `yieldGeneBonusMultiplier` | `Public` |
| `GrowableEntity` | Field | `yieldPool` | `Public` |
| `HackableLockedCrate` | Field | `hackSeconds` | `Public` |
| `HackableLockedCrate` | Field | `hasBeenOpened` | `Public` |
| `HackableLockedCrate` | Field | `hasLanded` | `Public` |
| `HackableLockedCrate` | Field | `mapMarkerInstance` | `Public` |
| `HackableLockedCrate` | Field | `originalHackerPlayer` | `Public` |
| `HackableLockedCrate` | Field | `originalHackerPlayerId` | `Public` |
| `HackableLockedCrate` | Field | `wasDropped` | `Public` |
| `HeldEntity` | Field | `genericVisible` | `Public` |
| `HeldEntity` | Field | `holsterVisible` | `Public` |
| `HeldEntity` | Field | `ownerItemUID` | `Public` |
| `HotAirBalloon` | Field | `avgTerrainHeight` | `Public` |
| `HotAirBalloon` | Method | `CheckGlobal` | `Public` |
| `HotAirBalloon` | Field | `currentBuoyancy` | `Public` |
| `HotAirBalloon` | Field | `Flag_CanModifyEquipment` | `Public` |
| `HotAirBalloon` | Field | `Flag_FullInflated` | `Public` |
| `HotAirBalloon` | Field | `Flag_Grounded` | `Public` |
| `HotAirBalloon` | Field | `Flag_HalfInflated` | `Public` |
| `HotAirBalloon` | Field | `Flag_HasFuel` | `Public` |
| `HotAirBalloon` | Field | `fuelSystem` | `Public` |
| `HotAirBalloon` | Field | `grounded` | `Public` |
| `HotAirBalloon` | Field | `lastFailedDecayPosition` | `Public` |
| `HotAirBalloon` | Field | `safeAreaOrigin` | `Public` |
| `HotAirBalloon` | Field | `safeAreaRadius` | `Public` |
| `HotAirBalloon` | Field | `sinceLastBlast` | `Public` |
| `HotAirBalloon` | Field | `spawnTime` | `Public` |
| `HumanNPC` | Field | `aimOverridePosition` | `Public` |
| `HumanNPC` | Property | `Brain` | `Public` |
| `HumanNPC` | Field | `cachedInfoZone` | `Public` |
| `HumanNPC` | Field | `lightsOn` | `Public` |
| `HumanNPC` | Field | `nextZoneSearchTime` | `Public` |
| `HumanNPC` | Field | `targetAimedDuration` | `Public` |
| `HuntingTrophy` | Field | `CurrentTrophyData` | `Public` |
| `IAIEventListener` | Type | `IAIEventListener` | `Public` |
| `IAIHungerAbove` | Type | `IAIHungerAbove` | `Public` |
| `IAIMounted` | Type | `IAIMounted` | `Public` |
| `IAISenses` | Type | `IAISenses` | `Public` |
| `IAISleep` | Type | `IAISleep` | `Public` |
| `IAITirednessAbove` | Type | `IAITirednessAbove` | `Public` |
| `IndividualSpawner` | Property | `IsSpawned` | `Public` |
| `IndividualSpawner` | Field | `nextSpawnTime` | `Public` |
| `IndividualSpawner` | Field | `oneTimeSpawner` | `Public` |
| `IndividualSpawner` | Field | `spawnInstance` | `Public` |
| `IndividualSpawner` | Method | `TryGetEntityBounds` | `Public` |
| `IndividualSpawner` | Method | `TrySpawnEntity` | `Public` |
| `IndustrialConveyor` | Field | `filterItems` | `Public` |
| `IndustrialConveyor` | Field | `mode` | `Public` |
| `IndustrialCrafter` | Field | `_inventory` | `Public` |
| `IndustrialCrafter` | Method | `CreateInventory` | `Public` |
| `IndustrialCrafter` | Property | `IItemContainerEntity.inventory` | `Public` |
| `IndustrialStorageAdaptor` | Field | `_cachedParent` | `Public` |
| `IndustrialStorageAdaptor` | Field | `cachedContainer` | `Public` |
| `InstantCameraTool` | Field | `_sinceLastPhoto` | `Public` |
| `InvisibleVendingMachine` | Field | `allMachines` | `Public` |
| `InvisibleVendingMachine` | Field | `cachedShopKeeper` | `Public` |
| `InvisibleVendingMachine` | Method | `CheckSellOrderRefresh` | `Public` |
| `InvisibleVendingMachine` | Field | `nextOrderRefresh` | `Public` |
| `IOEntity` | Field | `_processQueueProfilerString` | `Public` |
| `IOEntity` | Field | `_processQueues` | `Public` |
| `IOEntity` | Field | `cachedOutputsUsed` | `Public` |
| `IOEntity` | Field | `currentEnergy` | `Public` |
| `IOEntity` | Field | `ensureOutputsUpdated` | `Public` |
| `IOEntity` | Field | `lastEnergy` | `Public` |
| `IOEntity` | Field | `lastPassthroughEnergy` | `Public` |
| `IOEntity` | Field | `lastUpdateBlockedFrame` | `Public` |
| `IOEntity` | Field | `lastUpdateTime` | `Public` |
| `IOEntity` | Method | `ShouldUpdateOutputs` | `Public` |
| `Item` | Field | `_condition` | `Public` |
| `Item` | Field | `_maxCondition` | `Public` |
| `Item` | Method | `DoRemove` | `Public` |
| `Item` | Method | `RemoveFromWorld` | `Public` |
| `ItemBasedFlowRestrictor` | Field | `inventory` | `Public` |
| `ItemContainer` | Field | `availableSlots` | `Public` |
| `ItemContainer` | Method | `Clear` | `Public` |
| `ItemContainer` | Method | `FindContainer` | `Public` |
| `ItemContainer` | Method | `FindPosition` | `Public` |
| `ItemCrafter` | Method | `DoesHaveUsableItem` | `Public` |
| `ItemCrafter` | Method | `FinishCrafting` | `Public` |
| `ItemDefinition` | Field | `_skins2` | `Public` |
| `ItemDefinition` | Property | `ItemModBurnable` | `Public` |
| `ItemDefinition` | Property | `ItemModCookable` | `Public` |
| `ItemDefinition` | Property | `ItemModWearable` | `Public` |
| `Kayak` | Method | `BoatDecay` | `Public` |
| `Kayak` | Method | `CalculateDesiredDrag` | `Public` |
| `Kayak` | Method | `DoPushAction` | `Public` |
| `Kayak` | Field | `fixedDragUpdate` | `Public` |
| `Kayak` | Method | `GetPaddlePoint` | `Public` |
| `Kayak` | Method | `IsInWater` | `Public` |
| `Kayak` | Field | `playerPaddleCooldowns` | `Public` |
| `Kayak` | Field | `timeSinceLastUsed` | `Public` |
| `KeyLock` | Field | `firstKeyCreated` | `Public` |
| `KeyLock` | Field | `keyCode` | `Public` |
| `LargeShredder` | Field | `isShredding` | `Public` |
| `LargeShredder` | Field | `shredStartTime` | `Public` |
| `LegacyShelter` | Field | `lastInteractedWithDoor` | `Public` |
| `LiquidWeapon` | Field | `cooldownTime` | `Public` |
| `LiquidWeapon` | Field | `pressure` | `Public` |
| `Locker` | Field | `attireSize` | `Public` |
| `Locker` | Field | `backpackSlotIndex` | `Public` |
| `Locker` | Field | `beltSize` | `Public` |
| `Locker` | Field | `columnSize` | `Public` |
| `Locker` | Method | `DoesWearableConflictWithRow` | `Public` |
| `Locker` | Method | `GetRowType` | `Public` |
| `Locker` | Method | `IsBackpackSlot` | `Public` |
| `Locker` | Field | `setSize` | `Public` |
| `Locker/RowType` | Type | `RowType` | `Public` |
| `LockOnLauncher` | Field | `lockConeDot` | `Public` |
| `LockOnLauncher` | Field | `lockRange` | `Public` |
| `LockOnLauncher` | Field | `timeToLock` | `Public` |
| `LockOnLauncher` | Field | `timeToLoseLock` | `Public` |
| `MagnetCrane` | Field | `arm1Speed` | `Public` |
| `MagnetCrane` | Field | `arm2Speed` | `Public` |
| `MagnetCrane` | Field | `carPhysics` | `Public` |
| `MagnetCrane` | Field | `carSettings` | `Public` |
| `MagnetCrane` | Field | `engineKW` | `Public` |
| `MagnetCrane` | Field | `extensionArmState` | `Public` |
| `MagnetCrane` | Field | `extensionInput` | `Public` |
| `MagnetCrane` | Field | `extensionMove` | `Public` |
| `MagnetCrane` | Field | `handbrakeOn` | `Public` |
| `MagnetCrane` | Field | `idleFuelPerSec` | `Public` |
| `MagnetCrane` | Field | `lastDamagePos` | `Public` |
| `MagnetCrane` | Field | `lastDrivenTime` | `Public` |
| `MagnetCrane` | Field | `lastExtensionArmState` | `Public` |
| `MagnetCrane` | Field | `lastFixedUpdateTime` | `Public` |
| `MagnetCrane` | Field | `lastRaiseArmState` | `Public` |
| `MagnetCrane` | Field | `lastYawState` | `Public` |
| `MagnetCrane` | Field | `Magnet` | `Public` |
| `MagnetCrane` | Field | `magnetDamage` | `Public` |
| `MagnetCrane` | Field | `maxDistanceFromOrigin` | `Public` |
| `MagnetCrane` | Field | `maxFuelPerSec` | `Public` |
| `MagnetCrane` | Field | `myRigidbody` | `Public` |
| `MagnetCrane` | Field | `nextSelfHealTime` | `Public` |
| `MagnetCrane` | Field | `nextToggleTime` | `Public` |
| `MagnetCrane` | Field | `raiseArmInput` | `Public` |
| `MagnetCrane` | Field | `raiseArmMove` | `Public` |
| `MagnetCrane` | Field | `raiseArmState` | `Public` |
| `MagnetCrane` | Field | `selfDamageEffect` | `Public` |
| `MagnetCrane` | Field | `serverTerrainHandler` | `Public` |
| `MagnetCrane` | Field | `spawnOrigin` | `Public` |
| `MagnetCrane` | Field | `steerInput` | `Public` |
| `MagnetCrane` | Field | `throttleInput` | `Public` |
| `MagnetCrane` | Field | `turnYawSpeed` | `Public` |
| `MagnetCrane` | Field | `yawInput` | `Public` |
| `MagnetCrane` | Field | `yawMove` | `Public` |
| `MagnetCrane` | Field | `yawState` | `Public` |
| `MarketTerminal` | Field | `_onCurrencyRemovedCached` | `Public` |
| `MarketTerminal` | Field | `_onItemPurchasedCached` | `Public` |
| `Megaphone` | Method | `UpdateItemCondition` | `Public` |
| `MetabolismAttribute` | Field | `lastValue` | `Public` |
| `MiningQuarry` | Field | `_linkedDeposit` | `Public` |
| `MiningQuarry` | Method | `SetOn` | `Public` |
| `MixingTable` | Field | `currentProductionItem` | `Public` |
| `MixingTable` | Field | `currentQuantity` | `Public` |
| `MixingTable` | Field | `lastTickTimestamp` | `Public` |
| `MixingTable` | Method | `ProduceItem` | `Public` |
| `MixingTable` | Property | `RemainingMixTime` | `Public` |
| `MixingTable` | Method | `StartMixing` | `Public` |
| `MixingTable` | Method | `TickMix` | `Public` |
| `MixingTable` | Property | `TotalMixTime` | `Public` |
| `MLRS` | Property | `CanBeUsed` | `Public` |
| `MLRS` | Property | `CanFire` | `Public` |
| `MLRS` | Property | `CurGravityMultiplier` | `Public` |
| `MLRS` | Method | `EndFiring` | `Public` |
| `MLRS` | Method | `Fire` | `Public` |
| `MLRS` | Method | `FireNextRocket` | `Public` |
| `MLRS` | Method | `GetDashboardContainer` | `Public` |
| `MLRS` | Method | `GetRocketContainer` | `Public` |
| `MLRS` | Method | `GetSurfaceHeight` | `Public` |
| `MLRS` | Method | `HitPosToRotation` | `Public` |
| `MLRS` | Property | `HRotation` | `Public` |
| `MLRS` | Field | `hRotSpeed` | `Public` |
| `MLRS` | Property | `IsRealigning` | `Public` |
| `MLRS` | Field | `lastSentTargetHitPos` | `Public` |
| `MLRS` | Field | `lastSentTrueHitPos` | `Public` |
| `MLRS` | Field | `nextRocketIndex` | `Public` |
| `MLRS` | Method | `ProjectileDistToSpeed` | `Public` |
| `MLRS` | Field | `radiusModIndex` | `Public` |
| `MLRS` | Property | `RocketAmmoCount` | `Public` |
| `MLRS` | Field | `rocketBaseGravity` | `Public` |
| `MLRS` | Field | `rocketOwnerRef` | `Public` |
| `MLRS` | Field | `rocketSpeed` | `Public` |
| `MLRS` | Field | `rocketTubes` | `Public` |
| `MLRS` | Method | `SetRepaired` | `Public` |
| `MLRS` | Method | `SetUserTargetHitPos` | `Public` |
| `MLRS` | Field | `timeSinceBroken` | `Public` |
| `MLRS` | Property | `TrueHitPos` | `Public` |
| `MLRS` | Field | `trueTargetHitPos` | `Public` |
| `MLRS` | Method | `TryGetAimingModule` | `Public` |
| `MLRS` | Property | `UserTargetHitPos` | `Public` |
| `MLRS` | Property | `VRotation` | `Public` |
| `MLRS` | Field | `vRotMax` | `Public` |
| `MLRS` | Field | `vRotSpeed` | `Public` |
| `ModularCar` | Field | `airbourneCOMMultiplier` | `Public` |
| `ModularCar` | Field | `cachedFuelFraction` | `Public` |
| `ModularCar` | Method | `CanPushNow` | `Public` |
| `ModularCar` | Field | `carPhysics` | `Public` |
| `ModularCar` | Field | `carSettings` | `Public` |
| `ModularCar` | Field | `damageShowingRenderers` | `Public` |
| `ModularCar` | Field | `deathDamageCounter` | `Public` |
| `ModularCar` | Method | `DecayTick` | `Public` |
| `ModularCar` | Method | `DoCollisionDamage` | `Public` |
| `ModularCar` | Method | `DoServerDestroy` | `Public` |
| `ModularCar` | Field | `driverSeatInputs` | `Public` |
| `ModularCar` | Method | `GetCOMMultiplier` | `Public` |
| `ModularCar` | Field | `groundedCOMMultiplier` | `Public` |
| `ModularCar` | Field | `hurtTriggerFront` | `Public` |
| `ModularCar` | Field | `hurtTriggerMinSpeed` | `Public` |
| `ModularCar` | Field | `hurtTriggerRear` | `Public` |
| `ModularCar` | Field | `immortalProtection` | `Public` |
| `ModularCar` | Field | `lastEngineOnTime` | `Public` |
| `ModularCar` | Field | `lastSetEngineState` | `Public` |
| `ModularCar` | Method | `ModuleEntityAdded` | `Public` |
| `ModularCar` | Method | `ModuleEntityRemoved` | `Public` |
| `ModularCar` | Field | `mortalProtection` | `Public` |
| `ModularCar` | Field | `prevCOMMultiplier` | `Public` |
| `ModularCar` | Field | `prevPosition` | `Public` |
| `ModularCar` | Field | `prevRotation` | `Public` |
| `ModularCar` | Method | `PropagateDamageToModules` | `Public` |
| `ModularCar` | Method | `RefreshChassisProtectionState` | `Public` |
| `ModularCar` | Method | `RefreshEngineState` | `Public` |
| `ModularCar` | Method | `RollOffDriveForce` | `Public` |
| `ModularCar` | Field | `serverTerrainHandler` | `Public` |
| `ModularCar` | Method | `SpawnPreassignedModules` | `Public` |
| `ModularCar` | Field | `spawnSettings` | `Public` |
| `ModularCar` | Field | `timeSinceDeath` | `Public` |
| `ModularCar` | Method | `UpdateClients` | `Public` |
| `ModularCarCodeLock` | Field | `owner` | `Public` |
| `ModularCarGarage` | Property | `carOccupant` | `Public` |
| `ModularCarGarage` | Method | `DoServerDestroy` | `Public` |
| `ModularCarGarage` | Field | `downPos` | `Public` |
| `ModularCarGarage` | Method | `EditableOccupantEntered` | `Public` |
| `ModularCarGarage` | Method | `EditableOccupantLeft` | `Public` |
| `ModularCarGarage` | Method | `FinishDestroyingChassis` | `Public` |
| `ModularCarGarage` | Method | `FixedUpdate` | `Public` |
| `ModularCarGarage` | Method | `GrabOccupant` | `Public` |
| `ModularCarGarage` | Property | `HasDriveableOccupant` | `Public` |
| `ModularCarGarage` | Property | `HasEditableOccupant` | `Public` |
| `ModularCarGarage` | Property | `HasOccupant` | `Public` |
| `ModularCarGarage` | Field | `inUseLight` | `Public` |
| `ModularCarGarage` | Field | `liftLoopSoundDef` | `Public` |
| `ModularCarGarage` | Field | `liftMoveTime` | `Public` |
| `ModularCarGarage` | Field | `lockedOccupant` | `Public` |
| `ModularCarGarage` | Field | `lootingPlayers` | `Public` |
| `ModularCarGarage` | Field | `magnetSnap` | `Public` |
| `ModularCarGarage` | Method | `MoveLift` | `Public` |
| `ModularCarGarage` | Method | `MoveLiftDown` | `Public` |
| `ModularCarGarage` | Method | `MoveLiftUp` | `Public` |
| `ModularCarGarage` | Field | `needsElectricity` | `Public` |
| `ModularCarGarage` | Property | `OccupantLockState` | `Public` |
| `ModularCarGarage` | Field | `occupantTrigger` | `Public` |
| `ModularCarGarage` | Property | `PlatformIsOccupied` | `Public` |
| `ModularCarGarage` | Field | `poweredLight` | `Public` |
| `ModularCarGarage` | Field | `recycleDropPos` | `Public` |
| `ModularCarGarage` | Field | `recycleEfficiency` | `Public` |
| `ModularCarGarage` | Method | `RefreshLiftState` | `Public` |
| `ModularCarGarage` | Method | `RefreshLoot` | `Public` |
| `ModularCarGarage` | Method | `RefreshOnOffState` | `Public` |
| `ModularCarGarage` | Method | `ReleaseOccupant` | `Public` |
| `ModularCarGarage` | Method | `SetOccupantState` | `Public` |
| `ModularCarGarage` | Method | `StopChassisDestroy` | `Public` |
| `ModularCarGarage` | Method | `UpdateCarOccupant` | `Public` |
| `ModularCarGarage` | Method | `UpdateOccupantMode` | `Public` |
| `ModularCarGarage` | Field | `vehicleLift` | `Public` |
| `ModularCarGarage` | Field | `vehicleLiftAnim` | `Public` |
| `ModularCarGarage` | Field | `vehicleLiftPos` | `Public` |
| `ModularCarGarage` | Method | `WakeNearbyRigidbodies` | `Public` |
| `ModularVehicleShopFront` | Field | `maxUseDistance` | `Public` |
| `ModularVehicleShopFront` | Method | `WithinUseDistance` | `Public` |
| `MonumentNavMesh` | Field | `agentTypeId` | `Public` |
| `MonumentNavMesh` | Field | `HasBuildOperationStarted` | `Public` |
| `MotorRowboat` | Method | `CanPushNow` | `Public` |
| `MotorRowboat` | Method | `DoPushAction` | `Public` |
| `MotorRowboat` | Field | `fuelSystem` | `Public` |
| `MotorRowboat` | Field | `maxVelForStationaryDismount` | `Public` |
| `MotorRowboat` | Field | `submergeFractionMinimum` | `Public` |
| `MotorRowboat` | Field | `timeSinceLastUsedFuel` | `Public` |
| `NeonSign` | Field | `animationLoopAction` | `Public` |
| `NeonSign` | Field | `animationSpeed` | `Public` |
| `NeonSign` | Field | `currentFrame` | `Public` |
| `NeonSign` | Method | `EnsureInitialized` | `Public` |
| `NeonSign` | Field | `frameLighting` | `Public` |
| `NeonSign` | Field | `isAnimating` | `Public` |
| `NPCAutoTurret` | Method | `Ignore` | `Public` |
| `NPCPlayer` | Field | `lastGunShotTime` | `Public` |
| `NPCPlayer` | Field | `lastPos` | `Public` |
| `NPCPlayer` | Field | `nextTriggerTime` | `Public` |
| `NPCPlayer` | Field | `spawnPos` | `Public` |
| `NPCPlayer` | Field | `triggerEndTime` | `Public` |
| `NPCShopKeeper` | Field | `greetDir` | `Public` |
| `NPCShopKeeper` | Field | `initialFacingDir` | `Public` |
| `NPCShopKeeper` | Field | `lastWavedAtPlayer` | `Public` |
| `NPCTalking` | Field | `lastActionPlayer` | `Public` |
| `NPCTalking` | Field | `maxConversationDistance` | `Public` |
| `OreResourceEntity` | Field | `_hotSpot` | `Public` |
| `OreResourceEntity` | Field | `bonusesSpawned` | `Public` |
| `OreResourceEntity` | Field | `lastNodeDir` | `Public` |
| `OreResourceEntity` | Method | `UpdateNetworkStage` | `Public` |
| `PaintedItemStorageEntity` | Field | `_currentImageCrc` | `Public` |
| `Parachute` | Field | `collisionDeath` | `Public` |
| `Parachute` | Field | `collisionImpulse` | `Public` |
| `Parachute` | Field | `collisionLocalPos` | `Public` |
| `Parachute` | Field | `collisionWorldNormal` | `Public` |
| `Parachute` | Method | `DelayedDismount` | `Public` |
| `Parachute` | Method | `ProcessDeath` | `Public` |
| `PatrolHelicopter` | Field | `flightEngineGainMod` | `Public` |
| `PatrolHelicopter` | Field | `flightThwopsGainMod` | `Public` |
| `PatrolHelicopter` | Field | `lastNetworkUpdate` | `Public` |
| `PatrolHelicopter` | Field | `myAI` | `Public` |
| `PatrolHelicopterAI` | Field | `dangerZones` | `Public` |
| `PatrolHelicopterAI` | Method | `GetRandomPatrolDestination` | `Public` |
| `PatrolHelicopterAI` | Field | `isDead` | `Public` |
| `PatrolHelicopterAI` | Method | `IsInDangerZone` | `Public` |
| `PatrolHelicopterAI` | Method | `IsInNoGoZone` | `Public` |
| `PatrolHelicopterAI` | Field | `isRetiring` | `Public` |
| `PatrolHelicopterAI` | Field | `lastDamageTime` | `Public` |
| `PatrolHelicopterAI` | Field | `lastNapalmTime` | `Public` |
| `PatrolHelicopterAI` | Field | `lastRocketTime` | `Public` |
| `PatrolHelicopterAI` | Field | `lastStrafeTime` | `Public` |
| `PatrolHelicopterAI` | Field | `leftTubeFiredLast` | `Public` |
| `PatrolHelicopterAI` | Method | `MakeZone` | `Public` |
| `PatrolHelicopterAI` | Field | `maxOrbitDuration` | `Public` |
| `PatrolHelicopterAI` | Field | `maxRockets` | `Public` |
| `PatrolHelicopterAI` | Field | `noGoZones` | `Public` |
| `PatrolHelicopterAI` | Field | `numRocketsLeft` | `Public` |
| `PatrolHelicopterAI` | Field | `puttingDistance` | `Public` |
| `PatrolHelicopterAI` | Field | `spawnTime` | `Public` |
| `PatrolHelicopterAI` | Field | `strafe_approach_range` | `Public` |
| `PatrolHelicopterAI` | Field | `strafe_firing_range` | `Public` |
| `PatrolHelicopterAI` | Field | `strafe_target_position` | `Public` |
| `PatrolHelicopterAI` | Field | `timeBetweenRockets` | `Public` |
| `PatrolHelicopterAI/DangerZone` | Type | `DangerZone` | `Public` |
| `PatternFirework` | Method | `GetShellFuseLength` | `Public` |
| `PhoneController` | Field | `<savedNumbers>k__BackingField` | `Public` |
| `PhoneController` | Field | `<serverState>k__BackingField` | `Public` |
| `PhotoFrame` | Field | `_overlayTextureCrc` | `Public` |
| `PhotoFrame` | Field | `_photoEntity` | `Public` |
| `PlaceMonument/SpawnInfo` | Type | `SpawnInfo` | `Public` |
| `PlaceMonuments` | Field | `Attempts` | `Public` |
| `PlaceMonuments` | Field | `GroupCandidates` | `Public` |
| `PlaceMonuments` | Field | `IndividualCandidates` | `Public` |
| `PlaceMonuments/SpawnInfo` | Type | `SpawnInfo` | `Public` |
| `PlaceMonumentsOffshore` | Method | `CheckRadius` | `Public` |
| `PlaceMonumentsRoadside` | Field | `GroupCandidates` | `Public` |
| `PlaceMonumentsRoadside` | Field | `IndividualCandidates` | `Public` |
| `PlaceMonumentsRoadside` | Field | `rot90` | `Public` |
| `PlaceMonumentsRoadside/SpawnInfo` | Type | `SpawnInfo` | `Public` |
| `PlaceMonumentsRoadside/SpawnInfoGroup` | Type | `SpawnInfoGroup` | `Public` |
| `PlanterBox` | Field | `artificialLightExposure` | `Public` |
| `PlanterBox` | Method | `CalculateArtificialLightExposure` | `Public` |
| `PlanterBox` | Method | `CalculateArtificialTemperature` | `Public` |
| `PlanterBox` | Method | `CalculatePlantTemperature` | `Public` |
| `PlanterBox` | Method | `CalculateRainFactor` | `Public` |
| `PlanterBox` | Method | `CalculateSunExposure` | `Public` |
| `PlanterBox` | Field | `plantArtificalTemperature` | `Public` |
| `PlanterBox` | Field | `plantTemperature` | `Public` |
| `PlanterBox` | Field | `sunExposure` | `Public` |
| `PlayerBlueprints` | Method | `Reset` | `Public` |
| `PlayerBlueprints` | Method | `UnlockAll` | `Public` |
| `PlayerDetectionTrigger` | Method | `InterestedInObject` | `Public` |
| `PlayerDetectionTrigger` | Method | `OnEmpty` | `Public` |
| `PlayerDetectionTrigger` | Method | `OnObjects` | `Public` |
| `PlayerHelicopter` | Method | `ApplyForceAtWheels` | `Public` |
| `PlayerHelicopter` | Method | `ApplyForceWithoutWheels` | `Public` |
| `PlayerHelicopter` | Field | `brakeForceConstant` | `Public` |
| `PlayerHelicopter` | Field | `cachedFuelFraction` | `Public` |
| `PlayerHelicopter` | Property | `cachedPitch` | `Public` |
| `PlayerHelicopter` | Property | `cachedRoll` | `Public` |
| `PlayerHelicopter` | Property | `cachedYaw` | `Public` |
| `PlayerHelicopter` | Method | `CanPushNow` | `Public` |
| `PlayerHelicopter` | Method | `ClearRadarLock` | `Public` |
| `PlayerHelicopter` | Method | `ClearRadarWarning` | `Public` |
| `PlayerHelicopter` | Method | `DisablePushing` | `Public` |
| `PlayerHelicopter` | Method | `DoPushAction` | `Public` |
| `PlayerHelicopter` | Field | `engineController` | `Public` |
| `PlayerHelicopter` | Field | `fuelGaugeMax` | `Public` |
| `PlayerHelicopter` | Field | `fuelPerSec` | `Public` |
| `PlayerHelicopter` | Field | `fuelStoragePrefab` | `Public` |
| `PlayerHelicopter` | Field | `isPushing` | `Public` |
| `PlayerHelicopter` | Field | `lastEngineOnTime` | `Public` |
| `PlayerHelicopter` | Field | `maxPitchAnim` | `Public` |
| `PlayerHelicopter` | Field | `maxRollAnim` | `Public` |
| `PlayerHelicopter` | Field | `maxRotorSpeed` | `Public` |
| `PlayerHelicopter` | Field | `maxYawAnim` | `Public` |
| `PlayerHelicopter` | Field | `motorForceConstant` | `Public` |
| `PlayerHelicopter` | Field | `rotorBlurThreshold` | `Public` |
| `PlayerHelicopter` | Field | `timeSinceCachedFuelFraction` | `Public` |
| `PlayerHelicopter` | Field | `timeUntilMaxRotorSpeed` | `Public` |
| `PlayerHelicopter` | Field | `waterSample` | `Public` |
| `PlayerHelicopter` | Field | `wheels` | `Public` |
| `PlayerHelicopter/Wheel` | Type | `Wheel` | `Public` |
| `PlayerInventory` | Method | `CanEquipParachute` | `Public` |
| `PlayerInventory` | Method | `CanMoveItemsFrom` | `Public` |
| `PlayerInventory` | Method | `CanReplaceBackpack` | `Public` |
| `PlayerInventory` | Method | `CanWearItem` | `Public` |
| `PlayerInventory` | Method | `OnContentsDirty` | `Public` |
| `PlayerLoot` | Method | `MarkDirty` | `Public` |
| `PlayerLoot` | Field | `PositionChecks` | `Public` |
| `PlayerStatistics` | Field | `forPlayer` | `Public` |
| `PowerCounter` | Field | `counterNumber` | `Public` |
| `PowerCounter` | Field | `targetCounterNumber` | `Public` |
| `PoweredRemoteControlEntity` | Method | `CanChangeID` | `Public` |
| `PoweredRemoteControlEntity` | Property | `ControllingViewerId` | `Public` |
| `PoweredRemoteControlEntity` | Property | `ViewerCount` | `Public` |
| `PrefabAttribute/Library` | Field | `prefabs` | `Public` |
| `PrefabPreProcess` | Field | `cleanupList` | `Public` |
| `PrefabPreProcess` | Field | `destroyList` | `Public` |
| `PrefabPreProcess` | Method | `DoCleanup` | `Public` |
| `PrefabPreProcess` | Field | `prefabList` | `Public` |
| `PrefabPreProcess` | Method | `RunCleanupQueue` | `Public` |
| `PuzzleReset` | Field | `resetTimeElapsed` | `Public` |
| `RadialSpawnPoint` | Field | `radius` | `Public` |
| `ReactiveTarget` | Field | `knockdownHealth` | `Public` |
| `RecorderTool` | Property | `cachedCassette` | `Public` |
| `Recycler` | Field | `scrapRemainder` | `Public` |
| `RelationshipManager/PlayerTeam` | Field | `onlineMemberConnections` | `Public` |
| `RemoteControlEntity` | Method | `CanChangeID` | `Public` |
| `RemoteControlEntity` | Property | `ControllingViewerId` | `Public` |
| `RemoteControlEntity` | Property | `ViewerCount` | `Public` |
| `ResearchTable` | Field | `user` | `Public` |
| `ResourceEntity` | Field | `health` | `Public` |
| `RidableHorse` | Field | `baseHorseProtection` | `Public` |
| `RidableHorse` | Field | `currentBreed` | `Public` |
| `RidableHorse` | Field | `currentHitch` | `Public` |
| `RidableHorse` | Field | `equipmentSpeedMod` | `Public` |
| `RidableHorse` | Field | `kmDistance` | `Public` |
| `RidableHorse` | Field | `riderProtection` | `Public` |
| `RidableHorse` | Field | `tempDistanceTravelled` | `Public` |
| `RidableHorse2` | Field | `baseHorseProtection` | `Public` |
| `RidableHorse2` | Field | `currentBreed` | `Public` |
| `RidableHorse2` | Field | `currentBreedIndex` | `Public` |
| `RidableHorse2` | Field | `currentHitch` | `Public` |
| `RidableHorse2` | Field | `equipmentSpeedMod` | `Public` |
| `RidableHorse2` | Field | `kmDistance` | `Public` |
| `RidableHorse2` | Field | `lastEatTime` | `Public` |
| `RidableHorse2` | Field | `nextDecayTime` | `Public` |
| `RidableHorse2` | Field | `riderProtection` | `Public` |
| `RidableHorse2` | Field | `tempDistanceTravelled` | `Public` |
| `Rust.Modular.EngineStorage` | Property | `accelerationBoostPercent` | `Public` |
| `Rust.Modular.EngineStorage` | Field | `accelerationBoostSlots` | `Public` |
| `Rust.Modular.EngineStorage` | Field | `allEngineItems` | `Public` |
| `Rust.Modular.EngineStorage` | Property | `fuelEconomyBoostPercent` | `Public` |
| `Rust.Modular.EngineStorage` | Field | `fuelEconomyBoostSlots` | `Public` |
| `Rust.Modular.EngineStorage` | Method | `GetContainerItemsValueFor` | `Public` |
| `Rust.Modular.EngineStorage` | Method | `GetTierValue` | `Public` |
| `Rust.Modular.EngineStorage` | Method | `GetValidSlot` | `Public` |
| `Rust.Modular.EngineStorage` | Property | `isUsable` | `Public` |
| `Rust.Modular.EngineStorage` | Property | `topSpeedBoostPercent` | `Public` |
| `Rust.Modular.EngineStorage` | Field | `topSpeedBoostSlots` | `Public` |
| `SamSite` | Field | `ammoItem` | `Public` |
| `SamSite` | Method | `ClearTarget` | `Public` |
| `SamSite` | Field | `currentTarget` | `Public` |
| `SamSite` | Field | `currentTubeIndex` | `Public` |
| `SamSite` | Field | `firedCount` | `Public` |
| `SamSite` | Field | `lastAmmoCount` | `Public` |
| `SamSite` | Field | `lastTargetVisibleTime` | `Public` |
| `SamSite` | Field | `lockOnTime` | `Public` |
| `SamSite` | Method | `MarkIODirty` | `Public` |
| `SamSite` | Field | `mostRecentTargetType` | `Public` |
| `SamSite` | Method | `SetTarget` | `Public` |
| `SantaSleigh` | Field | `dropPosition` | `Public` |
| `ScarecrowNPC` | Property | `Brain` | `Public` |
| `ScientistNPC` | Field | `lastAlertedTime` | `Public` |
| `SearchLight` | Field | `aimDir` | `Public` |
| `SearchLight` | Field | `mountedPlayer` | `Public` |
| `ServerMgr` | Field | `restartCoroutine` | `Public` |
| `ServerProjectile` | Property | `CurrentVelocity` | `Public` |
| `ServerProjectile` | Field | `impacted` | `Public` |
| `ServerProjectile` | Field | `swimRandom` | `Public` |
| `ServerUsers` | Field | `users` | `Public` |
| `Signage` | Method | `EnsureInitialized` | `Public` |
| `Signage` | Method | `LogEdit` | `Public` |
| `SimplePrivilege` | Method | `AtMaxAuthCapacity` | `Public` |
| `SimplePrivilege` | Field | `Flag_MaxAuths` | `Public` |
| `SimplePrivilege` | Method | `UpdateMaxAuthCapacity` | `Public` |
| `SimpleShark` | Field | `nextAttackTime` | `Public` |
| `Sled` | Method | `ApplyInitialForce` | `Public` |
| `Sled` | Field | `BrakeOn` | `Public` |
| `Sled` | Field | `cachedMaterial` | `Public` |
| `Sled` | Field | `DecayFrequency` | `Public` |
| `Sled` | Method | `DecayOverTime` | `Public` |
| `Sled` | Method | `GetPhysicMaterial` | `Public` |
| `Sled` | Field | `initialForceScale` | `Public` |
| `Sled` | Field | `IsGrounded` | `Public` |
| `Sled` | Field | `lastNudge` | `Public` |
| `Sled` | Field | `leftIce` | `Public` |
| `Sled` | Field | `OnSand` | `Public` |
| `Sled` | Field | `OnSnow` | `Public` |
| `Sled` | Field | `terrainHandler` | `Public` |
| `Sled` | Method | `UpdateGroundedFlag` | `Public` |
| `Sled` | Method | `UpdatePhysicsMaterial` | `Public` |
| `SleepingBag` | Method | `DoServerDestroy` | `Public` |
| `SleepingBag` | Method | `SetDeployedBy` | `Public` |
| `SleepingBag` | Field | `unlockTime` | `Public` |
| `SmartAlarm` | Field | `_lastSentTime` | `Public` |
| `SmartAlarm` | Field | `_notificationBody` | `Public` |
| `SmartAlarm` | Field | `_notificationTitle` | `Public` |
| `Snowmobile` | Field | `airControlPower` | `Public` |
| `Snowmobile` | Field | `airControlStability` | `Public` |
| `Snowmobile` | Field | `badTerrainDrag` | `Public` |
| `Snowmobile` | Field | `carPhysics` | `Public` |
| `Snowmobile` | Field | `carSettings` | `Public` |
| `Snowmobile` | Field | `engineKW` | `Public` |
| `Snowmobile` | Field | `hurtTriggerFront` | `Public` |
| `Snowmobile` | Field | `hurtTriggerMinSpeed` | `Public` |
| `Snowmobile` | Field | `hurtTriggerRear` | `Public` |
| `Snowmobile` | Field | `idleFuelPerSec` | `Public` |
| `Snowmobile` | Field | `maxFuelPerSec` | `Public` |
| `Snowmobile` | Field | `prevTerrainModDrag` | `Public` |
| `Snowmobile` | Field | `riderProtection` | `Public` |
| `Snowmobile` | Field | `serverTerrainHandler` | `Public` |
| `Snowmobile` | Field | `timeSinceLastUsed` | `Public` |
| `Snowmobile` | Field | `timeSinceTerrainModCheck` | `Public` |
| `SpawnDistribution` | Field | `Count` | `Public` |
| `SpawnDistribution` | Field | `Density` | `Public` |
| `SpawnGroup` | Field | `fillOnSpawn` | `Public` |
| `SpawnGroup` | Field | `spawnClock` | `Public` |
| `SpawnGroup` | Field | `spawnInstances` | `Public` |
| `SpawnGroup` | Field | `spawnPoints` | `Public` |
| `SpawnHandler` | Field | `AllSpawnPopulations` | `Public` |
| `SpawnHandler` | Field | `CharDistribution` | `Public` |
| `SpawnHandler` | Field | `population2distribution` | `Public` |
| `SpawnHandler` | Field | `SpawnDistributions` | `Public` |
| `SpawnHandler` | Field | `SpawnGroups` | `Public` |
| `SpawnPointInstance` | Field | `parentSpawnPoint` | `Public` |
| `SpawnPointInstance` | Field | `parentSpawnPointUser` | `Public` |
| `SpawnPopulationBase` | Method | `Initialize` | `Public` |
| `SpawnPopulationBase` | Field | `numToSpawn` | `Public` |
| `SpawnPopulationBase` | Field | `Prefabs` | `Public` |
| `SphereEntity` | Method | `Update` | `Public` |
| `SphereEntity` | Method | `UpdateScale` | `Public` |
| `SprayCanSpray` | Method | `ApplyOutOfAuthConditionPenalty` | `Public` |
| `SprayCanSpray` | Method | `Menu_WaterClear_ShowIf` | `Public` |
| `SprayCanSpray` | Method | `RainCheck` | `Public` |
| `SprayCanSpray_Freehand` | Field | `colour` | `Public` |
| `SprayCanSpray_Freehand` | Method | `CopyPoints` | `Public` |
| `SprayCanSpray_Freehand` | Field | `editingPlayer` | `Public` |
| `SprayCanSpray_Freehand` | Method | `TimeoutEditing` | `Public` |
| `SprayCanSpray_Freehand` | Field | `width` | `Public` |
| `Sprinkler` | Field | `currentFuelType` | `Public` |
| `StabilityEntity/Support` | Type | `Support` | `Public` |
| `StagedResourceEntity` | Method | `UpdateNetworkStage` | `Public` |
| `SteamInventory` | Field | `Items` | `Public` |
| `StorageContainer` | Field | `_inventory` | `Public` |
| `StorageContainer` | Field | `isTransferringIndustrialItem` | `Public` |
| `StorageMonitor` | Field | `_onItemAddedRemoved` | `Public` |
| `StorageMonitor` | Method | `OnContainerChanged` | `Public` |
| `StringPool` | Field | `toNumber` | `Public` |
| `StringPool` | Field | `toString` | `Public` |
| `SupplyDrop` | Method | `CheckNightLight` | `Public` |
| `SupplyDrop` | Field | `FlagNightLight` | `Public` |
| `SupplyDrop` | Method | `RemoveParachute` | `Public` |
| `TargetTrigger` | Method | `InterestedInObject` | `Public` |
| `TelephoneManager` | Field | `allTelephones` | `Public` |
| `TelephoneManager` | Field | `maxAssignedPhoneNumber` | `Public` |
| `TerrainCollision` | Field | `ignoredColliders` | `Public` |
| `TerrainCollision` | Field | `terrainCollider` | `Public` |
| `TerrainPath` | Field | `DungeonBaseEntrances` | `Public` |
| `TerrainPath` | Field | `DungeonBaseLinks` | `Public` |
| `TerrainPath` | Field | `DungeonGridCells` | `Public` |
| `TerrainPath` | Field | `DungeonGridEntrances` | `Public` |
| `TerrainPath` | Field | `LakeObjs` | `Public` |
| `TerrainPath` | Field | `Landmarks` | `Public` |
| `TerrainPath` | Field | `MainRoads` | `Public` |
| `TerrainPath` | Field | `Monuments` | `Public` |
| `TerrainPath` | Field | `OceanPatrolClose` | `Public` |
| `TerrainPath` | Field | `OceanPatrolFar` | `Public` |
| `TerrainPath` | Field | `Powerlines` | `Public` |
| `TerrainPath` | Field | `Rails` | `Public` |
| `TerrainPath` | Field | `RiverObjs` | `Public` |
| `TerrainPath` | Field | `Rivers` | `Public` |
| `TerrainPath` | Field | `Roads` | `Public` |
| `TerrainPath` | Field | `SideRoads` | `Public` |
| `TerrainPath` | Field | `TrailRoads` | `Public` |
| `TerrainPath` | Field | `wires` | `Public` |
| `TinCanAlarm` | Field | `endPoint` | `Public` |
| `TinCanAlarm` | Field | `lastTriggerEntity` | `Public` |
| `TinCanAlarm` | Field | `lastTriggerTime` | `Public` |
| `TinCanAlarm` | Method | `TriggerAlarm` | `Public` |
| `TrainCar` | Field | `_frontTrackSection` | `Public` |
| `TrainCar` | Method | `AnyPlayersNearby` | `Public` |
| `TrainCar` | Method | `CanDieFromDecayNow` | `Public` |
| `TrainCar` | Field | `centreOfMassTransform` | `Public` |
| `TrainCar` | Field | `collisionDamageDivide` | `Public` |
| `TrainCar` | Field | `corpseSeconds` | `Public` |
| `TrainCar` | Field | `coupleSound` | `Public` |
| `TrainCar` | Field | `decayingFor` | `Public` |
| `TrainCar` | Method | `DecayTick` | `Public` |
| `TrainCar` | Field | `decayTickSpacing` | `Public` |
| `TrainCar` | Field | `derailCollisionForce` | `Public` |
| `TrainCar` | Field | `distFrontToBackWheel` | `Public` |
| `TrainCar` | Method | `DoServerDestroy` | `Public` |
| `TrainCar` | Field | `frontBogieCanRotate` | `Public` |
| `TrainCar` | Field | `frontBogieLocalOffset` | `Public` |
| `TrainCar` | Field | `frontBogiePivot` | `Public` |
| `TrainCar` | Field | `frontBogieYRot` | `Public` |
| `TrainCar` | Field | `frontCollisionTrigger` | `Public` |
| `TrainCar` | Field | `frontCouplingChangedFx` | `Public` |
| `TrainCar` | Property | `FrontTrackSection` | `Public` |
| `TrainCar` | Property | `FrontWheelSplineDist` | `Public` |
| `TrainCar` | Field | `fxDestroyed` | `Public` |
| `TrainCar` | Method | `GetDecayMinutes` | `Public` |
| `TrainCar` | Method | `GetExplosionPos` | `Public` |
| `TrainCar` | Method | `GetFrontWheelPos` | `Public` |
| `TrainCar` | Method | `GetRearWheelPos` | `Public` |
| `TrainCar` | Field | `hurtTriggerFront` | `Public` |
| `TrainCar` | Field | `hurtTriggerMinSpeed` | `Public` |
| `TrainCar` | Field | `hurtTriggerRear` | `Public` |
| `TrainCar` | Field | `initialSpawnTime` | `Public` |
| `TrainCar` | Property | `IsAtAStation` | `Public` |
| `TrainCar` | Property | `IsOnAboveGroundSpawnRail` | `Public` |
| `TrainCar` | Field | `lastDecayTick` | `Public` |
| `TrainCar` | Method | `MoveFrontWheelsAlongTrackSpline` | `Public` |
| `TrainCar` | Property | `networkUpdateOnCompleteTrainChange` | `Public` |
| `TrainCar` | Field | `newCouplingFX` | `Public` |
| `TrainCar` | Field | `platformParentTrigger` | `Public` |
| `TrainCar` | Method | `PlayerIsOnPlatform` | `Public` |
| `TrainCar` | Field | `rearBogieCanRotate` | `Public` |
| `TrainCar` | Field | `rearBogieLocalOffset` | `Public` |
| `TrainCar` | Field | `rearBogiePivot` | `Public` |
| `TrainCar` | Field | `rearBogieYRot` | `Public` |
| `TrainCar` | Field | `rearCollisionTrigger` | `Public` |
| `TrainCar` | Field | `rearCouplingChangedFx` | `Public` |
| `TrainCar` | Property | `RearTrackSection` | `Public` |
| `TrainCar` | Property | `RecentlySpawned` | `Public` |
| `TrainCar` | Method | `RemoveFromCompleteTrain` | `Public` |
| `TrainCar` | Method | `ServerFlagsChanged` | `Public` |
| `TrainCar` | Method | `SetTheRestFromFrontWheelData` | `Public` |
| `TrainCar` | Method | `SetTrackSelection` | `Public` |
| `TrainCar` | Field | `spawnOrigin` | `Public` |
| `TrainCar` | Method | `UpdateClients` | `Public` |
| `TrainCar` | Method | `UpdateCompleteTrain` | `Public` |
| `TrainCar` | Field | `wheelRadius` | `Public` |
| `TrainEngine` | Field | `buttonHoldTime` | `Public` |
| `TrainEngine` | Method | `CanMount` | `Public` |
| `TrainEngine` | Method | `CheckForHazards` | `Public` |
| `TrainEngine` | Property | `CurThrottleSetting` | `Public` |
| `TrainEngine` | Field | `driverProtection` | `Public` |
| `TrainEngine` | Field | `engineController` | `Public` |
| `TrainEngine` | Field | `engineDamage` | `Public` |
| `TrainEngine` | Field | `engineDamageTimeframe` | `Public` |
| `TrainEngine` | Field | `engineDamageToSlow` | `Public` |
| `TrainEngine` | Field | `engineForce` | `Public` |
| `TrainEngine` | Field | `engineLocalOffset` | `Public` |
| `TrainEngine` | Field | `engineSlowedMaxVel` | `Public` |
| `TrainEngine` | Field | `engineSlowedTime` | `Public` |
| `TrainEngine` | Field | `engineStartupTime` | `Public` |
| `TrainEngine` | Field | `engineWorldCol` | `Public` |
| `TrainEngine` | Field | `Flag_Horn` | `Public` |
| `TrainEngine` | Field | `fuelStoragePrefab` | `Public` |
| `TrainEngine` | Field | `fxEngineOn` | `Public` |
| `TrainEngine` | Field | `fxEngineTrouble` | `Public` |
| `TrainEngine` | Field | `fxHeavyDamage` | `Public` |
| `TrainEngine` | Field | `fxLightDamage` | `Public` |
| `TrainEngine` | Field | `fxMediumDamage` | `Public` |
| `TrainEngine` | Method | `GetCurEngineForce` | `Public` |
| `TrainEngine` | Method | `GetCurTopSpeed` | `Public` |
| `TrainEngine` | Method | `GetEnginePowerMultiplier` | `Public` |
| `TrainEngine` | Method | `GetExplosionPos` | `Public` |
| `TrainEngine` | Field | `headlights` | `Public` |
| `TrainEngine` | Field | `idleFuelPerSec` | `Public` |
| `TrainEngine` | Field | `leftHandGrip` | `Public` |
| `TrainEngine` | Field | `leftHandLever` | `Public` |
| `TrainEngine` | Field | `lootablesAreOnPlatform` | `Public` |
| `TrainEngine` | Field | `maxFuelPerSec` | `Public` |
| `TrainEngine` | Field | `maxSpeed` | `Public` |
| `TrainEngine` | Field | `MaxThrottle` | `Public` |
| `TrainEngine` | Field | `MinThrottle` | `Public` |
| `TrainEngine` | Field | `monitorCanvas` | `Public` |
| `TrainEngine` | Field | `monitorText` | `Public` |
| `TrainEngine` | Property | `networkUpdateOnCompleteTrainChange` | `Public` |
| `TrainEngine` | Method | `OnChildAdded` | `Public` |
| `TrainEngine` | Method | `OnEngineTookHeavyDamage` | `Public` |
| `TrainEngine` | Method | `ResetEngineToNormal` | `Public` |
| `TrainEngine` | Field | `rightHandGrip` | `Public` |
| `TrainEngine` | Field | `rightHandLever` | `Public` |
| `TrainEngine` | Method | `ServerFlagsChanged` | `Public` |
| `TrainEngine` | Method | `SetThrottle` | `Public` |
| `TrainEngine` | Method | `SetTrackSelection` | `Public` |
| `TrainEngine` | Method | `SetZeroThrottle` | `Public` |
| `TrainTrackSpline` | Method | `GetInitialVector` | `Public` |
| `TrainTrackSpline` | Method | `GetTrackSelection` | `Public` |
| `TrainTrackSpline` | Property | `HasNextTrack` | `Public` |
| `TrainTrackSpline` | Property | `HasPrevTrack` | `Public` |
| `TrainTrackSpline` | Field | `nextTracks` | `Public` |
| `TrainTrackSpline` | Field | `prevTracks` | `Public` |
| `TrainTrackSpline` | Field | `straightestNextIndex` | `Public` |
| `TrainTrackSpline` | Field | `straightestPrevIndex` | `Public` |
| `TrainTrackSpline/ConnectedTrackInfo` | Type | `ConnectedTrackInfo` | `Public` |
| `TravellingVendor` | Field | `vendingMachine` | `Public` |
| `TreeEntity` | Field | `xMarker` | `Public` |
| `TriggerAchievement` | Method | `InterestedInObject` | `Public` |
| `TriggerAchievement` | Method | `OnEntityEnter` | `Public` |
| `TriggerBase` | Method | `CheckEntity` | `Public` |
| `TriggerBase` | Method | `InterestedInObject` | `Public` |
| `TriggerBase` | Method | `OnEmpty` | `Public` |
| `TriggerBase` | Method | `OnEntityEnter` | `Public` |
| `TriggerBase` | Method | `OnEntityLeave` | `Public` |
| `TriggerBase` | Method | `OnObjectAdded` | `Public` |
| `TriggerBase` | Method | `OnObjectRemoved` | `Public` |
| `TriggerBase` | Method | `OnObjects` | `Public` |
| `TriggerBase` | Method | `OnTriggerExitImpl` | `Public` |
| `TriggerBase` | Method | `RemoveInvalidEntities` | `Public` |
| `TriggerComfort` | Method | `InterestedInObject` | `Public` |
| `TriggerComfort` | Method | `OnEntityEnter` | `Public` |
| `TriggerComfort` | Method | `OnEntityLeave` | `Public` |
| `TriggerEnsnare` | Method | `InterestedInObject` | `Public` |
| `TriggerForce` | Method | `InterestedInObject` | `Public` |
| `TriggerForce` | Method | `OnEntityEnter` | `Public` |
| `TriggerForce` | Method | `OnEntityLeave` | `Public` |
| `TriggerHurt` | Method | `InterestedInObject` | `Public` |
| `TriggerHurt` | Method | `OnEmpty` | `Public` |
| `TriggerHurt` | Method | `OnObjects` | `Public` |
| `TriggerHurtEx` | Method | `InterestedInObject` | `Public` |
| `TriggerHurtEx` | Method | `OnEmpty` | `Public` |
| `TriggerHurtEx` | Method | `OnEntityEnter` | `Public` |
| `TriggerHurtEx` | Method | `OnEntityLeave` | `Public` |
| `TriggerHurtEx` | Method | `OnObjects` | `Public` |
| `TriggerHurtNotChild` | Method | `InterestedInObject` | `Public` |
| `TriggerHurtNotChild` | Method | `OnEmpty` | `Public` |
| `TriggerHurtNotChild` | Method | `OnObjects` | `Public` |
| `TriggerLadder` | Method | `InterestedInObject` | `Public` |
| `TriggerParent` | Method | `InterestedInObject` | `Public` |
| `TriggerParent` | Method | `OnEntityEnter` | `Public` |
| `TriggerParent` | Method | `OnEntityLeave` | `Public` |
| `TriggerParentEnclosed` | Method | `IsInside` | `Public` |
| `TriggerParentExclusion` | Method | `InterestedInObject` | `Public` |
| `TriggerRadiation` | Method | `InterestedInObject` | `Public` |
| `TriggerTemperature` | Method | `InterestedInObject` | `Public` |
| `TriggerVehiclePush` | Method | `InterestedInObject` | `Public` |
| `TriggerWorkbench` | Method | `InterestedInObject` | `Public` |
| `UserPersistance` | Field | `blueprints` | `Public` |
| `UserPersistance` | Field | `deaths` | `Public` |
| `UserPersistance` | Field | `identities` | `Public` |
| `UserPersistance` | Field | `nameCache` | `Public` |
| `UserPersistance` | Field | `playerState` | `Public` |
| `UserPersistance` | Field | `tokenCache` | `Public` |
| `UserPersistance` | Field | `tokens` | `Public` |
| `VehicleEngineController`1` | Method | `CancelEngineStart` | `Public` |
| `VehicleEngineController`1` | Field | `engineStartingFlag` | `Public` |
| `VehicleEngineController`1` | Field | `engineStartupTime` | `Public` |
| `VehicleEngineController`1` | Field | `owner` | `Public` |
| `VehicleEngineController`1` | Field | `waterloggedPoint` | `Public` |
| `VehicleModuleCamper` | Field | `activeBbq` | `Public` |
| `VehicleModuleCamper` | Field | `activeLocker` | `Public` |
| `VehicleModuleCamper` | Field | `activeStorage` | `Public` |
| `VehicleModuleEngine` | Field | `engine` | `Public` |
| `VehicleModuleEngine` | Method | `GetPerformanceFraction` | `Public` |
| `VehicleModuleEngine` | Property | `IsUsable` | `Public` |
| `VehicleModuleEngine` | Property | `OverallPerformanceFraction` | `Public` |
| `VehicleModuleEngine` | Property | `PerformanceFractionAcceleration` | `Public` |
| `VehicleModuleEngine` | Property | `PerformanceFractionFuelEconomy` | `Public` |
| `VehicleModuleEngine` | Property | `PerformanceFractionTopSpeed` | `Public` |
| `VendingMachine` | Property | `blueprintBaseDef` | `Public` |
| `VendingMachine` | Field | `transactionActive` | `Public` |
| `Vis` | Field | `colBuffer` | `Public` |
| `WantedPoster` | Field | `imageCrc` | `Public` |
| `WantedPoster` | Field | `playerId` | `Public` |
| `WantedPoster` | Field | `playerName` | `Public` |
| `WaterPump` | Method | `CreateWater` | `Public` |
| `WaterPump` | Method | `IsFull` | `Public` |
| `WaterPurifier` | Field | `dirtyWaterProcssed` | `Public` |
| `WaterPurifier` | Field | `pendingFreshWater` | `Public` |
| `WaterPurifier` | Field | `purifiedWaterStorage` | `Public` |
| `WeaponRack` | Field | `gridSlots` | `Public` |
| `WeaponRack` | Method | `SetGridCellContents` | `Public` |
| `WireTool` | Method | `GetMaxWireLength` | `Public` |
| `WireTool` | Method | `IntToColour` | `Public` |
| `WireTool` | Method | `ValidateLine` | `Public` |
| `WireTool` | Method | `VerifyLineOfSight` | `Public` |
| `WorldSetup` | Method | `CreateObject` | `Public` |
| `WorldSetup` | Method | `OnValidate` | `Public` |
| `WorldSetup` | Field | `ProceduralObjects` | `Public` |
| `ZiplineLaunchPoint` | Method | `CalculateLineMidPoint` | `Public` |
| `ZiplineLaunchPoint` | Method | `CalculateZiplinePoints` | `Public` |
| `ZiplineLaunchPoint` | Method | `CheckLineOfSight` | `Public` |
| `ZiplineLaunchPoint` | Method | `ClearBusy` | `Public` |
| `ZiplineLaunchPoint` | Method | `FindZiplineTarget` | `Public` |
| `ZiplineLaunchPoint` | Method | `IsPlayerFacingValidDirection` | `Public` |
| `ZiplineLaunchPoint` | Method | `MountPlayer` | `Public` |
| `ZiplineLaunchPoint` | Method | `UpdateBuildingBlocks` | `Public` |
| `ZiplineLaunchPoint` | Field | `ziplineTargets` | `Public` |
| `ZiplineMountable` | Field | `additiveValue` | `Public` |
| `ZiplineMountable` | Field | `currentTravelDistance` | `Public` |
| `ZiplineMountable` | Field | `elapsedMoveTime` | `Public` |
| `ZiplineMountable` | Field | `endPosition` | `Public` |
| `ZiplineMountable` | Field | `endRotation` | `Public` |
| `ZiplineMountable` | Method | `EndZipline` | `Public` |
| `ZiplineMountable` | Method | `GetLineEndPoint` | `Public` |
| `ZiplineMountable` | Method | `GetNextLinePoint` | `Public` |
| `ZiplineMountable` | Field | `ignoreColliders` | `Public` |
| `ZiplineMountable` | Field | `isAnimatingIn` | `Public` |
| `ZiplineMountable` | Field | `mountTime` | `Public` |
| `ZiplineMountable` | Method | `MovePlayerToPosition` | `Public` |
| `ZiplineMountable` | Method | `ProcessBezierMovement` | `Public` |
| `ZiplineMountable` | Field | `PushForward` | `Public` |
| `ZiplineMountable` | Field | `ShowHandle` | `Public` |
| `ZiplineMountable` | Field | `startPosition` | `Public` |
| `ZiplineMountable` | Field | `startRotation` | `Public` |
