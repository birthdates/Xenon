# Xenon Hooks & Visibility Modifiers Reference

Auto-generated from `xenon.patches.json` against `Assembly-CSharp.dll`.

- **Total Hooks**: 1089
- **Total Visibility Modifiers**: 1518

## Hooks by Category

### _Patches (26)

#### `AllowNpcNonAdminHeliUse`
Notifies when `CH47HelicopterAIController.AttemptMount` runs (`AllowNpcNonAdminHeliUse`).
```csharp
private void AllowNpcNonAdminHeliUse(BasePlayer player, Boolean doMountChecks) {  }
```

#### `ConsumptionAmountField`
Notifies when `AutoTurret.ConsumptionAmount` runs (`ConsumptionAmountField`).
```csharp
private void ConsumptionAmountField() {  }
```

#### `ConsumptionAmountField`
Notifies when `AutoTurret..ctor` runs (`ConsumptionAmountField`).
```csharp
private void ConsumptionAmountField() {  }
```

#### `ContinueTargetScan`
Notifies when `AutoTurret.TargetScan` runs (`ContinueTargetScan`).
```csharp
private void ContinueTargetScan() {  }
```

#### `FixItemKeyId`
Notifies when `ItemCrafter.CraftItem` runs (`FixItemKeyId`).
```csharp
private void FixItemKeyId(ItemBlueprint bp, BasePlayer owner, InstanceData instanceData, Int32 amount, Int32 skinID, Item fromTempBlueprint, Boolean free, Int32 attachmentID) {  }
```

#### `ItemGiveMsg`
Notifies when `ConVar.Inventory.give` runs (`ItemGiveMsg`).
```csharp
private void ItemGiveMsg(Arg arg) {  }
```

#### `ItemGiveMsg`
Notifies when `ConVar.Inventory.giveall` runs (`ItemGiveMsg`).
```csharp
private void ItemGiveMsg(Arg arg) {  }
```

#### `ItemGiveMsg`
Notifies when `ConVar.Inventory.giveto` runs (`ItemGiveMsg`).
```csharp
private void ItemGiveMsg(Arg arg) {  }
```

#### `ItemGiveMsg`
Notifies when `ConVar.Inventory.giveid` runs (`ItemGiveMsg`).
```csharp
private void ItemGiveMsg(Arg arg) {  }
```

#### `ItemGiveMsg`
Notifies when `ConVar.Inventory.givearm` runs (`ItemGiveMsg`).
```csharp
private void ItemGiveMsg(Arg arg) {  }
```

#### `ItemGiveMsg`
Notifies when `ConVar.Inventory.copyTo` runs (`ItemGiveMsg`).
```csharp
private void ItemGiveMsg(BasePlayer from, BasePlayer toply) {  }
```

#### `ItemGiveMsg`
Notifies when `ConVar.Inventory.giveBp` runs (`ItemGiveMsg`).
```csharp
private void ItemGiveMsg(Arg arg) {  }
```

#### `LimitNetworkingSignalBroadcast`
Notifies when `BaseEntity.SignalBroadcast` runs (`LimitNetworkingSignalBroadcast`).
```csharp
private void LimitNetworkingSignalBroadcast(Signal signal, String arg, Connection sourceConnection) {  }
```

#### `NoLimboGroupForPlayers`
Notifies when `BaseEntity.UpdateNetworkGroup` runs (`NoLimboGroupForPlayers`).
```csharp
private void NoLimboGroupForPlayers() {  }
```

#### `OnCargoPlaneSignaled`
Notifies when `SupplySignal.Explode` runs (`OnCargoPlaneSignaled`).
```csharp
private void OnCargoPlaneSignaled() {  }
```

#### `OnFeedbackReported`
Notifies when `BasePlayer/<OnFeedbackReport>d__829.MoveNext` runs (`OnFeedbackReported`).
```csharp
private void OnFeedbackReported() {  }
```

#### `OnLootEntity`
Notifies when `PlayerLoot.StartLootingEntity` runs (`OnLootEntity`).
```csharp
private void OnLootEntity(BaseEntity targetEntity, Boolean doPositionChecks) {  }
```

#### `OnLootItem`
Notifies when `PlayerLoot.StartLootingItem` runs (`OnLootItem`).
```csharp
private void OnLootItem(Item item) {  }
```

#### `OnPlayerAttack`
Notifies when `BaseMelee.DoAttackShared` runs (`OnPlayerAttack`).
```csharp
private void OnPlayerAttack(HitInfo info) {  }
```

#### `OnPlayerAttack`
Notifies when `BasePlayer.OnProjectileAttack` runs (`OnPlayerAttack`).
```csharp
private void OnPlayerAttack(RPCMessage msg) {  }
```

#### `OnRconConnection`
Notifies when `Facepunch.RCon/RConListener.ProcessConnections` runs (`OnRconConnection`).
```csharp
private void OnRconConnection() {  }
```

#### `OnSupplyDropDropped`
Notifies when `CargoPlane.Update` runs (`OnSupplyDropDropped`).
```csharp
private void OnSupplyDropDropped() {  }
```

#### `OnSupplyDropDropped`
Notifies when `CargoPlane.Update` runs (`OnSupplyDropDropped`).
```csharp
private void OnSupplyDropDropped() {  }
```

#### `OnSupplyDropDropped`
Notifies when `CargoPlane.Update` runs (`OnSupplyDropDropped`).
```csharp
private void OnSupplyDropDropped() {  }
```

#### `OnWireClear`
Notifies when `WireTool.AttemptClearSlot` runs (`OnWireClear`).
```csharp
private void OnWireClear(BaseNetworkable clearEnt, BasePlayer ply, Int32 clearIndex, Boolean isInput) {  }
```

#### `SplashThresholdField`
Notifies when `SprayCanSpray.WantsSplash` runs (`SplashThresholdField`).
```csharp
private void SplashThresholdField(ItemDefinition splashType, Int32 amount) {  }
```

### AI (2)

#### `OnAICaresAbout`
Intercepts/can cancel `AIBrainSenses.AiCaresAbout` runs (`OnAICaresAbout`).
```csharp
private object? OnAICaresAbout(BaseEntity entity) { return null; }
```

#### `OnAIInitialize`
Notifies when `BaseAIBrain.InitializeAI` runs (`OnAIInitialize`).
```csharp
private void OnAIInitialize() {  }
```

### Animal (36)

#### `CanLivestockAnimalRefuseTarget`
Intercepts/can cancel `Rust.Ai.Gen2.LivestockAnimal.RefusesToTarget` runs (`CanLivestockAnimalRefuseTarget`).
```csharp
private object? CanLivestockAnimalRefuseTarget(BaseEntity entity) { return null; }
```

#### `OnAnimalDungProduce`
Intercepts/can cancel `RidableHorse.DoDung` runs (`OnAnimalDungProduce`).
```csharp
private object? OnAnimalDungProduce() { return null; }
```

#### `OnAnimalDungProduced`
Notifies when `RidableHorse.DoDung` runs (`OnAnimalDungProduced`).
```csharp
private void OnAnimalDungProduced() {  }
```

#### `OnAnimalDungProduced`
Notifies when `RidableHorse.DoDung` runs (`OnAnimalDungProduced`).
```csharp
private void OnAnimalDungProduced() {  }
```

#### `OnCowMilk`
Notifies when `Rust.Ai.Gen2.Cow.TryMilk` runs (`OnCowMilk`).
```csharp
private void OnCowMilk(BasePlayer player) {  }
```

#### `OnCowMilk`
Notifies when `Rust.Ai.Gen2.Cow.TryMilk` runs (`OnCowMilk`).
```csharp
private void OnCowMilk(BasePlayer player) {  }
```

#### `OnCowMilk`
Notifies when `Rust.Ai.Gen2.Cow.TryMilk` runs (`OnCowMilk`).
```csharp
private void OnCowMilk(BasePlayer player) {  }
```

#### `OnCowMilked`
Notifies when `Rust.Ai.Gen2.Cow.TryMilk` runs (`OnCowMilked`).
```csharp
private void OnCowMilked(BasePlayer player) {  }
```

#### `OnDungProduced`
Notifies when `BaseRidableAnimal.DoDung` runs (`OnDungProduced`).
```csharp
private void OnDungProduced() {  }
```

#### `OnDungProduction`
Intercepts/can cancel `BaseRidableAnimal.DoDung` runs (`OnDungProduction`).
```csharp
private object? OnDungProduction() { return null; }
```

#### `OnHorseDungUpdate`
Notifies when `RidableHorse.UpdateDung` runs (`OnHorseDungUpdate`).
```csharp
private void OnHorseDungUpdate(Single deltaTime) {  }
```

#### `OnHorseHitch`
Intercepts/can cancel `HitchTrough.AttemptToHitch` runs (`OnHorseHitch`).
```csharp
private object? OnHorseHitch(IHitchable hitchable, HitchSpot spot) { return null; }
```

#### `OnHorseLead`
Intercepts/can cancel `RidableHorse.SERVER_Lead` runs (`OnHorseLead`).
```csharp
private object? OnHorseLead(RPCMessage msg) { return null; }
```

#### `OnHorseStaminaUpdate`
Notifies when `RidableHorse.UpdateStamina` runs (`OnHorseStaminaUpdate`).
```csharp
private void OnHorseStaminaUpdate(Single delta) {  }
```

#### `OnHorseUnhitch`
Intercepts/can cancel `HitchTrough.UnHitch` runs (`OnHorseUnhitch`).
```csharp
private object? OnHorseUnhitch(IHitchable hitchable) { return null; }
```

#### `OnLivestockAnimalClaim`
Intercepts/can cancel `Rust.Ai.Gen2.LivestockAnimal.ClaimByTrough` runs (`OnLivestockAnimalClaim`).
```csharp
private object? OnLivestockAnimalClaim(HitchTrough trough) { return null; }
```

#### `OnLivestockAnimalFamiliarityAdd`
Intercepts/can cancel `Rust.Ai.Gen2.LivestockAnimal.AddFamiliarity` runs (`OnLivestockAnimalFamiliarityAdd`).
```csharp
private object? OnLivestockAnimalFamiliarityAdd(UInt64 userId, Single seconds) { return null; }
```

#### `OnLivestockAnimalFamiliarityAdded`
Notifies when `Rust.Ai.Gen2.LivestockAnimal.AddFamiliarity` runs (`OnLivestockAnimalFamiliarityAdded`).
```csharp
private void OnLivestockAnimalFamiliarityAdded(UInt64 userId, Single seconds) {  }
```

#### `OnLivestockAnimalFamiliarityAdded`
Notifies when `Rust.Ai.Gen2.LivestockAnimal.AddFamiliarity` runs (`OnLivestockAnimalFamiliarityAdded`).
```csharp
private void OnLivestockAnimalFamiliarityAdded(UInt64 userId, Single seconds) {  }
```

#### `OnLivestockAnimalFamiliarityAdded`
Notifies when `Rust.Ai.Gen2.LivestockAnimal.AddFamiliarity` runs (`OnLivestockAnimalFamiliarityAdded`).
```csharp
private void OnLivestockAnimalFamiliarityAdded(UInt64 userId, Single seconds) {  }
```

#### `OnLivestockAnimalGrown`
Notifies when `Rust.Ai.Gen2.LivestockAnimal.GrowIntoAdult` runs (`OnLivestockAnimalGrown`).
```csharp
private void OnLivestockAnimalGrown() {  }
```

#### `OnRidableAnimalClaim`
Intercepts/can cancel `RidableHorse.SERVER_Claim` runs (`OnRidableAnimalClaim`).
```csharp
private object? OnRidableAnimalClaim(RPCMessage msg) { return null; }
```

#### `OnRidableAnimalClaim`
Intercepts/can cancel `RidableHorse2.SERVER_Claim` runs (`OnRidableAnimalClaim`).
```csharp
private object? OnRidableAnimalClaim(BaseEntity/RPCMessage) { return null; }
```

#### `OnRidableAnimalClaimed`
Notifies when `RidableHorse.SERVER_Claim` runs (`OnRidableAnimalClaimed`).
```csharp
private void OnRidableAnimalClaimed(RPCMessage msg) {  }
```

#### `OnRidableAnimalClaimed`
Notifies when `RidableHorse2.SERVER_Claim` runs (`OnRidableAnimalClaimed`).
```csharp
private void OnRidableAnimalClaimed(BaseEntity/RPCMessage) {  }
```

#### `OnRidableAnimalDetach`
Intercepts/can cancel `RidableHorse2.SERVER_RequestDetach` runs (`OnRidableAnimalDetach`).
```csharp
private object? OnRidableAnimalDetach(BaseEntity/RPCMessage) { return null; }
```

#### `OnRidableAnimalLead`
Intercepts/can cancel `RidableHorse2.SERVER_Lead` runs (`OnRidableAnimalLead`).
```csharp
private object? OnRidableAnimalLead(BaseEntity/RPCMessage) { return null; }
```

#### `OnRidableAnimalTow`
Intercepts/can cancel `RidableHorse2.SERVER_RequestTow` runs (`OnRidableAnimalTow`).
```csharp
private object? OnRidableAnimalTow(BaseEntity/RPCMessage) { return null; }
```

#### `OnRidableHorseApplyBreed`
Notifies when `RidableHorse.ApplyBreed` runs (`OnRidableHorseApplyBreed`).
```csharp
private void OnRidableHorseApplyBreed(Int32 index) {  }
```

#### `OnRidableHorseApplyBreedInternal`
Notifies when `RidableHorse.ApplyBreedInternal` runs (`OnRidableHorseApplyBreedInternal`).
```csharp
private void OnRidableHorseApplyBreedInternal(HorseBreed breed) {  }
```

#### `OnRidableHorseGetBreed`
Notifies when `RidableHorse.GetBreed` runs (`OnRidableHorseGetBreed`).
```csharp
private void OnRidableHorseGetBreed() {  }
```

#### `OnRidableHorseItemIsSaddle`
Notifies when `RidableHorse.ItemIsSaddle` runs (`OnRidableHorseItemIsSaddle`).
```csharp
private void OnRidableHorseItemIsSaddle(Item item) {  }
```

#### `OnRidableHorseSetBreed`
Notifies when `RidableHorse.SetBreed` runs (`OnRidableHorseSetBreed`).
```csharp
private void OnRidableHorseSetBreed(Int32 index) {  }
```

#### `OnSaddleSwap`
Intercepts/can cancel `RidableHorse2.SERVER_RequestSaddleSwap` runs (`OnSaddleSwap`).
```csharp
private object? OnSaddleSwap(BaseEntity/RPCMessage) { return null; }
```

#### `OnSheepShear`
Notifies when `Rust.Ai.Gen2.Sheep.GiveShearItems` runs (`OnSheepShear`).
```csharp
private void OnSheepShear(BasePlayer player, Single woolYieldScale) {  }
```

#### `OnSheepSheared`
Notifies when `Rust.Ai.Gen2.Sheep.GiveShearItems` runs (`OnSheepSheared`).
```csharp
private void OnSheepSheared(BasePlayer player, Single woolYieldScale) {  }
```

### Apartments (18)

#### `CanAffordApartmentMasterKey`
Intercepts/can cancel `NPCApartmentSecurity.Conversation_CanAffordMasterKey` runs (`CanAffordApartmentMasterKey`).
```csharp
private object? CanAffordApartmentMasterKey(BasePlayer player) { return null; }
```

#### `OnApartmentMasterKeyPurchase`
Intercepts/can cancel `NPCApartmentSecurity.OnPurchaseKey` runs (`OnApartmentMasterKeyPurchase`).
```csharp
private object? OnApartmentMasterKeyPurchase(BasePlayer player, Vector3 position) { return null; }
```

#### `OnApartmentMasterKeyPurchased`
Notifies when `NPCApartmentSecurity.OnPurchaseKey` runs (`OnApartmentMasterKeyPurchased`).
```csharp
private void OnApartmentMasterKeyPurchased(BasePlayer player, Vector3 position) {  }
```

#### `OnApartmentMasterKeyPurchased`
Notifies when `NPCApartmentSecurity.OnPurchaseKey` runs (`OnApartmentMasterKeyPurchased`).
```csharp
private void OnApartmentMasterKeyPurchased(BasePlayer player, Vector3 position) {  }
```

#### `OnApartmentRoomBreakInComplete`
Intercepts/can cancel `ApartmentDoor.CompleteBreakIn` runs (`OnApartmentRoomBreakInComplete`).
```csharp
private object? OnApartmentRoomBreakInComplete(BasePlayer player) { return null; }
```

#### `OnApartmentRoomBreakInCompleted`
Notifies when `ApartmentDoor.CompleteBreakIn` runs (`OnApartmentRoomBreakInCompleted`).
```csharp
private void OnApartmentRoomBreakInCompleted(BasePlayer player) {  }
```

#### `OnApartmentRoomCheckedout`
Notifies when `ApartmentBuilding.TryCheckout` runs (`OnApartmentRoomCheckedout`).
```csharp
private void OnApartmentRoomCheckedout(BasePlayer player) {  }
```

#### `OnApartmentRoomCheckout`
Notifies when `ApartmentBuilding.TryCheckout` runs (`OnApartmentRoomCheckout`).
```csharp
private void OnApartmentRoomCheckout(BasePlayer player) {  }
```

#### `OnApartmentRoomPurchase`
Intercepts/can cancel `ApartmentBuilding.PurchaseRoom` runs (`OnApartmentRoomPurchase`).
```csharp
private object? OnApartmentRoomPurchase(BasePlayer player, ApartmentSize size) { return null; }
```

#### `OnApartmentRoomPurchased`
Notifies when `ApartmentBuilding.PurchaseRoom` runs (`OnApartmentRoomPurchased`).
```csharp
private void OnApartmentRoomPurchased(BasePlayer player, ApartmentSize size) {  }
```

#### `OnApartmentRoomUpgrade`
Intercepts/can cancel `ApartmentBuilding.TryUpgradeRoom` runs (`OnApartmentRoomUpgrade`).
```csharp
private object? OnApartmentRoomUpgrade(BasePlayer player, ApartmentSize size) { return null; }
```

#### `OnApartmentRoomUpgraded`
Notifies when `ApartmentBuilding.TryUpgradeRoom` runs (`OnApartmentRoomUpgraded`).
```csharp
private void OnApartmentRoomUpgraded(BasePlayer player, ApartmentSize size) {  }
```

#### `OnRentableShopBreakInComplete`
Intercepts/can cancel `RentableShop.CompleteBreakIn` runs (`OnRentableShopBreakInComplete`).
```csharp
private object? OnRentableShopBreakInComplete(BasePlayer player) { return null; }
```

#### `OnRentableShopBreakInCompleted`
Notifies when `RentableShop.CompleteBreakIn` runs (`OnRentableShopBreakInCompleted`).
```csharp
private void OnRentableShopBreakInCompleted(BasePlayer player) {  }
```

#### `OnRentableShopClose`
Intercepts/can cancel `RentableShop.CloseStore` runs (`OnRentableShopClose`).
```csharp
private object? OnRentableShopClose(Boolean notify) { return null; }
```

#### `OnRentableShopClosed`
Notifies when `RentableShop.OnShopClosed` runs (`OnRentableShopClosed`).
```csharp
private void OnRentableShopClosed(Boolean notify) {  }
```

#### `OnRentableShopOpen`
Intercepts/can cancel `RentableShop.Server_OpenStore` runs (`OnRentableShopOpen`).
```csharp
private object? OnRentableShopOpen(RPCMessage msg) { return null; }
```

#### `OnRentableShopOpened`
Notifies when `RentableShop.OnShopOpened` runs (`OnRentableShopOpened`).
```csharp
private void OnRentableShopOpened(BasePlayer byPlayer) {  }
```

### Bookmark (10)

#### `OnBookmarkAdd`
Intercepts/can cancel `ComputerStation.AddBookmark` runs (`OnBookmarkAdd`).
```csharp
private object? OnBookmarkAdd(RPCMessage msg) { return null; }
```

#### `OnBookmarkControl`
Intercepts/can cancel `ComputerStation.BeginControllingBookmark` runs (`OnBookmarkControl`).
```csharp
private object? OnBookmarkControl(RPCMessage msg) { return null; }
```

#### `OnBookmarkControlEnd`
Intercepts/can cancel `ComputerStation.StopControl` runs (`OnBookmarkControlEnd`).
```csharp
private object? OnBookmarkControlEnd(BasePlayer ply) { return null; }
```

#### `OnBookmarkControlEnded`
Notifies when `ComputerStation.StopControl` runs (`OnBookmarkControlEnded`).
```csharp
private void OnBookmarkControlEnded(BasePlayer ply) {  }
```

#### `OnBookmarkControlEnded`
Notifies when `ComputerStation.BeginControllingBookmark` runs (`OnBookmarkControlEnded`).
```csharp
private void OnBookmarkControlEnded(RPCMessage msg) {  }
```

#### `OnBookmarkControlEnded`
Notifies when `ComputerStation.BeginControllingBookmark` runs (`OnBookmarkControlEnded`).
```csharp
private void OnBookmarkControlEnded(RPCMessage msg) {  }
```

#### `OnBookmarkControlStarted`
Notifies when `ComputerStation.BeginControllingBookmark` runs (`OnBookmarkControlStarted`).
```csharp
private void OnBookmarkControlStarted(RPCMessage msg) {  }
```

#### `OnBookmarkDelete`
Intercepts/can cancel `ComputerStation.RemoveBookmark` runs (`OnBookmarkDelete`).
```csharp
private object? OnBookmarkDelete(String identifier, BasePlayer mountedPlayer) { return null; }
```

#### `OnBookmarkInput`
Intercepts/can cancel `ComputerStation.PlayerServerInput` runs (`OnBookmarkInput`).
```csharp
private object? OnBookmarkInput(InputState inputState, BasePlayer player) { return null; }
```

#### `OnBookmarksSendControl`
Intercepts/can cancel `ComputerStation.SendControlBookmarks` runs (`OnBookmarksSendControl`).
```csharp
private object? OnBookmarksSendControl(BasePlayer player) { return null; }
```

### Clans (5)

#### `OnClanManagerServer_CreateClan`
Notifies when `ClanManager.Server_CreateClan` runs (`OnClanManagerServer_CreateClan`).
```csharp
private void OnClanManagerServer_CreateClan(RPCMessage msg) {  }
```

#### `OnClanManagerServer_GetClan`
Notifies when `ClanManager.Server_GetClan` runs (`OnClanManagerServer_GetClan`).
```csharp
private void OnClanManagerServer_GetClan(RPCMessage msg) {  }
```

#### `OnClanManagerServer_GetInvitations`
Notifies when `ClanManager.Server_GetInvitations` runs (`OnClanManagerServer_GetInvitations`).
```csharp
private void OnClanManagerServer_GetInvitations(RPCMessage msg) {  }
```

#### `OnClanManagerServer_GetLogs`
Notifies when `ClanManager.Server_GetLogs` runs (`OnClanManagerServer_GetLogs`).
```csharp
private void OnClanManagerServer_GetLogs(RPCMessage msg) {  }
```

#### `OnClanManagerServer_GetScoreEvents`
Notifies when `ClanManager.Server_GetScoreEvents` runs (`OnClanManagerServer_GetScoreEvents`).
```csharp
private void OnClanManagerServer_GetScoreEvents(RPCMessage msg) {  }
```

### Combat (20)

#### `OnAutoTurretPeacekeeperMode`
Notifies when `AutoTurret.PeacekeeperMode` runs (`OnAutoTurretPeacekeeperMode`).
```csharp
private void OnAutoTurretPeacekeeperMode() {  }
```

#### `OnAutoTurretPostServerLoad_Interference`
Notifies when `AutoTurret.PostServerLoad_Interference` runs (`OnAutoTurretPostServerLoad_Interference`).
```csharp
private void OnAutoTurretPostServerLoad_Interference() {  }
```

#### `OnAutoTurretServerDestroy_Interference`
Notifies when `AutoTurret.ServerDestroy_Interference` runs (`OnAutoTurretServerDestroy_Interference`).
```csharp
private void OnAutoTurretServerDestroy_Interference() {  }
```

#### `OnAutoTurretServerInit_Interference`
Notifies when `AutoTurret.ServerInit_Interference` runs (`OnAutoTurretServerInit_Interference`).
```csharp
private void OnAutoTurretServerInit_Interference() {  }
```

#### `OnAutoTurretShouldApplyInterference`
Notifies when `AutoTurret.ShouldApplyInterference` runs (`OnAutoTurretShouldApplyInterference`).
```csharp
private void OnAutoTurretShouldApplyInterference() {  }
```

#### `OnBradleyAPCCheckForSplineStart`
Notifies when `BradleyAPC.CheckForSplineStart` runs (`OnBradleyAPCCheckForSplineStart`).
```csharp
private void OnBradleyAPCCheckForSplineStart() {  }
```

#### `OnBradleyAPCIsOnSpline`
Notifies when `BradleyAPC.IsOnSpline` runs (`OnBradleyAPCIsOnSpline`).
```csharp
private void OnBradleyAPCIsOnSpline() {  }
```

#### `OnBradleyAPCOnBasePathTrigger`
Notifies when `BradleyAPC.OnBasePathTrigger` runs (`OnBradleyAPCOnBasePathTrigger`).
```csharp
private void OnBradleyAPCOnBasePathTrigger(Int32 pathId, BasePath path) {  }
```

#### `OnBradleyAPCOnSplinePathTrigger`
Notifies when `BradleyAPC.OnSplinePathTrigger` runs (`OnBradleyAPCOnSplinePathTrigger`).
```csharp
private void OnBradleyAPCOnSplinePathTrigger(Int32 pathId, WorldSpline spline, Int32 direction) {  }
```

#### `OnBradleyAPCShouldJoinSpline`
Notifies when `BradleyAPC.ShouldJoinSpline` runs (`OnBradleyAPCShouldJoinSpline`).
```csharp
private void OnBradleyAPCShouldJoinSpline(WorldSpline spline) {  }
```

#### `OnPatrolHelicopterAntiHackVelocity`
Notifies when `PatrolHelicopter.AntiHackVelocity` runs (`OnPatrolHelicopterAntiHackVelocity`).
```csharp
private void OnPatrolHelicopterAntiHackVelocity() {  }
```

#### `OnPatrolHelicopterInitalizeWeakspots`
Notifies when `PatrolHelicopter.InitalizeWeakspots` runs (`OnPatrolHelicopterInitalizeWeakspots`).
```csharp
private void OnPatrolHelicopterInitalizeWeakspots() {  }
```

#### `OnPatrolHelicopterInitShared`
Notifies when `PatrolHelicopter.InitShared` runs (`OnPatrolHelicopterInitShared`).
```csharp
private void OnPatrolHelicopterInitShared() {  }
```

#### `OnPatrolHelicopterOnAttacked`
Notifies when `PatrolHelicopter.OnAttacked` runs (`OnPatrolHelicopterOnAttacked`).
```csharp
private void OnPatrolHelicopterOnAttacked(HitInfo info) {  }
```

#### `OnPatrolHelicopterRadarLock`
Notifies when `PatrolHelicopter.RadarLock` runs (`OnPatrolHelicopterRadarLock`).
```csharp
private void OnPatrolHelicopterRadarLock(SeekingServerProjectile incoming) {  }
```

#### `OnSamSiteConsumptionAmount`
Notifies when `SamSite.ConsumptionAmount` runs (`OnSamSiteConsumptionAmount`).
```csharp
private void OnSamSiteConsumptionAmount() {  }
```

#### `OnSamSiteIsInDefenderMode`
Notifies when `SamSite.IsInDefenderMode` runs (`OnSamSiteIsInDefenderMode`).
```csharp
private void OnSamSiteIsInDefenderMode() {  }
```

#### `OnSamSiteIsPowered`
Notifies when `SamSite.IsPowered` runs (`OnSamSiteIsPowered`).
```csharp
private void OnSamSiteIsPowered() {  }
```

#### `OnSamSiteMarkIODirty`
Notifies when `SamSite.MarkIODirty` runs (`OnSamSiteMarkIODirty`).
```csharp
private void OnSamSiteMarkIODirty() {  }
```

#### `OnSamSiteSetTarget`
Notifies when `SamSite.SetTarget` runs (`OnSamSiteSetTarget`).
```csharp
private void OnSamSiteSetTarget(ISamSiteTarget target) {  }
```

### CommunityUI (2)

#### `OnCuiDraggableDrag`
Notifies when `CommunityEntity.Hook_DragRPC` runs (`OnCuiDraggableDrag`).
```csharp
private void OnCuiDraggableDrag(BasePlayer player, String name, Vector3 position, DraggablePositionSendType type) {  }
```

#### `OnCuiDraggableDrop`
Notifies when `CommunityEntity.Hook_DropRPC` runs (`OnCuiDraggableDrop`).
```csharp
private void OnCuiDraggableDrop(BasePlayer player, String draggedName, String draggedSlot, String swappedName, String swappedSlot) {  }
```

### Crafting (23)

#### `CanBeRecycled`
Intercepts/can cancel `Recycler.CanBeRecycled` runs (`CanBeRecycled`).
```csharp
private object? CanBeRecycled(Item item) { return null; }
```

#### `CanCraft`
Intercepts/can cancel `ItemCrafter.CanCraft` runs (`CanCraft`).
```csharp
private object? CanCraft(ItemBlueprint bp, Int32 amount, Boolean free) { return null; }
```

#### `CanCraft`
Intercepts/can cancel `PlayerBlueprints.CanCraft` runs (`CanCraft`).
```csharp
private object? CanCraft(Int32 itemid, Int32 skinItemId, BasePlayer player) { return null; }
```

#### `CanRecycle`
Intercepts/can cancel `Recycler.HasRecyclable` runs (`CanRecycle`).
```csharp
private object? CanRecycle() { return null; }
```

#### `OnEntityReskin`
Intercepts/can cancel `SprayCan.ChangeItemSkin` runs (`OnEntityReskin`).
```csharp
private object? OnEntityReskin(RPCMessage msg) { return null; }
```

#### `OnEntityReskinned`
Notifies when `SprayCan.ChangeItemSkin` runs (`OnEntityReskinned`).
```csharp
private void OnEntityReskinned(RPCMessage msg) {  }
```

#### `OnIngredientsCollect`
Intercepts/can cancel `ItemCrafter.CollectIngredients` runs (`OnIngredientsCollect`).
```csharp
private object? OnIngredientsCollect(ItemBlueprint bp, ItemCraftTask task, Int32 amount, BasePlayer player, Boolean takeBroken) { return null; }
```

#### `OnMixingTableCanAcceptItem`
Notifies when `MixingTable.CanAcceptItem` runs (`OnMixingTableCanAcceptItem`).
```csharp
private void OnMixingTableCanAcceptItem(BasePlayer player, Item item, Int32 targetSlot) {  }
```

#### `OnMixingTableOnInventoryDirty`
Notifies when `MixingTable.OnInventoryDirty` runs (`OnMixingTableOnInventoryDirty`).
```csharp
private void OnMixingTableOnInventoryDirty() {  }
```

#### `OnMixingTableReturnInventory`
Notifies when `MixingTable.ReturnInventory` runs (`OnMixingTableReturnInventory`).
```csharp
private void OnMixingTableReturnInventory(BasePlayer player) {  }
```

#### `OnMixingTableSV_FillInventoryForRecipe`
Notifies when `MixingTable.SV_FillInventoryForRecipe` runs (`OnMixingTableSV_FillInventoryForRecipe`).
```csharp
private void OnMixingTableSV_FillInventoryForRecipe(RPCMessage msg) {  }
```

#### `OnMixingTableTryFillInventoryForRecipe`
Notifies when `MixingTable.TryFillInventoryForRecipe` runs (`OnMixingTableTryFillInventoryForRecipe`).
```csharp
private void OnMixingTableTryFillInventoryForRecipe(Recipe recipe, BasePlayer player, Int32 amount) {  }
```

#### `OnResearchTableGetBlueprintStacksize`
Notifies when `ResearchTable.GetBlueprintStacksize` runs (`OnResearchTableGetBlueprintStacksize`).
```csharp
private void OnResearchTableGetBlueprintStacksize(Item sourceItem) {  }
```

#### `OnResearchTableGetIdealSlot`
Notifies when `ResearchTable.GetIdealSlot` runs (`OnResearchTableGetIdealSlot`).
```csharp
private void OnResearchTableGetIdealSlot(BasePlayer player, ItemContainer container, Item item) {  }
```

#### `OnResearchTableIsItemResearchable`
Notifies when `ResearchTable.IsItemResearchable` runs (`OnResearchTableIsItemResearchable`).
```csharp
private void OnResearchTableIsItemResearchable(Item item) {  }
```

#### `OnResearchTableIsResearching`
Notifies when `ResearchTable.IsResearching` runs (`OnResearchTableIsResearching`).
```csharp
private void OnResearchTableIsResearching() {  }
```

#### `OnResearchTableRarityMultiplier`
Notifies when `ResearchTable.RarityMultiplier` runs (`OnResearchTableRarityMultiplier`).
```csharp
private void OnResearchTableRarityMultiplier(Rarity rarity) {  }
```

#### `OnSprayCreate`
Intercepts/can cancel `SprayCan.CreateSpray` runs (`OnSprayCreate`).
```csharp
private object? OnSprayCreate(RPCMessage msg) { return null; }
```

#### `OnWorkbenchGetTechTreeCostMultiplier`
Notifies when `Workbench.GetTechTreeCostMultiplier` runs (`OnWorkbenchGetTechTreeCostMultiplier`).
```csharp
private void OnWorkbenchGetTechTreeCostMultiplier() {  }
```

#### `OnWorkbenchIsUpgradeBlockedByClearanceZone`
Notifies when `Workbench.IsUpgradeBlockedByClearanceZone` runs (`OnWorkbenchIsUpgradeBlockedByClearanceZone`).
```csharp
private void OnWorkbenchIsUpgradeBlockedByClearanceZone(ItemDefinition upgradeDef) {  }
```

#### `OnWorkbenchIsUpgradeBlockedByClearanceZoneInternal`
Notifies when `Workbench.IsUpgradeBlockedByClearanceZoneInternal` runs (`OnWorkbenchIsUpgradeBlockedByClearanceZoneInternal`).
```csharp
private void OnWorkbenchIsUpgradeBlockedByClearanceZoneInternal(ItemDefinition upgradeDef) {  }
```

#### `OnWorkbenchIsUpgradeSlot`
Notifies when `Workbench.IsUpgradeSlot` runs (`OnWorkbenchIsUpgradeSlot`).
```csharp
private void OnWorkbenchIsUpgradeSlot(Int32 slot) {  }
```

#### `OnWorkbenchRefreshPreventBuildingZones`
Notifies when `Workbench.RefreshPreventBuildingZones` runs (`OnWorkbenchRefreshPreventBuildingZones`).
```csharp
private void OnWorkbenchRefreshPreventBuildingZones(HashSet`1 installedUpgrades) {  }
```

### Economy (5)

#### `OnVendingMachineAddPurchaseHistory`
Notifies when `VendingMachine.AddPurchaseHistory` runs (`OnVendingMachineAddPurchaseHistory`).
```csharp
private void OnVendingMachineAddPurchaseHistory(Int32 itemId, Int32 amount, Int32 priceId, Int32 price, Boolean itemIsBp, Boolean priceIsBp) {  }
```

#### `OnVendingMachineClearAllVendingCustomerHistory`
Notifies when `VendingMachine.ClearAllVendingCustomerHistory` runs (`OnVendingMachineClearAllVendingCustomerHistory`).
```csharp
private void OnVendingMachineClearAllVendingCustomerHistory() {  }
```

#### `OnVendingMachineClearAllVendingHistory`
Notifies when `VendingMachine.ClearAllVendingHistory` runs (`OnVendingMachineClearAllVendingHistory`).
```csharp
private void OnVendingMachineClearAllVendingHistory() {  }
```

#### `OnVendingMachineSV_RequestLongTermData`
Notifies when `VendingMachine.SV_RequestLongTermData` runs (`OnVendingMachineSV_RequestLongTermData`).
```csharp
private void OnVendingMachineSV_RequestLongTermData(RPCMessage msg) {  }
```

#### `OnVendingMachineSV_RequestPurchaseData`
Notifies when `VendingMachine.SV_RequestPurchaseData` runs (`OnVendingMachineSV_RequestPurchaseData`).
```csharp
private void OnVendingMachineSV_RequestPurchaseData(RPCMessage msg) {  }
```

### Electrical (35)

#### `OnBoomBoxClearRadioByUser`
Notifies when `BoomBox.ClearRadioByUser` runs (`OnBoomBoxClearRadioByUser`).
```csharp
private void OnBoomBoxClearRadioByUser(Arg arg) {  }
```

#### `OnBoomBoxClearRadioByUserId`
Notifies when `BoomBox.ClearRadioByUserId` runs (`OnBoomBoxClearRadioByUserId`).
```csharp
private void OnBoomBoxClearRadioByUserId(UInt64 id) {  }
```

#### `OnBoomBoxGetStationData`
Notifies when `BoomBox.GetStationData` runs (`OnBoomBoxGetStationData`).
```csharp
private void OnBoomBoxGetStationData() {  }
```

#### `OnBoomBoxLoadStations`
Notifies when `BoomBox.LoadStations` runs (`OnBoomBoxLoadStations`).
```csharp
private void OnBoomBoxLoadStations() {  }
```

#### `OnBoomBoxParseServerUrlList`
Notifies when `BoomBox.ParseServerUrlList` runs (`OnBoomBoxParseServerUrlList`).
```csharp
private void OnBoomBoxParseServerUrlList() {  }
```

#### `OnElectricSwitchCalculateCurrentEnergy`
Notifies when `ElectricSwitch.CalculateCurrentEnergy` runs (`OnElectricSwitchCalculateCurrentEnergy`).
```csharp
private void OnElectricSwitchCalculateCurrentEnergy(Int32 inputAmount, Int32 inputSlot) {  }
```

#### `OnElectricSwitchConsumptionAmount`
Notifies when `ElectricSwitch.ConsumptionAmount` runs (`OnElectricSwitchConsumptionAmount`).
```csharp
private void OnElectricSwitchConsumptionAmount() {  }
```

#### `OnElectricSwitchGetPassthroughAmount`
Notifies when `ElectricSwitch.GetPassthroughAmount` runs (`OnElectricSwitchGetPassthroughAmount`).
```csharp
private void OnElectricSwitchGetPassthroughAmount(Int32 outputSlot) {  }
```

#### `OnElectricSwitchResetIOState`
Notifies when `ElectricSwitch.ResetIOState` runs (`OnElectricSwitchResetIOState`).
```csharp
private void OnElectricSwitchResetIOState() {  }
```

#### `OnElectricSwitchWantsPower`
Notifies when `ElectricSwitch.WantsPower` runs (`OnElectricSwitchWantsPower`).
```csharp
private void OnElectricSwitchWantsPower(Int32 inputIndex) {  }
```

#### `OnElevatorCallElevator`
Notifies when `Elevator.CallElevator` runs (`OnElevatorCallElevator`).
```csharp
private void OnElevatorCallElevator() {  }
```

#### `OnElevatorConsumptionAmount`
Notifies when `Elevator.ConsumptionAmount` runs (`OnElevatorConsumptionAmount`).
```csharp
private void OnElevatorConsumptionAmount() {  }
```

#### `OnElevatorOnDeployed`
Notifies when `Elevator.OnDeployed` runs (`OnElevatorOnDeployed`).
```csharp
private void OnElevatorOnDeployed(BaseEntity parent, BasePlayer deployedBy, Item fromItem) {  }
```

#### `OnElevatorOpenLiftDoors`
Notifies when `Elevator.OpenLiftDoors` runs (`OnElevatorOpenLiftDoors`).
```csharp
private void OnElevatorOpenLiftDoors() {  }
```

#### `OnElevatorServer_RaiseLowerElevator`
Notifies when `Elevator.Server_RaiseLowerElevator` runs (`OnElevatorServer_RaiseLowerElevator`).
```csharp
private void OnElevatorServer_RaiseLowerElevator(Int32 targetFloor, Boolean relative, Boolean& wantsMoveUp) {  }
```

#### `OnNeonSignConsumptionAmount`
Notifies when `NeonSign.ConsumptionAmount` runs (`OnNeonSignConsumptionAmount`).
```csharp
private void OnNeonSignConsumptionAmount() {  }
```

#### `OnNeonSignDesiredPower`
Notifies when `NeonSign.DesiredPower` runs (`OnNeonSignDesiredPower`).
```csharp
private void OnNeonSignDesiredPower(Int32 inputIndex) {  }
```

#### `OnNeonSignSwitchToFrame`
Notifies when `NeonSign.SwitchToFrame` runs (`OnNeonSignSwitchToFrame`).
```csharp
private void OnNeonSignSwitchToFrame(Int32 index) {  }
```

#### `OnNeonSignUpdateFromInput`
Notifies when `NeonSign.UpdateFromInput` runs (`OnNeonSignUpdateFromInput`).
```csharp
private void OnNeonSignUpdateFromInput(Int32 inputAmount, Int32 inputSlot) {  }
```

#### `OnNeonSignUpdateHasPower`
Notifies when `NeonSign.UpdateHasPower` runs (`OnNeonSignUpdateHasPower`).
```csharp
private void OnNeonSignUpdateHasPower(Int32 inputAmount, Int32 inputSlot) {  }
```

#### `OnRFBroadcasterCanChangeFrequency`
Notifies when `RFBroadcaster.CanChangeFrequency` runs (`OnRFBroadcasterCanChangeFrequency`).
```csharp
private void OnRFBroadcasterCanChangeFrequency(BasePlayer player) {  }
```

#### `OnRFBroadcasterGetFrequency`
Notifies when `RFBroadcaster.GetFrequency` runs (`OnRFBroadcasterGetFrequency`).
```csharp
private void OnRFBroadcasterGetFrequency() {  }
```

#### `OnRFBroadcasterGetMaxRange`
Notifies when `RFBroadcaster.GetMaxRange` runs (`OnRFBroadcasterGetMaxRange`).
```csharp
private void OnRFBroadcasterGetMaxRange() {  }
```

#### `OnRFBroadcasterGetPosition`
Notifies when `RFBroadcaster.GetPosition` runs (`OnRFBroadcasterGetPosition`).
```csharp
private void OnRFBroadcasterGetPosition() {  }
```

#### `OnRFBroadcasterRFSignalUpdate`
Notifies when `RFBroadcaster.RFSignalUpdate` runs (`OnRFBroadcasterRFSignalUpdate`).
```csharp
private void OnRFBroadcasterRFSignalUpdate(Boolean on) {  }
```

#### `OnRFReceiverCanChangeFrequency`
Notifies when `RFReceiver.CanChangeFrequency` runs (`OnRFReceiverCanChangeFrequency`).
```csharp
private void OnRFReceiverCanChangeFrequency(BasePlayer player) {  }
```

#### `OnRFReceiverGetFrequency`
Notifies when `RFReceiver.GetFrequency` runs (`OnRFReceiverGetFrequency`).
```csharp
private void OnRFReceiverGetFrequency() {  }
```

#### `OnRFReceiverGetMaxRange`
Notifies when `RFReceiver.GetMaxRange` runs (`OnRFReceiverGetMaxRange`).
```csharp
private void OnRFReceiverGetMaxRange() {  }
```

#### `OnRFReceiverGetPosition`
Notifies when `RFReceiver.GetPosition` runs (`OnRFReceiverGetPosition`).
```csharp
private void OnRFReceiverGetPosition() {  }
```

#### `OnRFReceiverRFSignalUpdate`
Notifies when `RFReceiver.RFSignalUpdate` runs (`OnRFReceiverRFSignalUpdate`).
```csharp
private void OnRFReceiverRFSignalUpdate(Boolean on) {  }
```

#### `OnTelephoneAnswerPhone`
Notifies when `Telephone.AnswerPhone` runs (`OnTelephoneAnswerPhone`).
```csharp
private void OnTelephoneAnswerPhone(RPCMessage msg) {  }
```

#### `OnTelephoneClearCurrentUser`
Notifies when `Telephone.ClearCurrentUser` runs (`OnTelephoneClearCurrentUser`).
```csharp
private void OnTelephoneClearCurrentUser(RPCMessage msg) {  }
```

#### `OnTelephoneDoServerDestroy`
Notifies when `Telephone.DoServerDestroy` runs (`OnTelephoneDoServerDestroy`).
```csharp
private void OnTelephoneDoServerDestroy() {  }
```

#### `OnTelephoneInitiateCall`
Notifies when `Telephone.InitiateCall` runs (`OnTelephoneInitiateCall`).
```csharp
private void OnTelephoneInitiateCall(RPCMessage msg) {  }
```

#### `OnTelephoneSetCurrentUser`
Notifies when `Telephone.SetCurrentUser` runs (`OnTelephoneSetCurrentUser`).
```csharp
private void OnTelephoneSetCurrentUser(RPCMessage msg) {  }
```

### Electronic (28)

#### `OnButtonPress`
Intercepts/can cancel `PressButton.RPC_Press` runs (`OnButtonPress`).
```csharp
private object? OnButtonPress(RPCMessage msg) { return null; }
```

#### `OnCardSwipe`
Intercepts/can cancel `CardReader.ServerCardSwiped` runs (`OnCardSwipe`).
```csharp
private object? OnCardSwipe(RPCMessage msg) { return null; }
```

#### `OnCCTVDirectionChange`
Intercepts/can cancel `CCTV_RC.Server_SetDir` runs (`OnCCTVDirectionChange`).
```csharp
private object? OnCCTVDirectionChange(RPCMessage msg) { return null; }
```

#### `OnCounterModeToggle`
Notifies when `PowerCounter.ToggleDisplayMode` runs (`OnCounterModeToggle`).
```csharp
private void OnCounterModeToggle(RPCMessage msg) {  }
```

#### `OnCounterModeToggle`
Notifies when `PowerCounter.ToggleDisplayMode` runs (`OnCounterModeToggle`).
```csharp
private void OnCounterModeToggle(RPCMessage msg) {  }
```

#### `OnCounterTargetChange`
Notifies when `PowerCounter.SERVER_SetTarget` runs (`OnCounterTargetChange`).
```csharp
private void OnCounterTargetChange(RPCMessage msg) {  }
```

#### `OnCounterTargetChange`
Notifies when `PowerCounter.SERVER_SetTarget` runs (`OnCounterTargetChange`).
```csharp
private void OnCounterTargetChange(RPCMessage msg) {  }
```

#### `OnDigitalClockAlarmsSet`
Intercepts/can cancel `DigitalClock.RPC_SetAlarms` runs (`OnDigitalClockAlarmsSet`).
```csharp
private object? OnDigitalClockAlarmsSet(RPCMessage msg) { return null; }
```

#### `OnDigitalClockRing`
Intercepts/can cancel `DigitalClock.Ring` runs (`OnDigitalClockRing`).
```csharp
private object? OnDigitalClockRing() { return null; }
```

#### `OnDigitalClockRingStop`
Intercepts/can cancel `DigitalClock.StopRinging` runs (`OnDigitalClockRingStop`).
```csharp
private object? OnDigitalClockRingStop() { return null; }
```

#### `OnDigitalClockSetAlarms`
Intercepts/can cancel `DigitalClock.RPC_SetAlarms` runs (`OnDigitalClockSetAlarms`).
```csharp
private object? OnDigitalClockSetAlarms(RPCMessage msg) { return null; }
```

#### `OnDigitalClockStopRinging`
Intercepts/can cancel `DigitalClock.StopRinging` runs (`OnDigitalClockStopRinging`).
```csharp
private object? OnDigitalClockStopRinging() { return null; }
```

#### `OnEntityControl`
Intercepts/can cancel `AutoTurret.CanControl` runs (`OnEntityControl`).
```csharp
private object? OnEntityControl(UInt64 playerID) { return null; }
```

#### `OnEntityControl`
Intercepts/can cancel `PoweredRemoteControlEntity.CanControl` runs (`OnEntityControl`).
```csharp
private object? OnEntityControl(UInt64 playerID) { return null; }
```

#### `OnEntityControl`
Intercepts/can cancel `RemoteControlEntity.CanControl` runs (`OnEntityControl`).
```csharp
private object? OnEntityControl(UInt64 playerID) { return null; }
```

#### `OnExcavatorSuppliesRequest`
Intercepts/can cancel `ExcavatorSignalComputer.RequestSupplies` runs (`OnExcavatorSuppliesRequest`).
```csharp
private object? OnExcavatorSuppliesRequest(RPCMessage rpc) { return null; }
```

#### `OnExcavatorSuppliesRequested`
Notifies when `ExcavatorSignalComputer.RequestSupplies` runs (`OnExcavatorSuppliesRequested`).
```csharp
private void OnExcavatorSuppliesRequested(RPCMessage rpc) {  }
```

#### `OnInputUpdate`
Intercepts/can cancel `IOEntity.UpdateFromInput` runs (`OnInputUpdate`).
```csharp
private object? OnInputUpdate(Int32 inputAmount, Int32 inputSlot) { return null; }
```

#### `OnIORefCleared`
Notifies when `IOEntity/IORef.Clear` runs (`OnIORefCleared`).
```csharp
private void OnIORefCleared() {  }
```

#### `OnIORefCleared`
Notifies when `IOEntity/IORef.Clear` runs (`OnIORefCleared`).
```csharp
private void OnIORefCleared() {  }
```

#### `OnOutputUpdate`
Intercepts/can cancel `IOEntity.UpdateOutputs` runs (`OnOutputUpdate`).
```csharp
private object? OnOutputUpdate() { return null; }
```

#### `OnPhoneNameUpdate`
Intercepts/can cancel `PhoneController.UpdatePhoneName` runs (`OnPhoneNameUpdate`).
```csharp
private object? OnPhoneNameUpdate(String newName) { return null; }
```

#### `OnPhoneNameUpdated`
Notifies when `PhoneController.UpdatePhoneName` runs (`OnPhoneNameUpdated`).
```csharp
private void OnPhoneNameUpdated(String newName) {  }
```

#### `OnPowergridStageChange`
Notifies when `PowergridManager.ServerTick` runs (`OnPowergridStageChange`).
```csharp
private void OnPowergridStageChange() {  }
```

#### `OnPowergridStageChange`
Notifies when `PowergridManager.ServerTick` runs (`OnPowergridStageChange`).
```csharp
private void OnPowergridStageChange() {  }
```

#### `OnPowergridStageChanged`
Notifies when `PowergridManager.ServerTick` runs (`OnPowergridStageChanged`).
```csharp
private void OnPowergridStageChanged() {  }
```

#### `OnSensorDetect`
Notifies when `HBHFSensor.CountDetectedPlayers` runs (`OnSensorDetect`).
```csharp
private void OnSensorDetect() {  }
```

#### `OnSolarPanelSunUpdate`
Intercepts/can cancel `SolarPanel.SunUpdate` runs (`OnSolarPanelSunUpdate`).
```csharp
private object? OnSolarPanelSunUpdate() { return null; }
```

### Elevator (6)

#### `CanElevatorLiftMove`
Intercepts/can cancel `ElevatorLift.CanMove` runs (`CanElevatorLiftMove`).
```csharp
private object? CanElevatorLiftMove() { return null; }
```

#### `OnElevatorButtonPress`
Intercepts/can cancel `ElevatorLift.Server_RaiseLowerFloor` runs (`OnElevatorButtonPress`).
```csharp
private object? OnElevatorButtonPress(RPCMessage msg) { return null; }
```

#### `OnElevatorCall`
Intercepts/can cancel `Elevator.<CallElevator>b__26_0` runs (`OnElevatorCall`).
```csharp
private object? OnElevatorCall(Elevator elevatorEnt) { return null; }
```

#### `OnElevatorMove`
Notifies when `Elevator.RequestMoveLiftTo` runs (`OnElevatorMove`).
```csharp
private void OnElevatorMove(Int32 targetFloor, Single& timeToTravel, Elevator fromElevator) {  }
```

#### `OnLiftUse`
Intercepts/can cancel `Lift.RPC_UseLift` runs (`OnLiftUse`).
```csharp
private object? OnLiftUse(RPCMessage rpc) { return null; }
```

#### `OnLiftUse`
Intercepts/can cancel `ProceduralLift.RPC_UseLift` runs (`OnLiftUse`).
```csharp
private object? OnLiftUse(RPCMessage rpc) { return null; }
```

### Entity (128)

#### `CanEntityBeHostile`
Intercepts/can cancel `BaseCombatEntity.IsHostile` runs (`CanEntityBeHostile`).
```csharp
private object? CanEntityBeHostile() { return null; }
```

#### `CanEntityBeHostile`
Intercepts/can cancel `BasePlayer.IsHostile` runs (`CanEntityBeHostile`).
```csharp
private object? CanEntityBeHostile() { return null; }
```

#### `CanExplosiveStick`
Intercepts/can cancel `TimedExplosive.CanStickTo` runs (`CanExplosiveStick`).
```csharp
private object? CanExplosiveStick(BaseEntity entity) { return null; }
```

#### `CanLootEntity`
Intercepts/can cancel `WorldItem.RPC_OpenLoot` runs (`CanLootEntity`).
```csharp
private object? CanLootEntity(RPCMessage rpc) { return null; }
```

#### `CanMannequinChangePose`
Intercepts/can cancel `Mannequin.Server_ChangePose` runs (`CanMannequinChangePose`).
```csharp
private object? CanMannequinChangePose(RPCMessage msg) { return null; }
```

#### `CanMannequinSwap`
Intercepts/can cancel `Mannequin.Server_RequestSwap` runs (`CanMannequinSwap`).
```csharp
private object? CanMannequinSwap(RPCMessage msg) { return null; }
```

#### `CanSamSiteShoot`
Intercepts/can cancel `SamSite.WeaponTick` runs (`CanSamSiteShoot`).
```csharp
private object? CanSamSiteShoot() { return null; }
```

#### `CanSeeStash`
Intercepts/can cancel `BasePlayer.CheckStashRevealInvoke` runs (`CanSeeStash`).
```csharp
private object? CanSeeStash() { return null; }
```

#### `CanWaterBallSplash`
Intercepts/can cancel `WaterBall.DoSplash` runs (`CanWaterBallSplash`).
```csharp
private object? CanWaterBallSplash(Vector3 position, Single radius, ItemDefinition liquidDef, Int32 amount, Boolean funWater) { return null; }
```

#### `IOnBaseCombatEntityHurt`
Intercepts/can cancel `BaseCombatEntity.Hurt` runs (`IOnBaseCombatEntityHurt`).
```csharp
private object? IOnBaseCombatEntityHurt(Single amount) { return null; }
```

#### `IOnEntitySaved`
Notifies when `BaseNetworkable.ToStream` runs (`IOnEntitySaved`).
```csharp
private void IOnEntitySaved(Stream stream, SaveInfo saveInfo) {  }
```

#### `OnAirdrop`
Notifies when `CargoPlane.UpdateDropPosition` runs (`OnAirdrop`).
```csharp
private void OnAirdrop(Vector3 newDropPosition) {  }
```

#### `OnAnalysisComplete`
Notifies when `SurveyCrater.AnalysisComplete` runs (`OnAnalysisComplete`).
```csharp
private void OnAnalysisComplete(RPCMessage msg) {  }
```

#### `OnArcadeAddScore`
Notifies when `BaseArcadeMachine.AddScore` runs (`OnArcadeAddScore`).
```csharp
private void OnArcadeAddScore(BasePlayer player, Int32 score) {  }
```

#### `OnArcadeScoreAdded`
Notifies when `BaseArcadeMachine.AddScore` runs (`OnArcadeScoreAdded`).
```csharp
private void OnArcadeScoreAdded(BasePlayer player, Int32 score) {  }
```

#### `OnBedMade`
Notifies when `SleepingBag.RPC_MakeBed` runs (`OnBedMade`).
```csharp
private void OnBedMade(RPCMessage msg) {  }
```

#### `OnBigWheelLoss`
Notifies when `BigWheelGame.Payout` runs (`OnBigWheelLoss`).
```csharp
private void OnBigWheelLoss() {  }
```

#### `OnBigWheelWin`
Notifies when `BigWheelGame.Payout` runs (`OnBigWheelWin`).
```csharp
private void OnBigWheelWin() {  }
```

#### `OnBuildingPrivilege`
Intercepts/can cancel `BaseEntity.GetBuildingPrivilege` runs (`OnBuildingPrivilege`).
```csharp
private object? OnBuildingPrivilege(OBB obb, Boolean cached, Single cacheDuration, BuildingPrivlidge exclude, Boolean ignorePosition) { return null; }
```

#### `OnCargoPlaneSignaled`
Notifies when `SupplySignal.Explode` runs (`OnCargoPlaneSignaled`).
```csharp
private void OnCargoPlaneSignaled() {  }
```

#### `OnCargoShipApproachingHarbor`
Notifies when `CargoShip.StartHarborApproach` runs (`OnCargoShipApproachingHarbor`).
```csharp
private void OnCargoShipApproachingHarbor() {  }
```

#### `OnCargoShipArrivedAtHarbor`
Notifies when `CargoShip.OnArrivedAtHarbor` runs (`OnCargoShipArrivedAtHarbor`).
```csharp
private void OnCargoShipArrivedAtHarbor() {  }
```

#### `OnCargoShipEgress`
Intercepts/can cancel `CargoShip.StartEgress` runs (`OnCargoShipEgress`).
```csharp
private object? OnCargoShipEgress() { return null; }
```

#### `OnCargoShipHarborApproach`
Intercepts/can cancel `CargoShip.StartHarborApproach` runs (`OnCargoShipHarborApproach`).
```csharp
private object? OnCargoShipHarborApproach(CargoNotifier cn) { return null; }
```

#### `OnCargoShipHarborArrived`
Notifies when `CargoShip.OnArrivedAtHarbor` runs (`OnCargoShipHarborArrived`).
```csharp
private void OnCargoShipHarborArrived() {  }
```

#### `OnCargoShipHarborLeave`
Notifies when `CargoShip.LeaveHarbor` runs (`OnCargoShipHarborLeave`).
```csharp
private void OnCargoShipHarborLeave() {  }
```

#### `OnCargoShipLeavingHarbor`
Notifies when `CargoShip.LeaveHarbor` runs (`OnCargoShipLeavingHarbor`).
```csharp
private void OnCargoShipLeavingHarbor() {  }
```

#### `OnCargoShipSpawnCrate`
Intercepts/can cancel `CargoShip.RespawnLoot` runs (`OnCargoShipSpawnCrate`).
```csharp
private object? OnCargoShipSpawnCrate() { return null; }
```

#### `OnContainerDropItems`
Intercepts/can cancel `DropUtil.DropItems` runs (`OnContainerDropItems`).
```csharp
private object? OnContainerDropItems(ItemContainer container, Vector3 position, Boolean scatter) { return null; }
```

#### `OnCrateDropped`
Notifies when `HackableLockedCrate.SetWasDropped` runs (`OnCrateDropped`).
```csharp
private void OnCrateDropped() {  }
```

#### `OnCrateHack`
Notifies when `HackableLockedCrate.StartHacking` runs (`OnCrateHack`).
```csharp
private void OnCrateHack() {  }
```

#### `OnCrateHackEnd`
Notifies when `HackableLockedCrate.HackProgress` runs (`OnCrateHackEnd`).
```csharp
private void OnCrateHackEnd() {  }
```

#### `OnCrateLanded`
Notifies when `HackableLockedCrate.LandCheck` runs (`OnCrateLanded`).
```csharp
private void OnCrateLanded() {  }
```

#### `OnCrateLaptopAttack`
Intercepts/can cancel `HackableLockedCrate.OnAttacked` runs (`OnCrateLaptopAttack`).
```csharp
private object? OnCrateLaptopAttack(HitInfo info) { return null; }
```

#### `OnCrateSpawned`
Notifies when `PatrolHelicopter.OnDied` runs (`OnCrateSpawned`).
```csharp
private void OnCrateSpawned(HitInfo info) {  }
```

#### `OnCrateSpawned`
Notifies when `BradleyAPC.OnDied` runs (`OnCrateSpawned`).
```csharp
private void OnCrateSpawned(HitInfo info) {  }
```

#### `OnDebrisSpawn`
Intercepts/can cancel `DecayEntity.SpawnDebris` runs (`OnDebrisSpawn`).
```csharp
private object? OnDebrisSpawn(Vector3 localPos, Quaternion rot, Boolean dropToTerrain) { return null; }
```

#### `OnDecayDamage`
Intercepts/can cancel `DecayEntity.OnDecay` runs (`OnDecayDamage`).
```csharp
private object? OnDecayDamage(Decay decay, Single decayDeltaTime) { return null; }
```

#### `OnDecayHeal`
Intercepts/can cancel `DecayEntity.OnDecay` runs (`OnDecayHeal`).
```csharp
private object? OnDecayHeal(Decay decay, Single decayDeltaTime) { return null; }
```

#### `OnDieselEngineToggle`
Intercepts/can cancel `DieselEngine.EngineSwitch` runs (`OnDieselEngineToggle`).
```csharp
private object? OnDieselEngineToggle(RPCMessage msg) { return null; }
```

#### `OnDieselEngineToggled`
Notifies when `DieselEngine.EngineOff` runs (`OnDieselEngineToggled`).
```csharp
private void OnDieselEngineToggled() {  }
```

#### `OnDieselEngineToggled`
Notifies when `DieselEngine.EngineOn` runs (`OnDieselEngineToggled`).
```csharp
private void OnDieselEngineToggled() {  }
```

#### `OnEntityActiveCheck`
Intercepts/can cancel `BaseEntity/RPC_Server/IsActiveItem.Test` runs (`OnEntityActiveCheck`).
```csharp
private object? OnEntityActiveCheck(System.UInt32, System.String, BaseEntity, BasePlayer) { return null; }
```

#### `OnEntityCrateSpawned`
Notifies when `PatrolHelicopter.OnDied` runs (`OnEntityCrateSpawned`).
```csharp
private void OnEntityCrateSpawned(HitInfo info) {  }
```

#### `OnEntityDeath`
Notifies when `ResourceEntity.OnDied` runs (`OnEntityDeath`).
```csharp
private void OnEntityDeath(HitInfo info) {  }
```

#### `OnEntityDeath`
Notifies when `MonumentBlocker.OnDied` runs (`OnEntityDeath`).
```csharp
private void OnEntityDeath(HitInfo info) {  }
```

#### `OnEntityDeath`
Notifies when `BaseCombatEntity.Die` runs (`OnEntityDeath`).
```csharp
private void OnEntityDeath(HitInfo info) {  }
```

#### `OnEntityDestroy`
Intercepts/can cancel `CH47HelicopterAIController.OnDied` runs (`OnEntityDestroy`).
```csharp
private object? OnEntityDestroy(HitInfo info) { return null; }
```

#### `OnEntityDestroy`
Intercepts/can cancel `BradleyAPC.OnDied` runs (`OnEntityDestroy`).
```csharp
private object? OnEntityDestroy(HitInfo info) { return null; }
```

#### `OnEntityDismounted`
Notifies when `BaseMountable.DismountPlayer` runs (`OnEntityDismounted`).
```csharp
private void OnEntityDismounted(BasePlayer player, Boolean lite) {  }
```

#### `OnEntityDismounted`
Notifies when `BaseMountable.DismountPlayer` runs (`OnEntityDismounted`).
```csharp
private void OnEntityDismounted(BasePlayer player, Boolean lite) {  }
```

#### `OnEntityDistanceCheck`
Intercepts/can cancel `BaseEntity/RPC_Server/MaxDistance.Test` runs (`OnEntityDistanceCheck`).
```csharp
private object? OnEntityDistanceCheck(System.UInt32, System.String, BaseEntity, BasePlayer, System.Single, System.Boolean) { return null; }
```

#### `OnEntityEnter`
Intercepts/can cancel `TriggerBase.OnEntityEnter` runs (`OnEntityEnter`).
```csharp
private object? OnEntityEnter(BaseEntity ent) { return null; }
```

#### `OnEntityEnter`
Intercepts/can cancel `TriggerComfort.OnEntityEnter` runs (`OnEntityEnter`).
```csharp
private object? OnEntityEnter(BaseEntity ent) { return null; }
```

#### `OnEntityFlagsChanged`
Notifies when `BaseEntity.OnFlagsChanged` runs (`OnEntityFlagsChanged`).
```csharp
private void OnEntityFlagsChanged(Flags old, Flags next) {  }
```

#### `OnEntityFlagsNetworkUpdate`
Intercepts/can cancel `BaseEntity.SendNetworkUpdate_Flags` runs (`OnEntityFlagsNetworkUpdate`).
```csharp
private object? OnEntityFlagsNetworkUpdate() { return null; }
```

#### `OnEntityFromOwnerCheck`
Intercepts/can cancel `BaseEntity/RPC_Server/FromOwner.Test` runs (`OnEntityFromOwnerCheck`).
```csharp
private object? OnEntityFromOwnerCheck(System.UInt32, System.String, BaseEntity, BasePlayer) { return null; }
```

#### `OnEntityGibsCreated`
Notifies when `ServerGib.CreateGibs` runs (`OnEntityGibsCreated`).
```csharp
private void OnEntityGibsCreated(String entityToCreatePath, GameObject creator, GameObject gibSource, Vector3 inheritVelocity, Single spreadVelocity) {  }
```

#### `OnEntityGroundMissing`
Intercepts/can cancel `DestroyOnGroundMissing.OnGroundMissing` runs (`OnEntityGroundMissing`).
```csharp
private object? OnEntityGroundMissing() { return null; }
```

#### `OnEntityKill`
Intercepts/can cancel `BaseNetworkable.Kill` runs (`OnEntityKill`).
```csharp
private object? OnEntityKill(DestroyMode mode, Boolean callOnKilled) { return null; }
```

#### `OnEntityLeave`
Intercepts/can cancel `TriggerBase.OnEntityLeave` runs (`OnEntityLeave`).
```csharp
private object? OnEntityLeave(BaseEntity ent) { return null; }
```

#### `OnEntityLeave`
Intercepts/can cancel `TriggerComfort.OnEntityLeave` runs (`OnEntityLeave`).
```csharp
private object? OnEntityLeave(BaseEntity ent) { return null; }
```

#### `OnEntityLoaded`
Notifies when `BaseNetworkable.Load` runs (`OnEntityLoaded`).
```csharp
private void OnEntityLoaded(LoadInfo info) {  }
```

#### `OnEntityMarkHostile`
Intercepts/can cancel `BaseCombatEntity.MarkHostileFor` runs (`OnEntityMarkHostile`).
```csharp
private object? OnEntityMarkHostile(Single duration) { return null; }
```

#### `OnEntityMarkHostile`
Intercepts/can cancel `BasePlayer.MarkHostileFor` runs (`OnEntityMarkHostile`).
```csharp
private object? OnEntityMarkHostile(Single duration) { return null; }
```

#### `OnEntityPickedUp`
Notifies when `BaseCombatEntity.OnPickedUp` runs (`OnEntityPickedUp`).
```csharp
private void OnEntityPickedUp(Item createdItem, BasePlayer player) {  }
```

#### `OnEntitySnapshot`
Intercepts/can cancel `BaseNetworkable.SendAsSnapshot` runs (`OnEntitySnapshot`).
```csharp
private object? OnEntitySnapshot(Connection connection, Boolean ordered) { return null; }
```

#### `OnEntitySnapshot`
Intercepts/can cancel `BasePlayer.SendEntitySnapshot` runs (`OnEntitySnapshot`).
```csharp
private object? OnEntitySnapshot(BaseNetworkable ent) { return null; }
```

#### `OnEntitySnapshot`
Intercepts/can cancel `BaseNetworkable.SendAsSnapshot` runs (`OnEntitySnapshot`).
```csharp
private object? OnEntitySnapshot(Connection connection, NetWrite write, ThreadSafeTime& time, Boolean ordered) { return null; }
```

#### `OnEntitySpawned`
Notifies when `BaseNetworkable.Spawn` runs (`OnEntitySpawned`).
```csharp
private void OnEntitySpawned() {  }
```

#### `OnEntityStabilityCheck`
Intercepts/can cancel `StabilityEntity.StabilityCheck` runs (`OnEntityStabilityCheck`).
```csharp
private object? OnEntityStabilityCheck() { return null; }
```

#### `OnEntityTakeDamage`
Intercepts/can cancel `ResourceEntity.OnAttacked` runs (`OnEntityTakeDamage`).
```csharp
private object? OnEntityTakeDamage(HitInfo info) { return null; }
```

#### `OnEntityTakeDamage`
Intercepts/can cancel `MonumentBlocker.OnAttacked` runs (`OnEntityTakeDamage`).
```csharp
private object? OnEntityTakeDamage(HitInfo info) { return null; }
```

#### `OnEntityTakeDamage`
Intercepts/can cancel `Rust.Ai.Gen2.LivestockAnimal.Hurt` runs (`OnEntityTakeDamage`).
```csharp
private object? OnEntityTakeDamage(HitInfo info) { return null; }
```

#### `OnEntityVisibilityCheck`
Intercepts/can cancel `BaseEntity/RPC_Server/IsVisible.Test` runs (`OnEntityVisibilityCheck`).
```csharp
private object? OnEntityVisibilityCheck(System.UInt32, System.String, BaseEntity, BasePlayer, System.Single) { return null; }
```

#### `OnEventTrigger`
Intercepts/can cancel `TriggeredEventPrefab.RunEvent` runs (`OnEventTrigger`).
```csharp
private object? OnEventTrigger() { return null; }
```

#### `OnFreeableContainerRelease`
Intercepts/can cancel `FreeableLootContainer.Release` runs (`OnFreeableContainerRelease`).
```csharp
private object? OnFreeableContainerRelease(BasePlayer ply) { return null; }
```

#### `OnFreeableContainerReleased`
Notifies when `FreeableLootContainer.Release` runs (`OnFreeableContainerReleased`).
```csharp
private void OnFreeableContainerReleased(BasePlayer ply) {  }
```

#### `OnFreeableContainerReleaseStarted`
Notifies when `FreeableLootContainer.RPC_FreeCrateTimer` runs (`OnFreeableContainerReleaseStarted`).
```csharp
private void OnFreeableContainerReleaseStarted(RPCMessage msg) {  }
```

#### `OnGibsSpawned`
Notifies when `ServerGib.CreateGibs` runs (`OnGibsSpawned`).
```csharp
private void OnGibsSpawned(String entityToCreatePath, GameObject creator, GameObject gibSource, Vector3 inheritVelocity, Single spreadVelocity) {  }
```

#### `OnHotAirBalloonToggle`
Intercepts/can cancel `HotAirBalloon.EngineSwitch` runs (`OnHotAirBalloonToggle`).
```csharp
private object? OnHotAirBalloonToggle(RPCMessage msg) { return null; }
```

#### `OnHotAirBalloonToggled`
Notifies when `HotAirBalloon.EngineSwitch` runs (`OnHotAirBalloonToggled`).
```csharp
private void OnHotAirBalloonToggled(RPCMessage msg) {  }
```

#### `OnHotAirBalloonToggled`
Notifies when `HotAirBalloon.EngineSwitch` runs (`OnHotAirBalloonToggled`).
```csharp
private void OnHotAirBalloonToggled(RPCMessage msg) {  }
```

#### `OnLiquidVesselFill`
Intercepts/can cancel `BaseLiquidVessel.FillCheck` runs (`OnLiquidVesselFill`).
```csharp
private object? OnLiquidVesselFill() { return null; }
```

#### `OnMixingTableFinished`
Notifies when `MixingTable.ProduceItem` runs (`OnMixingTableFinished`).
```csharp
private void OnMixingTableFinished(Recipe recipe, Int32 quantity) {  }
```

#### `OnMixingTableToggle`
Intercepts/can cancel `MixingTable.SVSwitch` runs (`OnMixingTableToggle`).
```csharp
private object? OnMixingTableToggle(RPCMessage msg) { return null; }
```

#### `OnNoGoZoneAdded`
Intercepts/can cancel `PatrolHelicopterAI.NoGoZoneAdded` runs (`OnNoGoZoneAdded`).
```csharp
private object? OnNoGoZoneAdded(DangerZone zone) { return null; }
```

#### `OnOvenCook`
Intercepts/can cancel `BaseOven.Cook` runs (`OnOvenCook`).
```csharp
private object? OnOvenCook(Single deltaTime) { return null; }
```

#### `OnOvenCooked`
Notifies when `BaseOven.Cook` runs (`OnOvenCooked`).
```csharp
private void OnOvenCooked(Single deltaTime) {  }
```

#### `OnOvenStart`
Intercepts/can cancel `BaseOven.StartCooking` runs (`OnOvenStart`).
```csharp
private object? OnOvenStart() { return null; }
```

#### `OnOvenStarted`
Notifies when `BaseOven.StartCooking` runs (`OnOvenStarted`).
```csharp
private void OnOvenStarted() {  }
```

#### `OnOvenTemperature`
Intercepts/can cancel `BaseOven.GetTemperature` runs (`OnOvenTemperature`).
```csharp
private object? OnOvenTemperature(Int32 slot) { return null; }
```

#### `OnOvenToggle`
Intercepts/can cancel `BaseOven.SVSwitch` runs (`OnOvenToggle`).
```csharp
private object? OnOvenToggle(RPCMessage msg) { return null; }
```

#### `OnPatrolHelicopterKill`
Intercepts/can cancel `PatrolHelicopter.Hurt` runs (`OnPatrolHelicopterKill`).
```csharp
private object? OnPatrolHelicopterKill(HitInfo info) { return null; }
```

#### `OnPatrolHelicopterTakeDamage`
Intercepts/can cancel `PatrolHelicopter.Hurt` runs (`OnPatrolHelicopterTakeDamage`).
```csharp
private object? OnPatrolHelicopterTakeDamage(HitInfo info) { return null; }
```

#### `OnPhotoCapture`
Intercepts/can cancel `InstantCameraTool.TakePhoto` runs (`OnPhotoCapture`).
```csharp
private object? OnPhotoCapture(RPCMessage msg) { return null; }
```

#### `OnPhotoCaptured`
Notifies when `InstantCameraTool.TakePhoto` runs (`OnPhotoCaptured`).
```csharp
private void OnPhotoCaptured(RPCMessage msg) {  }
```

#### `OnPlanterBoxFertilize`
Intercepts/can cancel `PlanterBox.FertilizeGrowables` runs (`OnPlanterBoxFertilize`).
```csharp
private object? OnPlanterBoxFertilize() { return null; }
```

#### `OnReactiveTargetReset`
Notifies when `ReactiveTarget.ResetTarget` runs (`OnReactiveTargetReset`).
```csharp
private void OnReactiveTargetReset() {  }
```

#### `OnRecyclerToggle`
Intercepts/can cancel `Recycler.SVSwitch` runs (`OnRecyclerToggle`).
```csharp
private object? OnRecyclerToggle(RPCMessage msg) { return null; }
```

#### `OnRemoteIdentifierUpdate`
Intercepts/can cancel `PoweredRemoteControlEntity.UpdateIdentifier` runs (`OnRemoteIdentifierUpdate`).
```csharp
private object? OnRemoteIdentifierUpdate(String newID, Boolean clientSend) { return null; }
```

#### `OnSamSiteModeToggle`
Intercepts/can cancel `SamSite.ToggleDefenderMode` runs (`OnSamSiteModeToggle`).
```csharp
private object? OnSamSiteModeToggle(RPCMessage msg) { return null; }
```

#### `OnSamSiteTarget`
Notifies when `SamSite.TargetScan` runs (`OnSamSiteTarget`).
```csharp
private void OnSamSiteTarget() {  }
```

#### `OnSamSiteTargetScan`
Notifies when `SamSite.TargetScan` runs (`OnSamSiteTargetScan`).
```csharp
private void OnSamSiteTargetScan() {  }
```

#### `OnSleepingBagDestroy`
Notifies when `SleepingBag.DestroyBag` runs (`OnSleepingBagDestroy`).
```csharp
private void OnSleepingBagDestroy(UInt64 userID, NetworkableId sleepingBag) {  }
```

#### `OnSleepingBagDestroyed`
Notifies when `SleepingBag.DestroyBag` runs (`OnSleepingBagDestroyed`).
```csharp
private void OnSleepingBagDestroyed(UInt64 userID, NetworkableId sleepingBag) {  }
```

#### `OnSleepingBagValidCheck`
Intercepts/can cancel `SleepingBag.ValidForPlayer` runs (`OnSleepingBagValidCheck`).
```csharp
private object? OnSleepingBagValidCheck(UInt64 playerID, Boolean ignoreTimers) { return null; }
```

#### `OnSpawnDebris`
Intercepts/can cancel `DecayEntity.SpawnDebris` runs (`OnSpawnDebris`).
```csharp
private object? OnSpawnDebris(Vector3 localPos, Quaternion rot, Boolean dropToTerrain) { return null; }
```

#### `OnSprayRemove`
Intercepts/can cancel `SprayCanSpray.Server_RequestWaterClear` runs (`OnSprayRemove`).
```csharp
private object? OnSprayRemove(RPCMessage msg) { return null; }
```

#### `OnSprinklerSplashed`
Notifies when `Sprinkler.DoSplash` runs (`OnSprinklerSplashed`).
```csharp
private void OnSprinklerSplashed() {  }
```

#### `OnStashExposed`
Notifies when `BasePlayer.CheckStashRevealInvoke` runs (`OnStashExposed`).
```csharp
private void OnStashExposed() {  }
```

#### `OnStashHidden`
Notifies when `StashContainer.RPC_HideStash` runs (`OnStashHidden`).
```csharp
private void OnStashHidden(RPCMessage rpc) {  }
```

#### `OnStashOcclude`
Intercepts/can cancel `StashContainer.DoOccludedCheck` runs (`OnStashOcclude`).
```csharp
private object? OnStashOcclude() { return null; }
```

#### `OnSupplyDropDropped`
Notifies when `CargoPlane.Update` runs (`OnSupplyDropDropped`).
```csharp
private void OnSupplyDropDropped() {  }
```

#### `OnSupplyDropLanded`
Notifies when `SupplyDrop.OnCollisionEnter` runs (`OnSupplyDropLanded`).
```csharp
private void OnSupplyDropLanded(Collision collision) {  }
```

#### `OnSwitchToggle`
Intercepts/can cancel `ElectricSwitch.RPC_Switch` runs (`OnSwitchToggle`).
```csharp
private object? OnSwitchToggle(RPCMessage msg) { return null; }
```

#### `OnSwitchToggle`
Intercepts/can cancel `FuelGenerator.RPC_EngineSwitch` runs (`OnSwitchToggle`).
```csharp
private object? OnSwitchToggle(RPCMessage msg) { return null; }
```

#### `OnSwitchToggle`
Intercepts/can cancel `IndustrialConveyor.SvSwitch` runs (`OnSwitchToggle`).
```csharp
private object? OnSwitchToggle(RPCMessage msg) { return null; }
```

#### `OnSwitchToggled`
Notifies when `ElectricSwitch.RPC_Switch` runs (`OnSwitchToggled`).
```csharp
private void OnSwitchToggled(RPCMessage msg) {  }
```

#### `OnSwitchToggled`
Notifies when `FuelGenerator.RPC_EngineSwitch` runs (`OnSwitchToggled`).
```csharp
private void OnSwitchToggled(RPCMessage msg) {  }
```

#### `OnSwitchToggled`
Notifies when `IndustrialConveyor.SvSwitch` runs (`OnSwitchToggled`).
```csharp
private void OnSwitchToggled(RPCMessage msg) {  }
```

#### `OnTreeMarkerHit`
Intercepts/can cancel `TreeEntity.DidHitMarker` runs (`OnTreeMarkerHit`).
```csharp
private object? OnTreeMarkerHit(HitInfo info) { return null; }
```

#### `OnWaterCollect`
Intercepts/can cancel `WaterCatcher.CollectWater` runs (`OnWaterCollect`).
```csharp
private object? OnWaterCollect() { return null; }
```

#### `OnWaterCollect`
Intercepts/can cancel `WaterPump.CreateWater` runs (`OnWaterCollect`).
```csharp
private object? OnWaterCollect() { return null; }
```

#### `OnWaterPurified`
Notifies when `WaterPurifier.ConvertWater` runs (`OnWaterPurified`).
```csharp
private void OnWaterPurified(Single timeCooked) {  }
```

#### `OnWaterPurify`
Intercepts/can cancel `WaterPurifier.ConvertWater` runs (`OnWaterPurify`).
```csharp
private object? OnWaterPurify(Single timeCooked) { return null; }
```

#### `OnWindmillUpdate`
Intercepts/can cancel `ElectricWindmill.WindUpdate` runs (`OnWindmillUpdate`).
```csharp
private object? OnWindmillUpdate() { return null; }
```

#### `OnWindmillUpdated`
Notifies when `ElectricWindmill.WindUpdate` runs (`OnWindmillUpdated`).
```csharp
private void OnWindmillUpdated() {  }
```

### Event (10)

#### `OnCargoShipdebug_cargo_status`
Notifies when `CargoShip.debug_cargo_status` runs (`OnCargoShipdebug_cargo_status`).
```csharp
private void OnCargoShipdebug_cargo_status(Arg arg) {  }
```

#### `OnCargoShipdebug_info`
Notifies when `CargoShip.debug_info` runs (`OnCargoShipdebug_info`).
```csharp
private void OnCargoShipdebug_info(Arg arg) {  }
```

#### `OnCargoShipegress`
Notifies when `CargoShip.egress` runs (`OnCargoShipegress`).
```csharp
private void OnCargoShipegress(Arg arg) {  }
```

#### `OnCargoShipGetCargoApproachPath`
Notifies when `CargoShip.GetCargoApproachPath` runs (`OnCargoShipGetCargoApproachPath`).
```csharp
private void OnCargoShipGetCargoApproachPath(Int32 index) {  }
```

#### `OnCargoShipGetNetworkTime`
Notifies when `CargoShip.GetNetworkTime` runs (`OnCargoShipGetNetworkTime`).
```csharp
private void OnCargoShipGetNetworkTime() {  }
```

#### `OnHackableLockedCrateCreateMapMarker`
Notifies when `HackableLockedCrate.CreateMapMarker` runs (`OnHackableLockedCrateCreateMapMarker`).
```csharp
private void OnHackableLockedCrateCreateMapMarker(Single durationMinutes) {  }
```

#### `OnHackableLockedCrateHasBeenLooted`
Notifies when `HackableLockedCrate.HasBeenLooted` runs (`OnHackableLockedCrateHasBeenLooted`).
```csharp
private void OnHackableLockedCrateHasBeenLooted() {  }
```

#### `OnHackableLockedCrateIsBeingHacked`
Notifies when `HackableLockedCrate.IsBeingHacked` runs (`OnHackableLockedCrateIsBeingHacked`).
```csharp
private void OnHackableLockedCrateIsBeingHacked() {  }
```

#### `OnHackableLockedCrateIsFullyHacked`
Notifies when `HackableLockedCrate.IsFullyHacked` runs (`OnHackableLockedCrateIsFullyHacked`).
```csharp
private void OnHackableLockedCrateIsFullyHacked() {  }
```

#### `OnHackableLockedCrateRefreshDecay`
Notifies when `HackableLockedCrate.RefreshDecay` runs (`OnHackableLockedCrateRefreshDecay`).
```csharp
private void OnHackableLockedCrateRefreshDecay() {  }
```

### Farming (20)

#### `OnGrowableEntityCalculateLightQuality`
Notifies when `GrowableEntity.CalculateLightQuality` runs (`OnGrowableEntityCalculateLightQuality`).
```csharp
private void OnGrowableEntityCalculateLightQuality(Boolean forceArtificalUpdate) {  }
```

#### `OnGrowableEntityCalculateQualities`
Notifies when `GrowableEntity.CalculateQualities` runs (`OnGrowableEntityCalculateQualities`).
```csharp
private void OnGrowableEntityCalculateQualities(Boolean firstTime, Boolean forceArtificialLightUpdates, Boolean forceArtificialTemperatureUpdates) {  }
```

#### `OnGrowableEntityCalculateQualities_Water`
Notifies when `GrowableEntity.CalculateQualities_Water` runs (`OnGrowableEntityCalculateQualities_Water`).
```csharp
private void OnGrowableEntityCalculateQualities_Water() {  }
```

#### `OnGrowableEntityQueueForQualityUpdate`
Notifies when `GrowableEntity.QueueForQualityUpdate` runs (`OnGrowableEntityQueueForQualityUpdate`).
```csharp
private void OnGrowableEntityQueueForQualityUpdate() {  }
```

#### `OnGrowableEntitySetGodQuality`
Notifies when `GrowableEntity.SetGodQuality` runs (`OnGrowableEntitySetGodQuality`).
```csharp
private void OnGrowableEntitySetGodQuality(Boolean qual) {  }
```

#### `OnPlanterBoxDoServerDestroy`
Notifies when `PlanterBox.DoServerDestroy` runs (`OnPlanterBoxDoServerDestroy`).
```csharp
private void OnPlanterBoxDoServerDestroy() {  }
```

#### `OnPlanterBoxOnDeployed`
Notifies when `PlanterBox.OnDeployed` runs (`OnPlanterBoxOnDeployed`).
```csharp
private void OnPlanterBoxOnDeployed(BaseEntity parent, BasePlayer deployedBy, Item fromItem) {  }
```

#### `OnPlanterBoxOnItemAddedOrRemoved`
Notifies when `PlanterBox.OnItemAddedOrRemoved` runs (`OnPlanterBoxOnItemAddedOrRemoved`).
```csharp
private void OnPlanterBoxOnItemAddedOrRemoved(Item item, Boolean added, BasePlayer sourcePlayer) {  }
```

#### `OnPlanterBoxOnParentChanging`
Notifies when `PlanterBox.OnParentChanging` runs (`OnPlanterBoxOnParentChanging`).
```csharp
private void OnPlanterBoxOnParentChanging(BaseEntity oldParent, BaseEntity newParent) {  }
```

#### `OnPlanterBoxSetupTimeCaches`
Notifies when `PlanterBox.SetupTimeCaches` runs (`OnPlanterBoxSetupTimeCaches`).
```csharp
private void OnPlanterBoxSetupTimeCaches() {  }
```

#### `OnSprinklerCalculateCurrentEnergy`
Notifies when `Sprinkler.CalculateCurrentEnergy` runs (`OnSprinklerCalculateCurrentEnergy`).
```csharp
private void OnSprinklerCalculateCurrentEnergy(Int32 inputAmount, Int32 inputSlot) {  }
```

#### `OnSprinklerConsumptionAmount`
Notifies when `Sprinkler.ConsumptionAmount` runs (`OnSprinklerConsumptionAmount`).
```csharp
private void OnSprinklerConsumptionAmount() {  }
```

#### `OnSprinklerDesiredPower`
Notifies when `Sprinkler.DesiredPower` runs (`OnSprinklerDesiredPower`).
```csharp
private void OnSprinklerDesiredPower(Int32 inputIndex) {  }
```

#### `OnSprinklerIOStateChanged`
Notifies when `Sprinkler.IOStateChanged` runs (`OnSprinklerIOStateChanged`).
```csharp
private void OnSprinklerIOStateChanged(Int32 inputAmount, Int32 inputSlot) {  }
```

#### `OnSprinklerUpdateHasPower`
Notifies when `Sprinkler.UpdateHasPower` runs (`OnSprinklerUpdateHasPower`).
```csharp
private void OnSprinklerUpdateHasPower(Int32 inputAmount, Int32 inputSlot) {  }
```

#### `OnWaterPurifierDoServerDestroy`
Notifies when `WaterPurifier.DoServerDestroy` runs (`OnWaterPurifierDoServerDestroy`).
```csharp
private void OnWaterPurifierDoServerDestroy() {  }
```

#### `OnWaterPurifierIChildIOEntityProvider.get_ChildIOEntityAnchor`
Notifies when `WaterPurifier.IChildIOEntityProvider.get_ChildIOEntityAnchor` runs (`OnWaterPurifierIChildIOEntityProvider.get_ChildIOEntityAnchor`).
```csharp
private void OnWaterPurifierIChildIOEntityProvider.get_ChildIOEntityAnchor() {  }
```

#### `OnWaterPurifierIChildIOEntityProvider.get_ChildIOEntityPrefab`
Notifies when `WaterPurifier.IChildIOEntityProvider.get_ChildIOEntityPrefab` runs (`OnWaterPurifierIChildIOEntityProvider.get_ChildIOEntityPrefab`).
```csharp
private void OnWaterPurifierIChildIOEntityProvider.get_ChildIOEntityPrefab() {  }
```

#### `OnWaterPurifierIsBoiling`
Notifies when `WaterPurifier.IsBoiling` runs (`OnWaterPurifierIsBoiling`).
```csharp
private void OnWaterPurifierIsBoiling() {  }
```

#### `OnWaterPurifierSpawnStorageEnt`
Notifies when `WaterPurifier.SpawnStorageEnt` runs (`OnWaterPurifierSpawnStorageEnt`).
```csharp
private void OnWaterPurifierSpawnStorageEnt(Boolean load) {  }
```

### Firework (6)

#### `CanDesignFirework`
Intercepts/can cancel `PatternFirework.PlayerCanModify` runs (`CanDesignFirework`).
```csharp
private object? CanDesignFirework(BasePlayer player) { return null; }
```

#### `OnFireworkDamage`
Intercepts/can cancel `BaseFirework.OnAttacked` runs (`OnFireworkDamage`).
```csharp
private object? OnFireworkDamage(HitInfo info) { return null; }
```

#### `OnFireworkDesignChange`
Intercepts/can cancel `PatternFirework.ServerSetFireworkDesign` runs (`OnFireworkDesignChange`).
```csharp
private object? OnFireworkDesignChange(RPCMessage rpc) { return null; }
```

#### `OnFireworkDesignChanged`
Notifies when `PatternFirework.ServerSetFireworkDesign` runs (`OnFireworkDesignChanged`).
```csharp
private void OnFireworkDesignChanged(RPCMessage rpc) {  }
```

#### `OnFireworkExhausted`
Notifies when `BaseFirework.OnExhausted` runs (`OnFireworkExhausted`).
```csharp
private void OnFireworkExhausted() {  }
```

#### `OnFireworkStarted`
Notifies when `BaseFirework.Begin` runs (`OnFireworkStarted`).
```csharp
private void OnFireworkStarted() {  }
```

### Fishing (6)

#### `CanCastFishingRod`
Notifies when `BaseFishingRod.Server_RequestCast` runs (`CanCastFishingRod`).
```csharp
private void CanCastFishingRod(RPCMessage msg) {  }
```

#### `CanCatchFish`
Notifies when `BaseFishingRod.CatchProcessBudgeted` runs (`CanCatchFish`).
```csharp
private void CanCatchFish() {  }
```

#### `OnFishCatch`
Notifies when `BaseFishingRod.CatchProcessBudgeted` runs (`OnFishCatch`).
```csharp
private void OnFishCatch() {  }
```

#### `OnFishCaught`
Notifies when `BaseFishingRod.CatchProcessBudgeted` runs (`OnFishCaught`).
```csharp
private void OnFishCaught() {  }
```

#### `OnFishingRodCast`
Notifies when `BaseFishingRod.Server_RequestCast` runs (`OnFishingRodCast`).
```csharp
private void OnFishingRodCast(RPCMessage msg) {  }
```

#### `OnFishingStopped`
Notifies when `BaseFishingRod.Server_Cancel` runs (`OnFishingStopped`).
```csharp
private void OnFishingStopped(RPCMessage msg) {  }
```

### Fuel (7)

#### `CanCheckFuel`
Intercepts/can cancel `EntityFuelSystem.IsInFuelInteractionRange` runs (`CanCheckFuel`).
```csharp
private object? CanCheckFuel(BasePlayer player) { return null; }
```

#### `CanUseFuel`
Intercepts/can cancel `EntityFuelSystem.TryUseFuel` runs (`CanUseFuel`).
```csharp
private object? CanUseFuel(Single seconds, Single fuelUsedPerSecond) { return null; }
```

#### `OnFuelAmountCheck`
Intercepts/can cancel `EntityFuelSystem.GetFuelAmount` runs (`OnFuelAmountCheck`).
```csharp
private object? OnFuelAmountCheck() { return null; }
```

#### `OnFuelCheck`
Intercepts/can cancel `EntityFuelSystem.HasFuel` runs (`OnFuelCheck`).
```csharp
private object? OnFuelCheck(Boolean forceCheck) { return null; }
```

#### `OnFuelConsume`
Intercepts/can cancel `BaseOven.ConsumeFuel` runs (`OnFuelConsume`).
```csharp
private object? OnFuelConsume(Item fuel, ItemModBurnable burnable) { return null; }
```

#### `OnFuelConsumed`
Notifies when `BaseOven.ConsumeFuel` runs (`OnFuelConsumed`).
```csharp
private void OnFuelConsumed(Item fuel, ItemModBurnable burnable) {  }
```

#### `OnFuelItemCheck`
Intercepts/can cancel `EntityFuelSystem.GetFuelItem` runs (`OnFuelItemCheck`).
```csharp
private object? OnFuelItemCheck() { return null; }
```

### General (2)

#### `ModificationID`
Notifies when `BaseEntity.Save` runs (`ModificationID`).
```csharp
private void ModificationID(SaveInfo info) {  }
```

#### `ModificationID`
Notifies when `BaseEntity.Load` runs (`ModificationID`).
```csharp
private void ModificationID(LoadInfo info) {  }
```

### Industrial (10)

#### `OnConveyorFiltersChange`
Intercepts/can cancel `IndustrialConveyor.RPC_ChangeFilters` runs (`OnConveyorFiltersChange`).
```csharp
private object? OnConveyorFiltersChange(RPCMessage msg) { return null; }
```

#### `OnIndustrialConveyorFiltersSet`
Notifies when `IndustrialConveyor.SetFilters` runs (`OnIndustrialConveyorFiltersSet`).
```csharp
private void OnIndustrialConveyorFiltersSet(List`1 newFilter) {  }
```

#### `OnIndustrialConveyorRun`
Notifies when `IndustrialConveyor.RunConveyor` runs (`OnIndustrialConveyorRun`).
```csharp
private void OnIndustrialConveyorRun() {  }
```

#### `OnIndustrialConveyorSwitch`
Notifies when `IndustrialConveyor.SetSwitch` runs (`OnIndustrialConveyorSwitch`).
```csharp
private void OnIndustrialConveyorSwitch(Boolean wantsOn) {  }
```

#### `OnIndustrialCrafterIItemContainerEntity.get_DestroyLootPercent`
Notifies when `IndustrialCrafter.IItemContainerEntity.get_DestroyLootPercent` runs (`OnIndustrialCrafterIItemContainerEntity.get_DestroyLootPercent`).
```csharp
private void OnIndustrialCrafterIItemContainerEntity.get_DestroyLootPercent() {  }
```

#### `OnIndustrialCrafterIItemContainerEntity.get_DropsLoot`
Notifies when `IndustrialCrafter.IItemContainerEntity.get_DropsLoot` runs (`OnIndustrialCrafterIItemContainerEntity.get_DropsLoot`).
```csharp
private void OnIndustrialCrafterIItemContainerEntity.get_DropsLoot() {  }
```

#### `OnIndustrialCrafterIItemContainerEntity.get_inventory`
Notifies when `IndustrialCrafter.IItemContainerEntity.get_inventory` runs (`OnIndustrialCrafterIItemContainerEntity.get_inventory`).
```csharp
private void OnIndustrialCrafterIItemContainerEntity.get_inventory() {  }
```

#### `OnIndustrialCrafterIItemContainerEntity.get_Transform`
Notifies when `IndustrialCrafter.IItemContainerEntity.get_Transform` runs (`OnIndustrialCrafterIItemContainerEntity.get_Transform`).
```csharp
private void OnIndustrialCrafterIItemContainerEntity.get_Transform() {  }
```

#### `OnIndustrialCrafterOnFlagsChanged`
Notifies when `IndustrialCrafter.OnFlagsChanged` runs (`OnIndustrialCrafterOnFlagsChanged`).
```csharp
private void OnIndustrialCrafterOnFlagsChanged(Flags old, Flags next) {  }
```

#### `OnItemCraft`
Intercepts/can cancel `IndustrialCrafter.RunJob` runs (`OnItemCraft`).
```csharp
private object? OnItemCraft() { return null; }
```

### Item (77)

#### `CanAcceptItem`
Intercepts/can cancel `ItemContainer.CanAcceptItem` runs (`CanAcceptItem`).
```csharp
private object? CanAcceptItem(BasePlayer player, Item item, Int32 targetPos) { return null; }
```

#### `CanCombineDroppedItem`
Intercepts/can cancel `DroppedItem.OnDroppedOn` runs (`CanCombineDroppedItem`).
```csharp
private object? CanCombineDroppedItem(DroppedItem di) { return null; }
```

#### `CanDeployItem`
Intercepts/can cancel `Deployer.DoDeploy` runs (`CanDeployItem`).
```csharp
private object? CanDeployItem(RPCMessage msg) { return null; }
```

#### `CanEquipItem`
Intercepts/can cancel `PlayerInventory.CanEquipItem` runs (`CanEquipItem`).
```csharp
private object? CanEquipItem(BasePlayer player, Item item, Int32 targetSlot) { return null; }
```

#### `CanFastTrackCraftTask`
Intercepts/can cancel `ItemCrafter.FastTrackTask` runs (`CanFastTrackCraftTask`).
```csharp
private object? CanFastTrackCraftTask(Int32 taskID) { return null; }
```

#### `CanLockerAcceptItem`
Intercepts/can cancel `Locker.ItemFilter` runs (`CanLockerAcceptItem`).
```csharp
private object? CanLockerAcceptItem(BasePlayer player, Item item, Int32 targetSlot) { return null; }
```

#### `CanMoveItem`
Intercepts/can cancel `PlayerInventory.MoveItem` runs (`CanMoveItem`).
```csharp
private object? CanMoveItem(RPCMessage msg) { return null; }
```

#### `CanStackItem`
Intercepts/can cancel `Item.CanStack` runs (`CanStackItem`).
```csharp
private object? CanStackItem(Item item) { return null; }
```

#### `CanWearItem`
Intercepts/can cancel `PlayerInventory.CanWearItem` runs (`CanWearItem`).
```csharp
private object? CanWearItem(BasePlayer player, Item item, Int32 targetSlot) { return null; }
```

#### `IOnLoseCondition`
Intercepts/can cancel `Item.LoseCondition` runs (`IOnLoseCondition`).
```csharp
private object? IOnLoseCondition(Single amount) { return null; }
```

#### `OnBackpackDrop`
Intercepts/can cancel `PlayerInventory.TryDropBackpack` runs (`OnBackpackDrop`).
```csharp
private object? OnBackpackDrop() { return null; }
```

#### `OnBonusItemDrop`
Intercepts/can cancel `LootContainer.DropBonusItems` runs (`OnBonusItemDrop`).
```csharp
private object? OnBonusItemDrop(BaseEntity initiator, ItemContainer container) { return null; }
```

#### `OnBonusItemDropped`
Notifies when `LootContainer.DropBonusItems` runs (`OnBonusItemDropped`).
```csharp
private void OnBonusItemDropped(BaseEntity initiator, ItemContainer container) {  }
```

#### `OnBonusItemDropped`
Notifies when `LootContainer.DropBonusItems` runs (`OnBonusItemDropped`).
```csharp
private void OnBonusItemDropped(BaseEntity initiator, ItemContainer container) {  }
```

#### `OnBonusItemDropped`
Notifies when `LootContainer.DropBonusItems` runs (`OnBonusItemDropped`).
```csharp
private void OnBonusItemDropped(BaseEntity initiator, ItemContainer container) {  }
```

#### `OnBonusItemDropped`
Notifies when `LootContainer.DropBonusItems` runs (`OnBonusItemDropped`).
```csharp
private void OnBonusItemDropped(BaseEntity initiator, ItemContainer container) {  }
```

#### `OnBonusItemDropped`
Notifies when `LootContainer.DropBonusItems` runs (`OnBonusItemDropped`).
```csharp
private void OnBonusItemDropped(BaseEntity initiator, ItemContainer container) {  }
```

#### `OnBonusItemDropped`
Notifies when `LootContainer.DropBonusItems` runs (`OnBonusItemDropped`).
```csharp
private void OnBonusItemDropped(BaseEntity initiator, ItemContainer container) {  }
```

#### `OnDroppedItemCombined`
Notifies when `DroppedItem.OnDroppedOn` runs (`OnDroppedItemCombined`).
```csharp
private void OnDroppedItemCombined(DroppedItem di) {  }
```

#### `OnFindBurnable`
Intercepts/can cancel `BaseOven.FindBurnable` runs (`OnFindBurnable`).
```csharp
private object? OnFindBurnable() { return null; }
```

#### `OnHealingItemUse`
Intercepts/can cancel `MedicalTool.GiveEffectsTo` runs (`OnHealingItemUse`).
```csharp
private object? OnHealingItemUse(BasePlayer fromPlayer, IMedicalToolTarget toTarget) { return null; }
```

#### `OnInventoryAmmoFind`
Intercepts/can cancel `PlayerInventory.FindAmmo` runs (`OnInventoryAmmoFind`).
```csharp
private object? OnInventoryAmmoFind(List`1 list, AmmoTypes ammoType) { return null; }
```

#### `OnInventoryAmmoItemFind`
Intercepts/can cancel `Chainsaw.GetAmmo` runs (`OnInventoryAmmoItemFind`).
```csharp
private object? OnInventoryAmmoItemFind() { return null; }
```

#### `OnInventoryAmmoItemFind`
Intercepts/can cancel `FlameThrower.GetAmmo` runs (`OnInventoryAmmoItemFind`).
```csharp
private object? OnInventoryAmmoItemFind() { return null; }
```

#### `OnInventoryAmmoItemFind`
Intercepts/can cancel `PlayerInventory.FindAmmo` runs (`OnInventoryAmmoItemFind`).
```csharp
private object? OnInventoryAmmoItemFind(AmmoTypes ammoType) { return null; }
```

#### `OnInventoryItemFind`
Intercepts/can cancel `PlayerInventory.FindItemByItemID` runs (`OnInventoryItemFind`).
```csharp
private object? OnInventoryItemFind(String itemName, Boolean includeBackpack) { return null; }
```

#### `OnInventoryItemFind`
Intercepts/can cancel `PlayerInventory.FindItemByItemID` runs (`OnInventoryItemFind`).
```csharp
private object? OnInventoryItemFind(System.Int32) { return null; }
```

#### `OnInventoryItemsCount`
Intercepts/can cancel `PlayerInventory.GetAmount` runs (`OnInventoryItemsCount`).
```csharp
private object? OnInventoryItemsCount(Int32 itemid, Boolean includeBackpack, Boolean redirectAllowed) { return null; }
```

#### `OnInventoryItemsFind`
Intercepts/can cancel `PlayerInventory.FindItemsByItemID` runs (`OnInventoryItemsFind`).
```csharp
private object? OnInventoryItemsFind(List`1 list, Int32 id, Boolean includeBackpack) { return null; }
```

#### `OnInventoryItemsTake`
Intercepts/can cancel `PlayerInventory.Take` runs (`OnInventoryItemsTake`).
```csharp
private object? OnInventoryItemsTake(List`1 collect, Int32 itemid, Int32 amount, Boolean includeBackpack) { return null; }
```

#### `OnItemAction`
Intercepts/can cancel `PlayerInventory.ItemCmd` runs (`OnItemAction`).
```csharp
private object? OnItemAction(RPCMessage msg) { return null; }
```

#### `OnItemAddedToContainer`
Notifies when `ItemContainer.Insert` runs (`OnItemAddedToContainer`).
```csharp
private void OnItemAddedToContainer(Item item, BasePlayer sourcePlayer) {  }
```

#### `OnItemCraft`
Intercepts/can cancel `ItemCrafter.CraftItem` runs (`OnItemCraft`).
```csharp
private object? OnItemCraft(ItemBlueprint bp, BasePlayer owner, InstanceData instanceData, Int32 amount, Int32 skinID, Item fromTempBlueprint, Boolean free, Int32 attachmentID) { return null; }
```

#### `OnItemCraftCancelled`
Notifies when `ItemCrafter.CancelTask` runs (`OnItemCraftCancelled`).
```csharp
private void OnItemCraftCancelled(Int32 iID) {  }
```

#### `OnItemCraftFinished`
Notifies when `ItemCrafter.FinishCrafting` runs (`OnItemCraftFinished`).
```csharp
private void OnItemCraftFinished(ItemCraftTask task) {  }
```

#### `OnItemDeployed`
Notifies when `Deployer.DoDeploy_Regular` runs (`OnItemDeployed`).
```csharp
private void OnItemDeployed(Deployable deployable, Ray ray) {  }
```

#### `OnItemDeployed`
Notifies when `Deployer.DoDeploy_Slot` runs (`OnItemDeployed`).
```csharp
private void OnItemDeployed(Deployable deployable, Ray ray, NetworkableId entityID) {  }
```

#### `OnItemDespawn`
Notifies when `DroppedItem.IdleDestroy` runs (`OnItemDespawn`).
```csharp
private void OnItemDespawn() {  }
```

#### `OnItemDropped`
Notifies when `Item.Drop` runs (`OnItemDropped`).
```csharp
private void OnItemDropped(Vector3 vPos, Vector3 vVelocity, Quaternion rotation) {  }
```

#### `OnItemFilter`
Intercepts/can cancel `StorageContainer.ItemFilter` runs (`OnItemFilter`).
```csharp
private object? OnItemFilter(BasePlayer player, Item item, Int32 targetSlot) { return null; }
```

#### `OnItemFilter`
Notifies when `StorageContainer.ItemFilter` runs (`OnItemFilter`).
```csharp
private void OnItemFilter(Item, System.Int32) {  }
```

#### `OnItemLock`
Notifies when `Item.LockUnlock` runs (`OnItemLock`).
```csharp
private void OnItemLock(Boolean bNewState) {  }
```

#### `OnItemPainted`
Notifies when `PaintedItemStorageEntity.Server_UpdateImage` runs (`OnItemPainted`).
```csharp
private void OnItemPainted(RPCMessage msg) {  }
```

#### `OnItemPickup`
Intercepts/can cancel `WorldItem.Pickup` runs (`OnItemPickup`).
```csharp
private object? OnItemPickup(RPCMessage msg) { return null; }
```

#### `OnItemRecycle`
Notifies when `Recycler.RecycleThink` runs (`OnItemRecycle`).
```csharp
private void OnItemRecycle() {  }
```

#### `OnItemRecycle`
Notifies when `Recycler.RecycleThink` runs (`OnItemRecycle`).
```csharp
private void OnItemRecycle() {  }
```

#### `OnItemRecycleAmount`
Intercepts/can cancel `Recycler.RecycleThink` runs (`OnItemRecycleAmount`).
```csharp
private object? OnItemRecycleAmount() { return null; }
```

#### `OnItemRefill`
Intercepts/can cancel `ItemModRepair.ServerCommand` runs (`OnItemRefill`).
```csharp
private object? OnItemRefill(Item item, String command, BasePlayer player) { return null; }
```

#### `OnItemRemove`
Intercepts/can cancel `Item.Remove` runs (`OnItemRemove`).
```csharp
private object? OnItemRemove(Single fTime) { return null; }
```

#### `OnItemRemovedFromContainer`
Notifies when `ItemContainer.Remove` runs (`OnItemRemovedFromContainer`).
```csharp
private void OnItemRemovedFromContainer(Item item, BasePlayer sourcePlayer) {  }
```

#### `OnItemRepair`
Intercepts/can cancel `RepairBench.RepairAnItem` runs (`OnItemRepair`).
```csharp
private object? OnItemRepair(Item itemToRepair, BasePlayer player, BaseEntity repairBenchEntity, Single maxConditionLostOnRepair, Boolean mustKnowBlueprint) { return null; }
```

#### `OnItemResearch`
Notifies when `ResearchTable.DoResearch` runs (`OnItemResearch`).
```csharp
private void OnItemResearch(RPCMessage msg) {  }
```

#### `OnItemResearched`
Intercepts/can cancel `ResearchTable.ResearchAttemptFinished` runs (`OnItemResearched`).
```csharp
private object? OnItemResearched() { return null; }
```

#### `OnItemSkinChange`
Intercepts/can cancel `RepairBench.ChangeSkin` runs (`OnItemSkinChange`).
```csharp
private object? OnItemSkinChange(RPCMessage msg) { return null; }
```

#### `OnItemSplit`
Intercepts/can cancel `Item.SplitItem` runs (`OnItemSplit`).
```csharp
private object? OnItemSplit(Int32 split_Amount) { return null; }
```

#### `OnItemStacked`
Notifies when `Item.MoveToContainer` runs (`OnItemStacked`).
```csharp
private void OnItemStacked(ItemContainer newcontainer, Int32 iTargetPos, Boolean allowStack, Boolean ignoreStackLimit, BasePlayer sourcePlayer, Boolean allowSwap) {  }
```

#### `OnItemStacked`
Notifies when `Item.MoveToContainer` runs (`OnItemStacked`).
```csharp
private void OnItemStacked(ItemContainer newcontainer, Int32 iTargetPos, Boolean allowStack, Boolean ignoreStackLimit, BasePlayer sourcePlayer, Boolean allowSwap) {  }
```

#### `OnItemSubmit`
Notifies when `Mailbox.SubmitInputItems` runs (`OnItemSubmit`).
```csharp
private void OnItemSubmit(BasePlayer fromPlayer) {  }
```

#### `OnItemSubmit`
Notifies when `Mailbox.SubmitInputItems` runs (`OnItemSubmit`).
```csharp
private void OnItemSubmit(BasePlayer fromPlayer) {  }
```

#### `OnItemUnlock`
Notifies when `Item.LockUnlock` runs (`OnItemUnlock`).
```csharp
private void OnItemUnlock(Boolean bNewState) {  }
```

#### `OnItemUnwrap`
Intercepts/can cancel `ItemModUnwrap.ServerCommand` runs (`OnItemUnwrap`).
```csharp
private object? OnItemUnwrap(Item item, String command, BasePlayer player) { return null; }
```

#### `OnItemUpgrade`
Notifies when `ItemModUpgrade.ServerCommand` runs (`OnItemUpgrade`).
```csharp
private void OnItemUpgrade(Item item, String command, BasePlayer player) {  }
```

#### `OnItemUse`
Intercepts/can cancel `Item.UseItem` runs (`OnItemUse`).
```csharp
private object? OnItemUse(Int32 amountToConsume) { return null; }
```

#### `OnMapImageUpdated`
Notifies when `MapEntity.ImageUpdate` runs (`OnMapImageUpdated`).
```csharp
private void OnMapImageUpdated(RPCMessage msg) {  }
```

#### `OnMaxStackable`
Intercepts/can cancel `Item.MaxStackable` runs (`OnMaxStackable`).
```csharp
private object? OnMaxStackable() { return null; }
```

#### `OnRackedWeaponLoad`
Intercepts/can cancel `WeaponRack.LoadWeaponAmmo` runs (`OnRackedWeaponLoad`).
```csharp
private object? OnRackedWeaponLoad(RPCMessage msg) { return null; }
```

#### `OnRackedWeaponLoaded`
Notifies when `WeaponRack.LoadWeaponAmmo` runs (`OnRackedWeaponLoaded`).
```csharp
private void OnRackedWeaponLoaded(RPCMessage msg) {  }
```

#### `OnRackedWeaponMount`
Intercepts/can cancel `WeaponRack.MountWeapon` runs (`OnRackedWeaponMount`).
```csharp
private object? OnRackedWeaponMount(Item item, BasePlayer player, Int32 gridCellIndex, Int32 rotation, Boolean sendUpdate) { return null; }
```

#### `OnRackedWeaponMounted`
Notifies when `WeaponRack.MountWeapon` runs (`OnRackedWeaponMounted`).
```csharp
private void OnRackedWeaponMounted(Item item, BasePlayer player, Int32 gridCellIndex, Int32 rotation, Boolean sendUpdate) {  }
```

#### `OnRackedWeaponSwap`
Intercepts/can cancel `WeaponRack.SwapPlayerWeapon` runs (`OnRackedWeaponSwap`).
```csharp
private object? OnRackedWeaponSwap(BasePlayer player, Int32 gridCellIndex, Int32 takeFromBeltIndex, Int32 rotation) { return null; }
```

#### `OnRackedWeaponSwapped`
Notifies when `WeaponRack.SwapPlayerWeapon` runs (`OnRackedWeaponSwapped`).
```csharp
private void OnRackedWeaponSwapped(BasePlayer player, Int32 gridCellIndex, Int32 takeFromBeltIndex, Int32 rotation) {  }
```

#### `OnRackedWeaponTake`
Intercepts/can cancel `WeaponRack.GivePlayerWeapon` runs (`OnRackedWeaponTake`).
```csharp
private object? OnRackedWeaponTake(BasePlayer player, Int32 mountSlotIndex, Int32 playerBeltIndex, Boolean tryHold, Boolean sendUpdate) { return null; }
```

#### `OnRackedWeaponTaken`
Notifies when `WeaponRack.GivePlayerWeapon` runs (`OnRackedWeaponTaken`).
```csharp
private void OnRackedWeaponTaken(BasePlayer player, Int32 mountSlotIndex, Int32 playerBeltIndex, Boolean tryHold, Boolean sendUpdate) {  }
```

#### `OnRackedWeaponUnload`
Intercepts/can cancel `WeaponRack.UnloadWeapon` runs (`OnRackedWeaponUnload`).
```csharp
private object? OnRackedWeaponUnload(BasePlayer player, Int32 mountSlotIndex) { return null; }
```

#### `OnRackedWeaponUnloaded`
Notifies when `WeaponRack.UnloadWeapon` runs (`OnRackedWeaponUnloaded`).
```csharp
private void OnRackedWeaponUnloaded(BasePlayer player, Int32 mountSlotIndex) {  }
```

#### `OnResearchCostDetermine`
Intercepts/can cancel `ResearchTable.ScrapForResearch` runs (`OnResearchCostDetermine`).
```csharp
private object? OnResearchCostDetermine(Item item) { return null; }
```

#### `OnResearchCostDetermine`
Intercepts/can cancel `ResearchTable.ScrapForResearch` runs (`OnResearchCostDetermine`).
```csharp
private object? OnResearchCostDetermine(Item item) { return null; }
```

### Mission (6)

#### `CanAssignMission`
Intercepts/can cancel `BaseMission.AssignMission` runs (`CanAssignMission`).
```csharp
private object? CanAssignMission(BasePlayer assignee, IMissionProvider provider, BaseMission mission) { return null; }
```

#### `OnMissionAssigned`
Notifies when `BaseMission.AssignMission` runs (`OnMissionAssigned`).
```csharp
private void OnMissionAssigned(BasePlayer assignee, IMissionProvider provider, BaseMission mission) {  }
```

#### `OnMissionFailed`
Notifies when `BaseMission.MissionFailed` runs (`OnMissionFailed`).
```csharp
private void OnMissionFailed(MissionInstance instance, BasePlayer assignee, MissionFailReason failReason, Boolean saveImmediately) {  }
```

#### `OnMissionStart`
Intercepts/can cancel `BaseMission.MissionStart` runs (`OnMissionStart`).
```csharp
private object? OnMissionStart(MissionInstance instance, BasePlayer assignee) { return null; }
```

#### `OnMissionStarted`
Notifies when `BaseMission.MissionStart` runs (`OnMissionStarted`).
```csharp
private void OnMissionStarted(MissionInstance instance, BasePlayer assignee) {  }
```

#### `OnMissionSucceeded`
Notifies when `BaseMission.MissionSuccess` runs (`OnMissionSucceeded`).
```csharp
private void OnMissionSucceeded(MissionInstance instance, BasePlayer assignee) {  }
```

### Monument (10)

#### `OnExcavatorArmFixedUpdate`
Notifies when `ExcavatorArm.FixedUpdate` runs (`OnExcavatorArmFixedUpdate`).
```csharp
private void OnExcavatorArmFixedUpdate() {  }
```

#### `OnExcavatorArmGetNetworkTime`
Notifies when `ExcavatorArm.GetNetworkTime` runs (`OnExcavatorArmGetNetworkTime`).
```csharp
private void OnExcavatorArmGetNetworkTime() {  }
```

#### `OnExcavatorArmIsMining`
Notifies when `ExcavatorArm.IsMining` runs (`OnExcavatorArmIsMining`).
```csharp
private void OnExcavatorArmIsMining() {  }
```

#### `OnExcavatorArmIsPowered`
Notifies when `ExcavatorArm.IsPowered` runs (`OnExcavatorArmIsPowered`).
```csharp
private void OnExcavatorArmIsPowered() {  }
```

#### `OnExcavatorArmOnEntityMessage`
Notifies when `ExcavatorArm.OnEntityMessage` runs (`OnExcavatorArmOnEntityMessage`).
```csharp
private void OnExcavatorArmOnEntityMessage(BaseEntity from, String msg) {  }
```

#### `OnRecyclerIPowergridEntity.Server_OnPowergridStageChanged`
Notifies when `Recycler.IPowergridEntity.Server_OnPowergridStageChanged` runs (`OnRecyclerIPowergridEntity.Server_OnPowergridStageChanged`).
```csharp
private void OnRecyclerIPowergridEntity.Server_OnPowergridStageChanged(Int32 newStage) {  }
```

#### `OnRecyclerIPowergridEntity.Server_ShouldConnectToPowergrid`
Notifies when `Recycler.IPowergridEntity.Server_ShouldConnectToPowergrid` runs (`OnRecyclerIPowergridEntity.Server_ShouldConnectToPowergrid`).
```csharp
private void OnRecyclerIPowergridEntity.Server_ShouldConnectToPowergrid() {  }
```

#### `OnRecyclerOnItemAddedRemoved`
Notifies when `Recycler.OnItemAddedRemoved` runs (`OnRecyclerOnItemAddedRemoved`).
```csharp
private void OnRecyclerOnItemAddedRemoved(Item item, Boolean added, BasePlayer sourcePlayer) {  }
```

#### `OnRecyclerRecyclerItemFilter`
Notifies when `Recycler.RecyclerItemFilter` runs (`OnRecyclerRecyclerItemFilter`).
```csharp
private void OnRecyclerRecyclerItemFilter(BasePlayer player, Item item, Int32 targetSlot) {  }
```

#### `OnRecyclerServer_RefreshPowergridState`
Notifies when `Recycler.Server_RefreshPowergridState` runs (`OnRecyclerServer_RefreshPowergridState`).
```csharp
private void OnRecyclerServer_RefreshPowergridState() {  }
```

### Naval (19)

#### `CanEditPlayerBoat`
Intercepts/can cancel `PlayerBoat.CanStartEditing` runs (`CanEditPlayerBoat`).
```csharp
private object? CanEditPlayerBoat(BasePlayer player, Boolean sendErrorToasts) { return null; }
```

#### `CanLightCannonFuse`
Intercepts/can cancel `Cannon.CanLightFuse` runs (`CanLightCannonFuse`).
```csharp
private object? CanLightCannonFuse() { return null; }
```

#### `CanLowerSail`
Intercepts/can cancel `Sail.CanBeLowered` runs (`CanLowerSail`).
```csharp
private object? CanLowerSail(BasePlayer player) { return null; }
```

#### `CanRaiseSail`
Intercepts/can cancel `Sail.CanBeRaised` runs (`CanRaiseSail`).
```csharp
private object? CanRaiseSail(BasePlayer player) { return null; }
```

#### `CanRotateSail`
Intercepts/can cancel `Sail.CanRotate` runs (`CanRotateSail`).
```csharp
private object? CanRotateSail(BasePlayer player) { return null; }
```

#### `CanTeleportDeepSea`
Intercepts/can cancel `TriggerDeepSeaPortal.CanEntityTeleport` runs (`CanTeleportDeepSea`).
```csharp
private object? CanTeleportDeepSea(BaseEntity entity) { return null; }
```

#### `OnBoatGroupSpawn`
Intercepts/can cancel `BoatGroupSpawner.SpawnBoatGroup` runs (`OnBoatGroupSpawn`).
```csharp
private object? OnBoatGroupSpawn(HashSet`1 list, AILoadMode loadMode, Boolean spawnsPT) { return null; }
```

#### `OnBoatGroupSpawned`
Notifies when `BoatGroupSpawner.SpawnBoatGroup` runs (`OnBoatGroupSpawned`).
```csharp
private void OnBoatGroupSpawned(HashSet`1 list, AILoadMode loadMode, Boolean spawnsPT) {  }
```

#### `OnBoatGroupSpawned`
Notifies when `BoatGroupSpawner.SpawnBoatGroup` runs (`OnBoatGroupSpawned`).
```csharp
private void OnBoatGroupSpawned(HashSet`1 list, AILoadMode loadMode, Boolean spawnsPT) {  }
```

#### `OnDeepSeaClose`
Notifies when `DeepSeaManager/<CloseDeepSeaAsync>d__80.MoveNext` runs (`OnDeepSeaClose`).
```csharp
private void OnDeepSeaClose() {  }
```

#### `OnDeepSeaClosed`
Notifies when `DeepSeaManager/<CloseDeepSeaAsync>d__80.MoveNext` runs (`OnDeepSeaClosed`).
```csharp
private void OnDeepSeaClosed() {  }
```

#### `OnDeepSeaOpen`
Notifies when `DeepSeaManager/<OpenDeepSeaAsync>d__78.MoveNext` runs (`OnDeepSeaOpen`).
```csharp
private void OnDeepSeaOpen() {  }
```

#### `OnDeepSeaOpened`
Notifies when `DeepSeaManager/<OpenDeepSeaAsync>d__78.MoveNext` runs (`OnDeepSeaOpened`).
```csharp
private void OnDeepSeaOpened() {  }
```

#### `OnDeepSeaTeleport`
Intercepts/can cancel `TriggerDeepSeaPortal.OnEntityEnter` runs (`OnDeepSeaTeleport`).
```csharp
private object? OnDeepSeaTeleport(BaseEntity ent) { return null; }
```

#### `OnEngineReverse`
Intercepts/can cancel `SmallEngine.SV_ToggleReverse` runs (`OnEngineReverse`).
```csharp
private object? OnEngineReverse(RPCMessage msg) { return null; }
```

#### `OnEngineStart`
Intercepts/can cancel `SmallEngine.TurnOn` runs (`OnEngineStart`).
```csharp
private object? OnEngineStart(RPCMessage msg) { return null; }
```

#### `OnEngineStop`
Intercepts/can cancel `SmallEngine.TurnOff` runs (`OnEngineStop`).
```csharp
private object? OnEngineStop(RPCMessage msg) { return null; }
```

#### `OnPlayerBoatCollide`
Intercepts/can cancel `PlayerBoat.ProcessCollision` runs (`OnPlayerBoatCollide`).
```csharp
private object? OnPlayerBoatCollide(Collision collision) { return null; }
```

#### `OnPlayerBoatEditStarted`
Notifies when `BoatBuildingStation.ConvertPlayerBoatToConstruction` runs (`OnPlayerBoatEditStarted`).
```csharp
private void OnPlayerBoatEditStarted() {  }
```

### Network (4)

#### `CanNetworkTo`
Intercepts/can cancel `BaseNetworkable.ShouldNetworkTo` runs (`CanNetworkTo`).
```csharp
private object? CanNetworkTo(BasePlayer player) { return null; }
```

#### `OnNetworkGroupEntered`
Notifies when `BaseNetworkable.OnNetworkGroupEnter` runs (`OnNetworkGroupEntered`).
```csharp
private void OnNetworkGroupEntered(Group group) {  }
```

#### `OnNetworkGroupLeft`
Notifies when `BaseNetworkable.OnNetworkGroupLeave` runs (`OnNetworkGroupLeft`).
```csharp
private void OnNetworkGroupLeft(Group group) {  }
```

#### `OnNetworkSubscriptionsGather`
Intercepts/can cancel `NetworkVisibilityGrid.GetVisibleFrom` runs (`OnNetworkSubscriptionsGather`).
```csharp
private object? OnNetworkSubscriptionsGather(Group group, ListHashSet`1 groups, Int32 radius) { return null; }
```

### NPC (30)

#### `CanBradleyDeployScientists`
Intercepts/can cancel `BradleyAPC.CanDeployScientists` runs (`CanBradleyDeployScientists`).
```csharp
private object? CanBradleyDeployScientists(BaseEntity attacker, List`1 scientistPrefabs, List`1 spawnPositions) { return null; }
```

#### `CanDeployScientists`
Intercepts/can cancel `BradleyAPC.CanDeployScientists` runs (`CanDeployScientists`).
```csharp
private object? CanDeployScientists(BaseEntity attacker, List`1 scientistPrefabs, List`1 spawnPositions) { return null; }
```

#### `CanNpcEat`
Intercepts/can cancel `BaseNpc.WantsToEat` runs (`CanNpcEat`).
```csharp
private object? CanNpcEat(BaseEntity best) { return null; }
```

#### `IOnNpcTarget`
Intercepts/can cancel `Rust.Ai.Gen2.SenseComponent.CanTarget` runs (`IOnNpcTarget`).
```csharp
private object? IOnNpcTarget(BaseEntity entity) { return null; }
```

#### `IOnNpcTarget`
Intercepts/can cancel `WildlifeHazard.ShouldStartHazard` runs (`IOnNpcTarget`).
```csharp
private object? IOnNpcTarget(BasePlayer player) { return null; }
```

#### `IOnNpcTarget`
Intercepts/can cancel `BoatAI.IsPlayerTargetValid` runs (`IOnNpcTarget`).
```csharp
private object? IOnNpcTarget(BasePlayer ply) { return null; }
```

#### `OnAIBrainStateSwitch`
Intercepts/can cancel `BaseAIBrain.SwitchToState` runs (`OnAIBrainStateSwitch`).
```csharp
private object? OnAIBrainStateSwitch(AIState newState, Int32 stateContainerID) { return null; }
```

#### `OnAIBrainStateSwitched`
Notifies when `BaseAIBrain.SwitchToState` runs (`OnAIBrainStateSwitched`).
```csharp
private void OnAIBrainStateSwitched(AIState newState, Int32 stateContainerID) {  }
```

#### `OnBradleyScientistInitialized`
Notifies when `BradleyAPC.InitScientist` runs (`OnBradleyScientistInitialized`).
```csharp
private void OnBradleyScientistInitialized(ScientistNPC scientist, Vector3 spawnPos, BasePlayer triggerPlayer, Boolean roadSpawned, Boolean startChasing) {  }
```

#### `OnBradleyScientistRecalled`
Notifies when `BradleyAPC.OnScientistMounted` runs (`OnBradleyScientistRecalled`).
```csharp
private void OnBradleyScientistRecalled(ScientistNPC scientist) {  }
```

#### `OnCorpsePopulate`
Intercepts/can cancel `NPCPlayer.CreateCorpse` runs (`OnCorpsePopulate`).
```csharp
private object? OnCorpsePopulate(PlayerFlags flagsOnDeath, Vector3 posOnDeath, Quaternion rotOnDeath, List`1 triggersOnDeath, Boolean forceServerSide) { return null; }
```

#### `OnCorpsePopulate`
Notifies when `Rust.Ai.Gen2.State_Dead.StartRagdoll` runs (`OnCorpsePopulate`).
```csharp
private void OnCorpsePopulate() {  }
```

#### `OnCorpsePopulate`
Notifies when `Rust.Ai.Gen2.State_Dead.StartRagdoll` runs (`OnCorpsePopulate`).
```csharp
private void OnCorpsePopulate() {  }
```

#### `OnLivestockVendorOfferAccept`
Intercepts/can cancel `LivestockVendor.Server_AcceptOffer` runs (`OnLivestockVendorOfferAccept`).
```csharp
private object? OnLivestockVendorOfferAccept(BasePlayer player) { return null; }
```

#### `OnNpcAlert`
Intercepts/can cancel `ScientistNPC.Alert` runs (`OnNpcAlert`).
```csharp
private object? OnNpcAlert() { return null; }
```

#### `OnNpcConversationEnded`
Notifies when `NPCTalking.OnConversationEnded` runs (`OnNpcConversationEnded`).
```csharp
private void OnNpcConversationEnded(BasePlayer player) {  }
```

#### `OnNpcConversationRespond`
Intercepts/can cancel `NPCTalking.HandleResponse` runs (`OnNpcConversationRespond`).
```csharp
private object? OnNpcConversationRespond(BasePlayer ply, Int32 speechNodeIndex, Int32 responseIndex, UInt32 previewingMissionId, UInt32 selectedMissionId, NetworkableId selectedAnimalId) { return null; }
```

#### `OnNpcConversationResponded`
Notifies when `NPCTalking.HandleResponse` runs (`OnNpcConversationResponded`).
```csharp
private void OnNpcConversationResponded(BasePlayer ply, Int32 speechNodeIndex, Int32 responseIndex, UInt32 previewingMissionId, UInt32 selectedMissionId, NetworkableId selectedAnimalId) {  }
```

#### `OnNpcConversationStart`
Intercepts/can cancel `NPCTalking.Server_BeginTalking` runs (`OnNpcConversationStart`).
```csharp
private object? OnNpcConversationStart(RPCMessage msg) { return null; }
```

#### `OnNpcDuck`
Intercepts/can cancel `HumanNPC.SetDucked` runs (`OnNpcDuck`).
```csharp
private object? OnNpcDuck(Boolean flag) { return null; }
```

#### `OnNpcEquipWeapon`
Intercepts/can cancel `NPCPlayer.EquipWeapon` runs (`OnNpcEquipWeapon`).
```csharp
private object? OnNpcEquipWeapon(Boolean skipDeployDelay) { return null; }
```

#### `OnNpcEquipWeapon`
Intercepts/can cancel `ScientistNPC.EquipWeapon` runs (`OnNpcEquipWeapon`).
```csharp
private object? OnNpcEquipWeapon(Boolean skipDeployDelay) { return null; }
```

#### `OnNpcGetBestRoamPoint`
Intercepts/can cancel `HumanPathFinder.GetBestRoamPoint` runs (`OnNpcGetBestRoamPoint`).
```csharp
private object? OnNpcGetBestRoamPoint(Vector3 anchorPos, Vector3 currentPos, Vector3 currentDirection, Single anchorClampDistance, Single lookupMaxRange) { return null; }
```

#### `OnNpcGiveSoldItem`
Intercepts/can cancel `NPCVendingMachine.GiveSoldItem` runs (`OnNpcGiveSoldItem`).
```csharp
private object? OnNpcGiveSoldItem(Item soldItem, BasePlayer buyer) { return null; }
```

#### `OnNpcRadioChatter`
Intercepts/can cancel `ScientistNPC.PlayRadioChatter` runs (`OnNpcRadioChatter`).
```csharp
private object? OnNpcRadioChatter() { return null; }
```

#### `OnNpcTarget`
Notifies when `AIBrainSenses.GetNearest` runs (`OnNpcTarget`).
```csharp
private void OnNpcTarget(List`1 entities, Single rangeFraction) {  }
```

#### `OnNpcTarget`
Notifies when `HumanNPC.GetBestTarget` runs (`OnNpcTarget`).
```csharp
private void OnNpcTarget() {  }
```

#### `OnNpcTargetSense`
Intercepts/can cancel `Rust.Ai.SimpleAIMemory.SetKnown` runs (`OnNpcTargetSense`).
```csharp
private object? OnNpcTargetSense(BaseEntity ent, BaseEntity owner, AIBrainSenses brainSenses) { return null; }
```

#### `OnScientistInitialized`
Notifies when `BradleyAPC.InitScientist` runs (`OnScientistInitialized`).
```csharp
private void OnScientistInitialized(ScientistNPC scientist, Vector3 spawnPos, BasePlayer triggerPlayer, Boolean roadSpawned, Boolean startChasing) {  }
```

#### `OnScientistRecalled`
Notifies when `BradleyAPC.OnScientistMounted` runs (`OnScientistRecalled`).
```csharp
private void OnScientistRecalled(ScientistNPC scientist) {  }
```

### Pet (4)

#### `OnFrankensteinPetSleep`
Intercepts/can cancel `FrankensteinTable.SleepFrankenstein` runs (`OnFrankensteinPetSleep`).
```csharp
private object? OnFrankensteinPetSleep(BasePlayer owner) { return null; }
```

#### `OnFrankensteinPetWake`
Intercepts/can cancel `FrankensteinTable.WakeFrankenstein` runs (`OnFrankensteinPetWake`).
```csharp
private object? OnFrankensteinPetWake(BasePlayer owner) { return null; }
```

#### `OnSleepFrankenstein`
Intercepts/can cancel `FrankensteinTable.SleepFrankenstein` runs (`OnSleepFrankenstein`).
```csharp
private object? OnSleepFrankenstein(BasePlayer owner) { return null; }
```

#### `OnWakeFrankenstein`
Intercepts/can cancel `FrankensteinTable.WakeFrankenstein` runs (`OnWakeFrankenstein`).
```csharp
private object? OnWakeFrankenstein(BasePlayer owner) { return null; }
```

### Phone (10)

#### `CanReceiveCall`
Intercepts/can cancel `PhoneController.CanReceiveCall` runs (`CanReceiveCall`).
```csharp
private object? CanReceiveCall() { return null; }
```

#### `OnPhoneAnswer`
Intercepts/can cancel `PhoneController.AnswerPhone` runs (`OnPhoneAnswer`).
```csharp
private object? OnPhoneAnswer(RPCMessage msg) { return null; }
```

#### `OnPhoneAnswered`
Notifies when `PhoneController.AnswerPhone` runs (`OnPhoneAnswered`).
```csharp
private void OnPhoneAnswered(RPCMessage msg) {  }
```

#### `OnPhoneCallStart`
Intercepts/can cancel `PhoneController.BeginCall` runs (`OnPhoneCallStart`).
```csharp
private object? OnPhoneCallStart() { return null; }
```

#### `OnPhoneCallStarted`
Notifies when `PhoneController.BeginCall` runs (`OnPhoneCallStarted`).
```csharp
private void OnPhoneCallStarted() {  }
```

#### `OnPhoneDial`
Intercepts/can cancel `PhoneController.CallPhone` runs (`OnPhoneDial`).
```csharp
private object? OnPhoneDial(Int32 number) { return null; }
```

#### `OnPhoneDialFail`
Intercepts/can cancel `PhoneController.OnDialFailed` runs (`OnPhoneDialFail`).
```csharp
private object? OnPhoneDialFail(DialFailReason reason) { return null; }
```

#### `OnPhoneDialFailed`
Notifies when `PhoneController.OnDialFailed` runs (`OnPhoneDialFailed`).
```csharp
private void OnPhoneDialFailed(DialFailReason reason) {  }
```

#### `OnPhoneDialTimedOut`
Notifies when `PhoneController.TimeOutDialing` runs (`OnPhoneDialTimedOut`).
```csharp
private void OnPhoneDialTimedOut() {  }
```

#### `OnPhoneDialTimeout`
Intercepts/can cancel `PhoneController.TimeOutDialing` runs (`OnPhoneDialTimeout`).
```csharp
private object? OnPhoneDialTimeout() { return null; }
```

### Player (182)

#### `CanAssignBed`
Intercepts/can cancel `SleepingBag.AssignToFriend` runs (`CanAssignBed`).
```csharp
private object? CanAssignBed(RPCMessage msg) { return null; }
```

#### `CanBeSplashed`
Intercepts/can cancel `BasePlayer.WantsSplash` runs (`CanBeSplashed`).
```csharp
private object? CanBeSplashed(ItemDefinition splashType, Int32 amount) { return null; }
```

#### `CanBeTargeted`
Intercepts/can cancel `AutoTurret.ObjectVisible` runs (`CanBeTargeted`).
```csharp
private object? CanBeTargeted(BaseCombatEntity obj) { return null; }
```

#### `CanBeTargeted`
Intercepts/can cancel `HelicopterTurret.InFiringArc` runs (`CanBeTargeted`).
```csharp
private object? CanBeTargeted(BaseCombatEntity potentialtarget) { return null; }
```

#### `CanBeTargeted`
Notifies when `FlameTurret.CheckTrigger` runs (`CanBeTargeted`).
```csharp
private void CanBeTargeted() {  }
```

#### `CanBeTargeted`
Notifies when `GunTrap.CheckTrigger` runs (`CanBeTargeted`).
```csharp
private void CanBeTargeted() {  }
```

#### `CanBeTargeted`
Notifies when `FlameTurret.CheckTrigger` runs (`CanBeTargeted`).
```csharp
private void CanBeTargeted() {  }
```

#### `CanBeTargeted`
Notifies when `GunTrap.CheckTrigger` runs (`CanBeTargeted`).
```csharp
private void CanBeTargeted() {  }
```

#### `CanBeTargeted`
Notifies when `GunTrap.CheckTrigger` runs (`CanBeTargeted`).
```csharp
private void CanBeTargeted() {  }
```

#### `CanBeWounded`
Intercepts/can cancel `BasePlayer.EligibleForWounding` runs (`CanBeWounded`).
```csharp
private object? CanBeWounded(HitInfo info) { return null; }
```

#### `CanBypassQueue`
Intercepts/can cancel `ConnectionQueue.CanJumpQueue` runs (`CanBypassQueue`).
```csharp
private object? CanBypassQueue(Connection connection) { return null; }
```

#### `CanChangeCode`
Intercepts/can cancel `CodeLock.RPC_ChangeCode` runs (`CanChangeCode`).
```csharp
private object? CanChangeCode(RPCMessage rpc) { return null; }
```

#### `CanDismountEntity`
Intercepts/can cancel `BaseMountable.DismountPlayer` runs (`CanDismountEntity`).
```csharp
private object? CanDismountEntity(BasePlayer player, Boolean lite) { return null; }
```

#### `CanDropActiveItem`
Intercepts/can cancel `BasePlayer.ShouldDropActiveItem` runs (`CanDropActiveItem`).
```csharp
private object? CanDropActiveItem() { return null; }
```

#### `CanHackCrate`
Intercepts/can cancel `HackableLockedCrate.RPC_Hack` runs (`CanHackCrate`).
```csharp
private object? CanHackCrate(RPCMessage msg) { return null; }
```

#### `CanHideStash`
Intercepts/can cancel `StashContainer.RPC_HideStash` runs (`CanHideStash`).
```csharp
private object? CanHideStash(RPCMessage rpc) { return null; }
```

#### `CanLock`
Intercepts/can cancel `CodeLock.TryLock` runs (`CanLock`).
```csharp
private object? CanLock(RPCMessage rpc) { return null; }
```

#### `CanLock`
Intercepts/can cancel `KeyLock.Lock` runs (`CanLock`).
```csharp
private object? CanLock(BasePlayer player) { return null; }
```

#### `CanLootEntity`
Intercepts/can cancel `LootableCorpse.RPC_LootCorpse` runs (`CanLootEntity`).
```csharp
private object? CanLootEntity(RPCMessage rpc) { return null; }
```

#### `CanLootEntity`
Intercepts/can cancel `ResourceContainer.StartLootingContainer` runs (`CanLootEntity`).
```csharp
private object? CanLootEntity(RPCMessage msg) { return null; }
```

#### `CanLootEntity`
Intercepts/can cancel `DroppedItemContainer.PlayerOpenLoot` runs (`CanLootEntity`).
```csharp
private object? CanLootEntity(BasePlayer player) { return null; }
```

#### `CanLootEntity`
Intercepts/can cancel `RidableHorse.SERVER_OpenLoot` runs (`CanLootEntity`).
```csharp
private object? CanLootEntity(RPCMessage rpc) { return null; }
```

#### `CanLootEntity`
Notifies when `StorageContainer.PlayerOpenLoot` runs (`CanLootEntity`).
```csharp
private void CanLootEntity(BasePlayer player, String panelToOpen, Boolean doPositionChecks) {  }
```

#### `CanLootEntity`
Notifies when `ContainerIOEntity.PlayerOpenLoot` runs (`CanLootEntity`).
```csharp
private void CanLootEntity(BasePlayer player, String panelToOpen, Boolean doPositionChecks) {  }
```

#### `CanLootEntity`
Notifies when `IndustrialCrafter.PlayerOpenLoot` runs (`CanLootEntity`).
```csharp
private void CanLootEntity(BasePlayer player, String panelToOpen, Boolean doPositionChecks) {  }
```

#### `CanLootPlayer`
Intercepts/can cancel `BasePlayer.CanBeLooted` runs (`CanLootPlayer`).
```csharp
private object? CanLootPlayer(BasePlayer player) { return null; }
```

#### `CanMountEntity`
Intercepts/can cancel `BaseMountable.MountPlayer` runs (`CanMountEntity`).
```csharp
private object? CanMountEntity(BasePlayer player) { return null; }
```

#### `CanNetworkTo`
Intercepts/can cancel `BasePlayer.ShouldNetworkTo` runs (`CanNetworkTo`).
```csharp
private object? CanNetworkTo(BasePlayer player) { return null; }
```

#### `CanPickupEntity`
Intercepts/can cancel `BaseCombatEntity.CanCompletePickup` runs (`CanPickupEntity`).
```csharp
private object? CanPickupEntity(BasePlayer player) { return null; }
```

#### `CanPickupLock`
Intercepts/can cancel `BaseLock.RPC_TakeLock` runs (`CanPickupLock`).
```csharp
private object? CanPickupLock(RPCMessage rpc) { return null; }
```

#### `CanRagdollDismount`
Intercepts/can cancel `BaseRagdoll.AllowPlayerInstigatedDismount` runs (`CanRagdollDismount`).
```csharp
private object? CanRagdollDismount(BasePlayer player) { return null; }
```

#### `CanRenameBed`
Intercepts/can cancel `SleepingBag.Rename` runs (`CanRenameBed`).
```csharp
private object? CanRenameBed(RPCMessage msg) { return null; }
```

#### `CanResearchItem`
Intercepts/can cancel `ResearchTable.DoResearch` runs (`CanResearchItem`).
```csharp
private object? CanResearchItem(RPCMessage msg) { return null; }
```

#### `CanSetBedPublic`
Intercepts/can cancel `SleepingBag.RPC_MakePublic` runs (`CanSetBedPublic`).
```csharp
private object? CanSetBedPublic(RPCMessage msg) { return null; }
```

#### `CanSetRelationship`
Intercepts/can cancel `RelationshipManager.SetRelationship` runs (`CanSetRelationship`).
```csharp
private object? CanSetRelationship(BasePlayer player, BasePlayer otherPlayer, RelationshipType type, Int32 weight, Boolean sendImmediate) { return null; }
```

#### `CanSpectateTarget`
Intercepts/can cancel `BasePlayer.UpdateSpectateTarget` runs (`CanSpectateTarget`).
```csharp
private object? CanSpectateTarget(String strName, Boolean invalidateIfNone, Boolean announce) { return null; }
```

#### `CanStartTattooSession`
Intercepts/can cancel `BasePlayer.StartTattooSession` runs (`CanStartTattooSession`).
```csharp
private object? CanStartTattooSession(BasePlayer artist) { return null; }
```

#### `CanSwapToSeat`
Intercepts/can cancel `BaseMountable.CanSwapToThis` runs (`CanSwapToSeat`).
```csharp
private object? CanSwapToSeat(BasePlayer player) { return null; }
```

#### `CanSwapToSeat`
Intercepts/can cancel `ModularCarSeat.CanSwapToThis` runs (`CanSwapToSeat`).
```csharp
private object? CanSwapToSeat(BasePlayer player) { return null; }
```

#### `CanTakeCutting`
Intercepts/can cancel `GrowableEntity.TakeClones` runs (`CanTakeCutting`).
```csharp
private object? CanTakeCutting(BasePlayer player) { return null; }
```

#### `CanUnlock`
Intercepts/can cancel `CodeLock.TryUnlock` runs (`CanUnlock`).
```csharp
private object? CanUnlock(RPCMessage rpc) { return null; }
```

#### `CanUnlock`
Intercepts/can cancel `KeyLock.RPC_Unlock` runs (`CanUnlock`).
```csharp
private object? CanUnlock(RPCMessage rpc) { return null; }
```

#### `CanUnlock`
Intercepts/can cancel `ModularCarCodeLock.TryOpenWithCode` runs (`CanUnlock`).
```csharp
private object? CanUnlock(BasePlayer player, String codeEntered) { return null; }
```

#### `CanUpdateSign`
Intercepts/can cancel `Signage.CanUpdateSign` runs (`CanUpdateSign`).
```csharp
private object? CanUpdateSign(BasePlayer player) { return null; }
```

#### `CanUpdateSign`
Intercepts/can cancel `PhotoFrame.CanUpdateSign` runs (`CanUpdateSign`).
```csharp
private object? CanUpdateSign(BasePlayer player) { return null; }
```

#### `CanUpdateSign`
Intercepts/can cancel `CarvablePumpkin.CanUpdateSign` runs (`CanUpdateSign`).
```csharp
private object? CanUpdateSign(BasePlayer player) { return null; }
```

#### `CanUseGesture`
Intercepts/can cancel `GestureConfig.IsOwnedBy` runs (`CanUseGesture`).
```csharp
private object? CanUseGesture(BasePlayer player, Boolean allowCinematic) { return null; }
```

#### `CanUseHBHFSensor`
Intercepts/can cancel `HBHFSensor.CanUse` runs (`CanUseHBHFSensor`).
```csharp
private object? CanUseHBHFSensor(BasePlayer player) { return null; }
```

#### `CanUseLockedEntity`
Intercepts/can cancel `CodeLock.OnTryToOpen` runs (`CanUseLockedEntity`).
```csharp
private object? CanUseLockedEntity(BasePlayer player) { return null; }
```

#### `CanUseLockedEntity`
Intercepts/can cancel `CodeLock.OnTryToClose` runs (`CanUseLockedEntity`).
```csharp
private object? CanUseLockedEntity(BasePlayer player) { return null; }
```

#### `CanUseLockedEntity`
Intercepts/can cancel `KeyLock.OnTryToClose` runs (`CanUseLockedEntity`).
```csharp
private object? CanUseLockedEntity(BasePlayer player) { return null; }
```

#### `CanUseLockedEntity`
Intercepts/can cancel `KeyLock.OnTryToOpen` runs (`CanUseLockedEntity`).
```csharp
private object? CanUseLockedEntity(BasePlayer player) { return null; }
```

#### `CanUseMailbox`
Intercepts/can cancel `Mailbox.PlayerIsOwner` runs (`CanUseMailbox`).
```csharp
private object? CanUseMailbox(BasePlayer player) { return null; }
```

#### `CanUseWires`
Intercepts/can cancel `WireTool.CanPlayerUseWires` runs (`CanUseWires`).
```csharp
private object? CanUseWires(BasePlayer player, Boolean cached, Single cacheDuration, IOEntity targetIoEnt) { return null; }
```

#### `ICanPickupEntity`
Intercepts/can cancel `DoorCloser.RPC_Take` runs (`ICanPickupEntity`).
```csharp
private object? ICanPickupEntity(RPCMessage rpc) { return null; }
```

#### `ICanPickupEntity`
Intercepts/can cancel `RFTimedExplosive.Pickup` runs (`ICanPickupEntity`).
```csharp
private object? ICanPickupEntity(RPCMessage msg) { return null; }
```

#### `IOnBasePlayerAttacked`
Intercepts/can cancel `BasePlayer.OnAttacked` runs (`IOnBasePlayerAttacked`).
```csharp
private object? IOnBasePlayerAttacked(HitInfo info) { return null; }
```

#### `IOnBasePlayerHurt`
Intercepts/can cancel `BasePlayer.Hurt` runs (`IOnBasePlayerHurt`).
```csharp
private object? IOnBasePlayerHurt(HitInfo info) { return null; }
```

#### `IOnPlayerBanned`
Notifies when `ServerMgr.OnValidateAuthTicketResponse` runs (`IOnPlayerBanned`).
```csharp
private void IOnPlayerBanned(UInt64 SteamId, UInt64 OwnerId, AuthResponse Status) {  }
```

#### `IOnPlayerChat`
Notifies when `ConVar.Chat/<sayAs>d__22.MoveNext` runs (`IOnPlayerChat`).
```csharp
private void IOnPlayerChat() {  }
```

#### `IOnPlayerChat`
Notifies when `ConVar.Chat/<sayAs>d__22.MoveNext` runs (`IOnPlayerChat`).
```csharp
private void IOnPlayerChat() {  }
```

#### `IOnPlayerChat`
Notifies when `ConVar.Chat/<sayAs>d__22.MoveNext` runs (`IOnPlayerChat`).
```csharp
private void IOnPlayerChat() {  }
```

#### `IOnPlayerConnected`
Notifies when `BasePlayer.PlayerInit` runs (`IOnPlayerConnected`).
```csharp
private void IOnPlayerConnected(Connection c) {  }
```

#### `IOnUserApprove`
Intercepts/can cancel `ConnectionAuth.OnNewConnection` runs (`IOnUserApprove`).
```csharp
private object? IOnUserApprove(Connection connection) { return null; }
```

#### `OnActiveItemChange`
Intercepts/can cancel `BasePlayer.UpdateActiveItem` runs (`OnActiveItemChange`).
```csharp
private object? OnActiveItemChange(ItemId itemID) { return null; }
```

#### `OnActiveItemChanged`
Notifies when `BasePlayer.UpdateActiveItem` runs (`OnActiveItemChanged`).
```csharp
private void OnActiveItemChanged(ItemId itemID) {  }
```

#### `OnActiveTelephoneUpdated`
Notifies when `BasePlayer.SetActiveTelephone` runs (`OnActiveTelephoneUpdated`).
```csharp
private void OnActiveTelephoneUpdated(PhoneController t) {  }
```

#### `OnCentralizedBanCheck`
Notifies when `Auth_CentralizedBans/<Run>d__0.MoveNext` runs (`OnCentralizedBanCheck`).
```csharp
private void OnCentralizedBanCheck() {  }
```

#### `OnClientAuth`
Notifies when `ServerMgr.OnGiveUserInformation` runs (`OnClientAuth`).
```csharp
private void OnClientAuth(Message packet) {  }
```

#### `OnClientCommand`
Intercepts/can cancel `ConsoleNetwork.OnClientCommand` runs (`OnClientCommand`).
```csharp
private object? OnClientCommand(Message packet) { return null; }
```

#### `OnClientDisconnect`
Notifies when `ServerMgr.ReadDisconnectReason` runs (`OnClientDisconnect`).
```csharp
private void OnClientDisconnect(Message packet) {  }
```

#### `OnClientProjectileEffectCreate`
Intercepts/can cancel `BaseProjectile.CreateProjectileEffectClientside` runs (`OnClientProjectileEffectCreate`).
```csharp
private object? OnClientProjectileEffectCreate(String prefabName, Vector3 pos, Vector3 velocity, Int32 seed, Connection sourceConnection, Boolean silenced, Boolean forceClientsideEffects, List`1 targets, Single distanceOverride) { return null; }
```

#### `OnClothingItemChanged`
Notifies when `PlayerInventory.OnClothingChanged` runs (`OnClothingItemChanged`).
```csharp
private void OnClothingItemChanged(Item item, Boolean bAdded, BasePlayer sourcePlayer) {  }
```

#### `OnCuttingTake`
Notifies when `GrowableEntity.TakeClones` runs (`OnCuttingTake`).
```csharp
private void OnCuttingTake(BasePlayer player) {  }
```

#### `OnCuttingTake`
Notifies when `GrowableEntity.TakeClones` runs (`OnCuttingTake`).
```csharp
private void OnCuttingTake(BasePlayer player) {  }
```

#### `OnCuttingTaken`
Notifies when `GrowableEntity.TakeClones` runs (`OnCuttingTaken`).
```csharp
private void OnCuttingTaken(BasePlayer player) {  }
```

#### `OnDefaultItemsReceive`
Intercepts/can cancel `PlayerInventory.GiveDefaultItems` runs (`OnDefaultItemsReceive`).
```csharp
private object? OnDefaultItemsReceive() { return null; }
```

#### `OnDefaultItemsReceived`
Notifies when `PlayerInventory.GiveDefaultItems` runs (`OnDefaultItemsReceived`).
```csharp
private void OnDefaultItemsReceived() {  }
```

#### `OnDemoRecordingStart`
Intercepts/can cancel `BasePlayer.StartServerDemoRecording` runs (`OnDemoRecordingStart`).
```csharp
private object? OnDemoRecordingStart() { return null; }
```

#### `OnDemoRecordingStarted`
Notifies when `BasePlayer.StartServerDemoRecording` runs (`OnDemoRecordingStarted`).
```csharp
private void OnDemoRecordingStarted() {  }
```

#### `OnDemoRecordingStop`
Intercepts/can cancel `BasePlayer.StopServerDemoRecording` runs (`OnDemoRecordingStop`).
```csharp
private object? OnDemoRecordingStop() { return null; }
```

#### `OnDemoRecordingStopped`
Notifies when `BasePlayer.StopServerDemoRecording` runs (`OnDemoRecordingStopped`).
```csharp
private void OnDemoRecordingStopped() {  }
```

#### `OnEntityMounted`
Notifies when `BaseMountable.MountPlayer` runs (`OnEntityMounted`).
```csharp
private void OnEntityMounted(BasePlayer player) {  }
```

#### `OnEyePosValidate`
Intercepts/can cancel `AttackEntity.ValidateEyePos` runs (`OnEyePosValidate`).
```csharp
private object? OnEyePosValidate(BasePlayer player, Vector3 eyePos, Boolean checkLineOfSight) { return null; }
```

#### `OnFeedbackReported`
Notifies when `BasePlayer/<OnFeedbackReport>d__829.MoveNext` runs (`OnFeedbackReported`).
```csharp
private void OnFeedbackReported() {  }
```

#### `OnFindSpawnPoint`
Intercepts/can cancel `ServerMgr.FindSpawnPoint` runs (`OnFindSpawnPoint`).
```csharp
private object? OnFindSpawnPoint(BasePlayer forPlayer, UInt64 teamId) { return null; }
```

#### `OnFogOfWarCleared`
Notifies when `BasePlayer.ServerClearFog` runs (`OnFogOfWarCleared`).
```csharp
private void OnFogOfWarCleared(Boolean mainland, Boolean deepSea) {  }
```

#### `OnFogOfWarImageUpdate`
Intercepts/can cancel `BasePlayer.FogImageUpdate` runs (`OnFogOfWarImageUpdate`).
```csharp
private object? OnFogOfWarImageUpdate(RPCMessage msg) { return null; }
```

#### `OnFogOfWarStale`
Notifies when `BasePlayer.OnFogOfWarStale` runs (`OnFogOfWarStale`).
```csharp
private void OnFogOfWarStale() {  }
```

#### `OnInventoryNetworkUpdate`
Intercepts/can cancel `PlayerInventory.SendUpdatedInventoryInternal` runs (`OnInventoryNetworkUpdate`).
```csharp
private object? OnInventoryNetworkUpdate(Type type, ItemContainer container, NetworkInventoryMode mode) { return null; }
```

#### `OnLootEntity`
Notifies when `PlayerLoot.StartLootingEntity` runs (`OnLootEntity`).
```csharp
private void OnLootEntity(BaseEntity targetEntity, Boolean doPositionChecks) {  }
```

#### `OnLootEntityEnd`
Notifies when `LootableCorpse.PlayerStoppedLooting` runs (`OnLootEntityEnd`).
```csharp
private void OnLootEntityEnd(BasePlayer player) {  }
```

#### `OnLootEntityEnd`
Notifies when `StorageContainer.PlayerStoppedLooting` runs (`OnLootEntityEnd`).
```csharp
private void OnLootEntityEnd(BasePlayer player) {  }
```

#### `OnLootEntityEnd`
Notifies when `ContainerIOEntity.PlayerStoppedLooting` runs (`OnLootEntityEnd`).
```csharp
private void OnLootEntityEnd(BasePlayer player) {  }
```

#### `OnLootEntityEnd`
Notifies when `DroppedItemContainer.PlayerStoppedLooting` runs (`OnLootEntityEnd`).
```csharp
private void OnLootEntityEnd(BasePlayer player) {  }
```

#### `OnLootEntityEnd`
Notifies when `ItemBasedFlowRestrictor.PlayerStoppedLooting` runs (`OnLootEntityEnd`).
```csharp
private void OnLootEntityEnd(BasePlayer player) {  }
```

#### `OnLootItem`
Notifies when `PlayerLoot.StartLootingItem` runs (`OnLootItem`).
```csharp
private void OnLootItem(Item item) {  }
```

#### `OnLootNetworkUpdate`
Intercepts/can cancel `PlayerLoot.SendUpdate` runs (`OnLootNetworkUpdate`).
```csharp
private object? OnLootNetworkUpdate() { return null; }
```

#### `OnLootPlayer`
Notifies when `BasePlayer.RPC_LootPlayer` runs (`OnLootPlayer`).
```csharp
private void OnLootPlayer(RPCMessage msg) {  }
```

#### `OnMapMarkerAdd`
Notifies when `BasePlayer.Server_AddMarker` runs (`OnMapMarkerAdd`).
```csharp
private void OnMapMarkerAdd(RPCMessage msg) {  }
```

#### `OnMapMarkerAdd`
Notifies when `BasePlayer.Server_AddMarker` runs (`OnMapMarkerAdd`).
```csharp
private void OnMapMarkerAdd(RPCMessage msg) {  }
```

#### `OnMapMarkerAdded`
Notifies when `BasePlayer.Server_AddMarker` runs (`OnMapMarkerAdded`).
```csharp
private void OnMapMarkerAdded(RPCMessage msg) {  }
```

#### `OnMapMarkerRemove`
Intercepts/can cancel `BasePlayer.Server_RemovePointOfInterest` runs (`OnMapMarkerRemove`).
```csharp
private object? OnMapMarkerRemove(RPCMessage msg) { return null; }
```

#### `OnMapMarkersClear`
Intercepts/can cancel `BasePlayer.Server_ClearMapMarkers` runs (`OnMapMarkersClear`).
```csharp
private object? OnMapMarkersClear(RPCMessage msg) { return null; }
```

#### `OnMapMarkersCleared`
Notifies when `BasePlayer.Server_ClearMapMarkers` runs (`OnMapMarkersCleared`).
```csharp
private void OnMapMarkersCleared(RPCMessage msg) {  }
```

#### `OnMeleeAttack`
Intercepts/can cancel `BaseMelee.PlayerAttack` runs (`OnMeleeAttack`).
```csharp
private object? OnMeleeAttack(RPCMessage msg) { return null; }
```

#### `OnMetalDetectorFlagRequest`
Notifies when `BaseMetalDetector.RPC_RequestFlag` runs (`OnMetalDetectorFlagRequest`).
```csharp
private void OnMetalDetectorFlagRequest(RPCMessage rpc) {  }
```

#### `OnPayForPlacement`
Intercepts/can cancel `Planner.PayForPlacement` runs (`OnPayForPlacement`).
```csharp
private object? OnPayForPlacement(BasePlayer player, Construction component) { return null; }
```

#### `OnPayForPlacement`
Intercepts/can cancel `WallpaperPlanner.PayForPlacement` runs (`OnPayForPlacement`).
```csharp
private object? OnPayForPlacement(BasePlayer player, Construction component) { return null; }
```

#### `OnPayForUpgrade`
Intercepts/can cancel `BuildingBlock.PayForUpgrade` runs (`OnPayForUpgrade`).
```csharp
private object? OnPayForUpgrade(ConstructionGrade g, BasePlayer player) { return null; }
```

#### `OnPlayerActiveShieldDrop`
Intercepts/can cancel `PlayerBelt.DropActive` runs (`OnPlayerActiveShieldDrop`).
```csharp
private object? OnPlayerActiveShieldDrop(Vector3 position, Vector3 velocity) { return null; }
```

#### `OnPlayerAddModifiers`
Notifies when `ItemModConsume.DoAction` runs (`OnPlayerAddModifiers`).
```csharp
private void OnPlayerAddModifiers(Item item, BasePlayer player) {  }
```

#### `OnPlayerAssist`
Intercepts/can cancel `BasePlayer.RPC_Assist` runs (`OnPlayerAssist`).
```csharp
private object? OnPlayerAssist(RPCMessage msg) { return null; }
```

#### `OnPlayerAttack`
Notifies when `BaseMelee.DoAttackShared` runs (`OnPlayerAttack`).
```csharp
private void OnPlayerAttack(HitInfo info) {  }
```

#### `OnPlayerAttack`
Notifies when `BasePlayer.OnProjectileAttack` runs (`OnPlayerAttack`).
```csharp
private void OnPlayerAttack(RPCMessage msg) {  }
```

#### `OnPlayerBanned`
Notifies when `EACServer.OnClientActionRequired` runs (`OnPlayerBanned`).
```csharp
private void OnPlayerBanned(OnClientActionRequiredCallbackInfo& data) {  }
```

#### `OnPlayerColliderEnable`
Intercepts/can cancel `BasePlayer.EnablePlayerCollider` runs (`OnPlayerColliderEnable`).
```csharp
private object? OnPlayerColliderEnable() { return null; }
```

#### `OnPlayerCorpseSpawn`
Notifies when `BasePlayer.CreateCorpse` runs (`OnPlayerCorpseSpawn`).
```csharp
private void OnPlayerCorpseSpawn(PlayerFlags flagsOnDeath, Vector3 posOnDeath, Quaternion rotOnDeath, List`1 triggersOnDeath, Boolean forceServerSide) {  }
```

#### `OnPlayerCorpseSpawned`
Notifies when `BasePlayer.CreateCorpse` runs (`OnPlayerCorpseSpawned`).
```csharp
private void OnPlayerCorpseSpawned(PlayerFlags flagsOnDeath, Vector3 posOnDeath, Quaternion rotOnDeath, List`1 triggersOnDeath, Boolean forceServerSide) {  }
```

#### `OnPlayerDeath`
Intercepts/can cancel `BasePlayer.Die` runs (`OnPlayerDeath`).
```csharp
private object? OnPlayerDeath(HitInfo info) { return null; }
```

#### `OnPlayerDig`
Intercepts/can cancel `BaseDiggableEntity.Dig` runs (`OnPlayerDig`).
```csharp
private object? OnPlayerDig(BasePlayer player) { return null; }
```

#### `OnPlayerDigComplete`
Intercepts/can cancel `BaseDiggableEntity.OnFullyDug` runs (`OnPlayerDigComplete`).
```csharp
private object? OnPlayerDigComplete(BasePlayer player) { return null; }
```

#### `OnPlayerDigComplete`
Intercepts/can cancel `MetalDetectorFlag.OnFullyDug` runs (`OnPlayerDigComplete`).
```csharp
private object? OnPlayerDigComplete(BasePlayer player) { return null; }
```

#### `OnPlayerDisconnected`
Notifies when `ServerMgr.OnDisconnected` runs (`OnPlayerDisconnected`).
```csharp
private void OnPlayerDisconnected(String strReason, Connection connection) {  }
```

#### `OnPlayerDismountFailed`
Notifies when `BaseMountable.RPC_WantsDismount` runs (`OnPlayerDismountFailed`).
```csharp
private void OnPlayerDismountFailed(RPCMessage msg) {  }
```

#### `OnPlayerDrink`
Intercepts/can cancel `LiquidContainer.SVDrink` runs (`OnPlayerDrink`).
```csharp
private object? OnPlayerDrink(RPCMessage rpc) { return null; }
```

#### `OnPlayerDropActiveItem`
Intercepts/can cancel `PlayerBelt.DropActive` runs (`OnPlayerDropActiveItem`).
```csharp
private object? OnPlayerDropActiveItem(Vector3 position, Vector3 velocity) { return null; }
```

#### `OnPlayerHandcuff`
Intercepts/can cancel `Handcuffs.SV_HandcuffVictim` runs (`OnPlayerHandcuff`).
```csharp
private object? OnPlayerHandcuff(BasePlayer victim, BasePlayer handcuffer) { return null; }
```

#### `OnPlayerHandcuffed`
Notifies when `Handcuffs.SV_HandcuffVictim` runs (`OnPlayerHandcuffed`).
```csharp
private void OnPlayerHandcuffed(BasePlayer victim, BasePlayer handcuffer) {  }
```

#### `OnPlayerHealthChange`
Intercepts/can cancel `BasePlayer.OnHealthChanged` runs (`OnPlayerHealthChange`).
```csharp
private object? OnPlayerHealthChange(Single oldvalue, Single newvalue) { return null; }
```

#### `OnPlayerInput`
Intercepts/can cancel `BasePlayer.OnReceiveTick` runs (`OnPlayerInput`).
```csharp
private object? OnPlayerInput(PlayerTick msg, Boolean wasPlayerStalled) { return null; }
```

#### `OnPlayerKeepAlive`
Intercepts/can cancel `BasePlayer.RPC_KeepAlive` runs (`OnPlayerKeepAlive`).
```csharp
private object? OnPlayerKeepAlive(RPCMessage msg) { return null; }
```

#### `OnPlayerKicked`
Notifies when `BasePlayer.Kick` runs (`OnPlayerKicked`).
```csharp
private void OnPlayerKicked(String reason, Boolean reserveSlot) {  }
```

#### `OnPlayerKicked`
Notifies when `EACServer.OnClientActionRequired` runs (`OnPlayerKicked`).
```csharp
private void OnPlayerKicked(OnClientActionRequiredCallbackInfo& data) {  }
```

#### `OnPlayerLand`
Intercepts/can cancel `BasePlayer.ApplyFallDamageFromVelocity` runs (`OnPlayerLand`).
```csharp
private object? OnPlayerLand(Single velocity) { return null; }
```

#### `OnPlayerLanded`
Notifies when `BasePlayer.ApplyFallDamageFromVelocity` runs (`OnPlayerLanded`).
```csharp
private void OnPlayerLanded(Single velocity) {  }
```

#### `OnPlayerLootEnd`
Notifies when `PlayerLoot.Clear` runs (`OnPlayerLootEnd`).
```csharp
private void OnPlayerLootEnd() {  }
```

#### `OnPlayerMarkersSend`
Notifies when `BasePlayer.SendMarkersToClient` runs (`OnPlayerMarkersSend`).
```csharp
private void OnPlayerMarkersSend() {  }
```

#### `OnPlayerMetabolize`
Notifies when `PlayerMetabolism.ServerUpdate` runs (`OnPlayerMetabolize`).
```csharp
private void OnPlayerMetabolize(BaseCombatEntity ownerEntity, Single delta) {  }
```

#### `OnPlayerPingsSend`
Notifies when `BasePlayer.SendPingsToClient` runs (`OnPlayerPingsSend`).
```csharp
private void OnPlayerPingsSend() {  }
```

#### `OnPlayerRecover`
Intercepts/can cancel `BasePlayer.RecoverFromWounded` runs (`OnPlayerRecover`).
```csharp
private object? OnPlayerRecover() { return null; }
```

#### `OnPlayerRecovered`
Notifies when `BasePlayer.RecoverFromWounded` runs (`OnPlayerRecovered`).
```csharp
private void OnPlayerRecovered() {  }
```

#### `OnPlayerReported`
Notifies when `BasePlayer/<OnPlayerReported>d__828.MoveNext` runs (`OnPlayerReported`).
```csharp
private void OnPlayerReported() {  }
```

#### `OnPlayerRespawn`
Intercepts/can cancel `BasePlayer.Respawn` runs (`OnPlayerRespawn`).
```csharp
private object? OnPlayerRespawn() { return null; }
```

#### `OnPlayerRespawn`
Intercepts/can cancel `SleepingBag.SpawnPlayer` runs (`OnPlayerRespawn`).
```csharp
private object? OnPlayerRespawn(BasePlayer player, NetworkableId sleepingBag) { return null; }
```

#### `OnPlayerRespawned`
Notifies when `BasePlayer.RespawnAt` runs (`OnPlayerRespawned`).
```csharp
private void OnPlayerRespawned(Vector3 position, Quaternion rotation, BaseEntity spawnPointEntity) {  }
```

#### `OnPlayerRevive`
Intercepts/can cancel `BasePlayer.OnMedicalToolApplied` runs (`OnPlayerRevive`).
```csharp
private object? OnPlayerRevive(BasePlayer fromPlayer, ItemDefinition itemDef, ItemModConsumable consumable, MedicalTool medicalToolEntity, Boolean canRevive) { return null; }
```

#### `OnPlayerSetInfo`
Notifies when `ServerMgr.ClientReady` runs (`OnPlayerSetInfo`).
```csharp
private void OnPlayerSetInfo(Message packet) {  }
```

#### `OnPlayerSetInfo`
Notifies when `BasePlayer.SetInfo` runs (`OnPlayerSetInfo`).
```csharp
private void OnPlayerSetInfo(String key, String val) {  }
```

#### `OnPlayerSleep`
Notifies when `BasePlayer.StartSleeping` runs (`OnPlayerSleep`).
```csharp
private void OnPlayerSleep() {  }
```

#### `OnPlayerSleepEnd`
Intercepts/can cancel `BasePlayer.EndSleeping` runs (`OnPlayerSleepEnd`).
```csharp
private object? OnPlayerSleepEnd() { return null; }
```

#### `OnPlayerSleepEnded`
Notifies when `BasePlayer.EndSleeping` runs (`OnPlayerSleepEnded`).
```csharp
private void OnPlayerSleepEnded() {  }
```

#### `OnPlayerSpawn`
Notifies when `ServerMgr.SpawnNewPlayer` runs (`OnPlayerSpawn`).
```csharp
private void OnPlayerSpawn(Connection connection) {  }
```

#### `OnPlayerSpectate`
Intercepts/can cancel `BasePlayer.StartSpectating` runs (`OnPlayerSpectate`).
```csharp
private object? OnPlayerSpectate() { return null; }
```

#### `OnPlayerSpectateEnd`
Intercepts/can cancel `BasePlayer.StopSpectating` runs (`OnPlayerSpectateEnd`).
```csharp
private object? OnPlayerSpectateEnd() { return null; }
```

#### `OnPlayerStudyBlueprint`
Intercepts/can cancel `ItemModStudyBlueprint.ServerCommand` runs (`OnPlayerStudyBlueprint`).
```csharp
private object? OnPlayerStudyBlueprint(Item item, String command, BasePlayer player) { return null; }
```

#### `OnPlayerTick`
Intercepts/can cancel `BasePlayer.OnReceiveTick` runs (`OnPlayerTick`).
```csharp
private object? OnPlayerTick(PlayerTick msg, Boolean wasPlayerStalled) { return null; }
```

#### `OnPlayerUnvanish`
Intercepts/can cancel `ConVar.Debugging.invis` runs (`OnPlayerUnvanish`).
```csharp
private object? OnPlayerUnvanish(Arg arg) { return null; }
```

#### `OnPlayerUnvanished`
Notifies when `ConVar.Debugging.invis` runs (`OnPlayerUnvanished`).
```csharp
private void OnPlayerUnvanished(Arg arg) {  }
```

#### `OnPlayerUnvanished`
Notifies when `ConVar.Debugging.invis` runs (`OnPlayerUnvanished`).
```csharp
private void OnPlayerUnvanished(Arg arg) {  }
```

#### `OnPlayerVanish`
Intercepts/can cancel `ConVar.Debugging.invis` runs (`OnPlayerVanish`).
```csharp
private object? OnPlayerVanish(Arg arg) { return null; }
```

#### `OnPlayerVanished`
Notifies when `ConVar.Debugging.invis` runs (`OnPlayerVanished`).
```csharp
private void OnPlayerVanished(Arg arg) {  }
```

#### `OnPlayerViolation`
Intercepts/can cancel `AntiHack.AddViolation` runs (`OnPlayerViolation`).
```csharp
private object? OnPlayerViolation(BasePlayer ply, AntiHackType type, Single amount, GameObject gameObject) { return null; }
```

#### `OnPlayerVoice`
Intercepts/can cancel `ServerMgr.OnPlayerVoice` runs (`OnPlayerVoice`).
```csharp
private object? OnPlayerVoice(Message packet) { return null; }
```

#### `OnPlayerWantsDismount`
Intercepts/can cancel `BaseMountable.RPC_WantsDismount` runs (`OnPlayerWantsDismount`).
```csharp
private object? OnPlayerWantsDismount(RPCMessage msg) { return null; }
```

#### `OnPlayerWantsMount`
Intercepts/can cancel `BaseMountable.WantsMount` runs (`OnPlayerWantsMount`).
```csharp
private object? OnPlayerWantsMount(BasePlayer player) { return null; }
```

#### `OnPlayerWound`
Intercepts/can cancel `BasePlayer.BecomeWounded` runs (`OnPlayerWound`).
```csharp
private object? OnPlayerWound(HitInfo info) { return null; }
```

#### `OnPortalUse`
Intercepts/can cancel `BasePortal.UsePortal` runs (`OnPortalUse`).
```csharp
private object? OnPortalUse(BasePlayer player) { return null; }
```

#### `OnPortalUsed`
Notifies when `BasePortal.UsePortal` runs (`OnPortalUsed`).
```csharp
private void OnPortalUsed(BasePlayer player) {  }
```

#### `OnRequestFlag`
Notifies when `BaseMetalDetector.RPC_RequestFlag` runs (`OnRequestFlag`).
```csharp
private void OnRequestFlag(RPCMessage rpc) {  }
```

#### `OnRespawnInformationGiven`
Notifies when `BasePlayer.SendRespawnOptions` runs (`OnRespawnInformationGiven`).
```csharp
private void OnRespawnInformationGiven() {  }
```

#### `OnRunPlayerMetabolism`
Intercepts/can cancel `PlayerMetabolism.RunMetabolism` runs (`OnRunPlayerMetabolism`).
```csharp
private object? OnRunPlayerMetabolism(BaseCombatEntity ownerEntity, Single delta) { return null; }
```

#### `OnSendMarkersToClient`
Notifies when `BasePlayer.SendMarkersToClient` runs (`OnSendMarkersToClient`).
```csharp
private void OnSendMarkersToClient() {  }
```

#### `OnSendModelState`
Notifies when `BasePlayer.SendModelState` runs (`OnSendModelState`).
```csharp
private void OnSendModelState(Boolean force) {  }
```

#### `OnSignalBroadcast`
Intercepts/can cancel `BaseEntity.SignalBroadcast` runs (`OnSignalBroadcast`).
```csharp
private object? OnSignalBroadcast(Signal signal, String arg, Connection sourceConnection) { return null; }
```

#### `OnSpinWheel`
Intercepts/can cancel `SpinnerWheel.RPC_Spin` runs (`OnSpinWheel`).
```csharp
private object? OnSpinWheel(RPCMessage rpc) { return null; }
```

#### `OnSteamInventoryUpdated`
Notifies when `SteamInventory/<UpdateSteamInventory>d__12.MoveNext` runs (`OnSteamInventoryUpdated`).
```csharp
private void OnSteamInventoryUpdated() {  }
```

#### `OnTattooApplied`
Notifies when `BasePlayer.ApplyTattoo` runs (`OnTattooApplied`).
```csharp
private void OnTattooApplied(BasePlayer artist, Byte[] headPng, Byte[] bodyPng, Byte[] headOriginal, Byte[] bodyOriginal, Boolean moderate) {  }
```

#### `OnThreatLevelUpdate`
Intercepts/can cancel `BasePlayer.EnsureUpdated` runs (`OnThreatLevelUpdate`).
```csharp
private object? OnThreatLevelUpdate() { return null; }
```

#### `OnTryLootEntity`
Intercepts/can cancel `RidableHorse2.SERVER_OpenLoot` runs (`OnTryLootEntity`).
```csharp
private object? OnTryLootEntity(BaseEntity/RPCMessage) { return null; }
```

#### `OnWireClear`
Notifies when `WireTool.AttemptClearSlot` runs (`OnWireClear`).
```csharp
private void OnWireClear(BaseNetworkable clearEnt, BasePlayer ply, Int32 clearIndex, Boolean isInput) {  }
```

#### `OnWireConnect`
Intercepts/can cancel `WireTool.RPC_MakeConnection` runs (`OnWireConnect`).
```csharp
private object? OnWireConnect(RPCMessage rpc) { return null; }
```

### Primitive (7)

#### `OnCatapultFireForce`
Intercepts/can cancel `Catapult.Fire` runs (`OnCatapultFireForce`).
```csharp
private object? OnCatapultFireForce(BasePlayer shooter, Single force) { return null; }
```

#### `OnMountedWeaponReload`
Intercepts/can cancel `BaseMountedWeapon.ServerStartReload` runs (`OnMountedWeaponReload`).
```csharp
private object? OnMountedWeaponReload(BasePlayer player) { return null; }
```

#### `OnSiegeWeaponDoorClose`
Intercepts/can cancel `BatteringRam.RPC_CloseDoor` runs (`OnSiegeWeaponDoorClose`).
```csharp
private object? OnSiegeWeaponDoorClose(RPCMessage rpc) { return null; }
```

#### `OnSiegeWeaponDoorOpen`
Intercepts/can cancel `BatteringRam.RPC_OpenDoor` runs (`OnSiegeWeaponDoorOpen`).
```csharp
private object? OnSiegeWeaponDoorOpen(RPCMessage rpc) { return null; }
```

#### `OnSiegeWeaponFire`
Intercepts/can cancel `Catapult.SERVER_WantsFire` runs (`OnSiegeWeaponFire`).
```csharp
private object? OnSiegeWeaponFire(RPCMessage msg) { return null; }
```

#### `OnSiegeWeaponFire`
Intercepts/can cancel `BatteringRam.SERVER_WantsAttack` runs (`OnSiegeWeaponFire`).
```csharp
private object? OnSiegeWeaponFire(RPCMessage msg) { return null; }
```

#### `OnSiegeWeaponPull`
Intercepts/can cancel `BaseSiegeWeapon.SERVER_StartPulling` runs (`OnSiegeWeaponPull`).
```csharp
private object? OnSiegeWeaponPull(RPCMessage msg) { return null; }
```

### Queue (4)

#### `OnConnectionDequeue`
Intercepts/can cancel `ConnectionQueue.RemoveConnection` runs (`OnConnectionDequeue`).
```csharp
private object? OnConnectionDequeue(Connection connection) { return null; }
```

#### `OnConnectionQueue`
Intercepts/can cancel `ConnectionQueue.Join` runs (`OnConnectionQueue`).
```csharp
private object? OnConnectionQueue(Connection connection) { return null; }
```

#### `OnQueueCycle`
Intercepts/can cancel `ConnectionQueue.Cycle` runs (`OnQueueCycle`).
```csharp
private object? OnQueueCycle(Int32 availableSlots) { return null; }
```

#### `OnQueueUpdate`
Intercepts/can cancel `ConnectionQueue.SendQueueUpdate` runs (`OnQueueUpdate`).
```csharp
private object? OnQueueUpdate(Connection c, Int32 position) { return null; }
```

### Radio (24)

#### `OnBoomboxIsStationValid`
Notifies when `BoomBox.IsStationValid` runs (`OnBoomboxIsStationValid`).
```csharp
private void OnBoomboxIsStationValid(String url) {  }
```

#### `OnBoomboxPlayToggle`
Notifies when `BoomBox.ServerTogglePlay` runs (`OnBoomboxPlayToggle`).
```csharp
private void OnBoomboxPlayToggle(Boolean play) {  }
```

#### `OnBoomboxRadioIPUpdate`
Notifies when `BoomBox.Server_UpdateRadioIP` runs (`OnBoomboxRadioIPUpdate`).
```csharp
private void OnBoomboxRadioIPUpdate(RPCMessage msg) {  }
```

#### `OnBoomboxStationUpdate`
Intercepts/can cancel `BoomBox.Server_UpdateRadioIP` runs (`OnBoomboxStationUpdate`).
```csharp
private object? OnBoomboxStationUpdate(RPCMessage msg) { return null; }
```

#### `OnBoomboxStationUpdated`
Notifies when `BoomBox.Server_UpdateRadioIP` runs (`OnBoomboxStationUpdated`).
```csharp
private void OnBoomboxStationUpdated(RPCMessage msg) {  }
```

#### `OnBoomboxStationValidate`
Intercepts/can cancel `BoomBox.IsStationValid` runs (`OnBoomboxStationValidate`).
```csharp
private object? OnBoomboxStationValidate(String url) { return null; }
```

#### `OnBoomboxToggle`
Intercepts/can cancel `BoomBox.ServerTogglePlay` runs (`OnBoomboxToggle`).
```csharp
private object? OnBoomboxToggle(RPCMessage msg, Boolean bypassPower) { return null; }
```

#### `OnRfBroadcasterAdd`
Intercepts/can cancel `RFManager.AddBroadcaster` runs (`OnRfBroadcasterAdd`).
```csharp
private object? OnRfBroadcasterAdd(Int32 frequency, IRFObject obj) { return null; }
```

#### `OnRfBroadcasterAdded`
Notifies when `RFManager.AddBroadcaster` runs (`OnRfBroadcasterAdded`).
```csharp
private void OnRfBroadcasterAdded(Int32 frequency, IRFObject obj) {  }
```

#### `OnRfBroadcasterRemove`
Intercepts/can cancel `RFManager.RemoveBroadcaster` runs (`OnRfBroadcasterRemove`).
```csharp
private object? OnRfBroadcasterRemove(Int32 frequency, IRFObject obj) { return null; }
```

#### `OnRfBroadcasterRemoved`
Notifies when `RFManager.RemoveBroadcaster` runs (`OnRfBroadcasterRemoved`).
```csharp
private void OnRfBroadcasterRemoved(Int32 frequency, IRFObject obj) {  }
```

#### `OnRfFrequencyChange`
Intercepts/can cancel `RFBroadcaster.ServerSetFrequency` runs (`OnRfFrequencyChange`).
```csharp
private object? OnRfFrequencyChange(RPCMessage msg) { return null; }
```

#### `OnRfFrequencyChange`
Intercepts/can cancel `RFReceiver.ServerSetFrequency` runs (`OnRfFrequencyChange`).
```csharp
private object? OnRfFrequencyChange(RPCMessage msg) { return null; }
```

#### `OnRfFrequencyChange`
Intercepts/can cancel `Detonator.ServerSetFrequency` runs (`OnRfFrequencyChange`).
```csharp
private object? OnRfFrequencyChange(BasePlayer player, Int32 freq) { return null; }
```

#### `OnRfFrequencyChange`
Intercepts/can cancel `PagerEntity.ServerSetFrequency` runs (`OnRfFrequencyChange`).
```csharp
private object? OnRfFrequencyChange(RPCMessage msg) { return null; }
```

#### `OnRfFrequencyChanged`
Notifies when `RFBroadcaster.ServerSetFrequency` runs (`OnRfFrequencyChanged`).
```csharp
private void OnRfFrequencyChanged(RPCMessage msg) {  }
```

#### `OnRfFrequencyChanged`
Notifies when `RFReceiver.ServerSetFrequency` runs (`OnRfFrequencyChanged`).
```csharp
private void OnRfFrequencyChanged(RPCMessage msg) {  }
```

#### `OnRfFrequencyChanged`
Notifies when `Detonator.ServerSetFrequency` runs (`OnRfFrequencyChanged`).
```csharp
private void OnRfFrequencyChanged(BasePlayer player, Int32 freq) {  }
```

#### `OnRfFrequencyChanged`
Notifies when `PagerEntity.ServerSetFrequency` runs (`OnRfFrequencyChanged`).
```csharp
private void OnRfFrequencyChanged(RPCMessage msg) {  }
```

#### `OnRfListenerAdd`
Intercepts/can cancel `RFManager.AddListener` runs (`OnRfListenerAdd`).
```csharp
private object? OnRfListenerAdd(Int32 frequency, IRFObject obj) { return null; }
```

#### `OnRfListenerAdded`
Notifies when `RFManager.AddListener` runs (`OnRfListenerAdded`).
```csharp
private void OnRfListenerAdded(Int32 frequency, IRFObject obj) {  }
```

#### `OnRfListenerRemove`
Intercepts/can cancel `RFManager.RemoveListener` runs (`OnRfListenerRemove`).
```csharp
private object? OnRfListenerRemove(Int32 frequency, IRFObject obj) { return null; }
```

#### `OnRfListenerRemoved`
Notifies when `RFManager.RemoveListener` runs (`OnRfListenerRemoved`).
```csharp
private void OnRfListenerRemoved(Int32 frequency, IRFObject obj) {  }
```

#### `OnRfListenerRemoved`
Notifies when `RFManager.RemoveListener` runs (`OnRfListenerRemoved`).
```csharp
private void OnRfListenerRemoved(Int32 frequency, IRFObject obj) {  }
```

### Resource (29)

#### `OnCoalingTowerGather`
Notifies when `CoalingTower.EmptyTenPercent` runs (`OnCoalingTowerGather`).
```csharp
private void OnCoalingTowerGather() {  }
```

#### `OnCoalingTowerStart`
Intercepts/can cancel `CoalingTower.RPC_Unload` runs (`OnCoalingTowerStart`).
```csharp
private object? OnCoalingTowerStart(RPCMessage msg) { return null; }
```

#### `OnCollectiblePickedup`
Notifies when `CollectibleEntity.DoPickup` runs (`OnCollectiblePickedup`).
```csharp
private void OnCollectiblePickedup(BasePlayer reciever, Boolean eat) {  }
```

#### `OnCollectiblePickup`
Intercepts/can cancel `CollectibleEntity.DoPickup` runs (`OnCollectiblePickup`).
```csharp
private object? OnCollectiblePickup(BasePlayer reciever, Boolean eat) { return null; }
```

#### `OnDispenserBonus`
Intercepts/can cancel `ResourceDispenser.AssignFinishBonus` runs (`OnDispenserBonus`).
```csharp
private object? OnDispenserBonus(BasePlayer player, Single fraction, AttackEntity weapon) { return null; }
```

#### `OnDispenserBonusReceived`
Notifies when `ResourceDispenser.AssignFinishBonus` runs (`OnDispenserBonusReceived`).
```csharp
private void OnDispenserBonusReceived(BasePlayer player, Single fraction, AttackEntity weapon) {  }
```

#### `OnDispenserGather`
Intercepts/can cancel `ResourceDispenser.GiveResourceFromItem` runs (`OnDispenserGather`).
```csharp
private object? OnDispenserGather(BasePlayer entity, ItemAmount itemAmt, Single gatherDamage, Single destroyFraction, AttackEntity attackWeapon) { return null; }
```

#### `OnDispenserGathered`
Notifies when `ResourceDispenser.GiveResourceFromItem` runs (`OnDispenserGathered`).
```csharp
private void OnDispenserGathered(BasePlayer entity, ItemAmount itemAmt, Single gatherDamage, Single destroyFraction, AttackEntity attackWeapon) {  }
```

#### `OnExcavatorGather`
Intercepts/can cancel `ExcavatorArm.ProduceResources` runs (`OnExcavatorGather`).
```csharp
private object? OnExcavatorGather() { return null; }
```

#### `OnExcavatorMiningToggled`
Notifies when `ExcavatorArm.BeginMining` runs (`OnExcavatorMiningToggled`).
```csharp
private void OnExcavatorMiningToggled() {  }
```

#### `OnExcavatorMiningToggled`
Notifies when `ExcavatorArm.StopMining` runs (`OnExcavatorMiningToggled`).
```csharp
private void OnExcavatorMiningToggled() {  }
```

#### `OnExcavatorResourceSet`
Intercepts/can cancel `ExcavatorArm.RPC_SetResourceTarget` runs (`OnExcavatorResourceSet`).
```csharp
private object? OnExcavatorResourceSet(RPCMessage msg) { return null; }
```

#### `OnGrowableGather`
Intercepts/can cancel `GrowableEntity.PickFruit` runs (`OnGrowableGather`).
```csharp
private object? OnGrowableGather(BasePlayer player, Boolean eat) { return null; }
```

#### `OnGrowableGathered`
Notifies when `GrowableEntity.GiveFruit` runs (`OnGrowableGathered`).
```csharp
private void OnGrowableGathered(BasePlayer player, Int32 amount, Boolean applyCondition, Boolean eat) {  }
```

#### `OnGrowableStateChange`
Intercepts/can cancel `GrowableEntity.ChangeState` runs (`OnGrowableStateChange`).
```csharp
private object? OnGrowableStateChange(State state, Boolean resetAge, Boolean loading) { return null; }
```

#### `OnLootSpawn`
Intercepts/can cancel `LootContainer.SpawnLoot` runs (`OnLootSpawn`).
```csharp
private object? OnLootSpawn() { return null; }
```

#### `OnLootSpawn`
Intercepts/can cancel `LootFill.DelayFill` runs (`OnLootSpawn`).
```csharp
private object? OnLootSpawn() { return null; }
```

#### `OnQuarryConsumeFuel`
Intercepts/can cancel `MiningQuarry.FuelCheck` runs (`OnQuarryConsumeFuel`).
```csharp
private object? OnQuarryConsumeFuel() { return null; }
```

#### `OnQuarryGather`
Notifies when `MiningQuarry.ProcessResources` runs (`OnQuarryGather`).
```csharp
private void OnQuarryGather() {  }
```

#### `OnQuarryToggle`
Intercepts/can cancel `EngineSwitch.StartEngine` runs (`OnQuarryToggle`).
```csharp
private object? OnQuarryToggle(RPCMessage msg) { return null; }
```

#### `OnQuarryToggle`
Intercepts/can cancel `EngineSwitch.StopEngine` runs (`OnQuarryToggle`).
```csharp
private object? OnQuarryToggle(RPCMessage msg) { return null; }
```

#### `OnQuarryToggled`
Notifies when `EngineSwitch.StopEngine` runs (`OnQuarryToggled`).
```csharp
private void OnQuarryToggled(RPCMessage msg) {  }
```

#### `OnQuarryToggled`
Notifies when `EngineSwitch.StopEngine` runs (`OnQuarryToggled`).
```csharp
private void OnQuarryToggled(RPCMessage msg) {  }
```

#### `OnQuarryToggled`
Notifies when `EngineSwitch.StartEngine` runs (`OnQuarryToggled`).
```csharp
private void OnQuarryToggled(RPCMessage msg) {  }
```

#### `OnQuarryToggled`
Notifies when `EngineSwitch.StartEngine` runs (`OnQuarryToggled`).
```csharp
private void OnQuarryToggled(RPCMessage msg) {  }
```

#### `OnRandomItemAward`
Notifies when `RandomItemDispenser.TryAward` runs (`OnRandomItemAward`).
```csharp
private void OnRandomItemAward(RandomItemChance itemChance, BasePlayer forPlayer, Vector3 distributorPosition) {  }
```

#### `OnRemoveDying`
Intercepts/can cancel `GrowableEntity.RemoveDying` runs (`OnRemoveDying`).
```csharp
private object? OnRemoveDying(BasePlayer receiver) { return null; }
```

#### `OnResourceDepositCreated`
Notifies when `ResourceDepositManager.CreateFromPosition` runs (`OnResourceDepositCreated`).
```csharp
private void OnResourceDepositCreated(Vector3 pos) {  }
```

#### `OnSurveyGather`
Notifies when `SurveyCharge.Explode` runs (`OnSurveyGather`).
```csharp
private void OnSurveyGather() {  }
```

### Seasonal (9)

#### `CanBeAwardedAdventGift`
Notifies when `AdventCalendar.WasAwardedTodaysGift` runs (`CanBeAwardedAdventGift`).
```csharp
private void CanBeAwardedAdventGift(BasePlayer player) {  }
```

#### `OnAdventGiftAward`
Intercepts/can cancel `AdventCalendar.AwardGift` runs (`OnAdventGiftAward`).
```csharp
private object? OnAdventGiftAward(BasePlayer player) { return null; }
```

#### `OnAdventGiftAwarded`
Notifies when `AdventCalendar.AwardGift` runs (`OnAdventGiftAwarded`).
```csharp
private void OnAdventGiftAwarded(BasePlayer player) {  }
```

#### `OnEventCollectablePickup`
Intercepts/can cancel `CollectableEasterEgg.RPC_PickUp` runs (`OnEventCollectablePickup`).
```csharp
private object? OnEventCollectablePickup(RPCMessage msg) { return null; }
```

#### `OnHuntEventEnd`
Intercepts/can cancel `EggHuntEvent.Update` runs (`OnHuntEventEnd`).
```csharp
private object? OnHuntEventEnd() { return null; }
```

#### `OnHuntEventStart`
Intercepts/can cancel `EggHuntEvent.StartEvent` runs (`OnHuntEventStart`).
```csharp
private object? OnHuntEventStart() { return null; }
```

#### `OnXmasGiftsDistribute`
Notifies when `XMasRefill.DistributeGiftsForPlayer` runs (`OnXmasGiftsDistribute`).
```csharp
private void OnXmasGiftsDistribute(BasePlayer player) {  }
```

#### `OnXmasLootDistribute`
Intercepts/can cancel `XMasRefill.ServerInit` runs (`OnXmasLootDistribute`).
```csharp
private object? OnXmasLootDistribute() { return null; }
```

#### `OnXmasStockingFill`
Intercepts/can cancel `Stocking.SpawnLoot` runs (`OnXmasStockingFill`).
```csharp
private object? OnXmasStockingFill() { return null; }
```

### Server (25)

#### `InitLogging`
Notifies when `Bootstrap.StartupShared` runs (`InitLogging`).
```csharp
private void InitLogging() {  }
```

#### `IOnRconInitialize`
Intercepts/can cancel `Facepunch.RCon.Initialize` runs (`IOnRconInitialize`).
```csharp
private object? IOnRconInitialize() { return null; }
```

#### `IOnServerInitialized`
Notifies when `ServerMgr.OpenConnection` runs (`IOnServerInitialized`).
```csharp
private void IOnServerInitialized(Boolean useSteamServer) {  }
```

#### `IOnServerShutdown`
Notifies when `ServerMgr.Shutdown` runs (`IOnServerShutdown`).
```csharp
private void IOnServerShutdown() {  }
```

#### `OnBroadcastCommand`
Intercepts/can cancel `ConsoleNetwork.BroadcastToAllClients` runs (`OnBroadcastCommand`).
```csharp
private object? OnBroadcastCommand(String strCommand, Object[] args) { return null; }
```

#### `OnMessagePlayer`
Intercepts/can cancel `BasePlayer.ChatMessage` runs (`OnMessagePlayer`).
```csharp
private object? OnMessagePlayer(String msg) { return null; }
```

#### `OnNewSave`
Notifies when `SaveRestore.Load` runs (`OnNewSave`).
```csharp
private void OnNewSave(String strFilename, Boolean allowOutOfDateSaves) {  }
```

#### `OnPlayerActionBroadcast`
Intercepts/can cancel `ConVar.Chat.BroadcastPlayerAction` runs (`OnPlayerActionBroadcast`).
```csharp
private object? OnPlayerActionBroadcast(BasePlayer subject, String action) { return null; }
```

#### `OnPlayerActionBroadcast`
Intercepts/can cancel `ConVar.Chat.BroadcastPlayerAction` runs (`OnPlayerActionBroadcast`).
```csharp
private object? OnPlayerActionBroadcast(BasePlayer subjectA, String middle, BasePlayer subjectB, String suffix) { return null; }
```

#### `OnRconConnection`
Notifies when `Facepunch.RCon/RConListener.ProcessConnections` runs (`OnRconConnection`).
```csharp
private void OnRconConnection() {  }
```

#### `OnSaveLoad`
Intercepts/can cancel `SaveRestore.Load` runs (`OnSaveLoad`).
```csharp
private object? OnSaveLoad(String strFilename, Boolean allowOutOfDateSaves) { return null; }
```

#### `OnSendCommand`
Intercepts/can cancel `ConsoleNetwork.SendClientCommand` runs (`OnSendCommand`).
```csharp
private object? OnSendCommand(Connection cn, String strCommand, Object[] args) { return null; }
```

#### `OnSendCommand`
Intercepts/can cancel `ConsoleNetwork.SendClientCommand` runs (`OnSendCommand`).
```csharp
private object? OnSendCommand(Connection cn, String strCommand, Object[] args) { return null; }
```

#### `OnServerInformationUpdated`
Notifies when `ServerMgr.UpdateServerInformation` runs (`OnServerInformationUpdated`).
```csharp
private void OnServerInformationUpdated() {  }
```

#### `OnServerInitialize`
Notifies when `ServerMgr.Initialize` runs (`OnServerInitialize`).
```csharp
private void OnServerInitialize(Boolean loadSave, String saveFile, Boolean allowOutOfDateSaves, Boolean skipInitialSpawn) {  }
```

#### `OnServerMessage`
Intercepts/can cancel `ConVar.Chat.Broadcast` runs (`OnServerMessage`).
```csharp
private object? OnServerMessage(String message, String username, String color, UInt64 userid) { return null; }
```

#### `OnServerRestart`
Intercepts/can cancel `ServerMgr.RestartServer` runs (`OnServerRestart`).
```csharp
private object? OnServerRestart(String strNotice, Int32 iSeconds) { return null; }
```

#### `OnServerRestartInterrupt`
Intercepts/can cancel `ServerMgr.RestartServer` runs (`OnServerRestartInterrupt`).
```csharp
private object? OnServerRestartInterrupt(String strNotice, Int32 iSeconds) { return null; }
```

#### `OnServerSave`
Notifies when `SaveRestore.DoAutomatedSave` runs (`OnServerSave`).
```csharp
private void OnServerSave(Boolean AndWait) {  }
```

#### `OnServerUserRemove`
Notifies when `ServerUsers.Remove` runs (`OnServerUserRemove`).
```csharp
private void OnServerUserRemove(UInt64 uid) {  }
```

#### `OnServerUserSet`
Notifies when `ServerUsers.Set` runs (`OnServerUserSet`).
```csharp
private void OnServerUserSet(UInt64 uid, UserGroup group, String username, String notes, Int64 expiry) {  }
```

#### `OnShutdown`
Notifies when `ServerMgr.Shutdown` runs (`OnShutdown`).
```csharp
private void OnShutdown() {  }
```

#### `OnStartup`
Notifies when `ServerMgr.OpenConnection` runs (`OnStartup`).
```csharp
private void OnStartup(Boolean useSteamServer) {  }
```

#### `OnTick`
Notifies when `ServerMgr.Update` runs (`OnTick`).
```csharp
private void OnTick() {  }
```

#### `OnTick`
Notifies when `ServerMgr.DoTick` runs (`OnTick`).
```csharp
private void OnTick() {  }
```

### Shop (3)

#### `OnShopAcceptClick`
Intercepts/can cancel `ShopFront.AcceptClicked` runs (`OnShopAcceptClick`).
```csharp
private object? OnShopAcceptClick(RPCMessage msg) { return null; }
```

#### `OnShopCancelClick`
Intercepts/can cancel `ShopFront.CancelClicked` runs (`OnShopCancelClick`).
```csharp
private object? OnShopCancelClick(RPCMessage msg) { return null; }
```

#### `OnShopCompleteTrade`
Intercepts/can cancel `ShopFront.CompleteTrade` runs (`OnShopCompleteTrade`).
```csharp
private object? OnShopCompleteTrade() { return null; }
```

### Structure (42)

#### `CanAffordToPlace`
Intercepts/can cancel `Planner.CanAffordToPlace` runs (`CanAffordToPlace`).
```csharp
private object? CanAffordToPlace(Construction component) { return null; }
```

#### `CanAffordUpgrade`
Intercepts/can cancel `BuildingBlock.CanAffordUpgrade` runs (`CanAffordUpgrade`).
```csharp
private object? CanAffordUpgrade(Enum iGrade, UInt64 iSkin, BasePlayer player) { return null; }
```

#### `CanBuild`
Intercepts/can cancel `Planner.DoBuild` runs (`CanBuild`).
```csharp
private object? CanBuild(CreateBuilding msg) { return null; }
```

#### `CanChangeGrade`
Intercepts/can cancel `BuildingBlock.CanChangeToGrade` runs (`CanChangeGrade`).
```csharp
private object? CanChangeGrade(Enum iGrade, UInt64 iSkin, BasePlayer player) { return null; }
```

#### `CanDemolish`
Intercepts/can cancel `DecayEntity.CanDemolish` runs (`CanDemolish`).
```csharp
private object? CanDemolish(BasePlayer player) { return null; }
```

#### `IOnCupboardAuthorize`
Intercepts/can cancel `BuildingPrivlidge.AddAuthorize` runs (`IOnCupboardAuthorize`).
```csharp
private object? IOnCupboardAuthorize(RPCMessage rpc) { return null; }
```

#### `OnBuildingMerge`
Notifies when `ServerBuildingManager.Merge` runs (`OnBuildingMerge`).
```csharp
private void OnBuildingMerge(Building building1, Building building2) {  }
```

#### `OnBuildingSplit`
Notifies when `ServerBuildingManager.Split` runs (`OnBuildingSplit`).
```csharp
private void OnBuildingSplit(Building oldBuilding, DecayEntity removed, List`1 pieces) {  }
```

#### `OnCodeChanged`
Notifies when `CodeLock.RPC_ChangeCode` runs (`OnCodeChanged`).
```csharp
private void OnCodeChanged(RPCMessage rpc) {  }
```

#### `OnCodeEntered`
Intercepts/can cancel `CodeLock.UnlockWithCode` runs (`OnCodeEntered`).
```csharp
private object? OnCodeEntered(RPCMessage rpc) { return null; }
```

#### `OnConstructionPlace`
Notifies when `Planner.DoPlacement` runs (`OnConstructionPlace`).
```csharp
private void OnConstructionPlace(Target placement, Construction component) {  }
```

#### `OnCupboardAuthorize`
Intercepts/can cancel `ItemModDeployable.OnDeployed` runs (`OnCupboardAuthorize`).
```csharp
private object? OnCupboardAuthorize(BaseEntity ent, BasePlayer player) { return null; }
```

#### `OnCupboardAuthorize`
Notifies when `BuildingPrivlidge.AddAuthorize` runs (`OnCupboardAuthorize`).
```csharp
private void OnCupboardAuthorize(RPCMessage rpc) {  }
```

#### `OnCupboardClearList`
Intercepts/can cancel `BuildingPrivlidge.ClearList` runs (`OnCupboardClearList`).
```csharp
private object? OnCupboardClearList(RPCMessage rpc) { return null; }
```

#### `OnCupboardDeauthorize`
Intercepts/can cancel `BuildingPrivlidge.RemoveSelfAuthorize` runs (`OnCupboardDeauthorize`).
```csharp
private object? OnCupboardDeauthorize(RPCMessage rpc) { return null; }
```

#### `OnCupboardProtectionCalculated`
Notifies when `BuildingPrivlidge.GetProtectedMinutes` runs (`OnCupboardProtectionCalculated`).
```csharp
private void OnCupboardProtectionCalculated(Boolean force) {  }
```

#### `OnDoorClosed`
Notifies when `Door.RPC_CloseDoor` runs (`OnDoorClosed`).
```csharp
private void OnDoorClosed(RPCMessage rpc) {  }
```

#### `OnDoorKnocked`
Notifies when `Door.RPC_KnockDoor` runs (`OnDoorKnocked`).
```csharp
private void OnDoorKnocked(RPCMessage rpc) {  }
```

#### `OnDoorKnocked`
Notifies when `DoorKnocker.Knock` runs (`OnDoorKnocked`).
```csharp
private void OnDoorKnocked(BasePlayer player) {  }
```

#### `OnDoorOpened`
Notifies when `Door.RPC_OpenDoor` runs (`OnDoorOpened`).
```csharp
private void OnDoorOpened(RPCMessage rpc) {  }
```

#### `OnEntityBuilt`
Notifies when `Planner.DoBuild` runs (`OnEntityBuilt`).
```csharp
private void OnEntityBuilt(Target target, Construction component) {  }
```

#### `OnHammerHit`
Intercepts/can cancel `Hammer.DoAttackShared` runs (`OnHammerHit`).
```csharp
private object? OnHammerHit(HitInfo info) { return null; }
```

#### `OnLockerSwap`
Intercepts/can cancel `Locker.RPC_Equip` runs (`OnLockerSwap`).
```csharp
private object? OnLockerSwap(RPCMessage msg) { return null; }
```

#### `OnPlayerPveDamage`
Intercepts/can cancel `BuildingBlock.Hurt` runs (`OnPlayerPveDamage`).
```csharp
private object? OnPlayerPveDamage(HitInfo info) { return null; }
```

#### `OnPoweredLightsPointAdd`
Intercepts/can cancel `StringLights.SERVER_AddPoint` runs (`OnPoweredLightsPointAdd`).
```csharp
private object? OnPoweredLightsPointAdd(RPCMessage msg) { return null; }
```

#### `OnPvePlayerDamage`
Intercepts/can cancel `BuildingBlock.Hurt` runs (`OnPvePlayerDamage`).
```csharp
private object? OnPvePlayerDamage(HitInfo info) { return null; }
```

#### `OnRemoveWallpaper`
Intercepts/can cancel `BuildingBlock.RemoveWallpaper` runs (`OnRemoveWallpaper`).
```csharp
private object? OnRemoveWallpaper() { return null; }
```

#### `OnSetWallpaper`
Intercepts/can cancel `BuildingBlock.SetWallpaper` runs (`OnSetWallpaper`).
```csharp
private object? OnSetWallpaper(System.UInt64) { return null; }
```

#### `OnSignContentCopied`
Notifies when `SignContent.CopyInfoToSign` runs (`OnSignContentCopied`).
```csharp
private void OnSignContentCopied(ISignage s, IUGCBrowserEntity b) {  }
```

#### `OnSignLocked`
Notifies when `Signage.LockSign` runs (`OnSignLocked`).
```csharp
private void OnSignLocked(RPCMessage msg) {  }
```

#### `OnSignLocked`
Notifies when `PhotoFrame.LockSign` runs (`OnSignLocked`).
```csharp
private void OnSignLocked(RPCMessage msg) {  }
```

#### `OnSignUpdated`
Notifies when `Signage.UpdateSign` runs (`OnSignUpdated`).
```csharp
private void OnSignUpdated(RPCMessage msg) {  }
```

#### `OnSignUpdated`
Notifies when `PhotoFrame.UpdateSign` runs (`OnSignUpdated`).
```csharp
private void OnSignUpdated(RPCMessage msg) {  }
```

#### `OnSignUpdated`
Notifies when `CarvablePumpkin.UpdateSign` runs (`OnSignUpdated`).
```csharp
private void OnSignUpdated(RPCMessage msg) {  }
```

#### `OnStructureDemolish`
Intercepts/can cancel `DecayEntity.DoImmediateDemolish` runs (`OnStructureDemolish`).
```csharp
private object? OnStructureDemolish(RPCMessage msg) { return null; }
```

#### `OnStructureDemolish`
Intercepts/can cancel `DecayEntity.DoDemolish` runs (`OnStructureDemolish`).
```csharp
private object? OnStructureDemolish(RPCMessage msg) { return null; }
```

#### `OnStructureRepair`
Intercepts/can cancel `BaseCombatEntity.DoRepair` runs (`OnStructureRepair`).
```csharp
private object? OnStructureRepair(BasePlayer player) { return null; }
```

#### `OnStructureRotate`
Intercepts/can cancel `BuildingBlock.DoRotation` runs (`OnStructureRotate`).
```csharp
private object? OnStructureRotate(RPCMessage msg) { return null; }
```

#### `OnStructureUpgrade`
Intercepts/can cancel `BuildingBlock.TryUpgradeToGrade` runs (`OnStructureUpgrade`).
```csharp
private object? OnStructureUpgrade(ConstructionGrade g, BasePlayer player, Boolean requireOwnedSkin) { return null; }
```

#### `OnStructureUpgraded`
Notifies when `BuildingBlock.TryUpgradeToGrade` runs (`OnStructureUpgraded`).
```csharp
private void OnStructureUpgraded(ConstructionGrade g, BasePlayer player, Boolean requireOwnedSkin) {  }
```

#### `OnWallpaperRemove`
Intercepts/can cancel `BuildingBlock.RemoveWallpaper` runs (`OnWallpaperRemove`).
```csharp
private object? OnWallpaperRemove(Int32 side) { return null; }
```

#### `OnWallpaperSet`
Intercepts/can cancel `BuildingBlock.SetWallpaper` runs (`OnWallpaperSet`).
```csharp
private object? OnWallpaperSet(UInt64 id, Int32 side, Single rotation) { return null; }
```

### Team (13)

#### `OnTeamAcceptInvite`
Intercepts/can cancel `RelationshipManager.acceptinvite` runs (`OnTeamAcceptInvite`).
```csharp
private object? OnTeamAcceptInvite(Arg arg) { return null; }
```

#### `OnTeamCreate`
Intercepts/can cancel `RelationshipManager.TryCreateTeam` runs (`OnTeamCreate`).
```csharp
private object? OnTeamCreate(RPCMessage rpc) { return null; }
```

#### `OnTeamCreated`
Notifies when `RelationshipManager.TryCreateTeam` runs (`OnTeamCreated`).
```csharp
private void OnTeamCreated(RPCMessage rpc) {  }
```

#### `OnTeamDisband`
Intercepts/can cancel `RelationshipManager.DisbandTeam` runs (`OnTeamDisband`).
```csharp
private object? OnTeamDisband(PlayerTeam teamToDisband) { return null; }
```

#### `OnTeamDisbanded`
Notifies when `RelationshipManager.DisbandTeam` runs (`OnTeamDisbanded`).
```csharp
private void OnTeamDisbanded(PlayerTeam teamToDisband) {  }
```

#### `OnTeamKick`
Intercepts/can cancel `RelationshipManager.kickmember` runs (`OnTeamKick`).
```csharp
private object? OnTeamKick(Arg arg) { return null; }
```

#### `OnTeamLeave`
Intercepts/can cancel `RelationshipManager.leaveteam` runs (`OnTeamLeave`).
```csharp
private object? OnTeamLeave(Arg arg) { return null; }
```

#### `OnTeamMemberInvite`
Intercepts/can cancel `RelationshipManager.sendofflineinvite` runs (`OnTeamMemberInvite`).
```csharp
private object? OnTeamMemberInvite(Arg arg) { return null; }
```

#### `OnTeamMemberInvite`
Notifies when `RelationshipManager.sendinvite` runs (`OnTeamMemberInvite`).
```csharp
private void OnTeamMemberInvite(Arg arg) {  }
```

#### `OnTeamMemberPromote`
Intercepts/can cancel `RelationshipManager/PlayerTeam.SetTeamLeader` runs (`OnTeamMemberPromote`).
```csharp
private object? OnTeamMemberPromote(System.UInt64) { return null; }
```

#### `OnTeamRejectInvite`
Intercepts/can cancel `RelationshipManager.rejectinvite` runs (`OnTeamRejectInvite`).
```csharp
private object? OnTeamRejectInvite(Arg arg) { return null; }
```

#### `OnTeamUpdate`
Intercepts/can cancel `BasePlayer.UpdateTeam` runs (`OnTeamUpdate`).
```csharp
private object? OnTeamUpdate(UInt64 newTeam) { return null; }
```

#### `OnTeamUpdated`
Intercepts/can cancel `BasePlayer.TeamUpdate` runs (`OnTeamUpdated`).
```csharp
private object? OnTeamUpdated(Boolean fullTeamUpdate) { return null; }
```

### TechTree (2)

#### `OnTechTreeNodeUnlock`
Intercepts/can cancel `Workbench.RPC_TechTreeUnlock` runs (`OnTechTreeNodeUnlock`).
```csharp
private object? OnTechTreeNodeUnlock(RPCMessage msg) { return null; }
```

#### `OnTechTreeNodeUnlocked`
Notifies when `Workbench.RPC_TechTreeUnlock` runs (`OnTechTreeNodeUnlocked`).
```csharp
private void OnTechTreeNodeUnlocked(RPCMessage msg) {  }
```

### Traps (7)

#### `OnTrapArm`
Intercepts/can cancel `BearTrap.RPC_Arm` runs (`OnTrapArm`).
```csharp
private object? OnTrapArm(RPCMessage rpc) { return null; }
```

#### `OnTrapDisarm`
Intercepts/can cancel `Landmine.RPC_Disarm` runs (`OnTrapDisarm`).
```csharp
private object? OnTrapDisarm(RPCMessage rpc) { return null; }
```

#### `OnTrapSnapped`
Notifies when `BaseTrapTrigger.OnObjectAdded` runs (`OnTrapSnapped`).
```csharp
private void OnTrapSnapped(GameObject obj, Collider col) {  }
```

#### `OnTrapTrigger`
Intercepts/can cancel `BearTrap.ObjectEntered` runs (`OnTrapTrigger`).
```csharp
private object? OnTrapTrigger(GameObject obj) { return null; }
```

#### `OnTrapTrigger`
Intercepts/can cancel `Landmine.ObjectEntered` runs (`OnTrapTrigger`).
```csharp
private object? OnTrapTrigger(GameObject obj) { return null; }
```

#### `OnWildlifeTrap`
Intercepts/can cancel `WildlifeTrap.TrapWildlife` runs (`OnWildlifeTrap`).
```csharp
private object? OnWildlifeTrap(TrappableWildlife trapped) { return null; }
```

#### `OnWildlifeTrap`
Intercepts/can cancel `SurvivalFishTrap.TrapThink` runs (`OnWildlifeTrap`).
```csharp
private object? OnWildlifeTrap() { return null; }
```

### Turret (18)

#### `OnInterferenceUpdate`
Intercepts/can cancel `AutoTurret.RecalculateInterference` runs (`OnInterferenceUpdate`).
```csharp
private object? OnInterferenceUpdate() { return null; }
```

#### `OnNearbyTurretsScan`
Notifies when `AutoTurret.AddNearbyTurrets` runs (`OnNearbyTurretsScan`).
```csharp
private void OnNearbyTurretsScan() {  }
```

#### `OnTurretAssign`
Intercepts/can cancel `AutoTurret.AssignToFriend` runs (`OnTurretAssign`).
```csharp
private object? OnTurretAssign(RPCMessage msg) { return null; }
```

#### `OnTurretAssigned`
Notifies when `AutoTurret.AssignToFriend` runs (`OnTurretAssigned`).
```csharp
private void OnTurretAssigned(RPCMessage msg) {  }
```

#### `OnTurretAuthorize`
Intercepts/can cancel `AutoTurret.AddSelfAuthorize` runs (`OnTurretAuthorize`).
```csharp
private object? OnTurretAuthorize(RPCMessage rpc) { return null; }
```

#### `OnTurretCheckHostile`
Intercepts/can cancel `AutoTurret.IsEntityHostile` runs (`OnTurretCheckHostile`).
```csharp
private object? OnTurretCheckHostile(BaseCombatEntity ent) { return null; }
```

#### `OnTurretCheckHostile`
Intercepts/can cancel `NPCAutoTurret.IsEntityHostile` runs (`OnTurretCheckHostile`).
```csharp
private object? OnTurretCheckHostile(BaseCombatEntity ent) { return null; }
```

#### `OnTurretClearList`
Intercepts/can cancel `AutoTurret.ClearList` runs (`OnTurretClearList`).
```csharp
private object? OnTurretClearList(RPCMessage rpc) { return null; }
```

#### `OnTurretDeauthorize`
Intercepts/can cancel `AutoTurret.RemoveSelfAuthorize` runs (`OnTurretDeauthorize`).
```csharp
private object? OnTurretDeauthorize(RPCMessage rpc) { return null; }
```

#### `OnTurretIdentifierSet`
Intercepts/can cancel `AutoTurret.SetID` runs (`OnTurretIdentifierSet`).
```csharp
private object? OnTurretIdentifierSet(BasePlayer player, String oldID, String newID, Boolean bypassChecks) { return null; }
```

#### `OnTurretModeToggle`
Intercepts/can cancel `AutoTurret.SERVER_Peacekeeper` runs (`OnTurretModeToggle`).
```csharp
private object? OnTurretModeToggle(RPCMessage rpc) { return null; }
```

#### `OnTurretModeToggle`
Intercepts/can cancel `AutoTurret.SERVER_AttackAll` runs (`OnTurretModeToggle`).
```csharp
private object? OnTurretModeToggle(RPCMessage rpc) { return null; }
```

#### `OnTurretRotate`
Intercepts/can cancel `AutoTurret.FlipAim` runs (`OnTurretRotate`).
```csharp
private object? OnTurretRotate(RPCMessage rpc) { return null; }
```

#### `OnTurretShouldTarget`
Intercepts/can cancel `AutoTurret.ShouldTarget` runs (`OnTurretShouldTarget`).
```csharp
private object? OnTurretShouldTarget(BaseCombatEntity targ) { return null; }
```

#### `OnTurretShutdown`
Intercepts/can cancel `AutoTurret.InitiateShutdown` runs (`OnTurretShutdown`).
```csharp
private object? OnTurretShutdown() { return null; }
```

#### `OnTurretStartup`
Intercepts/can cancel `AutoTurret.InitiateStartup` runs (`OnTurretStartup`).
```csharp
private object? OnTurretStartup() { return null; }
```

#### `OnTurretTarget`
Intercepts/can cancel `AutoTurret.SetTarget` runs (`OnTurretTarget`).
```csharp
private object? OnTurretTarget(BaseCombatEntity targ) { return null; }
```

#### `OnTurretToggle`
Intercepts/can cancel `AutoTurret.SetIsOnline` runs (`OnTurretToggle`).
```csharp
private object? OnTurretToggle(Boolean online) { return null; }
```

### Vehicle (98)

#### `CanBradleyApcTarget`
Intercepts/can cancel `BradleyAPC.VisibilityTest` runs (`CanBradleyApcTarget`).
```csharp
private object? CanBradleyApcTarget(BaseEntity ent) { return null; }
```

#### `CanDestroyLock`
Intercepts/can cancel `ModularCar.PlayerCanDestroyLock` runs (`CanDestroyLock`).
```csharp
private object? CanDestroyLock(BasePlayer player, BaseVehicleModule viaModule) { return null; }
```

#### `CanHelicopterDropCrate`
Intercepts/can cancel `CH47HelicopterAIController.CanDropCrate` runs (`CanHelicopterDropCrate`).
```csharp
private object? CanHelicopterDropCrate() { return null; }
```

#### `CanHelicopterStrafe`
Intercepts/can cancel `PatrolHelicopterAI.CanStrafe` runs (`CanHelicopterStrafe`).
```csharp
private object? CanHelicopterStrafe() { return null; }
```

#### `CanHelicopterStrafeTarget`
Intercepts/can cancel `PatrolHelicopterAI.ValidRocketTarget` runs (`CanHelicopterStrafeTarget`).
```csharp
private object? CanHelicopterStrafeTarget(BasePlayer ply) { return null; }
```

#### `CanHelicopterTarget`
Intercepts/can cancel `PatrolHelicopterAI.PlayerVisible` runs (`CanHelicopterTarget`).
```csharp
private object? CanHelicopterTarget(BasePlayer ply) { return null; }
```

#### `CanHelicopterUseNapalm`
Intercepts/can cancel `PatrolHelicopterAI.CanUseNapalm` runs (`CanHelicopterUseNapalm`).
```csharp
private object? CanHelicopterUseNapalm() { return null; }
```

#### `CanLock`
Intercepts/can cancel `ModularCarCodeLock.HasLockPermission` runs (`CanLock`).
```csharp
private object? CanLock(UInt64 steamId) { return null; }
```

#### `CanTrainCarCouple`
Intercepts/can cancel `TrainCoupling.TryCouple` runs (`CanTrainCarCouple`).
```csharp
private object? CanTrainCarCouple(TrainCoupling theirCoupling, Boolean reflect) { return null; }
```

#### `CanUseHelicopter`
Intercepts/can cancel `CH47HelicopterAIController.AttemptMount` runs (`CanUseHelicopter`).
```csharp
private object? CanUseHelicopter(BasePlayer player, Boolean doMountChecks) { return null; }
```

#### `OnBaseSubmarineAntiHackVelocity`
Notifies when `BaseSubmarine.AntiHackVelocity` runs (`OnBaseSubmarineAntiHackVelocity`).
```csharp
private void OnBaseSubmarineAntiHackVelocity() {  }
```

#### `OnBaseSubmarineDoServerDestroy`
Notifies when `BaseSubmarine.DoServerDestroy` runs (`OnBaseSubmarineDoServerDestroy`).
```csharp
private void OnBaseSubmarineDoServerDestroy() {  }
```

#### `OnBaseSubmarineOnChildAdded`
Notifies when `BaseSubmarine.OnChildAdded` runs (`OnBaseSubmarineOnChildAdded`).
```csharp
private void OnBaseSubmarineOnChildAdded(BaseEntity child) {  }
```

#### `OnBaseSubmarineOnCollisionEnter`
Notifies when `BaseSubmarine.OnCollisionEnter` runs (`OnBaseSubmarineOnCollisionEnter`).
```csharp
private void OnBaseSubmarineOnCollisionEnter(Collision collision) {  }
```

#### `OnBaseSubmarineServerFlagsChanged`
Notifies when `BaseSubmarine.ServerFlagsChanged` runs (`OnBaseSubmarineServerFlagsChanged`).
```csharp
private void OnBaseSubmarineServerFlagsChanged(Flags old, Flags next) {  }
```

#### `OnBoatPathGenerate`
Intercepts/can cancel `BaseBoat.GenerateOceanPatrolPath` runs (`OnBoatPathGenerate`).
```csharp
private object? OnBoatPathGenerate(Single minDistanceFromShore, Single minWaterDepth) { return null; }
```

#### `OnBradleyApcHunt`
Intercepts/can cancel `BradleyAPC.UpdateMovement_Hunt` runs (`OnBradleyApcHunt`).
```csharp
private object? OnBradleyApcHunt() { return null; }
```

#### `OnBradleyApcInitialize`
Intercepts/can cancel `BradleyAPC.Initialize` runs (`OnBradleyApcInitialize`).
```csharp
private object? OnBradleyApcInitialize() { return null; }
```

#### `OnBradleyApcPatrol`
Intercepts/can cancel `BradleyAPC.UpdateMovement_Patrol` runs (`OnBradleyApcPatrol`).
```csharp
private object? OnBradleyApcPatrol() { return null; }
```

#### `OnBradleyApcThink`
Intercepts/can cancel `BradleyAPC.DoSimpleAI` runs (`OnBradleyApcThink`).
```csharp
private object? OnBradleyApcThink() { return null; }
```

#### `OnCatapultFire`
Intercepts/can cancel `Catapult.Fire` runs (`OnCatapultFire`).
```csharp
private object? OnCatapultFire(BasePlayer shooter, Single force) { return null; }
```

#### `OnCodeChange`
Intercepts/can cancel `ModularCarGarage.RPC_RequestNewCode` runs (`OnCodeChange`).
```csharp
private object? OnCodeChange(RPCMessage msg) { return null; }
```

#### `OnCupboardAuthorize`
Intercepts/can cancel `VehiclePrivilege.AddSelfAuthorize` runs (`OnCupboardAuthorize`).
```csharp
private object? OnCupboardAuthorize(RPCMessage rpc) { return null; }
```

#### `OnCupboardClearList`
Intercepts/can cancel `VehiclePrivilege.ClearList` runs (`OnCupboardClearList`).
```csharp
private object? OnCupboardClearList(RPCMessage rpc) { return null; }
```

#### `OnCupboardDeauthorize`
Intercepts/can cancel `VehiclePrivilege.RemoveSelfAuthorize` runs (`OnCupboardDeauthorize`).
```csharp
private object? OnCupboardDeauthorize(RPCMessage rpc) { return null; }
```

#### `OnEngineLoadoutRefresh`
Intercepts/can cancel `Rust.Modular.EngineStorage.RefreshLoadoutData` runs (`OnEngineLoadoutRefresh`).
```csharp
private object? OnEngineLoadoutRefresh() { return null; }
```

#### `OnEngineStart`
Notifies when `MotorRowboat.EngineToggle` runs (`OnEngineStart`).
```csharp
private void OnEngineStart(Boolean wantsOn) {  }
```

#### `OnEngineStart`
Notifies when `VehicleEngineController`1.TryStartEngine` runs (`OnEngineStart`).
```csharp
private void OnEngineStart(BasePlayer player) {  }
```

#### `OnEngineStarted`
Notifies when `VehicleEngineController`1.TryStartEngine` runs (`OnEngineStarted`).
```csharp
private void OnEngineStarted(BasePlayer player) {  }
```

#### `OnEngineStarted`
Notifies when `MotorRowboat.EngineToggle` runs (`OnEngineStarted`).
```csharp
private void OnEngineStarted(Boolean wantsOn) {  }
```

#### `OnEngineStartFinished`
Notifies when `VehicleEngineController`1.FinishStartingEngine` runs (`OnEngineStartFinished`).
```csharp
private void OnEngineStartFinished() {  }
```

#### `OnEngineStatsRefresh`
Intercepts/can cancel `VehicleModuleEngine.RefreshPerformanceStats` runs (`OnEngineStatsRefresh`).
```csharp
private object? OnEngineStatsRefresh(EngineStorage engineStorage) { return null; }
```

#### `OnEngineStatsRefreshed`
Notifies when `VehicleModuleEngine.RefreshPerformanceStats` runs (`OnEngineStatsRefreshed`).
```csharp
private void OnEngineStatsRefreshed(EngineStorage engineStorage) {  }
```

#### `OnEngineStop`
Notifies when `VehicleEngineController`1.StopEngine` runs (`OnEngineStop`).
```csharp
private void OnEngineStop() {  }
```

#### `OnEngineStopped`
Notifies when `VehicleEngineController`1.StopEngine` runs (`OnEngineStopped`).
```csharp
private void OnEngineStopped() {  }
```

#### `OnHelicopterAttack`
Intercepts/can cancel `CH47HelicopterAIController.OnAttacked` runs (`OnHelicopterAttack`).
```csharp
private object? OnHelicopterAttack(HitInfo info) { return null; }
```

#### `OnHelicopterDropCrate`
Notifies when `CH47HelicopterAIController.DropCrate` runs (`OnHelicopterDropCrate`).
```csharp
private void OnHelicopterDropCrate() {  }
```

#### `OnHelicopterDropDoorOpen`
Intercepts/can cancel `CH47HelicopterAIController.SetDropDoorOpen` runs (`OnHelicopterDropDoorOpen`).
```csharp
private object? OnHelicopterDropDoorOpen(Boolean open) { return null; }
```

#### `OnHelicopterOutOfCrates`
Intercepts/can cancel `CH47HelicopterAIController.OutOfCrates` runs (`OnHelicopterOutOfCrates`).
```csharp
private object? OnHelicopterOutOfCrates() { return null; }
```

#### `OnHelicopterRetire`
Intercepts/can cancel `PatrolHelicopterAI.Retire` runs (`OnHelicopterRetire`).
```csharp
private object? OnHelicopterRetire() { return null; }
```

#### `OnHelicopterStrafeEnter`
Intercepts/can cancel `PatrolHelicopterAI.StartStrafe` runs (`OnHelicopterStrafeEnter`).
```csharp
private object? OnHelicopterStrafeEnter(BasePlayer strafeTarget, Boolean shouldUseNapalm) { return null; }
```

#### `OnHelicopterTarget`
Intercepts/can cancel `HelicopterTurret.SetTarget` runs (`OnHelicopterTarget`).
```csharp
private object? OnHelicopterTarget(BaseCombatEntity newTarget) { return null; }
```

#### `OnHotAirBalloonCanModifyEquipment`
Notifies when `HotAirBalloon.CanModifyEquipment` runs (`OnHotAirBalloonCanModifyEquipment`).
```csharp
private void OnHotAirBalloonCanModifyEquipment() {  }
```

#### `OnHotAirBalloonDelayNextUpgrade`
Notifies when `HotAirBalloon.DelayNextUpgrade` runs (`OnHotAirBalloonDelayNextUpgrade`).
```csharp
private void OnHotAirBalloonDelayNextUpgrade(Single delay) {  }
```

#### `OnHotAirBalloonGetEquipmentCount`
Notifies when `HotAirBalloon.GetEquipmentCount` runs (`OnHotAirBalloonGetEquipmentCount`).
```csharp
private void OnHotAirBalloonGetEquipmentCount(ItemModHABEquipment item) {  }
```

#### `OnHotAirBalloonInitShared`
Notifies when `HotAirBalloon.InitShared` runs (`OnHotAirBalloonInitShared`).
```csharp
private void OnHotAirBalloonInitShared() {  }
```

#### `OnHotAirBalloonRemoveItemsOfType`
Notifies when `HotAirBalloon.RemoveItemsOfType` runs (`OnHotAirBalloonRemoveItemsOfType`).
```csharp
private void OnHotAirBalloonRemoveItemsOfType(ItemModHABEquipment item) {  }
```

#### `OnLockRemove`
Intercepts/can cancel `ModularCarGarage.RPC_RequestRemoveLock` runs (`OnLockRemove`).
```csharp
private object? OnLockRemove(RPCMessage msg) { return null; }
```

#### `OnMlrsFire`
Intercepts/can cancel `MLRS.Fire` runs (`OnMlrsFire`).
```csharp
private object? OnMlrsFire(BasePlayer owner) { return null; }
```

#### `OnMlrsFired`
Notifies when `MLRS.Fire` runs (`OnMlrsFired`).
```csharp
private void OnMlrsFired(BasePlayer owner) {  }
```

#### `OnMlrsFiringEnded`
Notifies when `MLRS.EndFiring` runs (`OnMlrsFiringEnded`).
```csharp
private void OnMlrsFiringEnded() {  }
```

#### `OnMlrsRocketFired`
Notifies when `MLRS.FireNextRocket` runs (`OnMlrsRocketFired`).
```csharp
private void OnMlrsRocketFired() {  }
```

#### `OnMlrsTarget`
Intercepts/can cancel `MLRS.SetUserTargetHitPos` runs (`OnMlrsTarget`).
```csharp
private object? OnMlrsTarget(Vector3 worldPos) { return null; }
```

#### `OnMlrsTargetSet`
Notifies when `MLRS.SetUserTargetHitPos` runs (`OnMlrsTargetSet`).
```csharp
private void OnMlrsTargetSet(Vector3 worldPos) {  }
```

#### `OnModularCarDoServerDestroy`
Notifies when `ModularCar.DoServerDestroy` runs (`OnModularCarDoServerDestroy`).
```csharp
private void OnModularCarDoServerDestroy() {  }
```

#### `OnModularCarGetHandbrakeInput`
Notifies when `ModularCar.GetHandbrakeInput` runs (`OnModularCarGetHandbrakeInput`).
```csharp
private void OnModularCarGetHandbrakeInput() {  }
```

#### `OnModularCarGetSteerInput`
Notifies when `ModularCar.GetSteerInput` runs (`OnModularCarGetSteerInput`).
```csharp
private void OnModularCarGetSteerInput() {  }
```

#### `OnModularCarGetSteerMaxMult`
Notifies when `ModularCar.GetSteerMaxMult` runs (`OnModularCarGetSteerMaxMult`).
```csharp
private void OnModularCarGetSteerMaxMult(Single speed) {  }
```

#### `OnModularCarGetSteerSpeedMod`
Notifies when `ModularCar.GetSteerSpeedMod` runs (`OnModularCarGetSteerSpeedMod`).
```csharp
private void OnModularCarGetSteerSpeedMod(Single speed) {  }
```

#### `OnMotorRowboatDoServerDestroy`
Notifies when `MotorRowboat.DoServerDestroy` runs (`OnMotorRowboatDoServerDestroy`).
```csharp
private void OnMotorRowboatDoServerDestroy() {  }
```

#### `OnMotorRowboatGetFuelSystem`
Notifies when `MotorRowboat.GetFuelSystem` runs (`OnMotorRowboatGetFuelSystem`).
```csharp
private void OnMotorRowboatGetFuelSystem() {  }
```

#### `OnMotorRowboatInitShared`
Notifies when `MotorRowboat.InitShared` runs (`OnMotorRowboatInitShared`).
```csharp
private void OnMotorRowboatInitShared() {  }
```

#### `OnMotorRowboatOnChildAdded`
Notifies when `MotorRowboat.OnChildAdded` runs (`OnMotorRowboatOnChildAdded`).
```csharp
private void OnMotorRowboatOnChildAdded(BaseEntity child) {  }
```

#### `OnMotorRowboatStartingFuelUnits`
Notifies when `MotorRowboat.StartingFuelUnits` runs (`OnMotorRowboatStartingFuelUnits`).
```csharp
private void OnMotorRowboatStartingFuelUnits() {  }
```

#### `OnRHIBDriverInput`
Notifies when `RHIB.DriverInput` runs (`OnRHIBDriverInput`).
```csharp
private void OnRHIBDriverInput(InputState inputState, BasePlayer player) {  }
```

#### `OnRHIBEngineOn`
Notifies when `RHIB.EngineOn` runs (`OnRHIBEngineOn`).
```csharp
private void OnRHIBEngineOn() {  }
```

#### `OnRHIBLightToggle`
Notifies when `RHIB.LightToggle` runs (`OnRHIBLightToggle`).
```csharp
private void OnRHIBLightToggle(BasePlayer player) {  }
```

#### `OnRHIBServer_Release`
Notifies when `RHIB.Server_Release` runs (`OnRHIBServer_Release`).
```csharp
private void OnRHIBServer_Release(RPCMessage msg) {  }
```

#### `OnRHIBVehicleFixedUpdate`
Notifies when `RHIB.VehicleFixedUpdate` runs (`OnRHIBVehicleFixedUpdate`).
```csharp
private void OnRHIBVehicleFixedUpdate() {  }
```

#### `OnScrapTransportHelicopterDelayedNetworking`
Notifies when `ScrapTransportHelicopter.DelayedNetworking` runs (`OnScrapTransportHelicopterDelayedNetworking`).
```csharp
private void OnScrapTransportHelicopterDelayedNetworking() {  }
```

#### `OnScrapTransportHelicopterGetDamageMultiplier`
Notifies when `ScrapTransportHelicopter.GetDamageMultiplier` runs (`OnScrapTransportHelicopterGetDamageMultiplier`).
```csharp
private void OnScrapTransportHelicopterGetDamageMultiplier(BaseEntity ent) {  }
```

#### `OnScrapTransportHelicopterOnFlagsChanged`
Notifies when `ScrapTransportHelicopter.OnFlagsChanged` runs (`OnScrapTransportHelicopterOnFlagsChanged`).
```csharp
private void OnScrapTransportHelicopterOnFlagsChanged(Flags old, Flags next) {  }
```

#### `OnScrapTransportHelicopterOnHealthChanged`
Notifies when `ScrapTransportHelicopter.OnHealthChanged` runs (`OnScrapTransportHelicopterOnHealthChanged`).
```csharp
private void OnScrapTransportHelicopterOnHealthChanged(Single oldvalue, Single newvalue) {  }
```

#### `OnScrapTransportHelicopterOnHurtTriggerOccupant`
Notifies when `ScrapTransportHelicopter.OnHurtTriggerOccupant` runs (`OnScrapTransportHelicopterOnHurtTriggerOccupant`).
```csharp
private void OnScrapTransportHelicopterOnHurtTriggerOccupant(BaseEntity hurtEntity, DamageType damageType, Single damageTotal) {  }
```

#### `OnTrainCarUncouple`
Intercepts/can cancel `TrainCar.RPC_WantsUncouple` runs (`OnTrainCarUncouple`).
```csharp
private object? OnTrainCarUncouple(RPCMessage msg) { return null; }
```

#### `OnTrainEngineGetFuelSystem`
Notifies when `TrainEngine.GetFuelSystem` runs (`OnTrainEngineGetFuelSystem`).
```csharp
private void OnTrainEngineGetFuelSystem() {  }
```

#### `OnTrainEngineLightToggle`
Notifies when `TrainEngine.LightToggle` runs (`OnTrainEngineLightToggle`).
```csharp
private void OnTrainEngineLightToggle(BasePlayer player) {  }
```

#### `OnTrainEngineOnAttacked`
Notifies when `TrainEngine.OnAttacked` runs (`OnTrainEngineOnAttacked`).
```csharp
private void OnTrainEngineOnAttacked(HitInfo info) {  }
```

#### `OnTrainEngineOnChildAdded`
Notifies when `TrainEngine.OnChildAdded` runs (`OnTrainEngineOnChildAdded`).
```csharp
private void OnTrainEngineOnChildAdded(BaseEntity child) {  }
```

#### `OnTrainEngineVehicleFixedUpdate`
Notifies when `TrainEngine.VehicleFixedUpdate` runs (`OnTrainEngineVehicleFixedUpdate`).
```csharp
private void OnTrainEngineVehicleFixedUpdate() {  }
```

#### `OnTugboatAntiHackVelocity`
Notifies when `Tugboat.AntiHackVelocity` runs (`OnTugboatAntiHackVelocity`).
```csharp
private void OnTugboatAntiHackVelocity() {  }
```

#### `OnTugboatBoatDecay`
Notifies when `Tugboat.BoatDecay` runs (`OnTugboatBoatDecay`).
```csharp
private void OnTugboatBoatDecay() {  }
```

#### `OnTugboatLightToggle`
Notifies when `Tugboat.LightToggle` runs (`OnTugboatLightToggle`).
```csharp
private void OnTugboatLightToggle(BasePlayer player) {  }
```

#### `OnTugboatStartingFuelUnits`
Notifies when `Tugboat.StartingFuelUnits` runs (`OnTugboatStartingFuelUnits`).
```csharp
private void OnTugboatStartingFuelUnits() {  }
```

#### `OnTugboatVehicleFixedUpdate`
Notifies when `Tugboat.VehicleFixedUpdate` runs (`OnTugboatVehicleFixedUpdate`).
```csharp
private void OnTugboatVehicleFixedUpdate() {  }
```

#### `OnVehicleHornPressed`
Notifies when `VehicleModuleSeating.PlayerServerInput` runs (`OnVehicleHornPressed`).
```csharp
private void OnVehicleHornPressed(InputState inputState, BasePlayer player) {  }
```

#### `OnVehicleLockableCheck`
Intercepts/can cancel `ModularCarCodeLock.CanHaveALock` runs (`OnVehicleLockableCheck`).
```csharp
private object? OnVehicleLockableCheck() { return null; }
```

#### `OnVehicleLockRequest`
Intercepts/can cancel `ModularCarGarage.RPC_RequestAddLock` runs (`OnVehicleLockRequest`).
```csharp
private object? OnVehicleLockRequest(RPCMessage msg) { return null; }
```

#### `OnVehicleModuleDeselected`
Notifies when `ModularCarGarage.RPC_DeselectedLootItem` runs (`OnVehicleModuleDeselected`).
```csharp
private void OnVehicleModuleDeselected(RPCMessage msg) {  }
```

#### `OnVehicleModuleMove`
Intercepts/can cancel `BaseModularVehicle.CanMoveFrom` runs (`OnVehicleModuleMove`).
```csharp
private object? OnVehicleModuleMove(BasePlayer player, Item item) { return null; }
```

#### `OnVehicleModulesAssign`
Intercepts/can cancel `ModularCar.SpawnPreassignedModules` runs (`OnVehicleModulesAssign`).
```csharp
private object? OnVehicleModulesAssign() { return null; }
```

#### `OnVehicleModulesAssigned`
Notifies when `ModularCar.SpawnPreassignedModules` runs (`OnVehicleModulesAssigned`).
```csharp
private void OnVehicleModulesAssigned() {  }
```

#### `OnVehicleModuleSelect`
Intercepts/can cancel `ModularCarGarage.RPC_SelectedLootItem` runs (`OnVehicleModuleSelect`).
```csharp
private object? OnVehicleModuleSelect(RPCMessage msg) { return null; }
```

#### `OnVehicleModuleSelected`
Notifies when `ModularCarGarage.RPC_SelectedLootItem` runs (`OnVehicleModuleSelected`).
```csharp
private void OnVehicleModuleSelected(RPCMessage msg) {  }
```

#### `OnVehicleModuleSelectedFix`
Notifies when `ModularCarGarage.RPC_SelectedLootItem` runs (`OnVehicleModuleSelectedFix`).
```csharp
private void OnVehicleModuleSelectedFix(RPCMessage msg) {  }
```

#### `OnVehicleNewLockRequest`
Intercepts/can cancel `ModularCarGarage.RPC_RequestNewCode` runs (`OnVehicleNewLockRequest`).
```csharp
private object? OnVehicleNewLockRequest(RPCMessage msg) { return null; }
```

#### `OnVehiclePush`
Intercepts/can cancel `BaseVehicle.RPC_WantsPush` runs (`OnVehiclePush`).
```csharp
private object? OnVehiclePush(RPCMessage msg) { return null; }
```

#### `OnVehicleRemoveLockRequest`
Intercepts/can cancel `ModularCarGarage.RPC_RequestRemoveLock` runs (`OnVehicleRemoveLockRequest`).
```csharp
private object? OnVehicleRemoveLockRequest(RPCMessage msg) { return null; }
```

### Vending (24)

#### `CanAccessVendingMachine`
Intercepts/can cancel `MarketTerminal.<GetDeliveryEligibleVendingMachines>g__IsEligible|27_0` runs (`CanAccessVendingMachine`).
```csharp
private object? CanAccessVendingMachine(VendingMachine vendingMachine, Vector3 offset, Int32 n) { return null; }
```

#### `CanAdministerVending`
Intercepts/can cancel `VendingMachine.CanPlayerAdmin` runs (`CanAdministerVending`).
```csharp
private object? CanAdministerVending(BasePlayer player) { return null; }
```

#### `CanAdministerVending`
Intercepts/can cancel `NPCVendingMachine.CanPlayerAdmin` runs (`CanAdministerVending`).
```csharp
private object? CanAdministerVending(BasePlayer player) { return null; }
```

#### `CanPurchaseItem`
Intercepts/can cancel `VendingMachine.DoTransaction` runs (`CanPurchaseItem`).
```csharp
private object? CanPurchaseItem(BasePlayer buyer, Int32 sellOrderId, Int32 numberOfTransactions, ItemContainer targetContainer, Action`2 onCurrencyRemoved, Action`2 onItemPurchased, MarketTerminal droneMarketTerminal) { return null; }
```

#### `CanUseVending`
Intercepts/can cancel `VendingMachine.CanOpenLootPanel` runs (`CanUseVending`).
```csharp
private object? CanUseVending(BasePlayer player, String panelName) { return null; }
```

#### `CanVendingAcceptItem`
Intercepts/can cancel `VendingMachine.CanAcceptItem` runs (`CanVendingAcceptItem`).
```csharp
private object? CanVendingAcceptItem(BasePlayer player, Item item, Int32 targetSlot) { return null; }
```

#### `OnAddVendingOffer`
Notifies when `VendingMachine.AddSellOrder` runs (`OnAddVendingOffer`).
```csharp
private void OnAddVendingOffer(Int32 itemToSellID, Int32 itemToSellAmount, Int32 currencyToUseID, Int32 currencyAmount, Byte bpState, UInt64 sellSkinId, UInt64 costSkinId) {  }
```

#### `OnBuyVendingItem`
Intercepts/can cancel `VendingMachine.BuyItem` runs (`OnBuyVendingItem`).
```csharp
private object? OnBuyVendingItem(RPCMessage rpc) { return null; }
```

#### `OnDeleteVendingOffer`
Notifies when `VendingMachine.RPC_DeleteSellOrder` runs (`OnDeleteVendingOffer`).
```csharp
private void OnDeleteVendingOffer(RPCMessage msg) {  }
```

#### `OnGiveSoldItem`
Intercepts/can cancel `VendingMachine.GiveSoldItem` runs (`OnGiveSoldItem`).
```csharp
private object? OnGiveSoldItem(Item soldItem, BasePlayer buyer) { return null; }
```

#### `OnOpenVendingAdmin`
Notifies when `VendingMachine.RPC_OpenAdmin` runs (`OnOpenVendingAdmin`).
```csharp
private void OnOpenVendingAdmin(RPCMessage msg) {  }
```

#### `OnRefreshVendingStock`
Notifies when `VendingMachine.RefreshSellOrderStockLevel` runs (`OnRefreshVendingStock`).
```csharp
private void OnRefreshVendingStock(ItemDefinition itemDef) {  }
```

#### `OnRotateVendingMachine`
Intercepts/can cancel `VendingMachine.RPC_RotateVM` runs (`OnRotateVendingMachine`).
```csharp
private object? OnRotateVendingMachine(RPCMessage msg) { return null; }
```

#### `OnTakeCurrencyItem`
Intercepts/can cancel `VendingMachine.TakeCurrencyItem` runs (`OnTakeCurrencyItem`).
```csharp
private object? OnTakeCurrencyItem(Item takenCurrencyItem) { return null; }
```

#### `OnTakeCurrencyItem`
Intercepts/can cancel `NPCVendingMachine.TakeCurrencyItem` runs (`OnTakeCurrencyItem`).
```csharp
private object? OnTakeCurrencyItem(Item takenCurrencyItem) { return null; }
```

#### `OnToggleVendingBroadcast`
Notifies when `VendingMachine.RPC_Broadcast` runs (`OnToggleVendingBroadcast`).
```csharp
private void OnToggleVendingBroadcast(RPCMessage msg) {  }
```

#### `OnVendingShopOpen`
Intercepts/can cancel `VendingMachine.RPC_OpenShop` runs (`OnVendingShopOpen`).
```csharp
private object? OnVendingShopOpen(RPCMessage msg) { return null; }
```

#### `OnVendingShopOpen`
Intercepts/can cancel `NPCTalking.OnConversationAction` runs (`OnVendingShopOpen`).
```csharp
private object? OnVendingShopOpen(BasePlayer player, String action) { return null; }
```

#### `OnVendingShopOpen`
Intercepts/can cancel `TravellingVendor.SV_OpenMenu` runs (`OnVendingShopOpen`).
```csharp
private object? OnVendingShopOpen(RPCMessage msg) { return null; }
```

#### `OnVendingShopOpened`
Notifies when `VendingMachine.RPC_OpenShop` runs (`OnVendingShopOpened`).
```csharp
private void OnVendingShopOpened(RPCMessage msg) {  }
```

#### `OnVendingShopOpened`
Notifies when `NPCTalking.OnConversationAction` runs (`OnVendingShopOpened`).
```csharp
private void OnVendingShopOpened(BasePlayer player, String action) {  }
```

#### `OnVendingShopOpened`
Notifies when `TravellingVendor.SV_OpenMenu` runs (`OnVendingShopOpened`).
```csharp
private void OnVendingShopOpened(RPCMessage msg) {  }
```

#### `OnVendingShopRename`
Intercepts/can cancel `VendingMachine.RPC_UpdateShopName` runs (`OnVendingShopRename`).
```csharp
private object? OnVendingShopRename(RPCMessage msg) { return null; }
```

#### `OnVendingTransaction`
Intercepts/can cancel `VendingMachine.DoTransaction` runs (`OnVendingTransaction`).
```csharp
private object? OnVendingTransaction(BasePlayer buyer, Int32 sellOrderId, Int32 numberOfTransactions, ItemContainer targetContainer, Action`2 onCurrencyRemoved, Action`2 onItemPurchased, MarketTerminal droneMarketTerminal) { return null; }
```

### Weapon (29)

#### `CanBeHomingTargeted`
Intercepts/can cancel `BaseHelicopter.IsValidHomingTarget` runs (`CanBeHomingTargeted`).
```csharp
private object? CanBeHomingTargeted() { return null; }
```

#### `CanBeHomingTargeted`
Intercepts/can cancel `CH47Helicopter.IsValidHomingTarget` runs (`CanBeHomingTargeted`).
```csharp
private object? CanBeHomingTargeted() { return null; }
```

#### `CanBeHomingTargeted`
Intercepts/can cancel `PlayerHelicopter.IsValidHomingTarget` runs (`CanBeHomingTargeted`).
```csharp
private object? CanBeHomingTargeted() { return null; }
```

#### `CanBeHomingTargeted`
Intercepts/can cancel `PatrolHelicopter.IsValidHomingTarget` runs (`CanBeHomingTargeted`).
```csharp
private object? CanBeHomingTargeted() { return null; }
```

#### `CanBeHomingTargeted`
Intercepts/can cancel `HeliPilotFlare.IsValidHomingTarget` runs (`CanBeHomingTargeted`).
```csharp
private object? CanBeHomingTargeted() { return null; }
```

#### `CanCreateWorldProjectile`
Intercepts/can cancel `BasePlayer.CreateWorldProjectile` runs (`CanCreateWorldProjectile`).
```csharp
private object? CanCreateWorldProjectile(HitInfo info, ItemDefinition itemDef, ItemModProjectile itemMod, Projectile projectilePrefab, Item recycleItem) { return null; }
```

#### `CanFireLiquidWeapon`
Intercepts/can cancel `LiquidWeapon.CanFire` runs (`CanFireLiquidWeapon`).
```csharp
private object? CanFireLiquidWeapon(BasePlayer player) { return null; }
```

#### `OnAmmoSwitch`
Intercepts/can cancel `BaseProjectile.SwitchAmmoTo` runs (`OnAmmoSwitch`).
```csharp
private object? OnAmmoSwitch(RPCMessage msg) { return null; }
```

#### `OnAmmoUnload`
Intercepts/can cancel `BaseProjectile.UnloadAmmo` runs (`OnAmmoUnload`).
```csharp
private object? OnAmmoUnload(Item item, BasePlayer player) { return null; }
```

#### `OnExplosiveDropped`
Notifies when `ThrownWeapon.DoDrop` runs (`OnExplosiveDropped`).
```csharp
private void OnExplosiveDropped(RPCMessage msg) {  }
```

#### `OnExplosiveDud`
Notifies when `DudTimedExplosive.Explode` runs (`OnExplosiveDud`).
```csharp
private void OnExplosiveDud() {  }
```

#### `OnExplosiveFuseSet`
Intercepts/can cancel `TimedExplosive.SetFuse` runs (`OnExplosiveFuseSet`).
```csharp
private object? OnExplosiveFuseSet(Single fuseLength) { return null; }
```

#### `OnExplosiveThrown`
Notifies when `ThrownWeapon.DoThrow` runs (`OnExplosiveThrown`).
```csharp
private void OnExplosiveThrown(RPCMessage msg) {  }
```

#### `OnFireBallDamage`
Notifies when `FireBall.DoRadialDamage` runs (`OnFireBallDamage`).
```csharp
private void OnFireBallDamage() {  }
```

#### `OnFireBallSpread`
Notifies when `FireBall.TryToSpread` runs (`OnFireBallSpread`).
```csharp
private void OnFireBallSpread() {  }
```

#### `OnFlameExplosion`
Notifies when `FlameExplosive.FlameExplode` runs (`OnFlameExplosion`).
```csharp
private void OnFlameExplosion(Vector3 surfaceNormal) {  }
```

#### `OnFlameThrowerBurn`
Notifies when `FlameThrower.FlameTick` runs (`OnFlameThrowerBurn`).
```csharp
private void OnFlameThrowerBurn() {  }
```

#### `OnImpactEffectCreate`
Intercepts/can cancel `Effect/server.ImpactEffect` runs (`OnImpactEffectCreate`).
```csharp
private object? OnImpactEffectCreate(HitInfo, System.String) { return null; }
```

#### `OnLiquidWeaponFired`
Notifies when `LiquidWeapon.StartFiring` runs (`OnLiquidWeaponFired`).
```csharp
private void OnLiquidWeaponFired(RPCMessage msg) {  }
```

#### `OnLiquidWeaponFiringStopped`
Notifies when `LiquidWeapon.StopFiring` runs (`OnLiquidWeaponFiringStopped`).
```csharp
private void OnLiquidWeaponFiringStopped() {  }
```

#### `OnMagazineReload`
Intercepts/can cancel `BaseProjectile.TryReloadMagazine` runs (`OnMagazineReload`).
```csharp
private object? OnMagazineReload(IAmmoContainer ammoSource, Int32 desiredAmount, Boolean shouldUpdateShieldState) { return null; }
```

#### `OnMeleeThrown`
Notifies when `BaseMelee.CLProject` runs (`OnMeleeThrown`).
```csharp
private void OnMeleeThrown(RPCMessage msg) {  }
```

#### `OnProjectileRicochet`
Intercepts/can cancel `BasePlayer.OnProjectileRicochet` runs (`OnProjectileRicochet`).
```csharp
private object? OnProjectileRicochet(RPCMessage msg) { return null; }
```

#### `OnRocketLaunched`
Notifies when `BaseLauncher.SV_Launch` runs (`OnRocketLaunched`).
```csharp
private void OnRocketLaunched(RPCMessage msg) {  }
```

#### `OnTimedExplosiveExplode`
Intercepts/can cancel `TimedExplosive.Explode` runs (`OnTimedExplosiveExplode`).
```csharp
private object? OnTimedExplosiveExplode(Vector3 explosionFxPos) { return null; }
```

#### `OnWeaponFired`
Notifies when `BaseProjectile.ProcessCLProject` runs (`OnWeaponFired`).
```csharp
private void OnWeaponFired(RPCMessage msg, Boolean verified, BaseMountable mount) {  }
```

#### `OnWeaponModChange`
Intercepts/can cancel `BaseProjectile.DelayedModsChanged` runs (`OnWeaponModChange`).
```csharp
private object? OnWeaponModChange() { return null; }
```

#### `OnWeaponReload`
Intercepts/can cancel `BaseProjectile.ProcessStartReload` runs (`OnWeaponReload`).
```csharp
private object? OnWeaponReload(RPCMessage msg, Boolean verified) { return null; }
```

#### `OnWorldProjectileCreate`
Intercepts/can cancel `BasePlayer.CreateWorldProjectile` runs (`OnWorldProjectileCreate`).
```csharp
private object? OnWorldProjectileCreate(HitInfo info, ItemDefinition itemDef, ItemModProjectile itemMod, Projectile projectilePrefab, Item recycleItem) { return null; }
```

### World (8)

#### `OnTerrainCreate`
Notifies when `TerrainGenerator.CreateTerrain` runs (`OnTerrainCreate`).
```csharp
private void OnTerrainCreate(Int32 heightmapResolution, Int32 alphamapResolution) {  }
```

#### `OnTerrainInitialized`
Notifies when `TerrainMeta.PostSetupComponents` runs (`OnTerrainInitialized`).
```csharp
private void OnTerrainInitialized() {  }
```

#### `OnWorldPrefabSpawned`
Notifies when `World.SpawnPrefab` runs (`OnWorldPrefabSpawned`).
```csharp
private void OnWorldPrefabSpawned(String category, Prefab prefab, Vector3 position, Quaternion rotation, Vector3 scale) {  }
```

#### `OnZiplineMountableAntiHackVelocity`
Notifies when `ZiplineMountable.AntiHackVelocity` runs (`OnZiplineMountableAntiHackVelocity`).
```csharp
private void OnZiplineMountableAntiHackVelocity() {  }
```

#### `OnZiplineMountableGetLineEndPoint`
Notifies when `ZiplineMountable.GetLineEndPoint` runs (`OnZiplineMountableGetLineEndPoint`).
```csharp
private void OnZiplineMountableGetLineEndPoint(Boolean applyDismountOffset) {  }
```

#### `OnZiplineMountableGetNextLinePoint`
Notifies when `ZiplineMountable.GetNextLinePoint` runs (`OnZiplineMountableGetNextLinePoint`).
```csharp
private void OnZiplineMountableGetNextLinePoint(Transform forTransform) {  }
```

#### `OnZiplineMountableProcessBezierMovement`
Notifies when `ZiplineMountable.ProcessBezierMovement` runs (`OnZiplineMountableProcessBezierMovement`).
```csharp
private void OnZiplineMountableProcessBezierMovement(Single distanceToTravel) {  }
```

#### `OnZiplineMountableSetDestination`
Notifies when `ZiplineMountable.SetDestination` runs (`OnZiplineMountableSetDestination`).
```csharp
private void OnZiplineMountableSetDestination(List`1 targetLinePoints, Vector3 lineStartPos, Quaternion lineStartRot) {  }
```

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
