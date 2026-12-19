# Xenon Hooks & Visibility Modifiers Reference

Auto-generated from `xenon.patches.json` against `Assembly-CSharp.dll`.

- **Total Hooks**: 1089
- **Total Visibility Modifiers**: 1518

## Hooks by Category

### _Patches (26)

#### `AllowNpcNonAdminHeliUse`
Notifies when `CH47HelicopterAIController.AttemptMount` runs (`AllowNpcNonAdminHeliUse`).
```c#
private void AllowNpcNonAdminHeliUse(BasePlayer player, Boolean doMountChecks) {  }
```

#### `ConsumptionAmountField`
Notifies when `AutoTurret.ConsumptionAmount` runs (`ConsumptionAmountField`).
```c#
private void ConsumptionAmountField() {  }
```

#### `ConsumptionAmountField`
Notifies when `AutoTurret..ctor` runs (`ConsumptionAmountField`).
```c#
private void ConsumptionAmountField() {  }
```

#### `ContinueTargetScan`
Notifies when `AutoTurret.TargetScan` runs (`ContinueTargetScan`).
```c#
private void ContinueTargetScan() {  }
```

#### `FixItemKeyId`
Notifies when `ItemCrafter.CraftItem` runs (`FixItemKeyId`).
```c#
private void FixItemKeyId(ItemBlueprint bp, BasePlayer owner, InstanceData instanceData, Int32 amount, Int32 skinID, Item fromTempBlueprint, Boolean free, Int32 attachmentID) {  }
```

#### `ItemGiveMsg`
Notifies when `ConVar.Inventory.give` runs (`ItemGiveMsg`).
```c#
private void ItemGiveMsg(Arg arg) {  }
```

#### `ItemGiveMsg`
Notifies when `ConVar.Inventory.giveall` runs (`ItemGiveMsg`).
```c#
private void ItemGiveMsg(Arg arg) {  }
```

#### `ItemGiveMsg`
Notifies when `ConVar.Inventory.giveto` runs (`ItemGiveMsg`).
```c#
private void ItemGiveMsg(Arg arg) {  }
```

#### `ItemGiveMsg`
Notifies when `ConVar.Inventory.giveid` runs (`ItemGiveMsg`).
```c#
private void ItemGiveMsg(Arg arg) {  }
```

#### `ItemGiveMsg`
Notifies when `ConVar.Inventory.givearm` runs (`ItemGiveMsg`).
```c#
private void ItemGiveMsg(Arg arg) {  }
```

#### `ItemGiveMsg`
Notifies when `ConVar.Inventory.copyTo` runs (`ItemGiveMsg`).
```c#
private void ItemGiveMsg(BasePlayer from, BasePlayer toply) {  }
```

#### `ItemGiveMsg`
Notifies when `ConVar.Inventory.giveBp` runs (`ItemGiveMsg`).
```c#
private void ItemGiveMsg(Arg arg) {  }
```

#### `LimitNetworkingSignalBroadcast`
Notifies when `BaseEntity.SignalBroadcast` runs (`LimitNetworkingSignalBroadcast`).
```c#
private void LimitNetworkingSignalBroadcast(Signal signal, String arg, Connection sourceConnection) {  }
```

#### `NoLimboGroupForPlayers`
Notifies when `BaseEntity.UpdateNetworkGroup` runs (`NoLimboGroupForPlayers`).
```c#
private void NoLimboGroupForPlayers() {  }
```

#### `OnCargoPlaneSignaled`
Notifies when `SupplySignal.Explode` runs (`OnCargoPlaneSignaled`).
```c#
private void OnCargoPlaneSignaled() {  }
```

#### `OnFeedbackReported`
Notifies when `BasePlayer/<OnFeedbackReport>d__829.MoveNext` runs (`OnFeedbackReported`).
```c#
private void OnFeedbackReported() {  }
```

#### `OnLootEntity`
Notifies when `PlayerLoot.StartLootingEntity` runs (`OnLootEntity`).
```c#
private void OnLootEntity(BaseEntity targetEntity, Boolean doPositionChecks) {  }
```

#### `OnLootItem`
Notifies when `PlayerLoot.StartLootingItem` runs (`OnLootItem`).
```c#
private void OnLootItem(Item item) {  }
```

#### `OnPlayerAttack`
Notifies when `BaseMelee.DoAttackShared` runs (`OnPlayerAttack`).
```c#
private void OnPlayerAttack(HitInfo info) {  }
```

#### `OnPlayerAttack`
Notifies when `BasePlayer.OnProjectileAttack` runs (`OnPlayerAttack`).
```c#
private void OnPlayerAttack(RPCMessage msg) {  }
```

#### `OnRconConnection`
Notifies when `Facepunch.RCon/RConListener.ProcessConnections` runs (`OnRconConnection`).
```c#
private void OnRconConnection() {  }
```

#### `OnSupplyDropDropped`
Notifies when `CargoPlane.Update` runs (`OnSupplyDropDropped`).
```c#
private void OnSupplyDropDropped() {  }
```

#### `OnSupplyDropDropped`
Notifies when `CargoPlane.Update` runs (`OnSupplyDropDropped`).
```c#
private void OnSupplyDropDropped() {  }
```

#### `OnSupplyDropDropped`
Notifies when `CargoPlane.Update` runs (`OnSupplyDropDropped`).
```c#
private void OnSupplyDropDropped() {  }
```

#### `OnWireClear`
Notifies when `WireTool.AttemptClearSlot` runs (`OnWireClear`).
```c#
private void OnWireClear(BaseNetworkable clearEnt, BasePlayer ply, Int32 clearIndex, Boolean isInput) {  }
```

#### `SplashThresholdField`
Notifies when `SprayCanSpray.WantsSplash` runs (`SplashThresholdField`).
```c#
private void SplashThresholdField(ItemDefinition splashType, Int32 amount) {  }
```

### AI (2)

#### `OnAICaresAbout`
Intercepts/can cancel `AIBrainSenses.AiCaresAbout` runs (`OnAICaresAbout`).
```c#
private object? OnAICaresAbout(BaseEntity entity) { return null; }
```

#### `OnAIInitialize`
Notifies when `BaseAIBrain.InitializeAI` runs (`OnAIInitialize`).
```c#
private void OnAIInitialize() {  }
```

### Animal (36)

#### `CanLivestockAnimalRefuseTarget`
Intercepts/can cancel `Rust.Ai.Gen2.LivestockAnimal.RefusesToTarget` runs (`CanLivestockAnimalRefuseTarget`).
```c#
private object? CanLivestockAnimalRefuseTarget(BaseEntity entity) { return null; }
```

#### `OnAnimalDungProduce`
Intercepts/can cancel `RidableHorse.DoDung` runs (`OnAnimalDungProduce`).
```c#
private object? OnAnimalDungProduce() { return null; }
```

#### `OnAnimalDungProduced`
Notifies when `RidableHorse.DoDung` runs (`OnAnimalDungProduced`).
```c#
private void OnAnimalDungProduced() {  }
```

#### `OnAnimalDungProduced`
Notifies when `RidableHorse.DoDung` runs (`OnAnimalDungProduced`).
```c#
private void OnAnimalDungProduced() {  }
```

#### `OnCowMilk`
Notifies when `Rust.Ai.Gen2.Cow.TryMilk` runs (`OnCowMilk`).
```c#
private void OnCowMilk(BasePlayer player) {  }
```

#### `OnCowMilk`
Notifies when `Rust.Ai.Gen2.Cow.TryMilk` runs (`OnCowMilk`).
```c#
private void OnCowMilk(BasePlayer player) {  }
```

#### `OnCowMilk`
Notifies when `Rust.Ai.Gen2.Cow.TryMilk` runs (`OnCowMilk`).
```c#
private void OnCowMilk(BasePlayer player) {  }
```

#### `OnCowMilked`
Notifies when `Rust.Ai.Gen2.Cow.TryMilk` runs (`OnCowMilked`).
```c#
private void OnCowMilked(BasePlayer player) {  }
```

#### `OnDungProduced`
Notifies when `BaseRidableAnimal.DoDung` runs (`OnDungProduced`).
```c#
private void OnDungProduced() {  }
```

#### `OnDungProduction`
Intercepts/can cancel `BaseRidableAnimal.DoDung` runs (`OnDungProduction`).
```c#
private object? OnDungProduction() { return null; }
```

#### `OnHorseDungUpdate`
Notifies when `RidableHorse.UpdateDung` runs (`OnHorseDungUpdate`).
```c#
private void OnHorseDungUpdate(Single deltaTime) {  }
```

#### `OnHorseHitch`
Intercepts/can cancel `HitchTrough.AttemptToHitch` runs (`OnHorseHitch`).
```c#
private object? OnHorseHitch(IHitchable hitchable, HitchSpot spot) { return null; }
```

#### `OnHorseLead`
Intercepts/can cancel `RidableHorse.SERVER_Lead` runs (`OnHorseLead`).
```c#
private object? OnHorseLead(RPCMessage msg) { return null; }
```

#### `OnHorseStaminaUpdate`
Notifies when `RidableHorse.UpdateStamina` runs (`OnHorseStaminaUpdate`).
```c#
private void OnHorseStaminaUpdate(Single delta) {  }
```

#### `OnHorseUnhitch`
Intercepts/can cancel `HitchTrough.UnHitch` runs (`OnHorseUnhitch`).
```c#
private object? OnHorseUnhitch(IHitchable hitchable) { return null; }
```

#### `OnLivestockAnimalClaim`
Intercepts/can cancel `Rust.Ai.Gen2.LivestockAnimal.ClaimByTrough` runs (`OnLivestockAnimalClaim`).
```c#
private object? OnLivestockAnimalClaim(HitchTrough trough) { return null; }
```

#### `OnLivestockAnimalFamiliarityAdd`
Intercepts/can cancel `Rust.Ai.Gen2.LivestockAnimal.AddFamiliarity` runs (`OnLivestockAnimalFamiliarityAdd`).
```c#
private object? OnLivestockAnimalFamiliarityAdd(UInt64 userId, Single seconds) { return null; }
```

#### `OnLivestockAnimalFamiliarityAdded`
Notifies when `Rust.Ai.Gen2.LivestockAnimal.AddFamiliarity` runs (`OnLivestockAnimalFamiliarityAdded`).
```c#
private void OnLivestockAnimalFamiliarityAdded(UInt64 userId, Single seconds) {  }
```

#### `OnLivestockAnimalFamiliarityAdded`
Notifies when `Rust.Ai.Gen2.LivestockAnimal.AddFamiliarity` runs (`OnLivestockAnimalFamiliarityAdded`).
```c#
private void OnLivestockAnimalFamiliarityAdded(UInt64 userId, Single seconds) {  }
```

#### `OnLivestockAnimalFamiliarityAdded`
Notifies when `Rust.Ai.Gen2.LivestockAnimal.AddFamiliarity` runs (`OnLivestockAnimalFamiliarityAdded`).
```c#
private void OnLivestockAnimalFamiliarityAdded(UInt64 userId, Single seconds) {  }
```

#### `OnLivestockAnimalGrown`
Notifies when `Rust.Ai.Gen2.LivestockAnimal.GrowIntoAdult` runs (`OnLivestockAnimalGrown`).
```c#
private void OnLivestockAnimalGrown() {  }
```

#### `OnRidableAnimalClaim`
Intercepts/can cancel `RidableHorse.SERVER_Claim` runs (`OnRidableAnimalClaim`).
```c#
private object? OnRidableAnimalClaim(RPCMessage msg) { return null; }
```

#### `OnRidableAnimalClaim`
Intercepts/can cancel `RidableHorse2.SERVER_Claim` runs (`OnRidableAnimalClaim`).
```c#
private object? OnRidableAnimalClaim(BaseEntity/RPCMessage) { return null; }
```

#### `OnRidableAnimalClaimed`
Notifies when `RidableHorse.SERVER_Claim` runs (`OnRidableAnimalClaimed`).
```c#
private void OnRidableAnimalClaimed(RPCMessage msg) {  }
```

#### `OnRidableAnimalClaimed`
Notifies when `RidableHorse2.SERVER_Claim` runs (`OnRidableAnimalClaimed`).
```c#
private void OnRidableAnimalClaimed(BaseEntity/RPCMessage) {  }
```

#### `OnRidableAnimalDetach`
Intercepts/can cancel `RidableHorse2.SERVER_RequestDetach` runs (`OnRidableAnimalDetach`).
```c#
private object? OnRidableAnimalDetach(BaseEntity/RPCMessage) { return null; }
```

#### `OnRidableAnimalLead`
Intercepts/can cancel `RidableHorse2.SERVER_Lead` runs (`OnRidableAnimalLead`).
```c#
private object? OnRidableAnimalLead(BaseEntity/RPCMessage) { return null; }
```

#### `OnRidableAnimalTow`
Intercepts/can cancel `RidableHorse2.SERVER_RequestTow` runs (`OnRidableAnimalTow`).
```c#
private object? OnRidableAnimalTow(BaseEntity/RPCMessage) { return null; }
```

#### `OnRidableHorseApplyBreed`
Notifies when `RidableHorse.ApplyBreed` runs (`OnRidableHorseApplyBreed`).
```c#
private void OnRidableHorseApplyBreed(Int32 index) {  }
```

#### `OnRidableHorseApplyBreedInternal`
Notifies when `RidableHorse.ApplyBreedInternal` runs (`OnRidableHorseApplyBreedInternal`).
```c#
private void OnRidableHorseApplyBreedInternal(HorseBreed breed) {  }
```

#### `OnRidableHorseGetBreed`
Notifies when `RidableHorse.GetBreed` runs (`OnRidableHorseGetBreed`).
```c#
private void OnRidableHorseGetBreed() {  }
```

#### `OnRidableHorseItemIsSaddle`
Notifies when `RidableHorse.ItemIsSaddle` runs (`OnRidableHorseItemIsSaddle`).
```c#
private void OnRidableHorseItemIsSaddle(Item item) {  }
```

#### `OnRidableHorseSetBreed`
Notifies when `RidableHorse.SetBreed` runs (`OnRidableHorseSetBreed`).
```c#
private void OnRidableHorseSetBreed(Int32 index) {  }
```

#### `OnSaddleSwap`
Intercepts/can cancel `RidableHorse2.SERVER_RequestSaddleSwap` runs (`OnSaddleSwap`).
```c#
private object? OnSaddleSwap(BaseEntity/RPCMessage) { return null; }
```

#### `OnSheepShear`
Notifies when `Rust.Ai.Gen2.Sheep.GiveShearItems` runs (`OnSheepShear`).
```c#
private void OnSheepShear(BasePlayer player, Single woolYieldScale) {  }
```

#### `OnSheepSheared`
Notifies when `Rust.Ai.Gen2.Sheep.GiveShearItems` runs (`OnSheepSheared`).
```c#
private void OnSheepSheared(BasePlayer player, Single woolYieldScale) {  }
```

### Apartments (18)

#### `CanAffordApartmentMasterKey`
Intercepts/can cancel `NPCApartmentSecurity.Conversation_CanAffordMasterKey` runs (`CanAffordApartmentMasterKey`).
```c#
private object? CanAffordApartmentMasterKey(BasePlayer player) { return null; }
```

#### `OnApartmentMasterKeyPurchase`
Intercepts/can cancel `NPCApartmentSecurity.OnPurchaseKey` runs (`OnApartmentMasterKeyPurchase`).
```c#
private object? OnApartmentMasterKeyPurchase(BasePlayer player, Vector3 position) { return null; }
```

#### `OnApartmentMasterKeyPurchased`
Notifies when `NPCApartmentSecurity.OnPurchaseKey` runs (`OnApartmentMasterKeyPurchased`).
```c#
private void OnApartmentMasterKeyPurchased(BasePlayer player, Vector3 position) {  }
```

#### `OnApartmentMasterKeyPurchased`
Notifies when `NPCApartmentSecurity.OnPurchaseKey` runs (`OnApartmentMasterKeyPurchased`).
```c#
private void OnApartmentMasterKeyPurchased(BasePlayer player, Vector3 position) {  }
```

#### `OnApartmentRoomBreakInComplete`
Intercepts/can cancel `ApartmentDoor.CompleteBreakIn` runs (`OnApartmentRoomBreakInComplete`).
```c#
private object? OnApartmentRoomBreakInComplete(BasePlayer player) { return null; }
```

#### `OnApartmentRoomBreakInCompleted`
Notifies when `ApartmentDoor.CompleteBreakIn` runs (`OnApartmentRoomBreakInCompleted`).
```c#
private void OnApartmentRoomBreakInCompleted(BasePlayer player) {  }
```

#### `OnApartmentRoomCheckedout`
Notifies when `ApartmentBuilding.TryCheckout` runs (`OnApartmentRoomCheckedout`).
```c#
private void OnApartmentRoomCheckedout(BasePlayer player) {  }
```

#### `OnApartmentRoomCheckout`
Notifies when `ApartmentBuilding.TryCheckout` runs (`OnApartmentRoomCheckout`).
```c#
private void OnApartmentRoomCheckout(BasePlayer player) {  }
```

#### `OnApartmentRoomPurchase`
Intercepts/can cancel `ApartmentBuilding.PurchaseRoom` runs (`OnApartmentRoomPurchase`).
```c#
private object? OnApartmentRoomPurchase(BasePlayer player, ApartmentSize size) { return null; }
```

#### `OnApartmentRoomPurchased`
Notifies when `ApartmentBuilding.PurchaseRoom` runs (`OnApartmentRoomPurchased`).
```c#
private void OnApartmentRoomPurchased(BasePlayer player, ApartmentSize size) {  }
```

#### `OnApartmentRoomUpgrade`
Intercepts/can cancel `ApartmentBuilding.TryUpgradeRoom` runs (`OnApartmentRoomUpgrade`).
```c#
private object? OnApartmentRoomUpgrade(BasePlayer player, ApartmentSize size) { return null; }
```

#### `OnApartmentRoomUpgraded`
Notifies when `ApartmentBuilding.TryUpgradeRoom` runs (`OnApartmentRoomUpgraded`).
```c#
private void OnApartmentRoomUpgraded(BasePlayer player, ApartmentSize size) {  }
```

#### `OnRentableShopBreakInComplete`
Intercepts/can cancel `RentableShop.CompleteBreakIn` runs (`OnRentableShopBreakInComplete`).
```c#
private object? OnRentableShopBreakInComplete(BasePlayer player) { return null; }
```

#### `OnRentableShopBreakInCompleted`
Notifies when `RentableShop.CompleteBreakIn` runs (`OnRentableShopBreakInCompleted`).
```c#
private void OnRentableShopBreakInCompleted(BasePlayer player) {  }
```

#### `OnRentableShopClose`
Intercepts/can cancel `RentableShop.CloseStore` runs (`OnRentableShopClose`).
```c#
private object? OnRentableShopClose(Boolean notify) { return null; }
```

#### `OnRentableShopClosed`
Notifies when `RentableShop.OnShopClosed` runs (`OnRentableShopClosed`).
```c#
private void OnRentableShopClosed(Boolean notify) {  }
```

#### `OnRentableShopOpen`
Intercepts/can cancel `RentableShop.Server_OpenStore` runs (`OnRentableShopOpen`).
```c#
private object? OnRentableShopOpen(RPCMessage msg) { return null; }
```

#### `OnRentableShopOpened`
Notifies when `RentableShop.OnShopOpened` runs (`OnRentableShopOpened`).
```c#
private void OnRentableShopOpened(BasePlayer byPlayer) {  }
```

### Bookmark (10)

#### `OnBookmarkAdd`
Intercepts/can cancel `ComputerStation.AddBookmark` runs (`OnBookmarkAdd`).
```c#
private object? OnBookmarkAdd(RPCMessage msg) { return null; }
```

#### `OnBookmarkControl`
Intercepts/can cancel `ComputerStation.BeginControllingBookmark` runs (`OnBookmarkControl`).
```c#
private object? OnBookmarkControl(RPCMessage msg) { return null; }
```

#### `OnBookmarkControlEnd`
Intercepts/can cancel `ComputerStation.StopControl` runs (`OnBookmarkControlEnd`).
```c#
private object? OnBookmarkControlEnd(BasePlayer ply) { return null; }
```

#### `OnBookmarkControlEnded`
Notifies when `ComputerStation.StopControl` runs (`OnBookmarkControlEnded`).
```c#
private void OnBookmarkControlEnded(BasePlayer ply) {  }
```

#### `OnBookmarkControlEnded`
Notifies when `ComputerStation.BeginControllingBookmark` runs (`OnBookmarkControlEnded`).
```c#
private void OnBookmarkControlEnded(RPCMessage msg) {  }
```

#### `OnBookmarkControlEnded`
Notifies when `ComputerStation.BeginControllingBookmark` runs (`OnBookmarkControlEnded`).
```c#
private void OnBookmarkControlEnded(RPCMessage msg) {  }
```

#### `OnBookmarkControlStarted`
Notifies when `ComputerStation.BeginControllingBookmark` runs (`OnBookmarkControlStarted`).
```c#
private void OnBookmarkControlStarted(RPCMessage msg) {  }
```

#### `OnBookmarkDelete`
Intercepts/can cancel `ComputerStation.RemoveBookmark` runs (`OnBookmarkDelete`).
```c#
private object? OnBookmarkDelete(String identifier, BasePlayer mountedPlayer) { return null; }
```

#### `OnBookmarkInput`
Intercepts/can cancel `ComputerStation.PlayerServerInput` runs (`OnBookmarkInput`).
```c#
private object? OnBookmarkInput(InputState inputState, BasePlayer player) { return null; }
```

#### `OnBookmarksSendControl`
Intercepts/can cancel `ComputerStation.SendControlBookmarks` runs (`OnBookmarksSendControl`).
```c#
private object? OnBookmarksSendControl(BasePlayer player) { return null; }
```

### Clans (5)

#### `OnClanManagerServer_CreateClan`
Notifies when `ClanManager.Server_CreateClan` runs (`OnClanManagerServer_CreateClan`).
```c#
private void OnClanManagerServer_CreateClan(RPCMessage msg) {  }
```

#### `OnClanManagerServer_GetClan`
Notifies when `ClanManager.Server_GetClan` runs (`OnClanManagerServer_GetClan`).
```c#
private void OnClanManagerServer_GetClan(RPCMessage msg) {  }
```

#### `OnClanManagerServer_GetInvitations`
Notifies when `ClanManager.Server_GetInvitations` runs (`OnClanManagerServer_GetInvitations`).
```c#
private void OnClanManagerServer_GetInvitations(RPCMessage msg) {  }
```

#### `OnClanManagerServer_GetLogs`
Notifies when `ClanManager.Server_GetLogs` runs (`OnClanManagerServer_GetLogs`).
```c#
private void OnClanManagerServer_GetLogs(RPCMessage msg) {  }
```

#### `OnClanManagerServer_GetScoreEvents`
Notifies when `ClanManager.Server_GetScoreEvents` runs (`OnClanManagerServer_GetScoreEvents`).
```c#
private void OnClanManagerServer_GetScoreEvents(RPCMessage msg) {  }
```

### Combat (20)

#### `OnAutoTurretPeacekeeperMode`
Notifies when `AutoTurret.PeacekeeperMode` runs (`OnAutoTurretPeacekeeperMode`).
```c#
private void OnAutoTurretPeacekeeperMode() {  }
```

#### `OnAutoTurretPostServerLoad_Interference`
Notifies when `AutoTurret.PostServerLoad_Interference` runs (`OnAutoTurretPostServerLoad_Interference`).
```c#
private void OnAutoTurretPostServerLoad_Interference() {  }
```

#### `OnAutoTurretServerDestroy_Interference`
Notifies when `AutoTurret.ServerDestroy_Interference` runs (`OnAutoTurretServerDestroy_Interference`).
```c#
private void OnAutoTurretServerDestroy_Interference() {  }
```

#### `OnAutoTurretServerInit_Interference`
Notifies when `AutoTurret.ServerInit_Interference` runs (`OnAutoTurretServerInit_Interference`).
```c#
private void OnAutoTurretServerInit_Interference() {  }
```

#### `OnAutoTurretShouldApplyInterference`
Notifies when `AutoTurret.ShouldApplyInterference` runs (`OnAutoTurretShouldApplyInterference`).
```c#
private void OnAutoTurretShouldApplyInterference() {  }
```

#### `OnBradleyAPCCheckForSplineStart`
Notifies when `BradleyAPC.CheckForSplineStart` runs (`OnBradleyAPCCheckForSplineStart`).
```c#
private void OnBradleyAPCCheckForSplineStart() {  }
```

#### `OnBradleyAPCIsOnSpline`
Notifies when `BradleyAPC.IsOnSpline` runs (`OnBradleyAPCIsOnSpline`).
```c#
private void OnBradleyAPCIsOnSpline() {  }
```

#### `OnBradleyAPCOnBasePathTrigger`
Notifies when `BradleyAPC.OnBasePathTrigger` runs (`OnBradleyAPCOnBasePathTrigger`).
```c#
private void OnBradleyAPCOnBasePathTrigger(Int32 pathId, BasePath path) {  }
```

#### `OnBradleyAPCOnSplinePathTrigger`
Notifies when `BradleyAPC.OnSplinePathTrigger` runs (`OnBradleyAPCOnSplinePathTrigger`).
```c#
private void OnBradleyAPCOnSplinePathTrigger(Int32 pathId, WorldSpline spline, Int32 direction) {  }
```

#### `OnBradleyAPCShouldJoinSpline`
Notifies when `BradleyAPC.ShouldJoinSpline` runs (`OnBradleyAPCShouldJoinSpline`).
```c#
private void OnBradleyAPCShouldJoinSpline(WorldSpline spline) {  }
```

#### `OnPatrolHelicopterAntiHackVelocity`
Notifies when `PatrolHelicopter.AntiHackVelocity` runs (`OnPatrolHelicopterAntiHackVelocity`).
```c#
private void OnPatrolHelicopterAntiHackVelocity() {  }
```

#### `OnPatrolHelicopterInitalizeWeakspots`
Notifies when `PatrolHelicopter.InitalizeWeakspots` runs (`OnPatrolHelicopterInitalizeWeakspots`).
```c#
private void OnPatrolHelicopterInitalizeWeakspots() {  }
```

#### `OnPatrolHelicopterInitShared`
Notifies when `PatrolHelicopter.InitShared` runs (`OnPatrolHelicopterInitShared`).
```c#
private void OnPatrolHelicopterInitShared() {  }
```

#### `OnPatrolHelicopterOnAttacked`
Notifies when `PatrolHelicopter.OnAttacked` runs (`OnPatrolHelicopterOnAttacked`).
```c#
private void OnPatrolHelicopterOnAttacked(HitInfo info) {  }
```

#### `OnPatrolHelicopterRadarLock`
Notifies when `PatrolHelicopter.RadarLock` runs (`OnPatrolHelicopterRadarLock`).
```c#
private void OnPatrolHelicopterRadarLock(SeekingServerProjectile incoming) {  }
```

#### `OnSamSiteConsumptionAmount`
Notifies when `SamSite.ConsumptionAmount` runs (`OnSamSiteConsumptionAmount`).
```c#
private void OnSamSiteConsumptionAmount() {  }
```

#### `OnSamSiteIsInDefenderMode`
Notifies when `SamSite.IsInDefenderMode` runs (`OnSamSiteIsInDefenderMode`).
```c#
private void OnSamSiteIsInDefenderMode() {  }
```

#### `OnSamSiteIsPowered`
Notifies when `SamSite.IsPowered` runs (`OnSamSiteIsPowered`).
```c#
private void OnSamSiteIsPowered() {  }
```

#### `OnSamSiteMarkIODirty`
Notifies when `SamSite.MarkIODirty` runs (`OnSamSiteMarkIODirty`).
```c#
private void OnSamSiteMarkIODirty() {  }
```

#### `OnSamSiteSetTarget`
Notifies when `SamSite.SetTarget` runs (`OnSamSiteSetTarget`).
```c#
private void OnSamSiteSetTarget(ISamSiteTarget target) {  }
```

### CommunityUI (2)

#### `OnCuiDraggableDrag`
Notifies when `CommunityEntity.Hook_DragRPC` runs (`OnCuiDraggableDrag`).
```c#
private void OnCuiDraggableDrag(BasePlayer player, String name, Vector3 position, DraggablePositionSendType type) {  }
```

#### `OnCuiDraggableDrop`
Notifies when `CommunityEntity.Hook_DropRPC` runs (`OnCuiDraggableDrop`).
```c#
private void OnCuiDraggableDrop(BasePlayer player, String draggedName, String draggedSlot, String swappedName, String swappedSlot) {  }
```

### Crafting (23)

#### `CanBeRecycled`
Intercepts/can cancel `Recycler.CanBeRecycled` runs (`CanBeRecycled`).
```c#
private object? CanBeRecycled(Item item) { return null; }
```

#### `CanCraft`
Intercepts/can cancel `ItemCrafter.CanCraft` runs (`CanCraft`).
```c#
private object? CanCraft(ItemBlueprint bp, Int32 amount, Boolean free) { return null; }
```

#### `CanCraft`
Intercepts/can cancel `PlayerBlueprints.CanCraft` runs (`CanCraft`).
```c#
private object? CanCraft(Int32 itemid, Int32 skinItemId, BasePlayer player) { return null; }
```

#### `CanRecycle`
Intercepts/can cancel `Recycler.HasRecyclable` runs (`CanRecycle`).
```c#
private object? CanRecycle() { return null; }
```

#### `OnEntityReskin`
Intercepts/can cancel `SprayCan.ChangeItemSkin` runs (`OnEntityReskin`).
```c#
private object? OnEntityReskin(RPCMessage msg) { return null; }
```

#### `OnEntityReskinned`
Notifies when `SprayCan.ChangeItemSkin` runs (`OnEntityReskinned`).
```c#
private void OnEntityReskinned(RPCMessage msg) {  }
```

#### `OnIngredientsCollect`
Intercepts/can cancel `ItemCrafter.CollectIngredients` runs (`OnIngredientsCollect`).
```c#
private object? OnIngredientsCollect(ItemBlueprint bp, ItemCraftTask task, Int32 amount, BasePlayer player, Boolean takeBroken) { return null; }
```

#### `OnMixingTableCanAcceptItem`
Notifies when `MixingTable.CanAcceptItem` runs (`OnMixingTableCanAcceptItem`).
```c#
private void OnMixingTableCanAcceptItem(BasePlayer player, Item item, Int32 targetSlot) {  }
```

#### `OnMixingTableOnInventoryDirty`
Notifies when `MixingTable.OnInventoryDirty` runs (`OnMixingTableOnInventoryDirty`).
```c#
private void OnMixingTableOnInventoryDirty() {  }
```

#### `OnMixingTableReturnInventory`
Notifies when `MixingTable.ReturnInventory` runs (`OnMixingTableReturnInventory`).
```c#
private void OnMixingTableReturnInventory(BasePlayer player) {  }
```

#### `OnMixingTableSV_FillInventoryForRecipe`
Notifies when `MixingTable.SV_FillInventoryForRecipe` runs (`OnMixingTableSV_FillInventoryForRecipe`).
```c#
private void OnMixingTableSV_FillInventoryForRecipe(RPCMessage msg) {  }
```

#### `OnMixingTableTryFillInventoryForRecipe`
Notifies when `MixingTable.TryFillInventoryForRecipe` runs (`OnMixingTableTryFillInventoryForRecipe`).
```c#
private void OnMixingTableTryFillInventoryForRecipe(Recipe recipe, BasePlayer player, Int32 amount) {  }
```

#### `OnResearchTableGetBlueprintStacksize`
Notifies when `ResearchTable.GetBlueprintStacksize` runs (`OnResearchTableGetBlueprintStacksize`).
```c#
private void OnResearchTableGetBlueprintStacksize(Item sourceItem) {  }
```

#### `OnResearchTableGetIdealSlot`
Notifies when `ResearchTable.GetIdealSlot` runs (`OnResearchTableGetIdealSlot`).
```c#
private void OnResearchTableGetIdealSlot(BasePlayer player, ItemContainer container, Item item) {  }
```

#### `OnResearchTableIsItemResearchable`
Notifies when `ResearchTable.IsItemResearchable` runs (`OnResearchTableIsItemResearchable`).
```c#
private void OnResearchTableIsItemResearchable(Item item) {  }
```

#### `OnResearchTableIsResearching`
Notifies when `ResearchTable.IsResearching` runs (`OnResearchTableIsResearching`).
```c#
private void OnResearchTableIsResearching() {  }
```

#### `OnResearchTableRarityMultiplier`
Notifies when `ResearchTable.RarityMultiplier` runs (`OnResearchTableRarityMultiplier`).
```c#
private void OnResearchTableRarityMultiplier(Rarity rarity) {  }
```

#### `OnSprayCreate`
Intercepts/can cancel `SprayCan.CreateSpray` runs (`OnSprayCreate`).
```c#
private object? OnSprayCreate(RPCMessage msg) { return null; }
```

#### `OnWorkbenchGetTechTreeCostMultiplier`
Notifies when `Workbench.GetTechTreeCostMultiplier` runs (`OnWorkbenchGetTechTreeCostMultiplier`).
```c#
private void OnWorkbenchGetTechTreeCostMultiplier() {  }
```

#### `OnWorkbenchIsUpgradeBlockedByClearanceZone`
Notifies when `Workbench.IsUpgradeBlockedByClearanceZone` runs (`OnWorkbenchIsUpgradeBlockedByClearanceZone`).
```c#
private void OnWorkbenchIsUpgradeBlockedByClearanceZone(ItemDefinition upgradeDef) {  }
```

#### `OnWorkbenchIsUpgradeBlockedByClearanceZoneInternal`
Notifies when `Workbench.IsUpgradeBlockedByClearanceZoneInternal` runs (`OnWorkbenchIsUpgradeBlockedByClearanceZoneInternal`).
```c#
private void OnWorkbenchIsUpgradeBlockedByClearanceZoneInternal(ItemDefinition upgradeDef) {  }
```

#### `OnWorkbenchIsUpgradeSlot`
Notifies when `Workbench.IsUpgradeSlot` runs (`OnWorkbenchIsUpgradeSlot`).
```c#
private void OnWorkbenchIsUpgradeSlot(Int32 slot) {  }
```

#### `OnWorkbenchRefreshPreventBuildingZones`
Notifies when `Workbench.RefreshPreventBuildingZones` runs (`OnWorkbenchRefreshPreventBuildingZones`).
```c#
private void OnWorkbenchRefreshPreventBuildingZones(HashSet`1 installedUpgrades) {  }
```

### Economy (5)

#### `OnVendingMachineAddPurchaseHistory`
Notifies when `VendingMachine.AddPurchaseHistory` runs (`OnVendingMachineAddPurchaseHistory`).
```c#
private void OnVendingMachineAddPurchaseHistory(Int32 itemId, Int32 amount, Int32 priceId, Int32 price, Boolean itemIsBp, Boolean priceIsBp) {  }
```

#### `OnVendingMachineClearAllVendingCustomerHistory`
Notifies when `VendingMachine.ClearAllVendingCustomerHistory` runs (`OnVendingMachineClearAllVendingCustomerHistory`).
```c#
private void OnVendingMachineClearAllVendingCustomerHistory() {  }
```

#### `OnVendingMachineClearAllVendingHistory`
Notifies when `VendingMachine.ClearAllVendingHistory` runs (`OnVendingMachineClearAllVendingHistory`).
```c#
private void OnVendingMachineClearAllVendingHistory() {  }
```

#### `OnVendingMachineSV_RequestLongTermData`
Notifies when `VendingMachine.SV_RequestLongTermData` runs (`OnVendingMachineSV_RequestLongTermData`).
```c#
private void OnVendingMachineSV_RequestLongTermData(RPCMessage msg) {  }
```

#### `OnVendingMachineSV_RequestPurchaseData`
Notifies when `VendingMachine.SV_RequestPurchaseData` runs (`OnVendingMachineSV_RequestPurchaseData`).
```c#
private void OnVendingMachineSV_RequestPurchaseData(RPCMessage msg) {  }
```

### Electrical (35)

#### `OnBoomBoxClearRadioByUser`
Notifies when `BoomBox.ClearRadioByUser` runs (`OnBoomBoxClearRadioByUser`).
```c#
private void OnBoomBoxClearRadioByUser(Arg arg) {  }
```

#### `OnBoomBoxClearRadioByUserId`
Notifies when `BoomBox.ClearRadioByUserId` runs (`OnBoomBoxClearRadioByUserId`).
```c#
private void OnBoomBoxClearRadioByUserId(UInt64 id) {  }
```

#### `OnBoomBoxGetStationData`
Notifies when `BoomBox.GetStationData` runs (`OnBoomBoxGetStationData`).
```c#
private void OnBoomBoxGetStationData() {  }
```

#### `OnBoomBoxLoadStations`
Notifies when `BoomBox.LoadStations` runs (`OnBoomBoxLoadStations`).
```c#
private void OnBoomBoxLoadStations() {  }
```

#### `OnBoomBoxParseServerUrlList`
Notifies when `BoomBox.ParseServerUrlList` runs (`OnBoomBoxParseServerUrlList`).
```c#
private void OnBoomBoxParseServerUrlList() {  }
```

#### `OnElectricSwitchCalculateCurrentEnergy`
Notifies when `ElectricSwitch.CalculateCurrentEnergy` runs (`OnElectricSwitchCalculateCurrentEnergy`).
```c#
private void OnElectricSwitchCalculateCurrentEnergy(Int32 inputAmount, Int32 inputSlot) {  }
```

#### `OnElectricSwitchConsumptionAmount`
Notifies when `ElectricSwitch.ConsumptionAmount` runs (`OnElectricSwitchConsumptionAmount`).
```c#
private void OnElectricSwitchConsumptionAmount() {  }
```

#### `OnElectricSwitchGetPassthroughAmount`
Notifies when `ElectricSwitch.GetPassthroughAmount` runs (`OnElectricSwitchGetPassthroughAmount`).
```c#
private void OnElectricSwitchGetPassthroughAmount(Int32 outputSlot) {  }
```

#### `OnElectricSwitchResetIOState`
Notifies when `ElectricSwitch.ResetIOState` runs (`OnElectricSwitchResetIOState`).
```c#
private void OnElectricSwitchResetIOState() {  }
```

#### `OnElectricSwitchWantsPower`
Notifies when `ElectricSwitch.WantsPower` runs (`OnElectricSwitchWantsPower`).
```c#
private void OnElectricSwitchWantsPower(Int32 inputIndex) {  }
```

#### `OnElevatorCallElevator`
Notifies when `Elevator.CallElevator` runs (`OnElevatorCallElevator`).
```c#
private void OnElevatorCallElevator() {  }
```

#### `OnElevatorConsumptionAmount`
Notifies when `Elevator.ConsumptionAmount` runs (`OnElevatorConsumptionAmount`).
```c#
private void OnElevatorConsumptionAmount() {  }
```

#### `OnElevatorOnDeployed`
Notifies when `Elevator.OnDeployed` runs (`OnElevatorOnDeployed`).
```c#
private void OnElevatorOnDeployed(BaseEntity parent, BasePlayer deployedBy, Item fromItem) {  }
```

#### `OnElevatorOpenLiftDoors`
Notifies when `Elevator.OpenLiftDoors` runs (`OnElevatorOpenLiftDoors`).
```c#
private void OnElevatorOpenLiftDoors() {  }
```

#### `OnElevatorServer_RaiseLowerElevator`
Notifies when `Elevator.Server_RaiseLowerElevator` runs (`OnElevatorServer_RaiseLowerElevator`).
```c#
private void OnElevatorServer_RaiseLowerElevator(Int32 targetFloor, Boolean relative, Boolean& wantsMoveUp) {  }
```

#### `OnNeonSignConsumptionAmount`
Notifies when `NeonSign.ConsumptionAmount` runs (`OnNeonSignConsumptionAmount`).
```c#
private void OnNeonSignConsumptionAmount() {  }
```

#### `OnNeonSignDesiredPower`
Notifies when `NeonSign.DesiredPower` runs (`OnNeonSignDesiredPower`).
```c#
private void OnNeonSignDesiredPower(Int32 inputIndex) {  }
```

#### `OnNeonSignSwitchToFrame`
Notifies when `NeonSign.SwitchToFrame` runs (`OnNeonSignSwitchToFrame`).
```c#
private void OnNeonSignSwitchToFrame(Int32 index) {  }
```

#### `OnNeonSignUpdateFromInput`
Notifies when `NeonSign.UpdateFromInput` runs (`OnNeonSignUpdateFromInput`).
```c#
private void OnNeonSignUpdateFromInput(Int32 inputAmount, Int32 inputSlot) {  }
```

#### `OnNeonSignUpdateHasPower`
Notifies when `NeonSign.UpdateHasPower` runs (`OnNeonSignUpdateHasPower`).
```c#
private void OnNeonSignUpdateHasPower(Int32 inputAmount, Int32 inputSlot) {  }
```

#### `OnRFBroadcasterCanChangeFrequency`
Notifies when `RFBroadcaster.CanChangeFrequency` runs (`OnRFBroadcasterCanChangeFrequency`).
```c#
private void OnRFBroadcasterCanChangeFrequency(BasePlayer player) {  }
```

#### `OnRFBroadcasterGetFrequency`
Notifies when `RFBroadcaster.GetFrequency` runs (`OnRFBroadcasterGetFrequency`).
```c#
private void OnRFBroadcasterGetFrequency() {  }
```

#### `OnRFBroadcasterGetMaxRange`
Notifies when `RFBroadcaster.GetMaxRange` runs (`OnRFBroadcasterGetMaxRange`).
```c#
private void OnRFBroadcasterGetMaxRange() {  }
```

#### `OnRFBroadcasterGetPosition`
Notifies when `RFBroadcaster.GetPosition` runs (`OnRFBroadcasterGetPosition`).
```c#
private void OnRFBroadcasterGetPosition() {  }
```

#### `OnRFBroadcasterRFSignalUpdate`
Notifies when `RFBroadcaster.RFSignalUpdate` runs (`OnRFBroadcasterRFSignalUpdate`).
```c#
private void OnRFBroadcasterRFSignalUpdate(Boolean on) {  }
```

#### `OnRFReceiverCanChangeFrequency`
Notifies when `RFReceiver.CanChangeFrequency` runs (`OnRFReceiverCanChangeFrequency`).
```c#
private void OnRFReceiverCanChangeFrequency(BasePlayer player) {  }
```

#### `OnRFReceiverGetFrequency`
Notifies when `RFReceiver.GetFrequency` runs (`OnRFReceiverGetFrequency`).
```c#
private void OnRFReceiverGetFrequency() {  }
```

#### `OnRFReceiverGetMaxRange`
Notifies when `RFReceiver.GetMaxRange` runs (`OnRFReceiverGetMaxRange`).
```c#
private void OnRFReceiverGetMaxRange() {  }
```

#### `OnRFReceiverGetPosition`
Notifies when `RFReceiver.GetPosition` runs (`OnRFReceiverGetPosition`).
```c#
private void OnRFReceiverGetPosition() {  }
```

#### `OnRFReceiverRFSignalUpdate`
Notifies when `RFReceiver.RFSignalUpdate` runs (`OnRFReceiverRFSignalUpdate`).
```c#
private void OnRFReceiverRFSignalUpdate(Boolean on) {  }
```

#### `OnTelephoneAnswerPhone`
Notifies when `Telephone.AnswerPhone` runs (`OnTelephoneAnswerPhone`).
```c#
private void OnTelephoneAnswerPhone(RPCMessage msg) {  }
```

#### `OnTelephoneClearCurrentUser`
Notifies when `Telephone.ClearCurrentUser` runs (`OnTelephoneClearCurrentUser`).
```c#
private void OnTelephoneClearCurrentUser(RPCMessage msg) {  }
```

#### `OnTelephoneDoServerDestroy`
Notifies when `Telephone.DoServerDestroy` runs (`OnTelephoneDoServerDestroy`).
```c#
private void OnTelephoneDoServerDestroy() {  }
```

#### `OnTelephoneInitiateCall`
Notifies when `Telephone.InitiateCall` runs (`OnTelephoneInitiateCall`).
```c#
private void OnTelephoneInitiateCall(RPCMessage msg) {  }
```

#### `OnTelephoneSetCurrentUser`
Notifies when `Telephone.SetCurrentUser` runs (`OnTelephoneSetCurrentUser`).
```c#
private void OnTelephoneSetCurrentUser(RPCMessage msg) {  }
```

### Electronic (28)

#### `OnButtonPress`
Intercepts/can cancel `PressButton.RPC_Press` runs (`OnButtonPress`).
```c#
private object? OnButtonPress(RPCMessage msg) { return null; }
```

#### `OnCardSwipe`
Intercepts/can cancel `CardReader.ServerCardSwiped` runs (`OnCardSwipe`).
```c#
private object? OnCardSwipe(RPCMessage msg) { return null; }
```

#### `OnCCTVDirectionChange`
Intercepts/can cancel `CCTV_RC.Server_SetDir` runs (`OnCCTVDirectionChange`).
```c#
private object? OnCCTVDirectionChange(RPCMessage msg) { return null; }
```

#### `OnCounterModeToggle`
Notifies when `PowerCounter.ToggleDisplayMode` runs (`OnCounterModeToggle`).
```c#
private void OnCounterModeToggle(RPCMessage msg) {  }
```

#### `OnCounterModeToggle`
Notifies when `PowerCounter.ToggleDisplayMode` runs (`OnCounterModeToggle`).
```c#
private void OnCounterModeToggle(RPCMessage msg) {  }
```

#### `OnCounterTargetChange`
Notifies when `PowerCounter.SERVER_SetTarget` runs (`OnCounterTargetChange`).
```c#
private void OnCounterTargetChange(RPCMessage msg) {  }
```

#### `OnCounterTargetChange`
Notifies when `PowerCounter.SERVER_SetTarget` runs (`OnCounterTargetChange`).
```c#
private void OnCounterTargetChange(RPCMessage msg) {  }
```

#### `OnDigitalClockAlarmsSet`
Intercepts/can cancel `DigitalClock.RPC_SetAlarms` runs (`OnDigitalClockAlarmsSet`).
```c#
private object? OnDigitalClockAlarmsSet(RPCMessage msg) { return null; }
```

#### `OnDigitalClockRing`
Intercepts/can cancel `DigitalClock.Ring` runs (`OnDigitalClockRing`).
```c#
private object? OnDigitalClockRing() { return null; }
```

#### `OnDigitalClockRingStop`
Intercepts/can cancel `DigitalClock.StopRinging` runs (`OnDigitalClockRingStop`).
```c#
private object? OnDigitalClockRingStop() { return null; }
```

#### `OnDigitalClockSetAlarms`
Intercepts/can cancel `DigitalClock.RPC_SetAlarms` runs (`OnDigitalClockSetAlarms`).
```c#
private object? OnDigitalClockSetAlarms(RPCMessage msg) { return null; }
```

#### `OnDigitalClockStopRinging`
Intercepts/can cancel `DigitalClock.StopRinging` runs (`OnDigitalClockStopRinging`).
```c#
private object? OnDigitalClockStopRinging() { return null; }
```

#### `OnEntityControl`
Intercepts/can cancel `AutoTurret.CanControl` runs (`OnEntityControl`).
```c#
private object? OnEntityControl(UInt64 playerID) { return null; }
```

#### `OnEntityControl`
Intercepts/can cancel `PoweredRemoteControlEntity.CanControl` runs (`OnEntityControl`).
```c#
private object? OnEntityControl(UInt64 playerID) { return null; }
```

#### `OnEntityControl`
Intercepts/can cancel `RemoteControlEntity.CanControl` runs (`OnEntityControl`).
```c#
private object? OnEntityControl(UInt64 playerID) { return null; }
```

#### `OnExcavatorSuppliesRequest`
Intercepts/can cancel `ExcavatorSignalComputer.RequestSupplies` runs (`OnExcavatorSuppliesRequest`).
```c#
private object? OnExcavatorSuppliesRequest(RPCMessage rpc) { return null; }
```

#### `OnExcavatorSuppliesRequested`
Notifies when `ExcavatorSignalComputer.RequestSupplies` runs (`OnExcavatorSuppliesRequested`).
```c#
private void OnExcavatorSuppliesRequested(RPCMessage rpc) {  }
```

#### `OnInputUpdate`
Intercepts/can cancel `IOEntity.UpdateFromInput` runs (`OnInputUpdate`).
```c#
private object? OnInputUpdate(Int32 inputAmount, Int32 inputSlot) { return null; }
```

#### `OnIORefCleared`
Notifies when `IOEntity/IORef.Clear` runs (`OnIORefCleared`).
```c#
private void OnIORefCleared() {  }
```

#### `OnIORefCleared`
Notifies when `IOEntity/IORef.Clear` runs (`OnIORefCleared`).
```c#
private void OnIORefCleared() {  }
```

#### `OnOutputUpdate`
Intercepts/can cancel `IOEntity.UpdateOutputs` runs (`OnOutputUpdate`).
```c#
private object? OnOutputUpdate() { return null; }
```

#### `OnPhoneNameUpdate`
Intercepts/can cancel `PhoneController.UpdatePhoneName` runs (`OnPhoneNameUpdate`).
```c#
private object? OnPhoneNameUpdate(String newName) { return null; }
```

#### `OnPhoneNameUpdated`
Notifies when `PhoneController.UpdatePhoneName` runs (`OnPhoneNameUpdated`).
```c#
private void OnPhoneNameUpdated(String newName) {  }
```

#### `OnPowergridStageChange`
Notifies when `PowergridManager.ServerTick` runs (`OnPowergridStageChange`).
```c#
private void OnPowergridStageChange() {  }
```

#### `OnPowergridStageChange`
Notifies when `PowergridManager.ServerTick` runs (`OnPowergridStageChange`).
```c#
private void OnPowergridStageChange() {  }
```

#### `OnPowergridStageChanged`
Notifies when `PowergridManager.ServerTick` runs (`OnPowergridStageChanged`).
```c#
private void OnPowergridStageChanged() {  }
```

#### `OnSensorDetect`
Notifies when `HBHFSensor.CountDetectedPlayers` runs (`OnSensorDetect`).
```c#
private void OnSensorDetect() {  }
```

#### `OnSolarPanelSunUpdate`
Intercepts/can cancel `SolarPanel.SunUpdate` runs (`OnSolarPanelSunUpdate`).
```c#
private object? OnSolarPanelSunUpdate() { return null; }
```

### Elevator (6)

#### `CanElevatorLiftMove`
Intercepts/can cancel `ElevatorLift.CanMove` runs (`CanElevatorLiftMove`).
```c#
private object? CanElevatorLiftMove() { return null; }
```

#### `OnElevatorButtonPress`
Intercepts/can cancel `ElevatorLift.Server_RaiseLowerFloor` runs (`OnElevatorButtonPress`).
```c#
private object? OnElevatorButtonPress(RPCMessage msg) { return null; }
```

#### `OnElevatorCall`
Intercepts/can cancel `Elevator.<CallElevator>b__26_0` runs (`OnElevatorCall`).
```c#
private object? OnElevatorCall(Elevator elevatorEnt) { return null; }
```

#### `OnElevatorMove`
Notifies when `Elevator.RequestMoveLiftTo` runs (`OnElevatorMove`).
```c#
private void OnElevatorMove(Int32 targetFloor, Single& timeToTravel, Elevator fromElevator) {  }
```

#### `OnLiftUse`
Intercepts/can cancel `Lift.RPC_UseLift` runs (`OnLiftUse`).
```c#
private object? OnLiftUse(RPCMessage rpc) { return null; }
```

#### `OnLiftUse`
Intercepts/can cancel `ProceduralLift.RPC_UseLift` runs (`OnLiftUse`).
```c#
private object? OnLiftUse(RPCMessage rpc) { return null; }
```

### Entity (128)

#### `CanEntityBeHostile`
Intercepts/can cancel `BaseCombatEntity.IsHostile` runs (`CanEntityBeHostile`).
```c#
private object? CanEntityBeHostile() { return null; }
```

#### `CanEntityBeHostile`
Intercepts/can cancel `BasePlayer.IsHostile` runs (`CanEntityBeHostile`).
```c#
private object? CanEntityBeHostile() { return null; }
```

#### `CanExplosiveStick`
Intercepts/can cancel `TimedExplosive.CanStickTo` runs (`CanExplosiveStick`).
```c#
private object? CanExplosiveStick(BaseEntity entity) { return null; }
```

#### `CanLootEntity`
Intercepts/can cancel `WorldItem.RPC_OpenLoot` runs (`CanLootEntity`).
```c#
private object? CanLootEntity(RPCMessage rpc) { return null; }
```

#### `CanMannequinChangePose`
Intercepts/can cancel `Mannequin.Server_ChangePose` runs (`CanMannequinChangePose`).
```c#
private object? CanMannequinChangePose(RPCMessage msg) { return null; }
```

#### `CanMannequinSwap`
Intercepts/can cancel `Mannequin.Server_RequestSwap` runs (`CanMannequinSwap`).
```c#
private object? CanMannequinSwap(RPCMessage msg) { return null; }
```

#### `CanSamSiteShoot`
Intercepts/can cancel `SamSite.WeaponTick` runs (`CanSamSiteShoot`).
```c#
private object? CanSamSiteShoot() { return null; }
```

#### `CanSeeStash`
Intercepts/can cancel `BasePlayer.CheckStashRevealInvoke` runs (`CanSeeStash`).
```c#
private object? CanSeeStash() { return null; }
```

#### `CanWaterBallSplash`
Intercepts/can cancel `WaterBall.DoSplash` runs (`CanWaterBallSplash`).
```c#
private object? CanWaterBallSplash(Vector3 position, Single radius, ItemDefinition liquidDef, Int32 amount, Boolean funWater) { return null; }
```

#### `IOnBaseCombatEntityHurt`
Intercepts/can cancel `BaseCombatEntity.Hurt` runs (`IOnBaseCombatEntityHurt`).
```c#
private object? IOnBaseCombatEntityHurt(Single amount) { return null; }
```

#### `IOnEntitySaved`
Notifies when `BaseNetworkable.ToStream` runs (`IOnEntitySaved`).
```c#
private void IOnEntitySaved(Stream stream, SaveInfo saveInfo) {  }
```

#### `OnAirdrop`
Notifies when `CargoPlane.UpdateDropPosition` runs (`OnAirdrop`).
```c#
private void OnAirdrop(Vector3 newDropPosition) {  }
```

#### `OnAnalysisComplete`
Notifies when `SurveyCrater.AnalysisComplete` runs (`OnAnalysisComplete`).
```c#
private void OnAnalysisComplete(RPCMessage msg) {  }
```

#### `OnArcadeAddScore`
Notifies when `BaseArcadeMachine.AddScore` runs (`OnArcadeAddScore`).
```c#
private void OnArcadeAddScore(BasePlayer player, Int32 score) {  }
```

#### `OnArcadeScoreAdded`
Notifies when `BaseArcadeMachine.AddScore` runs (`OnArcadeScoreAdded`).
```c#
private void OnArcadeScoreAdded(BasePlayer player, Int32 score) {  }
```

#### `OnBedMade`
Notifies when `SleepingBag.RPC_MakeBed` runs (`OnBedMade`).
```c#
private void OnBedMade(RPCMessage msg) {  }
```

#### `OnBigWheelLoss`
Notifies when `BigWheelGame.Payout` runs (`OnBigWheelLoss`).
```c#
private void OnBigWheelLoss() {  }
```

#### `OnBigWheelWin`
Notifies when `BigWheelGame.Payout` runs (`OnBigWheelWin`).
```c#
private void OnBigWheelWin() {  }
```

#### `OnBuildingPrivilege`
Intercepts/can cancel `BaseEntity.GetBuildingPrivilege` runs (`OnBuildingPrivilege`).
```c#
private object? OnBuildingPrivilege(OBB obb, Boolean cached, Single cacheDuration, BuildingPrivlidge exclude, Boolean ignorePosition) { return null; }
```

#### `OnCargoPlaneSignaled`
Notifies when `SupplySignal.Explode` runs (`OnCargoPlaneSignaled`).
```c#
private void OnCargoPlaneSignaled() {  }
```

#### `OnCargoShipApproachingHarbor`
Notifies when `CargoShip.StartHarborApproach` runs (`OnCargoShipApproachingHarbor`).
```c#
private void OnCargoShipApproachingHarbor() {  }
```

#### `OnCargoShipArrivedAtHarbor`
Notifies when `CargoShip.OnArrivedAtHarbor` runs (`OnCargoShipArrivedAtHarbor`).
```c#
private void OnCargoShipArrivedAtHarbor() {  }
```

#### `OnCargoShipEgress`
Intercepts/can cancel `CargoShip.StartEgress` runs (`OnCargoShipEgress`).
```c#
private object? OnCargoShipEgress() { return null; }
```

#### `OnCargoShipHarborApproach`
Intercepts/can cancel `CargoShip.StartHarborApproach` runs (`OnCargoShipHarborApproach`).
```c#
private object? OnCargoShipHarborApproach(CargoNotifier cn) { return null; }
```

#### `OnCargoShipHarborArrived`
Notifies when `CargoShip.OnArrivedAtHarbor` runs (`OnCargoShipHarborArrived`).
```c#
private void OnCargoShipHarborArrived() {  }
```

#### `OnCargoShipHarborLeave`
Notifies when `CargoShip.LeaveHarbor` runs (`OnCargoShipHarborLeave`).
```c#
private void OnCargoShipHarborLeave() {  }
```

#### `OnCargoShipLeavingHarbor`
Notifies when `CargoShip.LeaveHarbor` runs (`OnCargoShipLeavingHarbor`).
```c#
private void OnCargoShipLeavingHarbor() {  }
```

#### `OnCargoShipSpawnCrate`
Intercepts/can cancel `CargoShip.RespawnLoot` runs (`OnCargoShipSpawnCrate`).
```c#
private object? OnCargoShipSpawnCrate() { return null; }
```

#### `OnContainerDropItems`
Intercepts/can cancel `DropUtil.DropItems` runs (`OnContainerDropItems`).
```c#
private object? OnContainerDropItems(ItemContainer container, Vector3 position, Boolean scatter) { return null; }
```

#### `OnCrateDropped`
Notifies when `HackableLockedCrate.SetWasDropped` runs (`OnCrateDropped`).
```c#
private void OnCrateDropped() {  }
```

#### `OnCrateHack`
Notifies when `HackableLockedCrate.StartHacking` runs (`OnCrateHack`).
```c#
private void OnCrateHack() {  }
```

#### `OnCrateHackEnd`
Notifies when `HackableLockedCrate.HackProgress` runs (`OnCrateHackEnd`).
```c#
private void OnCrateHackEnd() {  }
```

#### `OnCrateLanded`
Notifies when `HackableLockedCrate.LandCheck` runs (`OnCrateLanded`).
```c#
private void OnCrateLanded() {  }
```

#### `OnCrateLaptopAttack`
Intercepts/can cancel `HackableLockedCrate.OnAttacked` runs (`OnCrateLaptopAttack`).
```c#
private object? OnCrateLaptopAttack(HitInfo info) { return null; }
```

#### `OnCrateSpawned`
Notifies when `PatrolHelicopter.OnDied` runs (`OnCrateSpawned`).
```c#
private void OnCrateSpawned(HitInfo info) {  }
```

#### `OnCrateSpawned`
Notifies when `BradleyAPC.OnDied` runs (`OnCrateSpawned`).
```c#
private void OnCrateSpawned(HitInfo info) {  }
```

#### `OnDebrisSpawn`
Intercepts/can cancel `DecayEntity.SpawnDebris` runs (`OnDebrisSpawn`).
```c#
private object? OnDebrisSpawn(Vector3 localPos, Quaternion rot, Boolean dropToTerrain) { return null; }
```

#### `OnDecayDamage`
Intercepts/can cancel `DecayEntity.OnDecay` runs (`OnDecayDamage`).
```c#
private object? OnDecayDamage(Decay decay, Single decayDeltaTime) { return null; }
```

#### `OnDecayHeal`
Intercepts/can cancel `DecayEntity.OnDecay` runs (`OnDecayHeal`).
```c#
private object? OnDecayHeal(Decay decay, Single decayDeltaTime) { return null; }
```

#### `OnDieselEngineToggle`
Intercepts/can cancel `DieselEngine.EngineSwitch` runs (`OnDieselEngineToggle`).
```c#
private object? OnDieselEngineToggle(RPCMessage msg) { return null; }
```

#### `OnDieselEngineToggled`
Notifies when `DieselEngine.EngineOff` runs (`OnDieselEngineToggled`).
```c#
private void OnDieselEngineToggled() {  }
```

#### `OnDieselEngineToggled`
Notifies when `DieselEngine.EngineOn` runs (`OnDieselEngineToggled`).
```c#
private void OnDieselEngineToggled() {  }
```

#### `OnEntityActiveCheck`
Intercepts/can cancel `BaseEntity/RPC_Server/IsActiveItem.Test` runs (`OnEntityActiveCheck`).
```c#
private object? OnEntityActiveCheck(System.UInt32, System.String, BaseEntity, BasePlayer) { return null; }
```

#### `OnEntityCrateSpawned`
Notifies when `PatrolHelicopter.OnDied` runs (`OnEntityCrateSpawned`).
```c#
private void OnEntityCrateSpawned(HitInfo info) {  }
```

#### `OnEntityDeath`
Notifies when `ResourceEntity.OnDied` runs (`OnEntityDeath`).
```c#
private void OnEntityDeath(HitInfo info) {  }
```

#### `OnEntityDeath`
Notifies when `MonumentBlocker.OnDied` runs (`OnEntityDeath`).
```c#
private void OnEntityDeath(HitInfo info) {  }
```

#### `OnEntityDeath`
Notifies when `BaseCombatEntity.Die` runs (`OnEntityDeath`).
```c#
private void OnEntityDeath(HitInfo info) {  }
```

#### `OnEntityDestroy`
Intercepts/can cancel `CH47HelicopterAIController.OnDied` runs (`OnEntityDestroy`).
```c#
private object? OnEntityDestroy(HitInfo info) { return null; }
```

#### `OnEntityDestroy`
Intercepts/can cancel `BradleyAPC.OnDied` runs (`OnEntityDestroy`).
```c#
private object? OnEntityDestroy(HitInfo info) { return null; }
```

#### `OnEntityDismounted`
Notifies when `BaseMountable.DismountPlayer` runs (`OnEntityDismounted`).
```c#
private void OnEntityDismounted(BasePlayer player, Boolean lite) {  }
```

#### `OnEntityDismounted`
Notifies when `BaseMountable.DismountPlayer` runs (`OnEntityDismounted`).
```c#
private void OnEntityDismounted(BasePlayer player, Boolean lite) {  }
```

#### `OnEntityDistanceCheck`
Intercepts/can cancel `BaseEntity/RPC_Server/MaxDistance.Test` runs (`OnEntityDistanceCheck`).
```c#
private object? OnEntityDistanceCheck(System.UInt32, System.String, BaseEntity, BasePlayer, System.Single, System.Boolean) { return null; }
```

#### `OnEntityEnter`
Intercepts/can cancel `TriggerBase.OnEntityEnter` runs (`OnEntityEnter`).
```c#
private object? OnEntityEnter(BaseEntity ent) { return null; }
```

#### `OnEntityEnter`
Intercepts/can cancel `TriggerComfort.OnEntityEnter` runs (`OnEntityEnter`).
```c#
private object? OnEntityEnter(BaseEntity ent) { return null; }
```

#### `OnEntityFlagsChanged`
Notifies when `BaseEntity.OnFlagsChanged` runs (`OnEntityFlagsChanged`).
```c#
private void OnEntityFlagsChanged(Flags old, Flags next) {  }
```

#### `OnEntityFlagsNetworkUpdate`
Intercepts/can cancel `BaseEntity.SendNetworkUpdate_Flags` runs (`OnEntityFlagsNetworkUpdate`).
```c#
private object? OnEntityFlagsNetworkUpdate() { return null; }
```

#### `OnEntityFromOwnerCheck`
Intercepts/can cancel `BaseEntity/RPC_Server/FromOwner.Test` runs (`OnEntityFromOwnerCheck`).
```c#
private object? OnEntityFromOwnerCheck(System.UInt32, System.String, BaseEntity, BasePlayer) { return null; }
```

#### `OnEntityGibsCreated`
Notifies when `ServerGib.CreateGibs` runs (`OnEntityGibsCreated`).
```c#
private void OnEntityGibsCreated(String entityToCreatePath, GameObject creator, GameObject gibSource, Vector3 inheritVelocity, Single spreadVelocity) {  }
```

#### `OnEntityGroundMissing`
Intercepts/can cancel `DestroyOnGroundMissing.OnGroundMissing` runs (`OnEntityGroundMissing`).
```c#
private object? OnEntityGroundMissing() { return null; }
```

#### `OnEntityKill`
Intercepts/can cancel `BaseNetworkable.Kill` runs (`OnEntityKill`).
```c#
private object? OnEntityKill(DestroyMode mode, Boolean callOnKilled) { return null; }
```

#### `OnEntityLeave`
Intercepts/can cancel `TriggerBase.OnEntityLeave` runs (`OnEntityLeave`).
```c#
private object? OnEntityLeave(BaseEntity ent) { return null; }
```

#### `OnEntityLeave`
Intercepts/can cancel `TriggerComfort.OnEntityLeave` runs (`OnEntityLeave`).
```c#
private object? OnEntityLeave(BaseEntity ent) { return null; }
```

#### `OnEntityLoaded`
Notifies when `BaseNetworkable.Load` runs (`OnEntityLoaded`).
```c#
private void OnEntityLoaded(LoadInfo info) {  }
```

#### `OnEntityMarkHostile`
Intercepts/can cancel `BaseCombatEntity.MarkHostileFor` runs (`OnEntityMarkHostile`).
```c#
private object? OnEntityMarkHostile(Single duration) { return null; }
```

#### `OnEntityMarkHostile`
Intercepts/can cancel `BasePlayer.MarkHostileFor` runs (`OnEntityMarkHostile`).
```c#
private object? OnEntityMarkHostile(Single duration) { return null; }
```

#### `OnEntityPickedUp`
Notifies when `BaseCombatEntity.OnPickedUp` runs (`OnEntityPickedUp`).
```c#
private void OnEntityPickedUp(Item createdItem, BasePlayer player) {  }
```

#### `OnEntitySnapshot`
Intercepts/can cancel `BaseNetworkable.SendAsSnapshot` runs (`OnEntitySnapshot`).
```c#
private object? OnEntitySnapshot(Connection connection, Boolean ordered) { return null; }
```

#### `OnEntitySnapshot`
Intercepts/can cancel `BasePlayer.SendEntitySnapshot` runs (`OnEntitySnapshot`).
```c#
private object? OnEntitySnapshot(BaseNetworkable ent) { return null; }
```

#### `OnEntitySnapshot`
Intercepts/can cancel `BaseNetworkable.SendAsSnapshot` runs (`OnEntitySnapshot`).
```c#
private object? OnEntitySnapshot(Connection connection, NetWrite write, ThreadSafeTime& time, Boolean ordered) { return null; }
```

#### `OnEntitySpawned`
Notifies when `BaseNetworkable.Spawn` runs (`OnEntitySpawned`).
```c#
private void OnEntitySpawned() {  }
```

#### `OnEntityStabilityCheck`
Intercepts/can cancel `StabilityEntity.StabilityCheck` runs (`OnEntityStabilityCheck`).
```c#
private object? OnEntityStabilityCheck() { return null; }
```

#### `OnEntityTakeDamage`
Intercepts/can cancel `ResourceEntity.OnAttacked` runs (`OnEntityTakeDamage`).
```c#
private object? OnEntityTakeDamage(HitInfo info) { return null; }
```

#### `OnEntityTakeDamage`
Intercepts/can cancel `MonumentBlocker.OnAttacked` runs (`OnEntityTakeDamage`).
```c#
private object? OnEntityTakeDamage(HitInfo info) { return null; }
```

#### `OnEntityTakeDamage`
Intercepts/can cancel `Rust.Ai.Gen2.LivestockAnimal.Hurt` runs (`OnEntityTakeDamage`).
```c#
private object? OnEntityTakeDamage(HitInfo info) { return null; }
```

#### `OnEntityVisibilityCheck`
Intercepts/can cancel `BaseEntity/RPC_Server/IsVisible.Test` runs (`OnEntityVisibilityCheck`).
```c#
private object? OnEntityVisibilityCheck(System.UInt32, System.String, BaseEntity, BasePlayer, System.Single) { return null; }
```

#### `OnEventTrigger`
Intercepts/can cancel `TriggeredEventPrefab.RunEvent` runs (`OnEventTrigger`).
```c#
private object? OnEventTrigger() { return null; }
```

#### `OnFreeableContainerRelease`
Intercepts/can cancel `FreeableLootContainer.Release` runs (`OnFreeableContainerRelease`).
```c#
private object? OnFreeableContainerRelease(BasePlayer ply) { return null; }
```

#### `OnFreeableContainerReleased`
Notifies when `FreeableLootContainer.Release` runs (`OnFreeableContainerReleased`).
```c#
private void OnFreeableContainerReleased(BasePlayer ply) {  }
```

#### `OnFreeableContainerReleaseStarted`
Notifies when `FreeableLootContainer.RPC_FreeCrateTimer` runs (`OnFreeableContainerReleaseStarted`).
```c#
private void OnFreeableContainerReleaseStarted(RPCMessage msg) {  }
```

#### `OnGibsSpawned`
Notifies when `ServerGib.CreateGibs` runs (`OnGibsSpawned`).
```c#
private void OnGibsSpawned(String entityToCreatePath, GameObject creator, GameObject gibSource, Vector3 inheritVelocity, Single spreadVelocity) {  }
```

#### `OnHotAirBalloonToggle`
Intercepts/can cancel `HotAirBalloon.EngineSwitch` runs (`OnHotAirBalloonToggle`).
```c#
private object? OnHotAirBalloonToggle(RPCMessage msg) { return null; }
```

#### `OnHotAirBalloonToggled`
Notifies when `HotAirBalloon.EngineSwitch` runs (`OnHotAirBalloonToggled`).
```c#
private void OnHotAirBalloonToggled(RPCMessage msg) {  }
```

#### `OnHotAirBalloonToggled`
Notifies when `HotAirBalloon.EngineSwitch` runs (`OnHotAirBalloonToggled`).
```c#
private void OnHotAirBalloonToggled(RPCMessage msg) {  }
```

#### `OnLiquidVesselFill`
Intercepts/can cancel `BaseLiquidVessel.FillCheck` runs (`OnLiquidVesselFill`).
```c#
private object? OnLiquidVesselFill() { return null; }
```

#### `OnMixingTableFinished`
Notifies when `MixingTable.ProduceItem` runs (`OnMixingTableFinished`).
```c#
private void OnMixingTableFinished(Recipe recipe, Int32 quantity) {  }
```

#### `OnMixingTableToggle`
Intercepts/can cancel `MixingTable.SVSwitch` runs (`OnMixingTableToggle`).
```c#
private object? OnMixingTableToggle(RPCMessage msg) { return null; }
```

#### `OnNoGoZoneAdded`
Intercepts/can cancel `PatrolHelicopterAI.NoGoZoneAdded` runs (`OnNoGoZoneAdded`).
```c#
private object? OnNoGoZoneAdded(DangerZone zone) { return null; }
```

#### `OnOvenCook`
Intercepts/can cancel `BaseOven.Cook` runs (`OnOvenCook`).
```c#
private object? OnOvenCook(Single deltaTime) { return null; }
```

#### `OnOvenCooked`
Notifies when `BaseOven.Cook` runs (`OnOvenCooked`).
```c#
private void OnOvenCooked(Single deltaTime) {  }
```

#### `OnOvenStart`
Intercepts/can cancel `BaseOven.StartCooking` runs (`OnOvenStart`).
```c#
private object? OnOvenStart() { return null; }
```

#### `OnOvenStarted`
Notifies when `BaseOven.StartCooking` runs (`OnOvenStarted`).
```c#
private void OnOvenStarted() {  }
```

#### `OnOvenTemperature`
Intercepts/can cancel `BaseOven.GetTemperature` runs (`OnOvenTemperature`).
```c#
private object? OnOvenTemperature(Int32 slot) { return null; }
```

#### `OnOvenToggle`
Intercepts/can cancel `BaseOven.SVSwitch` runs (`OnOvenToggle`).
```c#
private object? OnOvenToggle(RPCMessage msg) { return null; }
```

#### `OnPatrolHelicopterKill`
Intercepts/can cancel `PatrolHelicopter.Hurt` runs (`OnPatrolHelicopterKill`).
```c#
private object? OnPatrolHelicopterKill(HitInfo info) { return null; }
```

#### `OnPatrolHelicopterTakeDamage`
Intercepts/can cancel `PatrolHelicopter.Hurt` runs (`OnPatrolHelicopterTakeDamage`).
```c#
private object? OnPatrolHelicopterTakeDamage(HitInfo info) { return null; }
```

#### `OnPhotoCapture`
Intercepts/can cancel `InstantCameraTool.TakePhoto` runs (`OnPhotoCapture`).
```c#
private object? OnPhotoCapture(RPCMessage msg) { return null; }
```

#### `OnPhotoCaptured`
Notifies when `InstantCameraTool.TakePhoto` runs (`OnPhotoCaptured`).
```c#
private void OnPhotoCaptured(RPCMessage msg) {  }
```

#### `OnPlanterBoxFertilize`
Intercepts/can cancel `PlanterBox.FertilizeGrowables` runs (`OnPlanterBoxFertilize`).
```c#
private object? OnPlanterBoxFertilize() { return null; }
```

#### `OnReactiveTargetReset`
Notifies when `ReactiveTarget.ResetTarget` runs (`OnReactiveTargetReset`).
```c#
private void OnReactiveTargetReset() {  }
```

#### `OnRecyclerToggle`
Intercepts/can cancel `Recycler.SVSwitch` runs (`OnRecyclerToggle`).
```c#
private object? OnRecyclerToggle(RPCMessage msg) { return null; }
```

#### `OnRemoteIdentifierUpdate`
Intercepts/can cancel `PoweredRemoteControlEntity.UpdateIdentifier` runs (`OnRemoteIdentifierUpdate`).
```c#
private object? OnRemoteIdentifierUpdate(String newID, Boolean clientSend) { return null; }
```

#### `OnSamSiteModeToggle`
Intercepts/can cancel `SamSite.ToggleDefenderMode` runs (`OnSamSiteModeToggle`).
```c#
private object? OnSamSiteModeToggle(RPCMessage msg) { return null; }
```

#### `OnSamSiteTarget`
Notifies when `SamSite.TargetScan` runs (`OnSamSiteTarget`).
```c#
private void OnSamSiteTarget() {  }
```

#### `OnSamSiteTargetScan`
Notifies when `SamSite.TargetScan` runs (`OnSamSiteTargetScan`).
```c#
private void OnSamSiteTargetScan() {  }
```

#### `OnSleepingBagDestroy`
Notifies when `SleepingBag.DestroyBag` runs (`OnSleepingBagDestroy`).
```c#
private void OnSleepingBagDestroy(UInt64 userID, NetworkableId sleepingBag) {  }
```

#### `OnSleepingBagDestroyed`
Notifies when `SleepingBag.DestroyBag` runs (`OnSleepingBagDestroyed`).
```c#
private void OnSleepingBagDestroyed(UInt64 userID, NetworkableId sleepingBag) {  }
```

#### `OnSleepingBagValidCheck`
Intercepts/can cancel `SleepingBag.ValidForPlayer` runs (`OnSleepingBagValidCheck`).
```c#
private object? OnSleepingBagValidCheck(UInt64 playerID, Boolean ignoreTimers) { return null; }
```

#### `OnSpawnDebris`
Intercepts/can cancel `DecayEntity.SpawnDebris` runs (`OnSpawnDebris`).
```c#
private object? OnSpawnDebris(Vector3 localPos, Quaternion rot, Boolean dropToTerrain) { return null; }
```

#### `OnSprayRemove`
Intercepts/can cancel `SprayCanSpray.Server_RequestWaterClear` runs (`OnSprayRemove`).
```c#
private object? OnSprayRemove(RPCMessage msg) { return null; }
```

#### `OnSprinklerSplashed`
Notifies when `Sprinkler.DoSplash` runs (`OnSprinklerSplashed`).
```c#
private void OnSprinklerSplashed() {  }
```

#### `OnStashExposed`
Notifies when `BasePlayer.CheckStashRevealInvoke` runs (`OnStashExposed`).
```c#
private void OnStashExposed() {  }
```

#### `OnStashHidden`
Notifies when `StashContainer.RPC_HideStash` runs (`OnStashHidden`).
```c#
private void OnStashHidden(RPCMessage rpc) {  }
```

#### `OnStashOcclude`
Intercepts/can cancel `StashContainer.DoOccludedCheck` runs (`OnStashOcclude`).
```c#
private object? OnStashOcclude() { return null; }
```

#### `OnSupplyDropDropped`
Notifies when `CargoPlane.Update` runs (`OnSupplyDropDropped`).
```c#
private void OnSupplyDropDropped() {  }
```

#### `OnSupplyDropLanded`
Notifies when `SupplyDrop.OnCollisionEnter` runs (`OnSupplyDropLanded`).
```c#
private void OnSupplyDropLanded(Collision collision) {  }
```

#### `OnSwitchToggle`
Intercepts/can cancel `ElectricSwitch.RPC_Switch` runs (`OnSwitchToggle`).
```c#
private object? OnSwitchToggle(RPCMessage msg) { return null; }
```

#### `OnSwitchToggle`
Intercepts/can cancel `FuelGenerator.RPC_EngineSwitch` runs (`OnSwitchToggle`).
```c#
private object? OnSwitchToggle(RPCMessage msg) { return null; }
```

#### `OnSwitchToggle`
Intercepts/can cancel `IndustrialConveyor.SvSwitch` runs (`OnSwitchToggle`).
```c#
private object? OnSwitchToggle(RPCMessage msg) { return null; }
```

#### `OnSwitchToggled`
Notifies when `ElectricSwitch.RPC_Switch` runs (`OnSwitchToggled`).
```c#
private void OnSwitchToggled(RPCMessage msg) {  }
```

#### `OnSwitchToggled`
Notifies when `FuelGenerator.RPC_EngineSwitch` runs (`OnSwitchToggled`).
```c#
private void OnSwitchToggled(RPCMessage msg) {  }
```

#### `OnSwitchToggled`
Notifies when `IndustrialConveyor.SvSwitch` runs (`OnSwitchToggled`).
```c#
private void OnSwitchToggled(RPCMessage msg) {  }
```

#### `OnTreeMarkerHit`
Intercepts/can cancel `TreeEntity.DidHitMarker` runs (`OnTreeMarkerHit`).
```c#
private object? OnTreeMarkerHit(HitInfo info) { return null; }
```

#### `OnWaterCollect`
Intercepts/can cancel `WaterCatcher.CollectWater` runs (`OnWaterCollect`).
```c#
private object? OnWaterCollect() { return null; }
```

#### `OnWaterCollect`
Intercepts/can cancel `WaterPump.CreateWater` runs (`OnWaterCollect`).
```c#
private object? OnWaterCollect() { return null; }
```

#### `OnWaterPurified`
Notifies when `WaterPurifier.ConvertWater` runs (`OnWaterPurified`).
```c#
private void OnWaterPurified(Single timeCooked) {  }
```

#### `OnWaterPurify`
Intercepts/can cancel `WaterPurifier.ConvertWater` runs (`OnWaterPurify`).
```c#
private object? OnWaterPurify(Single timeCooked) { return null; }
```

#### `OnWindmillUpdate`
Intercepts/can cancel `ElectricWindmill.WindUpdate` runs (`OnWindmillUpdate`).
```c#
private object? OnWindmillUpdate() { return null; }
```

#### `OnWindmillUpdated`
Notifies when `ElectricWindmill.WindUpdate` runs (`OnWindmillUpdated`).
```c#
private void OnWindmillUpdated() {  }
```

### Event (10)

#### `OnCargoShipdebug_cargo_status`
Notifies when `CargoShip.debug_cargo_status` runs (`OnCargoShipdebug_cargo_status`).
```c#
private void OnCargoShipdebug_cargo_status(Arg arg) {  }
```

#### `OnCargoShipdebug_info`
Notifies when `CargoShip.debug_info` runs (`OnCargoShipdebug_info`).
```c#
private void OnCargoShipdebug_info(Arg arg) {  }
```

#### `OnCargoShipegress`
Notifies when `CargoShip.egress` runs (`OnCargoShipegress`).
```c#
private void OnCargoShipegress(Arg arg) {  }
```

#### `OnCargoShipGetCargoApproachPath`
Notifies when `CargoShip.GetCargoApproachPath` runs (`OnCargoShipGetCargoApproachPath`).
```c#
private void OnCargoShipGetCargoApproachPath(Int32 index) {  }
```

#### `OnCargoShipGetNetworkTime`
Notifies when `CargoShip.GetNetworkTime` runs (`OnCargoShipGetNetworkTime`).
```c#
private void OnCargoShipGetNetworkTime() {  }
```

#### `OnHackableLockedCrateCreateMapMarker`
Notifies when `HackableLockedCrate.CreateMapMarker` runs (`OnHackableLockedCrateCreateMapMarker`).
```c#
private void OnHackableLockedCrateCreateMapMarker(Single durationMinutes) {  }
```

#### `OnHackableLockedCrateHasBeenLooted`
Notifies when `HackableLockedCrate.HasBeenLooted` runs (`OnHackableLockedCrateHasBeenLooted`).
```c#
private void OnHackableLockedCrateHasBeenLooted() {  }
```

#### `OnHackableLockedCrateIsBeingHacked`
Notifies when `HackableLockedCrate.IsBeingHacked` runs (`OnHackableLockedCrateIsBeingHacked`).
```c#
private void OnHackableLockedCrateIsBeingHacked() {  }
```

#### `OnHackableLockedCrateIsFullyHacked`
Notifies when `HackableLockedCrate.IsFullyHacked` runs (`OnHackableLockedCrateIsFullyHacked`).
```c#
private void OnHackableLockedCrateIsFullyHacked() {  }
```

#### `OnHackableLockedCrateRefreshDecay`
Notifies when `HackableLockedCrate.RefreshDecay` runs (`OnHackableLockedCrateRefreshDecay`).
```c#
private void OnHackableLockedCrateRefreshDecay() {  }
```

### Farming (20)

#### `OnGrowableEntityCalculateLightQuality`
Notifies when `GrowableEntity.CalculateLightQuality` runs (`OnGrowableEntityCalculateLightQuality`).
```c#
private void OnGrowableEntityCalculateLightQuality(Boolean forceArtificalUpdate) {  }
```

#### `OnGrowableEntityCalculateQualities`
Notifies when `GrowableEntity.CalculateQualities` runs (`OnGrowableEntityCalculateQualities`).
```c#
private void OnGrowableEntityCalculateQualities(Boolean firstTime, Boolean forceArtificialLightUpdates, Boolean forceArtificialTemperatureUpdates) {  }
```

#### `OnGrowableEntityCalculateQualities_Water`
Notifies when `GrowableEntity.CalculateQualities_Water` runs (`OnGrowableEntityCalculateQualities_Water`).
```c#
private void OnGrowableEntityCalculateQualities_Water() {  }
```

#### `OnGrowableEntityQueueForQualityUpdate`
Notifies when `GrowableEntity.QueueForQualityUpdate` runs (`OnGrowableEntityQueueForQualityUpdate`).
```c#
private void OnGrowableEntityQueueForQualityUpdate() {  }
```

#### `OnGrowableEntitySetGodQuality`
Notifies when `GrowableEntity.SetGodQuality` runs (`OnGrowableEntitySetGodQuality`).
```c#
private void OnGrowableEntitySetGodQuality(Boolean qual) {  }
```

#### `OnPlanterBoxDoServerDestroy`
Notifies when `PlanterBox.DoServerDestroy` runs (`OnPlanterBoxDoServerDestroy`).
```c#
private void OnPlanterBoxDoServerDestroy() {  }
```

#### `OnPlanterBoxOnDeployed`
Notifies when `PlanterBox.OnDeployed` runs (`OnPlanterBoxOnDeployed`).
```c#
private void OnPlanterBoxOnDeployed(BaseEntity parent, BasePlayer deployedBy, Item fromItem) {  }
```

#### `OnPlanterBoxOnItemAddedOrRemoved`
Notifies when `PlanterBox.OnItemAddedOrRemoved` runs (`OnPlanterBoxOnItemAddedOrRemoved`).
```c#
private void OnPlanterBoxOnItemAddedOrRemoved(Item item, Boolean added, BasePlayer sourcePlayer) {  }
```

#### `OnPlanterBoxOnParentChanging`
Notifies when `PlanterBox.OnParentChanging` runs (`OnPlanterBoxOnParentChanging`).
```c#
private void OnPlanterBoxOnParentChanging(BaseEntity oldParent, BaseEntity newParent) {  }
```

#### `OnPlanterBoxSetupTimeCaches`
Notifies when `PlanterBox.SetupTimeCaches` runs (`OnPlanterBoxSetupTimeCaches`).
```c#
private void OnPlanterBoxSetupTimeCaches() {  }
```

#### `OnSprinklerCalculateCurrentEnergy`
Notifies when `Sprinkler.CalculateCurrentEnergy` runs (`OnSprinklerCalculateCurrentEnergy`).
```c#
private void OnSprinklerCalculateCurrentEnergy(Int32 inputAmount, Int32 inputSlot) {  }
```

#### `OnSprinklerConsumptionAmount`
Notifies when `Sprinkler.ConsumptionAmount` runs (`OnSprinklerConsumptionAmount`).
```c#
private void OnSprinklerConsumptionAmount() {  }
```

#### `OnSprinklerDesiredPower`
Notifies when `Sprinkler.DesiredPower` runs (`OnSprinklerDesiredPower`).
```c#
private void OnSprinklerDesiredPower(Int32 inputIndex) {  }
```

#### `OnSprinklerIOStateChanged`
Notifies when `Sprinkler.IOStateChanged` runs (`OnSprinklerIOStateChanged`).
```c#
private void OnSprinklerIOStateChanged(Int32 inputAmount, Int32 inputSlot) {  }
```

#### `OnSprinklerUpdateHasPower`
Notifies when `Sprinkler.UpdateHasPower` runs (`OnSprinklerUpdateHasPower`).
```c#
private void OnSprinklerUpdateHasPower(Int32 inputAmount, Int32 inputSlot) {  }
```

#### `OnWaterPurifierDoServerDestroy`
Notifies when `WaterPurifier.DoServerDestroy` runs (`OnWaterPurifierDoServerDestroy`).
```c#
private void OnWaterPurifierDoServerDestroy() {  }
```

#### `OnWaterPurifierIChildIOEntityProvider.get_ChildIOEntityAnchor`
Notifies when `WaterPurifier.IChildIOEntityProvider.get_ChildIOEntityAnchor` runs (`OnWaterPurifierIChildIOEntityProvider.get_ChildIOEntityAnchor`).
```c#
private void OnWaterPurifierIChildIOEntityProvider.get_ChildIOEntityAnchor() {  }
```

#### `OnWaterPurifierIChildIOEntityProvider.get_ChildIOEntityPrefab`
Notifies when `WaterPurifier.IChildIOEntityProvider.get_ChildIOEntityPrefab` runs (`OnWaterPurifierIChildIOEntityProvider.get_ChildIOEntityPrefab`).
```c#
private void OnWaterPurifierIChildIOEntityProvider.get_ChildIOEntityPrefab() {  }
```

#### `OnWaterPurifierIsBoiling`
Notifies when `WaterPurifier.IsBoiling` runs (`OnWaterPurifierIsBoiling`).
```c#
private void OnWaterPurifierIsBoiling() {  }
```

#### `OnWaterPurifierSpawnStorageEnt`
Notifies when `WaterPurifier.SpawnStorageEnt` runs (`OnWaterPurifierSpawnStorageEnt`).
```c#
private void OnWaterPurifierSpawnStorageEnt(Boolean load) {  }
```

### Firework (6)

#### `CanDesignFirework`
Intercepts/can cancel `PatternFirework.PlayerCanModify` runs (`CanDesignFirework`).
```c#
private object? CanDesignFirework(BasePlayer player) { return null; }
```

#### `OnFireworkDamage`
Intercepts/can cancel `BaseFirework.OnAttacked` runs (`OnFireworkDamage`).
```c#
private object? OnFireworkDamage(HitInfo info) { return null; }
```

#### `OnFireworkDesignChange`
Intercepts/can cancel `PatternFirework.ServerSetFireworkDesign` runs (`OnFireworkDesignChange`).
```c#
private object? OnFireworkDesignChange(RPCMessage rpc) { return null; }
```

#### `OnFireworkDesignChanged`
Notifies when `PatternFirework.ServerSetFireworkDesign` runs (`OnFireworkDesignChanged`).
```c#
private void OnFireworkDesignChanged(RPCMessage rpc) {  }
```

#### `OnFireworkExhausted`
Notifies when `BaseFirework.OnExhausted` runs (`OnFireworkExhausted`).
```c#
private void OnFireworkExhausted() {  }
```

#### `OnFireworkStarted`
Notifies when `BaseFirework.Begin` runs (`OnFireworkStarted`).
```c#
private void OnFireworkStarted() {  }
```

### Fishing (6)

#### `CanCastFishingRod`
Notifies when `BaseFishingRod.Server_RequestCast` runs (`CanCastFishingRod`).
```c#
private void CanCastFishingRod(RPCMessage msg) {  }
```

#### `CanCatchFish`
Notifies when `BaseFishingRod.CatchProcessBudgeted` runs (`CanCatchFish`).
```c#
private void CanCatchFish() {  }
```

#### `OnFishCatch`
Notifies when `BaseFishingRod.CatchProcessBudgeted` runs (`OnFishCatch`).
```c#
private void OnFishCatch() {  }
```

#### `OnFishCaught`
Notifies when `BaseFishingRod.CatchProcessBudgeted` runs (`OnFishCaught`).
```c#
private void OnFishCaught() {  }
```

#### `OnFishingRodCast`
Notifies when `BaseFishingRod.Server_RequestCast` runs (`OnFishingRodCast`).
```c#
private void OnFishingRodCast(RPCMessage msg) {  }
```

#### `OnFishingStopped`
Notifies when `BaseFishingRod.Server_Cancel` runs (`OnFishingStopped`).
```c#
private void OnFishingStopped(RPCMessage msg) {  }
```

### Fuel (7)

#### `CanCheckFuel`
Intercepts/can cancel `EntityFuelSystem.IsInFuelInteractionRange` runs (`CanCheckFuel`).
```c#
private object? CanCheckFuel(BasePlayer player) { return null; }
```

#### `CanUseFuel`
Intercepts/can cancel `EntityFuelSystem.TryUseFuel` runs (`CanUseFuel`).
```c#
private object? CanUseFuel(Single seconds, Single fuelUsedPerSecond) { return null; }
```

#### `OnFuelAmountCheck`
Intercepts/can cancel `EntityFuelSystem.GetFuelAmount` runs (`OnFuelAmountCheck`).
```c#
private object? OnFuelAmountCheck() { return null; }
```

#### `OnFuelCheck`
Intercepts/can cancel `EntityFuelSystem.HasFuel` runs (`OnFuelCheck`).
```c#
private object? OnFuelCheck(Boolean forceCheck) { return null; }
```

#### `OnFuelConsume`
Intercepts/can cancel `BaseOven.ConsumeFuel` runs (`OnFuelConsume`).
```c#
private object? OnFuelConsume(Item fuel, ItemModBurnable burnable) { return null; }
```

#### `OnFuelConsumed`
Notifies when `BaseOven.ConsumeFuel` runs (`OnFuelConsumed`).
```c#
private void OnFuelConsumed(Item fuel, ItemModBurnable burnable) {  }
```

#### `OnFuelItemCheck`
Intercepts/can cancel `EntityFuelSystem.GetFuelItem` runs (`OnFuelItemCheck`).
```c#
private object? OnFuelItemCheck() { return null; }
```

### General (2)

#### `ModificationID`
Notifies when `BaseEntity.Save` runs (`ModificationID`).
```c#
private void ModificationID(SaveInfo info) {  }
```

#### `ModificationID`
Notifies when `BaseEntity.Load` runs (`ModificationID`).
```c#
private void ModificationID(LoadInfo info) {  }
```

### Industrial (10)

#### `OnConveyorFiltersChange`
Intercepts/can cancel `IndustrialConveyor.RPC_ChangeFilters` runs (`OnConveyorFiltersChange`).
```c#
private object? OnConveyorFiltersChange(RPCMessage msg) { return null; }
```

#### `OnIndustrialConveyorFiltersSet`
Notifies when `IndustrialConveyor.SetFilters` runs (`OnIndustrialConveyorFiltersSet`).
```c#
private void OnIndustrialConveyorFiltersSet(List`1 newFilter) {  }
```

#### `OnIndustrialConveyorRun`
Notifies when `IndustrialConveyor.RunConveyor` runs (`OnIndustrialConveyorRun`).
```c#
private void OnIndustrialConveyorRun() {  }
```

#### `OnIndustrialConveyorSwitch`
Notifies when `IndustrialConveyor.SetSwitch` runs (`OnIndustrialConveyorSwitch`).
```c#
private void OnIndustrialConveyorSwitch(Boolean wantsOn) {  }
```

#### `OnIndustrialCrafterIItemContainerEntity.get_DestroyLootPercent`
Notifies when `IndustrialCrafter.IItemContainerEntity.get_DestroyLootPercent` runs (`OnIndustrialCrafterIItemContainerEntity.get_DestroyLootPercent`).
```c#
private void OnIndustrialCrafterIItemContainerEntity.get_DestroyLootPercent() {  }
```

#### `OnIndustrialCrafterIItemContainerEntity.get_DropsLoot`
Notifies when `IndustrialCrafter.IItemContainerEntity.get_DropsLoot` runs (`OnIndustrialCrafterIItemContainerEntity.get_DropsLoot`).
```c#
private void OnIndustrialCrafterIItemContainerEntity.get_DropsLoot() {  }
```

#### `OnIndustrialCrafterIItemContainerEntity.get_inventory`
Notifies when `IndustrialCrafter.IItemContainerEntity.get_inventory` runs (`OnIndustrialCrafterIItemContainerEntity.get_inventory`).
```c#
private void OnIndustrialCrafterIItemContainerEntity.get_inventory() {  }
```

#### `OnIndustrialCrafterIItemContainerEntity.get_Transform`
Notifies when `IndustrialCrafter.IItemContainerEntity.get_Transform` runs (`OnIndustrialCrafterIItemContainerEntity.get_Transform`).
```c#
private void OnIndustrialCrafterIItemContainerEntity.get_Transform() {  }
```

#### `OnIndustrialCrafterOnFlagsChanged`
Notifies when `IndustrialCrafter.OnFlagsChanged` runs (`OnIndustrialCrafterOnFlagsChanged`).
```c#
private void OnIndustrialCrafterOnFlagsChanged(Flags old, Flags next) {  }
```

#### `OnItemCraft`
Intercepts/can cancel `IndustrialCrafter.RunJob` runs (`OnItemCraft`).
```c#
private object? OnItemCraft() { return null; }
```

### Item (77)

#### `CanAcceptItem`
Intercepts/can cancel `ItemContainer.CanAcceptItem` runs (`CanAcceptItem`).
```c#
private object? CanAcceptItem(BasePlayer player, Item item, Int32 targetPos) { return null; }
```

#### `CanCombineDroppedItem`
Intercepts/can cancel `DroppedItem.OnDroppedOn` runs (`CanCombineDroppedItem`).
```c#
private object? CanCombineDroppedItem(DroppedItem di) { return null; }
```

#### `CanDeployItem`
Intercepts/can cancel `Deployer.DoDeploy` runs (`CanDeployItem`).
```c#
private object? CanDeployItem(RPCMessage msg) { return null; }
```

#### `CanEquipItem`
Intercepts/can cancel `PlayerInventory.CanEquipItem` runs (`CanEquipItem`).
```c#
private object? CanEquipItem(BasePlayer player, Item item, Int32 targetSlot) { return null; }
```

#### `CanFastTrackCraftTask`
Intercepts/can cancel `ItemCrafter.FastTrackTask` runs (`CanFastTrackCraftTask`).
```c#
private object? CanFastTrackCraftTask(Int32 taskID) { return null; }
```

#### `CanLockerAcceptItem`
Intercepts/can cancel `Locker.ItemFilter` runs (`CanLockerAcceptItem`).
```c#
private object? CanLockerAcceptItem(BasePlayer player, Item item, Int32 targetSlot) { return null; }
```

#### `CanMoveItem`
Intercepts/can cancel `PlayerInventory.MoveItem` runs (`CanMoveItem`).
```c#
private object? CanMoveItem(RPCMessage msg) { return null; }
```

#### `CanStackItem`
Intercepts/can cancel `Item.CanStack` runs (`CanStackItem`).
```c#
private object? CanStackItem(Item item) { return null; }
```

#### `CanWearItem`
Intercepts/can cancel `PlayerInventory.CanWearItem` runs (`CanWearItem`).
```c#
private object? CanWearItem(BasePlayer player, Item item, Int32 targetSlot) { return null; }
```

#### `IOnLoseCondition`
Intercepts/can cancel `Item.LoseCondition` runs (`IOnLoseCondition`).
```c#
private object? IOnLoseCondition(Single amount) { return null; }
```

#### `OnBackpackDrop`
Intercepts/can cancel `PlayerInventory.TryDropBackpack` runs (`OnBackpackDrop`).
```c#
private object? OnBackpackDrop() { return null; }
```

#### `OnBonusItemDrop`
Intercepts/can cancel `LootContainer.DropBonusItems` runs (`OnBonusItemDrop`).
```c#
private object? OnBonusItemDrop(BaseEntity initiator, ItemContainer container) { return null; }
```

#### `OnBonusItemDropped`
Notifies when `LootContainer.DropBonusItems` runs (`OnBonusItemDropped`).
```c#
private void OnBonusItemDropped(BaseEntity initiator, ItemContainer container) {  }
```

#### `OnBonusItemDropped`
Notifies when `LootContainer.DropBonusItems` runs (`OnBonusItemDropped`).
```c#
private void OnBonusItemDropped(BaseEntity initiator, ItemContainer container) {  }
```

#### `OnBonusItemDropped`
Notifies when `LootContainer.DropBonusItems` runs (`OnBonusItemDropped`).
```c#
private void OnBonusItemDropped(BaseEntity initiator, ItemContainer container) {  }
```

#### `OnBonusItemDropped`
Notifies when `LootContainer.DropBonusItems` runs (`OnBonusItemDropped`).
```c#
private void OnBonusItemDropped(BaseEntity initiator, ItemContainer container) {  }
```

#### `OnBonusItemDropped`
Notifies when `LootContainer.DropBonusItems` runs (`OnBonusItemDropped`).
```c#
private void OnBonusItemDropped(BaseEntity initiator, ItemContainer container) {  }
```

#### `OnBonusItemDropped`
Notifies when `LootContainer.DropBonusItems` runs (`OnBonusItemDropped`).
```c#
private void OnBonusItemDropped(BaseEntity initiator, ItemContainer container) {  }
```

#### `OnDroppedItemCombined`
Notifies when `DroppedItem.OnDroppedOn` runs (`OnDroppedItemCombined`).
```c#
private void OnDroppedItemCombined(DroppedItem di) {  }
```

#### `OnFindBurnable`
Intercepts/can cancel `BaseOven.FindBurnable` runs (`OnFindBurnable`).
```c#
private object? OnFindBurnable() { return null; }
```

#### `OnHealingItemUse`
Intercepts/can cancel `MedicalTool.GiveEffectsTo` runs (`OnHealingItemUse`).
```c#
private object? OnHealingItemUse(BasePlayer fromPlayer, IMedicalToolTarget toTarget) { return null; }
```

#### `OnInventoryAmmoFind`
Intercepts/can cancel `PlayerInventory.FindAmmo` runs (`OnInventoryAmmoFind`).
```c#
private object? OnInventoryAmmoFind(List`1 list, AmmoTypes ammoType) { return null; }
```

#### `OnInventoryAmmoItemFind`
Intercepts/can cancel `Chainsaw.GetAmmo` runs (`OnInventoryAmmoItemFind`).
```c#
private object? OnInventoryAmmoItemFind() { return null; }
```

#### `OnInventoryAmmoItemFind`
Intercepts/can cancel `FlameThrower.GetAmmo` runs (`OnInventoryAmmoItemFind`).
```c#
private object? OnInventoryAmmoItemFind() { return null; }
```

#### `OnInventoryAmmoItemFind`
Intercepts/can cancel `PlayerInventory.FindAmmo` runs (`OnInventoryAmmoItemFind`).
```c#
private object? OnInventoryAmmoItemFind(AmmoTypes ammoType) { return null; }
```

#### `OnInventoryItemFind`
Intercepts/can cancel `PlayerInventory.FindItemByItemID` runs (`OnInventoryItemFind`).
```c#
private object? OnInventoryItemFind(String itemName, Boolean includeBackpack) { return null; }
```

#### `OnInventoryItemFind`
Intercepts/can cancel `PlayerInventory.FindItemByItemID` runs (`OnInventoryItemFind`).
```c#
private object? OnInventoryItemFind(System.Int32) { return null; }
```

#### `OnInventoryItemsCount`
Intercepts/can cancel `PlayerInventory.GetAmount` runs (`OnInventoryItemsCount`).
```c#
private object? OnInventoryItemsCount(Int32 itemid, Boolean includeBackpack, Boolean redirectAllowed) { return null; }
```

#### `OnInventoryItemsFind`
Intercepts/can cancel `PlayerInventory.FindItemsByItemID` runs (`OnInventoryItemsFind`).
```c#
private object? OnInventoryItemsFind(List`1 list, Int32 id, Boolean includeBackpack) { return null; }
```

#### `OnInventoryItemsTake`
Intercepts/can cancel `PlayerInventory.Take` runs (`OnInventoryItemsTake`).
```c#
private object? OnInventoryItemsTake(List`1 collect, Int32 itemid, Int32 amount, Boolean includeBackpack) { return null; }
```

#### `OnItemAction`
Intercepts/can cancel `PlayerInventory.ItemCmd` runs (`OnItemAction`).
```c#
private object? OnItemAction(RPCMessage msg) { return null; }
```

#### `OnItemAddedToContainer`
Notifies when `ItemContainer.Insert` runs (`OnItemAddedToContainer`).
```c#
private void OnItemAddedToContainer(Item item, BasePlayer sourcePlayer) {  }
```

#### `OnItemCraft`
Intercepts/can cancel `ItemCrafter.CraftItem` runs (`OnItemCraft`).
```c#
private object? OnItemCraft(ItemBlueprint bp, BasePlayer owner, InstanceData instanceData, Int32 amount, Int32 skinID, Item fromTempBlueprint, Boolean free, Int32 attachmentID) { return null; }
```

#### `OnItemCraftCancelled`
Notifies when `ItemCrafter.CancelTask` runs (`OnItemCraftCancelled`).
```c#
private void OnItemCraftCancelled(Int32 iID) {  }
```

#### `OnItemCraftFinished`
Notifies when `ItemCrafter.FinishCrafting` runs (`OnItemCraftFinished`).
```c#
private void OnItemCraftFinished(ItemCraftTask task) {  }
```

#### `OnItemDeployed`
Notifies when `Deployer.DoDeploy_Regular` runs (`OnItemDeployed`).
```c#
private void OnItemDeployed(Deployable deployable, Ray ray) {  }
```

#### `OnItemDeployed`
Notifies when `Deployer.DoDeploy_Slot` runs (`OnItemDeployed`).
```c#
private void OnItemDeployed(Deployable deployable, Ray ray, NetworkableId entityID) {  }
```

#### `OnItemDespawn`
Notifies when `DroppedItem.IdleDestroy` runs (`OnItemDespawn`).
```c#
private void OnItemDespawn() {  }
```

#### `OnItemDropped`
Notifies when `Item.Drop` runs (`OnItemDropped`).
```c#
private void OnItemDropped(Vector3 vPos, Vector3 vVelocity, Quaternion rotation) {  }
```

#### `OnItemFilter`
Intercepts/can cancel `StorageContainer.ItemFilter` runs (`OnItemFilter`).
```c#
private object? OnItemFilter(BasePlayer player, Item item, Int32 targetSlot) { return null; }
```

#### `OnItemFilter`
Notifies when `StorageContainer.ItemFilter` runs (`OnItemFilter`).
```c#
private void OnItemFilter(Item, System.Int32) {  }
```

#### `OnItemLock`
Notifies when `Item.LockUnlock` runs (`OnItemLock`).
```c#
private void OnItemLock(Boolean bNewState) {  }
```

#### `OnItemPainted`
Notifies when `PaintedItemStorageEntity.Server_UpdateImage` runs (`OnItemPainted`).
```c#
private void OnItemPainted(RPCMessage msg) {  }
```

#### `OnItemPickup`
Intercepts/can cancel `WorldItem.Pickup` runs (`OnItemPickup`).
```c#
private object? OnItemPickup(RPCMessage msg) { return null; }
```

#### `OnItemRecycle`
Notifies when `Recycler.RecycleThink` runs (`OnItemRecycle`).
```c#
private void OnItemRecycle() {  }
```

#### `OnItemRecycle`
Notifies when `Recycler.RecycleThink` runs (`OnItemRecycle`).
```c#
private void OnItemRecycle() {  }
```

#### `OnItemRecycleAmount`
Intercepts/can cancel `Recycler.RecycleThink` runs (`OnItemRecycleAmount`).
```c#
private object? OnItemRecycleAmount() { return null; }
```

#### `OnItemRefill`
Intercepts/can cancel `ItemModRepair.ServerCommand` runs (`OnItemRefill`).
```c#
private object? OnItemRefill(Item item, String command, BasePlayer player) { return null; }
```

#### `OnItemRemove`
Intercepts/can cancel `Item.Remove` runs (`OnItemRemove`).
```c#
private object? OnItemRemove(Single fTime) { return null; }
```

#### `OnItemRemovedFromContainer`
Notifies when `ItemContainer.Remove` runs (`OnItemRemovedFromContainer`).
```c#
private void OnItemRemovedFromContainer(Item item, BasePlayer sourcePlayer) {  }
```

#### `OnItemRepair`
Intercepts/can cancel `RepairBench.RepairAnItem` runs (`OnItemRepair`).
```c#
private object? OnItemRepair(Item itemToRepair, BasePlayer player, BaseEntity repairBenchEntity, Single maxConditionLostOnRepair, Boolean mustKnowBlueprint) { return null; }
```

#### `OnItemResearch`
Notifies when `ResearchTable.DoResearch` runs (`OnItemResearch`).
```c#
private void OnItemResearch(RPCMessage msg) {  }
```

#### `OnItemResearched`
Intercepts/can cancel `ResearchTable.ResearchAttemptFinished` runs (`OnItemResearched`).
```c#
private object? OnItemResearched() { return null; }
```

#### `OnItemSkinChange`
Intercepts/can cancel `RepairBench.ChangeSkin` runs (`OnItemSkinChange`).
```c#
private object? OnItemSkinChange(RPCMessage msg) { return null; }
```

#### `OnItemSplit`
Intercepts/can cancel `Item.SplitItem` runs (`OnItemSplit`).
```c#
private object? OnItemSplit(Int32 split_Amount) { return null; }
```

#### `OnItemStacked`
Notifies when `Item.MoveToContainer` runs (`OnItemStacked`).
```c#
private void OnItemStacked(ItemContainer newcontainer, Int32 iTargetPos, Boolean allowStack, Boolean ignoreStackLimit, BasePlayer sourcePlayer, Boolean allowSwap) {  }
```

#### `OnItemStacked`
Notifies when `Item.MoveToContainer` runs (`OnItemStacked`).
```c#
private void OnItemStacked(ItemContainer newcontainer, Int32 iTargetPos, Boolean allowStack, Boolean ignoreStackLimit, BasePlayer sourcePlayer, Boolean allowSwap) {  }
```

#### `OnItemSubmit`
Notifies when `Mailbox.SubmitInputItems` runs (`OnItemSubmit`).
```c#
private void OnItemSubmit(BasePlayer fromPlayer) {  }
```

#### `OnItemSubmit`
Notifies when `Mailbox.SubmitInputItems` runs (`OnItemSubmit`).
```c#
private void OnItemSubmit(BasePlayer fromPlayer) {  }
```

#### `OnItemUnlock`
Notifies when `Item.LockUnlock` runs (`OnItemUnlock`).
```c#
private void OnItemUnlock(Boolean bNewState) {  }
```

#### `OnItemUnwrap`
Intercepts/can cancel `ItemModUnwrap.ServerCommand` runs (`OnItemUnwrap`).
```c#
private object? OnItemUnwrap(Item item, String command, BasePlayer player) { return null; }
```

#### `OnItemUpgrade`
Notifies when `ItemModUpgrade.ServerCommand` runs (`OnItemUpgrade`).
```c#
private void OnItemUpgrade(Item item, String command, BasePlayer player) {  }
```

#### `OnItemUse`
Intercepts/can cancel `Item.UseItem` runs (`OnItemUse`).
```c#
private object? OnItemUse(Int32 amountToConsume) { return null; }
```

#### `OnMapImageUpdated`
Notifies when `MapEntity.ImageUpdate` runs (`OnMapImageUpdated`).
```c#
private void OnMapImageUpdated(RPCMessage msg) {  }
```

#### `OnMaxStackable`
Intercepts/can cancel `Item.MaxStackable` runs (`OnMaxStackable`).
```c#
private object? OnMaxStackable() { return null; }
```

#### `OnRackedWeaponLoad`
Intercepts/can cancel `WeaponRack.LoadWeaponAmmo` runs (`OnRackedWeaponLoad`).
```c#
private object? OnRackedWeaponLoad(RPCMessage msg) { return null; }
```

#### `OnRackedWeaponLoaded`
Notifies when `WeaponRack.LoadWeaponAmmo` runs (`OnRackedWeaponLoaded`).
```c#
private void OnRackedWeaponLoaded(RPCMessage msg) {  }
```

#### `OnRackedWeaponMount`
Intercepts/can cancel `WeaponRack.MountWeapon` runs (`OnRackedWeaponMount`).
```c#
private object? OnRackedWeaponMount(Item item, BasePlayer player, Int32 gridCellIndex, Int32 rotation, Boolean sendUpdate) { return null; }
```

#### `OnRackedWeaponMounted`
Notifies when `WeaponRack.MountWeapon` runs (`OnRackedWeaponMounted`).
```c#
private void OnRackedWeaponMounted(Item item, BasePlayer player, Int32 gridCellIndex, Int32 rotation, Boolean sendUpdate) {  }
```

#### `OnRackedWeaponSwap`
Intercepts/can cancel `WeaponRack.SwapPlayerWeapon` runs (`OnRackedWeaponSwap`).
```c#
private object? OnRackedWeaponSwap(BasePlayer player, Int32 gridCellIndex, Int32 takeFromBeltIndex, Int32 rotation) { return null; }
```

#### `OnRackedWeaponSwapped`
Notifies when `WeaponRack.SwapPlayerWeapon` runs (`OnRackedWeaponSwapped`).
```c#
private void OnRackedWeaponSwapped(BasePlayer player, Int32 gridCellIndex, Int32 takeFromBeltIndex, Int32 rotation) {  }
```

#### `OnRackedWeaponTake`
Intercepts/can cancel `WeaponRack.GivePlayerWeapon` runs (`OnRackedWeaponTake`).
```c#
private object? OnRackedWeaponTake(BasePlayer player, Int32 mountSlotIndex, Int32 playerBeltIndex, Boolean tryHold, Boolean sendUpdate) { return null; }
```

#### `OnRackedWeaponTaken`
Notifies when `WeaponRack.GivePlayerWeapon` runs (`OnRackedWeaponTaken`).
```c#
private void OnRackedWeaponTaken(BasePlayer player, Int32 mountSlotIndex, Int32 playerBeltIndex, Boolean tryHold, Boolean sendUpdate) {  }
```

#### `OnRackedWeaponUnload`
Intercepts/can cancel `WeaponRack.UnloadWeapon` runs (`OnRackedWeaponUnload`).
```c#
private object? OnRackedWeaponUnload(BasePlayer player, Int32 mountSlotIndex) { return null; }
```

#### `OnRackedWeaponUnloaded`
Notifies when `WeaponRack.UnloadWeapon` runs (`OnRackedWeaponUnloaded`).
```c#
private void OnRackedWeaponUnloaded(BasePlayer player, Int32 mountSlotIndex) {  }
```

#### `OnResearchCostDetermine`
Intercepts/can cancel `ResearchTable.ScrapForResearch` runs (`OnResearchCostDetermine`).
```c#
private object? OnResearchCostDetermine(Item item) { return null; }
```

#### `OnResearchCostDetermine`
Intercepts/can cancel `ResearchTable.ScrapForResearch` runs (`OnResearchCostDetermine`).
```c#
private object? OnResearchCostDetermine(Item item) { return null; }
```

### Mission (6)

#### `CanAssignMission`
Intercepts/can cancel `BaseMission.AssignMission` runs (`CanAssignMission`).
```c#
private object? CanAssignMission(BasePlayer assignee, IMissionProvider provider, BaseMission mission) { return null; }
```

#### `OnMissionAssigned`
Notifies when `BaseMission.AssignMission` runs (`OnMissionAssigned`).
```c#
private void OnMissionAssigned(BasePlayer assignee, IMissionProvider provider, BaseMission mission) {  }
```

#### `OnMissionFailed`
Notifies when `BaseMission.MissionFailed` runs (`OnMissionFailed`).
```c#
private void OnMissionFailed(MissionInstance instance, BasePlayer assignee, MissionFailReason failReason, Boolean saveImmediately) {  }
```

#### `OnMissionStart`
Intercepts/can cancel `BaseMission.MissionStart` runs (`OnMissionStart`).
```c#
private object? OnMissionStart(MissionInstance instance, BasePlayer assignee) { return null; }
```

#### `OnMissionStarted`
Notifies when `BaseMission.MissionStart` runs (`OnMissionStarted`).
```c#
private void OnMissionStarted(MissionInstance instance, BasePlayer assignee) {  }
```

#### `OnMissionSucceeded`
Notifies when `BaseMission.MissionSuccess` runs (`OnMissionSucceeded`).
```c#
private void OnMissionSucceeded(MissionInstance instance, BasePlayer assignee) {  }
```

### Monument (10)

#### `OnExcavatorArmFixedUpdate`
Notifies when `ExcavatorArm.FixedUpdate` runs (`OnExcavatorArmFixedUpdate`).
```c#
private void OnExcavatorArmFixedUpdate() {  }
```

#### `OnExcavatorArmGetNetworkTime`
Notifies when `ExcavatorArm.GetNetworkTime` runs (`OnExcavatorArmGetNetworkTime`).
```c#
private void OnExcavatorArmGetNetworkTime() {  }
```

#### `OnExcavatorArmIsMining`
Notifies when `ExcavatorArm.IsMining` runs (`OnExcavatorArmIsMining`).
```c#
private void OnExcavatorArmIsMining() {  }
```

#### `OnExcavatorArmIsPowered`
Notifies when `ExcavatorArm.IsPowered` runs (`OnExcavatorArmIsPowered`).
```c#
private void OnExcavatorArmIsPowered() {  }
```

#### `OnExcavatorArmOnEntityMessage`
Notifies when `ExcavatorArm.OnEntityMessage` runs (`OnExcavatorArmOnEntityMessage`).
```c#
private void OnExcavatorArmOnEntityMessage(BaseEntity from, String msg) {  }
```

#### `OnRecyclerIPowergridEntity.Server_OnPowergridStageChanged`
Notifies when `Recycler.IPowergridEntity.Server_OnPowergridStageChanged` runs (`OnRecyclerIPowergridEntity.Server_OnPowergridStageChanged`).
```c#
private void OnRecyclerIPowergridEntity.Server_OnPowergridStageChanged(Int32 newStage) {  }
```

#### `OnRecyclerIPowergridEntity.Server_ShouldConnectToPowergrid`
Notifies when `Recycler.IPowergridEntity.Server_ShouldConnectToPowergrid` runs (`OnRecyclerIPowergridEntity.Server_ShouldConnectToPowergrid`).
```c#
private void OnRecyclerIPowergridEntity.Server_ShouldConnectToPowergrid() {  }
```

#### `OnRecyclerOnItemAddedRemoved`
Notifies when `Recycler.OnItemAddedRemoved` runs (`OnRecyclerOnItemAddedRemoved`).
```c#
private void OnRecyclerOnItemAddedRemoved(Item item, Boolean added, BasePlayer sourcePlayer) {  }
```

#### `OnRecyclerRecyclerItemFilter`
Notifies when `Recycler.RecyclerItemFilter` runs (`OnRecyclerRecyclerItemFilter`).
```c#
private void OnRecyclerRecyclerItemFilter(BasePlayer player, Item item, Int32 targetSlot) {  }
```

#### `OnRecyclerServer_RefreshPowergridState`
Notifies when `Recycler.Server_RefreshPowergridState` runs (`OnRecyclerServer_RefreshPowergridState`).
```c#
private void OnRecyclerServer_RefreshPowergridState() {  }
```

### Naval (19)

#### `CanEditPlayerBoat`
Intercepts/can cancel `PlayerBoat.CanStartEditing` runs (`CanEditPlayerBoat`).
```c#
private object? CanEditPlayerBoat(BasePlayer player, Boolean sendErrorToasts) { return null; }
```

#### `CanLightCannonFuse`
Intercepts/can cancel `Cannon.CanLightFuse` runs (`CanLightCannonFuse`).
```c#
private object? CanLightCannonFuse() { return null; }
```

#### `CanLowerSail`
Intercepts/can cancel `Sail.CanBeLowered` runs (`CanLowerSail`).
```c#
private object? CanLowerSail(BasePlayer player) { return null; }
```

#### `CanRaiseSail`
Intercepts/can cancel `Sail.CanBeRaised` runs (`CanRaiseSail`).
```c#
private object? CanRaiseSail(BasePlayer player) { return null; }
```

#### `CanRotateSail`
Intercepts/can cancel `Sail.CanRotate` runs (`CanRotateSail`).
```c#
private object? CanRotateSail(BasePlayer player) { return null; }
```

#### `CanTeleportDeepSea`
Intercepts/can cancel `TriggerDeepSeaPortal.CanEntityTeleport` runs (`CanTeleportDeepSea`).
```c#
private object? CanTeleportDeepSea(BaseEntity entity) { return null; }
```

#### `OnBoatGroupSpawn`
Intercepts/can cancel `BoatGroupSpawner.SpawnBoatGroup` runs (`OnBoatGroupSpawn`).
```c#
private object? OnBoatGroupSpawn(HashSet`1 list, AILoadMode loadMode, Boolean spawnsPT) { return null; }
```

#### `OnBoatGroupSpawned`
Notifies when `BoatGroupSpawner.SpawnBoatGroup` runs (`OnBoatGroupSpawned`).
```c#
private void OnBoatGroupSpawned(HashSet`1 list, AILoadMode loadMode, Boolean spawnsPT) {  }
```

#### `OnBoatGroupSpawned`
Notifies when `BoatGroupSpawner.SpawnBoatGroup` runs (`OnBoatGroupSpawned`).
```c#
private void OnBoatGroupSpawned(HashSet`1 list, AILoadMode loadMode, Boolean spawnsPT) {  }
```

#### `OnDeepSeaClose`
Notifies when `DeepSeaManager/<CloseDeepSeaAsync>d__80.MoveNext` runs (`OnDeepSeaClose`).
```c#
private void OnDeepSeaClose() {  }
```

#### `OnDeepSeaClosed`
Notifies when `DeepSeaManager/<CloseDeepSeaAsync>d__80.MoveNext` runs (`OnDeepSeaClosed`).
```c#
private void OnDeepSeaClosed() {  }
```

#### `OnDeepSeaOpen`
Notifies when `DeepSeaManager/<OpenDeepSeaAsync>d__78.MoveNext` runs (`OnDeepSeaOpen`).
```c#
private void OnDeepSeaOpen() {  }
```

#### `OnDeepSeaOpened`
Notifies when `DeepSeaManager/<OpenDeepSeaAsync>d__78.MoveNext` runs (`OnDeepSeaOpened`).
```c#
private void OnDeepSeaOpened() {  }
```

#### `OnDeepSeaTeleport`
Intercepts/can cancel `TriggerDeepSeaPortal.OnEntityEnter` runs (`OnDeepSeaTeleport`).
```c#
private object? OnDeepSeaTeleport(BaseEntity ent) { return null; }
```

#### `OnEngineReverse`
Intercepts/can cancel `SmallEngine.SV_ToggleReverse` runs (`OnEngineReverse`).
```c#
private object? OnEngineReverse(RPCMessage msg) { return null; }
```

#### `OnEngineStart`
Intercepts/can cancel `SmallEngine.TurnOn` runs (`OnEngineStart`).
```c#
private object? OnEngineStart(RPCMessage msg) { return null; }
```

#### `OnEngineStop`
Intercepts/can cancel `SmallEngine.TurnOff` runs (`OnEngineStop`).
```c#
private object? OnEngineStop(RPCMessage msg) { return null; }
```

#### `OnPlayerBoatCollide`
Intercepts/can cancel `PlayerBoat.ProcessCollision` runs (`OnPlayerBoatCollide`).
```c#
private object? OnPlayerBoatCollide(Collision collision) { return null; }
```

#### `OnPlayerBoatEditStarted`
Notifies when `BoatBuildingStation.ConvertPlayerBoatToConstruction` runs (`OnPlayerBoatEditStarted`).
```c#
private void OnPlayerBoatEditStarted() {  }
```

### Network (4)

#### `CanNetworkTo`
Intercepts/can cancel `BaseNetworkable.ShouldNetworkTo` runs (`CanNetworkTo`).
```c#
private object? CanNetworkTo(BasePlayer player) { return null; }
```

#### `OnNetworkGroupEntered`
Notifies when `BaseNetworkable.OnNetworkGroupEnter` runs (`OnNetworkGroupEntered`).
```c#
private void OnNetworkGroupEntered(Group group) {  }
```

#### `OnNetworkGroupLeft`
Notifies when `BaseNetworkable.OnNetworkGroupLeave` runs (`OnNetworkGroupLeft`).
```c#
private void OnNetworkGroupLeft(Group group) {  }
```

#### `OnNetworkSubscriptionsGather`
Intercepts/can cancel `NetworkVisibilityGrid.GetVisibleFrom` runs (`OnNetworkSubscriptionsGather`).
```c#
private object? OnNetworkSubscriptionsGather(Group group, ListHashSet`1 groups, Int32 radius) { return null; }
```

### NPC (30)

#### `CanBradleyDeployScientists`
Intercepts/can cancel `BradleyAPC.CanDeployScientists` runs (`CanBradleyDeployScientists`).
```c#
private object? CanBradleyDeployScientists(BaseEntity attacker, List`1 scientistPrefabs, List`1 spawnPositions) { return null; }
```

#### `CanDeployScientists`
Intercepts/can cancel `BradleyAPC.CanDeployScientists` runs (`CanDeployScientists`).
```c#
private object? CanDeployScientists(BaseEntity attacker, List`1 scientistPrefabs, List`1 spawnPositions) { return null; }
```

#### `CanNpcEat`
Intercepts/can cancel `BaseNpc.WantsToEat` runs (`CanNpcEat`).
```c#
private object? CanNpcEat(BaseEntity best) { return null; }
```

#### `IOnNpcTarget`
Intercepts/can cancel `Rust.Ai.Gen2.SenseComponent.CanTarget` runs (`IOnNpcTarget`).
```c#
private object? IOnNpcTarget(BaseEntity entity) { return null; }
```

#### `IOnNpcTarget`
Intercepts/can cancel `WildlifeHazard.ShouldStartHazard` runs (`IOnNpcTarget`).
```c#
private object? IOnNpcTarget(BasePlayer player) { return null; }
```

#### `IOnNpcTarget`
Intercepts/can cancel `BoatAI.IsPlayerTargetValid` runs (`IOnNpcTarget`).
```c#
private object? IOnNpcTarget(BasePlayer ply) { return null; }
```

#### `OnAIBrainStateSwitch`
Intercepts/can cancel `BaseAIBrain.SwitchToState` runs (`OnAIBrainStateSwitch`).
```c#
private object? OnAIBrainStateSwitch(AIState newState, Int32 stateContainerID) { return null; }
```

#### `OnAIBrainStateSwitched`
Notifies when `BaseAIBrain.SwitchToState` runs (`OnAIBrainStateSwitched`).
```c#
private void OnAIBrainStateSwitched(AIState newState, Int32 stateContainerID) {  }
```

#### `OnBradleyScientistInitialized`
Notifies when `BradleyAPC.InitScientist` runs (`OnBradleyScientistInitialized`).
```c#
private void OnBradleyScientistInitialized(ScientistNPC scientist, Vector3 spawnPos, BasePlayer triggerPlayer, Boolean roadSpawned, Boolean startChasing) {  }
```

#### `OnBradleyScientistRecalled`
Notifies when `BradleyAPC.OnScientistMounted` runs (`OnBradleyScientistRecalled`).
```c#
private void OnBradleyScientistRecalled(ScientistNPC scientist) {  }
```

#### `OnCorpsePopulate`
Intercepts/can cancel `NPCPlayer.CreateCorpse` runs (`OnCorpsePopulate`).
```c#
private object? OnCorpsePopulate(PlayerFlags flagsOnDeath, Vector3 posOnDeath, Quaternion rotOnDeath, List`1 triggersOnDeath, Boolean forceServerSide) { return null; }
```

#### `OnCorpsePopulate`
Notifies when `Rust.Ai.Gen2.State_Dead.StartRagdoll` runs (`OnCorpsePopulate`).
```c#
private void OnCorpsePopulate() {  }
```

#### `OnCorpsePopulate`
Notifies when `Rust.Ai.Gen2.State_Dead.StartRagdoll` runs (`OnCorpsePopulate`).
```c#
private void OnCorpsePopulate() {  }
```

#### `OnLivestockVendorOfferAccept`
Intercepts/can cancel `LivestockVendor.Server_AcceptOffer` runs (`OnLivestockVendorOfferAccept`).
```c#
private object? OnLivestockVendorOfferAccept(BasePlayer player) { return null; }
```

#### `OnNpcAlert`
Intercepts/can cancel `ScientistNPC.Alert` runs (`OnNpcAlert`).
```c#
private object? OnNpcAlert() { return null; }
```

#### `OnNpcConversationEnded`
Notifies when `NPCTalking.OnConversationEnded` runs (`OnNpcConversationEnded`).
```c#
private void OnNpcConversationEnded(BasePlayer player) {  }
```

#### `OnNpcConversationRespond`
Intercepts/can cancel `NPCTalking.HandleResponse` runs (`OnNpcConversationRespond`).
```c#
private object? OnNpcConversationRespond(BasePlayer ply, Int32 speechNodeIndex, Int32 responseIndex, UInt32 previewingMissionId, UInt32 selectedMissionId, NetworkableId selectedAnimalId) { return null; }
```

#### `OnNpcConversationResponded`
Notifies when `NPCTalking.HandleResponse` runs (`OnNpcConversationResponded`).
```c#
private void OnNpcConversationResponded(BasePlayer ply, Int32 speechNodeIndex, Int32 responseIndex, UInt32 previewingMissionId, UInt32 selectedMissionId, NetworkableId selectedAnimalId) {  }
```

#### `OnNpcConversationStart`
Intercepts/can cancel `NPCTalking.Server_BeginTalking` runs (`OnNpcConversationStart`).
```c#
private object? OnNpcConversationStart(RPCMessage msg) { return null; }
```

#### `OnNpcDuck`
Intercepts/can cancel `HumanNPC.SetDucked` runs (`OnNpcDuck`).
```c#
private object? OnNpcDuck(Boolean flag) { return null; }
```

#### `OnNpcEquipWeapon`
Intercepts/can cancel `NPCPlayer.EquipWeapon` runs (`OnNpcEquipWeapon`).
```c#
private object? OnNpcEquipWeapon(Boolean skipDeployDelay) { return null; }
```

#### `OnNpcEquipWeapon`
Intercepts/can cancel `ScientistNPC.EquipWeapon` runs (`OnNpcEquipWeapon`).
```c#
private object? OnNpcEquipWeapon(Boolean skipDeployDelay) { return null; }
```

#### `OnNpcGetBestRoamPoint`
Intercepts/can cancel `HumanPathFinder.GetBestRoamPoint` runs (`OnNpcGetBestRoamPoint`).
```c#
private object? OnNpcGetBestRoamPoint(Vector3 anchorPos, Vector3 currentPos, Vector3 currentDirection, Single anchorClampDistance, Single lookupMaxRange) { return null; }
```

#### `OnNpcGiveSoldItem`
Intercepts/can cancel `NPCVendingMachine.GiveSoldItem` runs (`OnNpcGiveSoldItem`).
```c#
private object? OnNpcGiveSoldItem(Item soldItem, BasePlayer buyer) { return null; }
```

#### `OnNpcRadioChatter`
Intercepts/can cancel `ScientistNPC.PlayRadioChatter` runs (`OnNpcRadioChatter`).
```c#
private object? OnNpcRadioChatter() { return null; }
```

#### `OnNpcTarget`
Notifies when `AIBrainSenses.GetNearest` runs (`OnNpcTarget`).
```c#
private void OnNpcTarget(List`1 entities, Single rangeFraction) {  }
```

#### `OnNpcTarget`
Notifies when `HumanNPC.GetBestTarget` runs (`OnNpcTarget`).
```c#
private void OnNpcTarget() {  }
```

#### `OnNpcTargetSense`
Intercepts/can cancel `Rust.Ai.SimpleAIMemory.SetKnown` runs (`OnNpcTargetSense`).
```c#
private object? OnNpcTargetSense(BaseEntity ent, BaseEntity owner, AIBrainSenses brainSenses) { return null; }
```

#### `OnScientistInitialized`
Notifies when `BradleyAPC.InitScientist` runs (`OnScientistInitialized`).
```c#
private void OnScientistInitialized(ScientistNPC scientist, Vector3 spawnPos, BasePlayer triggerPlayer, Boolean roadSpawned, Boolean startChasing) {  }
```

#### `OnScientistRecalled`
Notifies when `BradleyAPC.OnScientistMounted` runs (`OnScientistRecalled`).
```c#
private void OnScientistRecalled(ScientistNPC scientist) {  }
```

### Pet (4)

#### `OnFrankensteinPetSleep`
Intercepts/can cancel `FrankensteinTable.SleepFrankenstein` runs (`OnFrankensteinPetSleep`).
```c#
private object? OnFrankensteinPetSleep(BasePlayer owner) { return null; }
```

#### `OnFrankensteinPetWake`
Intercepts/can cancel `FrankensteinTable.WakeFrankenstein` runs (`OnFrankensteinPetWake`).
```c#
private object? OnFrankensteinPetWake(BasePlayer owner) { return null; }
```

#### `OnSleepFrankenstein`
Intercepts/can cancel `FrankensteinTable.SleepFrankenstein` runs (`OnSleepFrankenstein`).
```c#
private object? OnSleepFrankenstein(BasePlayer owner) { return null; }
```

#### `OnWakeFrankenstein`
Intercepts/can cancel `FrankensteinTable.WakeFrankenstein` runs (`OnWakeFrankenstein`).
```c#
private object? OnWakeFrankenstein(BasePlayer owner) { return null; }
```

### Phone (10)

#### `CanReceiveCall`
Intercepts/can cancel `PhoneController.CanReceiveCall` runs (`CanReceiveCall`).
```c#
private object? CanReceiveCall() { return null; }
```

#### `OnPhoneAnswer`
Intercepts/can cancel `PhoneController.AnswerPhone` runs (`OnPhoneAnswer`).
```c#
private object? OnPhoneAnswer(RPCMessage msg) { return null; }
```

#### `OnPhoneAnswered`
Notifies when `PhoneController.AnswerPhone` runs (`OnPhoneAnswered`).
```c#
private void OnPhoneAnswered(RPCMessage msg) {  }
```

#### `OnPhoneCallStart`
Intercepts/can cancel `PhoneController.BeginCall` runs (`OnPhoneCallStart`).
```c#
private object? OnPhoneCallStart() { return null; }
```

#### `OnPhoneCallStarted`
Notifies when `PhoneController.BeginCall` runs (`OnPhoneCallStarted`).
```c#
private void OnPhoneCallStarted() {  }
```

#### `OnPhoneDial`
Intercepts/can cancel `PhoneController.CallPhone` runs (`OnPhoneDial`).
```c#
private object? OnPhoneDial(Int32 number) { return null; }
```

#### `OnPhoneDialFail`
Intercepts/can cancel `PhoneController.OnDialFailed` runs (`OnPhoneDialFail`).
```c#
private object? OnPhoneDialFail(DialFailReason reason) { return null; }
```

#### `OnPhoneDialFailed`
Notifies when `PhoneController.OnDialFailed` runs (`OnPhoneDialFailed`).
```c#
private void OnPhoneDialFailed(DialFailReason reason) {  }
```

#### `OnPhoneDialTimedOut`
Notifies when `PhoneController.TimeOutDialing` runs (`OnPhoneDialTimedOut`).
```c#
private void OnPhoneDialTimedOut() {  }
```

#### `OnPhoneDialTimeout`
Intercepts/can cancel `PhoneController.TimeOutDialing` runs (`OnPhoneDialTimeout`).
```c#
private object? OnPhoneDialTimeout() { return null; }
```

### Player (182)

#### `CanAssignBed`
Intercepts/can cancel `SleepingBag.AssignToFriend` runs (`CanAssignBed`).
```c#
private object? CanAssignBed(RPCMessage msg) { return null; }
```

#### `CanBeSplashed`
Intercepts/can cancel `BasePlayer.WantsSplash` runs (`CanBeSplashed`).
```c#
private object? CanBeSplashed(ItemDefinition splashType, Int32 amount) { return null; }
```

#### `CanBeTargeted`
Intercepts/can cancel `AutoTurret.ObjectVisible` runs (`CanBeTargeted`).
```c#
private object? CanBeTargeted(BaseCombatEntity obj) { return null; }
```

#### `CanBeTargeted`
Intercepts/can cancel `HelicopterTurret.InFiringArc` runs (`CanBeTargeted`).
```c#
private object? CanBeTargeted(BaseCombatEntity potentialtarget) { return null; }
```

#### `CanBeTargeted`
Notifies when `FlameTurret.CheckTrigger` runs (`CanBeTargeted`).
```c#
private void CanBeTargeted() {  }
```

#### `CanBeTargeted`
Notifies when `GunTrap.CheckTrigger` runs (`CanBeTargeted`).
```c#
private void CanBeTargeted() {  }
```

#### `CanBeTargeted`
Notifies when `FlameTurret.CheckTrigger` runs (`CanBeTargeted`).
```c#
private void CanBeTargeted() {  }
```

#### `CanBeTargeted`
Notifies when `GunTrap.CheckTrigger` runs (`CanBeTargeted`).
```c#
private void CanBeTargeted() {  }
```

#### `CanBeTargeted`
Notifies when `GunTrap.CheckTrigger` runs (`CanBeTargeted`).
```c#
private void CanBeTargeted() {  }
```

#### `CanBeWounded`
Intercepts/can cancel `BasePlayer.EligibleForWounding` runs (`CanBeWounded`).
```c#
private object? CanBeWounded(HitInfo info) { return null; }
```

#### `CanBypassQueue`
Intercepts/can cancel `ConnectionQueue.CanJumpQueue` runs (`CanBypassQueue`).
```c#
private object? CanBypassQueue(Connection connection) { return null; }
```

#### `CanChangeCode`
Intercepts/can cancel `CodeLock.RPC_ChangeCode` runs (`CanChangeCode`).
```c#
private object? CanChangeCode(RPCMessage rpc) { return null; }
```

#### `CanDismountEntity`
Intercepts/can cancel `BaseMountable.DismountPlayer` runs (`CanDismountEntity`).
```c#
private object? CanDismountEntity(BasePlayer player, Boolean lite) { return null; }
```

#### `CanDropActiveItem`
Intercepts/can cancel `BasePlayer.ShouldDropActiveItem` runs (`CanDropActiveItem`).
```c#
private object? CanDropActiveItem() { return null; }
```

#### `CanHackCrate`
Intercepts/can cancel `HackableLockedCrate.RPC_Hack` runs (`CanHackCrate`).
```c#
private object? CanHackCrate(RPCMessage msg) { return null; }
```

#### `CanHideStash`
Intercepts/can cancel `StashContainer.RPC_HideStash` runs (`CanHideStash`).
```c#
private object? CanHideStash(RPCMessage rpc) { return null; }
```

#### `CanLock`
Intercepts/can cancel `CodeLock.TryLock` runs (`CanLock`).
```c#
private object? CanLock(RPCMessage rpc) { return null; }
```

#### `CanLock`
Intercepts/can cancel `KeyLock.Lock` runs (`CanLock`).
```c#
private object? CanLock(BasePlayer player) { return null; }
```

#### `CanLootEntity`
Intercepts/can cancel `LootableCorpse.RPC_LootCorpse` runs (`CanLootEntity`).
```c#
private object? CanLootEntity(RPCMessage rpc) { return null; }
```

#### `CanLootEntity`
Intercepts/can cancel `ResourceContainer.StartLootingContainer` runs (`CanLootEntity`).
```c#
private object? CanLootEntity(RPCMessage msg) { return null; }
```

#### `CanLootEntity`
Intercepts/can cancel `DroppedItemContainer.PlayerOpenLoot` runs (`CanLootEntity`).
```c#
private object? CanLootEntity(BasePlayer player) { return null; }
```

#### `CanLootEntity`
Intercepts/can cancel `RidableHorse.SERVER_OpenLoot` runs (`CanLootEntity`).
```c#
private object? CanLootEntity(RPCMessage rpc) { return null; }
```

#### `CanLootEntity`
Notifies when `StorageContainer.PlayerOpenLoot` runs (`CanLootEntity`).
```c#
private void CanLootEntity(BasePlayer player, String panelToOpen, Boolean doPositionChecks) {  }
```

#### `CanLootEntity`
Notifies when `ContainerIOEntity.PlayerOpenLoot` runs (`CanLootEntity`).
```c#
private void CanLootEntity(BasePlayer player, String panelToOpen, Boolean doPositionChecks) {  }
```

#### `CanLootEntity`
Notifies when `IndustrialCrafter.PlayerOpenLoot` runs (`CanLootEntity`).
```c#
private void CanLootEntity(BasePlayer player, String panelToOpen, Boolean doPositionChecks) {  }
```

#### `CanLootPlayer`
Intercepts/can cancel `BasePlayer.CanBeLooted` runs (`CanLootPlayer`).
```c#
private object? CanLootPlayer(BasePlayer player) { return null; }
```

#### `CanMountEntity`
Intercepts/can cancel `BaseMountable.MountPlayer` runs (`CanMountEntity`).
```c#
private object? CanMountEntity(BasePlayer player) { return null; }
```

#### `CanNetworkTo`
Intercepts/can cancel `BasePlayer.ShouldNetworkTo` runs (`CanNetworkTo`).
```c#
private object? CanNetworkTo(BasePlayer player) { return null; }
```

#### `CanPickupEntity`
Intercepts/can cancel `BaseCombatEntity.CanCompletePickup` runs (`CanPickupEntity`).
```c#
private object? CanPickupEntity(BasePlayer player) { return null; }
```

#### `CanPickupLock`
Intercepts/can cancel `BaseLock.RPC_TakeLock` runs (`CanPickupLock`).
```c#
private object? CanPickupLock(RPCMessage rpc) { return null; }
```

#### `CanRagdollDismount`
Intercepts/can cancel `BaseRagdoll.AllowPlayerInstigatedDismount` runs (`CanRagdollDismount`).
```c#
private object? CanRagdollDismount(BasePlayer player) { return null; }
```

#### `CanRenameBed`
Intercepts/can cancel `SleepingBag.Rename` runs (`CanRenameBed`).
```c#
private object? CanRenameBed(RPCMessage msg) { return null; }
```

#### `CanResearchItem`
Intercepts/can cancel `ResearchTable.DoResearch` runs (`CanResearchItem`).
```c#
private object? CanResearchItem(RPCMessage msg) { return null; }
```

#### `CanSetBedPublic`
Intercepts/can cancel `SleepingBag.RPC_MakePublic` runs (`CanSetBedPublic`).
```c#
private object? CanSetBedPublic(RPCMessage msg) { return null; }
```

#### `CanSetRelationship`
Intercepts/can cancel `RelationshipManager.SetRelationship` runs (`CanSetRelationship`).
```c#
private object? CanSetRelationship(BasePlayer player, BasePlayer otherPlayer, RelationshipType type, Int32 weight, Boolean sendImmediate) { return null; }
```

#### `CanSpectateTarget`
Intercepts/can cancel `BasePlayer.UpdateSpectateTarget` runs (`CanSpectateTarget`).
```c#
private object? CanSpectateTarget(String strName, Boolean invalidateIfNone, Boolean announce) { return null; }
```

#### `CanStartTattooSession`
Intercepts/can cancel `BasePlayer.StartTattooSession` runs (`CanStartTattooSession`).
```c#
private object? CanStartTattooSession(BasePlayer artist) { return null; }
```

#### `CanSwapToSeat`
Intercepts/can cancel `BaseMountable.CanSwapToThis` runs (`CanSwapToSeat`).
```c#
private object? CanSwapToSeat(BasePlayer player) { return null; }
```

#### `CanSwapToSeat`
Intercepts/can cancel `ModularCarSeat.CanSwapToThis` runs (`CanSwapToSeat`).
```c#
private object? CanSwapToSeat(BasePlayer player) { return null; }
```

#### `CanTakeCutting`
Intercepts/can cancel `GrowableEntity.TakeClones` runs (`CanTakeCutting`).
```c#
private object? CanTakeCutting(BasePlayer player) { return null; }
```

#### `CanUnlock`
Intercepts/can cancel `CodeLock.TryUnlock` runs (`CanUnlock`).
```c#
private object? CanUnlock(RPCMessage rpc) { return null; }
```

#### `CanUnlock`
Intercepts/can cancel `KeyLock.RPC_Unlock` runs (`CanUnlock`).
```c#
private object? CanUnlock(RPCMessage rpc) { return null; }
```

#### `CanUnlock`
Intercepts/can cancel `ModularCarCodeLock.TryOpenWithCode` runs (`CanUnlock`).
```c#
private object? CanUnlock(BasePlayer player, String codeEntered) { return null; }
```

#### `CanUpdateSign`
Intercepts/can cancel `Signage.CanUpdateSign` runs (`CanUpdateSign`).
```c#
private object? CanUpdateSign(BasePlayer player) { return null; }
```

#### `CanUpdateSign`
Intercepts/can cancel `PhotoFrame.CanUpdateSign` runs (`CanUpdateSign`).
```c#
private object? CanUpdateSign(BasePlayer player) { return null; }
```

#### `CanUpdateSign`
Intercepts/can cancel `CarvablePumpkin.CanUpdateSign` runs (`CanUpdateSign`).
```c#
private object? CanUpdateSign(BasePlayer player) { return null; }
```

#### `CanUseGesture`
Intercepts/can cancel `GestureConfig.IsOwnedBy` runs (`CanUseGesture`).
```c#
private object? CanUseGesture(BasePlayer player, Boolean allowCinematic) { return null; }
```

#### `CanUseHBHFSensor`
Intercepts/can cancel `HBHFSensor.CanUse` runs (`CanUseHBHFSensor`).
```c#
private object? CanUseHBHFSensor(BasePlayer player) { return null; }
```

#### `CanUseLockedEntity`
Intercepts/can cancel `CodeLock.OnTryToOpen` runs (`CanUseLockedEntity`).
```c#
private object? CanUseLockedEntity(BasePlayer player) { return null; }
```

#### `CanUseLockedEntity`
Intercepts/can cancel `CodeLock.OnTryToClose` runs (`CanUseLockedEntity`).
```c#
private object? CanUseLockedEntity(BasePlayer player) { return null; }
```

#### `CanUseLockedEntity`
Intercepts/can cancel `KeyLock.OnTryToClose` runs (`CanUseLockedEntity`).
```c#
private object? CanUseLockedEntity(BasePlayer player) { return null; }
```

#### `CanUseLockedEntity`
Intercepts/can cancel `KeyLock.OnTryToOpen` runs (`CanUseLockedEntity`).
```c#
private object? CanUseLockedEntity(BasePlayer player) { return null; }
```

#### `CanUseMailbox`
Intercepts/can cancel `Mailbox.PlayerIsOwner` runs (`CanUseMailbox`).
```c#
private object? CanUseMailbox(BasePlayer player) { return null; }
```

#### `CanUseWires`
Intercepts/can cancel `WireTool.CanPlayerUseWires` runs (`CanUseWires`).
```c#
private object? CanUseWires(BasePlayer player, Boolean cached, Single cacheDuration, IOEntity targetIoEnt) { return null; }
```

#### `ICanPickupEntity`
Intercepts/can cancel `DoorCloser.RPC_Take` runs (`ICanPickupEntity`).
```c#
private object? ICanPickupEntity(RPCMessage rpc) { return null; }
```

#### `ICanPickupEntity`
Intercepts/can cancel `RFTimedExplosive.Pickup` runs (`ICanPickupEntity`).
```c#
private object? ICanPickupEntity(RPCMessage msg) { return null; }
```

#### `IOnBasePlayerAttacked`
Intercepts/can cancel `BasePlayer.OnAttacked` runs (`IOnBasePlayerAttacked`).
```c#
private object? IOnBasePlayerAttacked(HitInfo info) { return null; }
```

#### `IOnBasePlayerHurt`
Intercepts/can cancel `BasePlayer.Hurt` runs (`IOnBasePlayerHurt`).
```c#
private object? IOnBasePlayerHurt(HitInfo info) { return null; }
```

#### `IOnPlayerBanned`
Notifies when `ServerMgr.OnValidateAuthTicketResponse` runs (`IOnPlayerBanned`).
```c#
private void IOnPlayerBanned(UInt64 SteamId, UInt64 OwnerId, AuthResponse Status) {  }
```

#### `IOnPlayerChat`
Notifies when `ConVar.Chat/<sayAs>d__22.MoveNext` runs (`IOnPlayerChat`).
```c#
private void IOnPlayerChat() {  }
```

#### `IOnPlayerChat`
Notifies when `ConVar.Chat/<sayAs>d__22.MoveNext` runs (`IOnPlayerChat`).
```c#
private void IOnPlayerChat() {  }
```

#### `IOnPlayerChat`
Notifies when `ConVar.Chat/<sayAs>d__22.MoveNext` runs (`IOnPlayerChat`).
```c#
private void IOnPlayerChat() {  }
```

#### `IOnPlayerConnected`
Notifies when `BasePlayer.PlayerInit` runs (`IOnPlayerConnected`).
```c#
private void IOnPlayerConnected(Connection c) {  }
```

#### `IOnUserApprove`
Intercepts/can cancel `ConnectionAuth.OnNewConnection` runs (`IOnUserApprove`).
```c#
private object? IOnUserApprove(Connection connection) { return null; }
```

#### `OnActiveItemChange`
Intercepts/can cancel `BasePlayer.UpdateActiveItem` runs (`OnActiveItemChange`).
```c#
private object? OnActiveItemChange(ItemId itemID) { return null; }
```

#### `OnActiveItemChanged`
Notifies when `BasePlayer.UpdateActiveItem` runs (`OnActiveItemChanged`).
```c#
private void OnActiveItemChanged(ItemId itemID) {  }
```

#### `OnActiveTelephoneUpdated`
Notifies when `BasePlayer.SetActiveTelephone` runs (`OnActiveTelephoneUpdated`).
```c#
private void OnActiveTelephoneUpdated(PhoneController t) {  }
```

#### `OnCentralizedBanCheck`
Notifies when `Auth_CentralizedBans/<Run>d__0.MoveNext` runs (`OnCentralizedBanCheck`).
```c#
private void OnCentralizedBanCheck() {  }
```

#### `OnClientAuth`
Notifies when `ServerMgr.OnGiveUserInformation` runs (`OnClientAuth`).
```c#
private void OnClientAuth(Message packet) {  }
```

#### `OnClientCommand`
Intercepts/can cancel `ConsoleNetwork.OnClientCommand` runs (`OnClientCommand`).
```c#
private object? OnClientCommand(Message packet) { return null; }
```

#### `OnClientDisconnect`
Notifies when `ServerMgr.ReadDisconnectReason` runs (`OnClientDisconnect`).
```c#
private void OnClientDisconnect(Message packet) {  }
```

#### `OnClientProjectileEffectCreate`
Intercepts/can cancel `BaseProjectile.CreateProjectileEffectClientside` runs (`OnClientProjectileEffectCreate`).
```c#
private object? OnClientProjectileEffectCreate(String prefabName, Vector3 pos, Vector3 velocity, Int32 seed, Connection sourceConnection, Boolean silenced, Boolean forceClientsideEffects, List`1 targets, Single distanceOverride) { return null; }
```

#### `OnClothingItemChanged`
Notifies when `PlayerInventory.OnClothingChanged` runs (`OnClothingItemChanged`).
```c#
private void OnClothingItemChanged(Item item, Boolean bAdded, BasePlayer sourcePlayer) {  }
```

#### `OnCuttingTake`
Notifies when `GrowableEntity.TakeClones` runs (`OnCuttingTake`).
```c#
private void OnCuttingTake(BasePlayer player) {  }
```

#### `OnCuttingTake`
Notifies when `GrowableEntity.TakeClones` runs (`OnCuttingTake`).
```c#
private void OnCuttingTake(BasePlayer player) {  }
```

#### `OnCuttingTaken`
Notifies when `GrowableEntity.TakeClones` runs (`OnCuttingTaken`).
```c#
private void OnCuttingTaken(BasePlayer player) {  }
```

#### `OnDefaultItemsReceive`
Intercepts/can cancel `PlayerInventory.GiveDefaultItems` runs (`OnDefaultItemsReceive`).
```c#
private object? OnDefaultItemsReceive() { return null; }
```

#### `OnDefaultItemsReceived`
Notifies when `PlayerInventory.GiveDefaultItems` runs (`OnDefaultItemsReceived`).
```c#
private void OnDefaultItemsReceived() {  }
```

#### `OnDemoRecordingStart`
Intercepts/can cancel `BasePlayer.StartServerDemoRecording` runs (`OnDemoRecordingStart`).
```c#
private object? OnDemoRecordingStart() { return null; }
```

#### `OnDemoRecordingStarted`
Notifies when `BasePlayer.StartServerDemoRecording` runs (`OnDemoRecordingStarted`).
```c#
private void OnDemoRecordingStarted() {  }
```

#### `OnDemoRecordingStop`
Intercepts/can cancel `BasePlayer.StopServerDemoRecording` runs (`OnDemoRecordingStop`).
```c#
private object? OnDemoRecordingStop() { return null; }
```

#### `OnDemoRecordingStopped`
Notifies when `BasePlayer.StopServerDemoRecording` runs (`OnDemoRecordingStopped`).
```c#
private void OnDemoRecordingStopped() {  }
```

#### `OnEntityMounted`
Notifies when `BaseMountable.MountPlayer` runs (`OnEntityMounted`).
```c#
private void OnEntityMounted(BasePlayer player) {  }
```

#### `OnEyePosValidate`
Intercepts/can cancel `AttackEntity.ValidateEyePos` runs (`OnEyePosValidate`).
```c#
private object? OnEyePosValidate(BasePlayer player, Vector3 eyePos, Boolean checkLineOfSight) { return null; }
```

#### `OnFeedbackReported`
Notifies when `BasePlayer/<OnFeedbackReport>d__829.MoveNext` runs (`OnFeedbackReported`).
```c#
private void OnFeedbackReported() {  }
```

#### `OnFindSpawnPoint`
Intercepts/can cancel `ServerMgr.FindSpawnPoint` runs (`OnFindSpawnPoint`).
```c#
private object? OnFindSpawnPoint(BasePlayer forPlayer, UInt64 teamId) { return null; }
```

#### `OnFogOfWarCleared`
Notifies when `BasePlayer.ServerClearFog` runs (`OnFogOfWarCleared`).
```c#
private void OnFogOfWarCleared(Boolean mainland, Boolean deepSea) {  }
```

#### `OnFogOfWarImageUpdate`
Intercepts/can cancel `BasePlayer.FogImageUpdate` runs (`OnFogOfWarImageUpdate`).
```c#
private object? OnFogOfWarImageUpdate(RPCMessage msg) { return null; }
```

#### `OnFogOfWarStale`
Notifies when `BasePlayer.OnFogOfWarStale` runs (`OnFogOfWarStale`).
```c#
private void OnFogOfWarStale() {  }
```

#### `OnInventoryNetworkUpdate`
Intercepts/can cancel `PlayerInventory.SendUpdatedInventoryInternal` runs (`OnInventoryNetworkUpdate`).
```c#
private object? OnInventoryNetworkUpdate(Type type, ItemContainer container, NetworkInventoryMode mode) { return null; }
```

#### `OnLootEntity`
Notifies when `PlayerLoot.StartLootingEntity` runs (`OnLootEntity`).
```c#
private void OnLootEntity(BaseEntity targetEntity, Boolean doPositionChecks) {  }
```

#### `OnLootEntityEnd`
Notifies when `LootableCorpse.PlayerStoppedLooting` runs (`OnLootEntityEnd`).
```c#
private void OnLootEntityEnd(BasePlayer player) {  }
```

#### `OnLootEntityEnd`
Notifies when `StorageContainer.PlayerStoppedLooting` runs (`OnLootEntityEnd`).
```c#
private void OnLootEntityEnd(BasePlayer player) {  }
```

#### `OnLootEntityEnd`
Notifies when `ContainerIOEntity.PlayerStoppedLooting` runs (`OnLootEntityEnd`).
```c#
private void OnLootEntityEnd(BasePlayer player) {  }
```

#### `OnLootEntityEnd`
Notifies when `DroppedItemContainer.PlayerStoppedLooting` runs (`OnLootEntityEnd`).
```c#
private void OnLootEntityEnd(BasePlayer player) {  }
```

#### `OnLootEntityEnd`
Notifies when `ItemBasedFlowRestrictor.PlayerStoppedLooting` runs (`OnLootEntityEnd`).
```c#
private void OnLootEntityEnd(BasePlayer player) {  }
```

#### `OnLootItem`
Notifies when `PlayerLoot.StartLootingItem` runs (`OnLootItem`).
```c#
private void OnLootItem(Item item) {  }
```

#### `OnLootNetworkUpdate`
Intercepts/can cancel `PlayerLoot.SendUpdate` runs (`OnLootNetworkUpdate`).
```c#
private object? OnLootNetworkUpdate() { return null; }
```

#### `OnLootPlayer`
Notifies when `BasePlayer.RPC_LootPlayer` runs (`OnLootPlayer`).
```c#
private void OnLootPlayer(RPCMessage msg) {  }
```

#### `OnMapMarkerAdd`
Notifies when `BasePlayer.Server_AddMarker` runs (`OnMapMarkerAdd`).
```c#
private void OnMapMarkerAdd(RPCMessage msg) {  }
```

#### `OnMapMarkerAdd`
Notifies when `BasePlayer.Server_AddMarker` runs (`OnMapMarkerAdd`).
```c#
private void OnMapMarkerAdd(RPCMessage msg) {  }
```

#### `OnMapMarkerAdded`
Notifies when `BasePlayer.Server_AddMarker` runs (`OnMapMarkerAdded`).
```c#
private void OnMapMarkerAdded(RPCMessage msg) {  }
```

#### `OnMapMarkerRemove`
Intercepts/can cancel `BasePlayer.Server_RemovePointOfInterest` runs (`OnMapMarkerRemove`).
```c#
private object? OnMapMarkerRemove(RPCMessage msg) { return null; }
```

#### `OnMapMarkersClear`
Intercepts/can cancel `BasePlayer.Server_ClearMapMarkers` runs (`OnMapMarkersClear`).
```c#
private object? OnMapMarkersClear(RPCMessage msg) { return null; }
```

#### `OnMapMarkersCleared`
Notifies when `BasePlayer.Server_ClearMapMarkers` runs (`OnMapMarkersCleared`).
```c#
private void OnMapMarkersCleared(RPCMessage msg) {  }
```

#### `OnMeleeAttack`
Intercepts/can cancel `BaseMelee.PlayerAttack` runs (`OnMeleeAttack`).
```c#
private object? OnMeleeAttack(RPCMessage msg) { return null; }
```

#### `OnMetalDetectorFlagRequest`
Notifies when `BaseMetalDetector.RPC_RequestFlag` runs (`OnMetalDetectorFlagRequest`).
```c#
private void OnMetalDetectorFlagRequest(RPCMessage rpc) {  }
```

#### `OnPayForPlacement`
Intercepts/can cancel `Planner.PayForPlacement` runs (`OnPayForPlacement`).
```c#
private object? OnPayForPlacement(BasePlayer player, Construction component) { return null; }
```

#### `OnPayForPlacement`
Intercepts/can cancel `WallpaperPlanner.PayForPlacement` runs (`OnPayForPlacement`).
```c#
private object? OnPayForPlacement(BasePlayer player, Construction component) { return null; }
```

#### `OnPayForUpgrade`
Intercepts/can cancel `BuildingBlock.PayForUpgrade` runs (`OnPayForUpgrade`).
```c#
private object? OnPayForUpgrade(ConstructionGrade g, BasePlayer player) { return null; }
```

#### `OnPlayerActiveShieldDrop`
Intercepts/can cancel `PlayerBelt.DropActive` runs (`OnPlayerActiveShieldDrop`).
```c#
private object? OnPlayerActiveShieldDrop(Vector3 position, Vector3 velocity) { return null; }
```

#### `OnPlayerAddModifiers`
Notifies when `ItemModConsume.DoAction` runs (`OnPlayerAddModifiers`).
```c#
private void OnPlayerAddModifiers(Item item, BasePlayer player) {  }
```

#### `OnPlayerAssist`
Intercepts/can cancel `BasePlayer.RPC_Assist` runs (`OnPlayerAssist`).
```c#
private object? OnPlayerAssist(RPCMessage msg) { return null; }
```

#### `OnPlayerAttack`
Notifies when `BaseMelee.DoAttackShared` runs (`OnPlayerAttack`).
```c#
private void OnPlayerAttack(HitInfo info) {  }
```

#### `OnPlayerAttack`
Notifies when `BasePlayer.OnProjectileAttack` runs (`OnPlayerAttack`).
```c#
private void OnPlayerAttack(RPCMessage msg) {  }
```

#### `OnPlayerBanned`
Notifies when `EACServer.OnClientActionRequired` runs (`OnPlayerBanned`).
```c#
private void OnPlayerBanned(OnClientActionRequiredCallbackInfo& data) {  }
```

#### `OnPlayerColliderEnable`
Intercepts/can cancel `BasePlayer.EnablePlayerCollider` runs (`OnPlayerColliderEnable`).
```c#
private object? OnPlayerColliderEnable() { return null; }
```

#### `OnPlayerCorpseSpawn`
Notifies when `BasePlayer.CreateCorpse` runs (`OnPlayerCorpseSpawn`).
```c#
private void OnPlayerCorpseSpawn(PlayerFlags flagsOnDeath, Vector3 posOnDeath, Quaternion rotOnDeath, List`1 triggersOnDeath, Boolean forceServerSide) {  }
```

#### `OnPlayerCorpseSpawned`
Notifies when `BasePlayer.CreateCorpse` runs (`OnPlayerCorpseSpawned`).
```c#
private void OnPlayerCorpseSpawned(PlayerFlags flagsOnDeath, Vector3 posOnDeath, Quaternion rotOnDeath, List`1 triggersOnDeath, Boolean forceServerSide) {  }
```

#### `OnPlayerDeath`
Intercepts/can cancel `BasePlayer.Die` runs (`OnPlayerDeath`).
```c#
private object? OnPlayerDeath(HitInfo info) { return null; }
```

#### `OnPlayerDig`
Intercepts/can cancel `BaseDiggableEntity.Dig` runs (`OnPlayerDig`).
```c#
private object? OnPlayerDig(BasePlayer player) { return null; }
```

#### `OnPlayerDigComplete`
Intercepts/can cancel `BaseDiggableEntity.OnFullyDug` runs (`OnPlayerDigComplete`).
```c#
private object? OnPlayerDigComplete(BasePlayer player) { return null; }
```

#### `OnPlayerDigComplete`
Intercepts/can cancel `MetalDetectorFlag.OnFullyDug` runs (`OnPlayerDigComplete`).
```c#
private object? OnPlayerDigComplete(BasePlayer player) { return null; }
```

#### `OnPlayerDisconnected`
Notifies when `ServerMgr.OnDisconnected` runs (`OnPlayerDisconnected`).
```c#
private void OnPlayerDisconnected(String strReason, Connection connection) {  }
```

#### `OnPlayerDismountFailed`
Notifies when `BaseMountable.RPC_WantsDismount` runs (`OnPlayerDismountFailed`).
```c#
private void OnPlayerDismountFailed(RPCMessage msg) {  }
```

#### `OnPlayerDrink`
Intercepts/can cancel `LiquidContainer.SVDrink` runs (`OnPlayerDrink`).
```c#
private object? OnPlayerDrink(RPCMessage rpc) { return null; }
```

#### `OnPlayerDropActiveItem`
Intercepts/can cancel `PlayerBelt.DropActive` runs (`OnPlayerDropActiveItem`).
```c#
private object? OnPlayerDropActiveItem(Vector3 position, Vector3 velocity) { return null; }
```

#### `OnPlayerHandcuff`
Intercepts/can cancel `Handcuffs.SV_HandcuffVictim` runs (`OnPlayerHandcuff`).
```c#
private object? OnPlayerHandcuff(BasePlayer victim, BasePlayer handcuffer) { return null; }
```

#### `OnPlayerHandcuffed`
Notifies when `Handcuffs.SV_HandcuffVictim` runs (`OnPlayerHandcuffed`).
```c#
private void OnPlayerHandcuffed(BasePlayer victim, BasePlayer handcuffer) {  }
```

#### `OnPlayerHealthChange`
Intercepts/can cancel `BasePlayer.OnHealthChanged` runs (`OnPlayerHealthChange`).
```c#
private object? OnPlayerHealthChange(Single oldvalue, Single newvalue) { return null; }
```

#### `OnPlayerInput`
Intercepts/can cancel `BasePlayer.OnReceiveTick` runs (`OnPlayerInput`).
```c#
private object? OnPlayerInput(PlayerTick msg, Boolean wasPlayerStalled) { return null; }
```

#### `OnPlayerKeepAlive`
Intercepts/can cancel `BasePlayer.RPC_KeepAlive` runs (`OnPlayerKeepAlive`).
```c#
private object? OnPlayerKeepAlive(RPCMessage msg) { return null; }
```

#### `OnPlayerKicked`
Notifies when `BasePlayer.Kick` runs (`OnPlayerKicked`).
```c#
private void OnPlayerKicked(String reason, Boolean reserveSlot) {  }
```

#### `OnPlayerKicked`
Notifies when `EACServer.OnClientActionRequired` runs (`OnPlayerKicked`).
```c#
private void OnPlayerKicked(OnClientActionRequiredCallbackInfo& data) {  }
```

#### `OnPlayerLand`
Intercepts/can cancel `BasePlayer.ApplyFallDamageFromVelocity` runs (`OnPlayerLand`).
```c#
private object? OnPlayerLand(Single velocity) { return null; }
```

#### `OnPlayerLanded`
Notifies when `BasePlayer.ApplyFallDamageFromVelocity` runs (`OnPlayerLanded`).
```c#
private void OnPlayerLanded(Single velocity) {  }
```

#### `OnPlayerLootEnd`
Notifies when `PlayerLoot.Clear` runs (`OnPlayerLootEnd`).
```c#
private void OnPlayerLootEnd() {  }
```

#### `OnPlayerMarkersSend`
Notifies when `BasePlayer.SendMarkersToClient` runs (`OnPlayerMarkersSend`).
```c#
private void OnPlayerMarkersSend() {  }
```

#### `OnPlayerMetabolize`
Notifies when `PlayerMetabolism.ServerUpdate` runs (`OnPlayerMetabolize`).
```c#
private void OnPlayerMetabolize(BaseCombatEntity ownerEntity, Single delta) {  }
```

#### `OnPlayerPingsSend`
Notifies when `BasePlayer.SendPingsToClient` runs (`OnPlayerPingsSend`).
```c#
private void OnPlayerPingsSend() {  }
```

#### `OnPlayerRecover`
Intercepts/can cancel `BasePlayer.RecoverFromWounded` runs (`OnPlayerRecover`).
```c#
private object? OnPlayerRecover() { return null; }
```

#### `OnPlayerRecovered`
Notifies when `BasePlayer.RecoverFromWounded` runs (`OnPlayerRecovered`).
```c#
private void OnPlayerRecovered() {  }
```

#### `OnPlayerReported`
Notifies when `BasePlayer/<OnPlayerReported>d__828.MoveNext` runs (`OnPlayerReported`).
```c#
private void OnPlayerReported() {  }
```

#### `OnPlayerRespawn`
Intercepts/can cancel `BasePlayer.Respawn` runs (`OnPlayerRespawn`).
```c#
private object? OnPlayerRespawn() { return null; }
```

#### `OnPlayerRespawn`
Intercepts/can cancel `SleepingBag.SpawnPlayer` runs (`OnPlayerRespawn`).
```c#
private object? OnPlayerRespawn(BasePlayer player, NetworkableId sleepingBag) { return null; }
```

#### `OnPlayerRespawned`
Notifies when `BasePlayer.RespawnAt` runs (`OnPlayerRespawned`).
```c#
private void OnPlayerRespawned(Vector3 position, Quaternion rotation, BaseEntity spawnPointEntity) {  }
```

#### `OnPlayerRevive`
Intercepts/can cancel `BasePlayer.OnMedicalToolApplied` runs (`OnPlayerRevive`).
```c#
private object? OnPlayerRevive(BasePlayer fromPlayer, ItemDefinition itemDef, ItemModConsumable consumable, MedicalTool medicalToolEntity, Boolean canRevive) { return null; }
```

#### `OnPlayerSetInfo`
Notifies when `ServerMgr.ClientReady` runs (`OnPlayerSetInfo`).
```c#
private void OnPlayerSetInfo(Message packet) {  }
```

#### `OnPlayerSetInfo`
Notifies when `BasePlayer.SetInfo` runs (`OnPlayerSetInfo`).
```c#
private void OnPlayerSetInfo(String key, String val) {  }
```

#### `OnPlayerSleep`
Notifies when `BasePlayer.StartSleeping` runs (`OnPlayerSleep`).
```c#
private void OnPlayerSleep() {  }
```

#### `OnPlayerSleepEnd`
Intercepts/can cancel `BasePlayer.EndSleeping` runs (`OnPlayerSleepEnd`).
```c#
private object? OnPlayerSleepEnd() { return null; }
```

#### `OnPlayerSleepEnded`
Notifies when `BasePlayer.EndSleeping` runs (`OnPlayerSleepEnded`).
```c#
private void OnPlayerSleepEnded() {  }
```

#### `OnPlayerSpawn`
Notifies when `ServerMgr.SpawnNewPlayer` runs (`OnPlayerSpawn`).
```c#
private void OnPlayerSpawn(Connection connection) {  }
```

#### `OnPlayerSpectate`
Intercepts/can cancel `BasePlayer.StartSpectating` runs (`OnPlayerSpectate`).
```c#
private object? OnPlayerSpectate() { return null; }
```

#### `OnPlayerSpectateEnd`
Intercepts/can cancel `BasePlayer.StopSpectating` runs (`OnPlayerSpectateEnd`).
```c#
private object? OnPlayerSpectateEnd() { return null; }
```

#### `OnPlayerStudyBlueprint`
Intercepts/can cancel `ItemModStudyBlueprint.ServerCommand` runs (`OnPlayerStudyBlueprint`).
```c#
private object? OnPlayerStudyBlueprint(Item item, String command, BasePlayer player) { return null; }
```

#### `OnPlayerTick`
Intercepts/can cancel `BasePlayer.OnReceiveTick` runs (`OnPlayerTick`).
```c#
private object? OnPlayerTick(PlayerTick msg, Boolean wasPlayerStalled) { return null; }
```

#### `OnPlayerUnvanish`
Intercepts/can cancel `ConVar.Debugging.invis` runs (`OnPlayerUnvanish`).
```c#
private object? OnPlayerUnvanish(Arg arg) { return null; }
```

#### `OnPlayerUnvanished`
Notifies when `ConVar.Debugging.invis` runs (`OnPlayerUnvanished`).
```c#
private void OnPlayerUnvanished(Arg arg) {  }
```

#### `OnPlayerUnvanished`
Notifies when `ConVar.Debugging.invis` runs (`OnPlayerUnvanished`).
```c#
private void OnPlayerUnvanished(Arg arg) {  }
```

#### `OnPlayerVanish`
Intercepts/can cancel `ConVar.Debugging.invis` runs (`OnPlayerVanish`).
```c#
private object? OnPlayerVanish(Arg arg) { return null; }
```

#### `OnPlayerVanished`
Notifies when `ConVar.Debugging.invis` runs (`OnPlayerVanished`).
```c#
private void OnPlayerVanished(Arg arg) {  }
```

#### `OnPlayerViolation`
Intercepts/can cancel `AntiHack.AddViolation` runs (`OnPlayerViolation`).
```c#
private object? OnPlayerViolation(BasePlayer ply, AntiHackType type, Single amount, GameObject gameObject) { return null; }
```

#### `OnPlayerVoice`
Intercepts/can cancel `ServerMgr.OnPlayerVoice` runs (`OnPlayerVoice`).
```c#
private object? OnPlayerVoice(Message packet) { return null; }
```

#### `OnPlayerWantsDismount`
Intercepts/can cancel `BaseMountable.RPC_WantsDismount` runs (`OnPlayerWantsDismount`).
```c#
private object? OnPlayerWantsDismount(RPCMessage msg) { return null; }
```

#### `OnPlayerWantsMount`
Intercepts/can cancel `BaseMountable.WantsMount` runs (`OnPlayerWantsMount`).
```c#
private object? OnPlayerWantsMount(BasePlayer player) { return null; }
```

#### `OnPlayerWound`
Intercepts/can cancel `BasePlayer.BecomeWounded` runs (`OnPlayerWound`).
```c#
private object? OnPlayerWound(HitInfo info) { return null; }
```

#### `OnPortalUse`
Intercepts/can cancel `BasePortal.UsePortal` runs (`OnPortalUse`).
```c#
private object? OnPortalUse(BasePlayer player) { return null; }
```

#### `OnPortalUsed`
Notifies when `BasePortal.UsePortal` runs (`OnPortalUsed`).
```c#
private void OnPortalUsed(BasePlayer player) {  }
```

#### `OnRequestFlag`
Notifies when `BaseMetalDetector.RPC_RequestFlag` runs (`OnRequestFlag`).
```c#
private void OnRequestFlag(RPCMessage rpc) {  }
```

#### `OnRespawnInformationGiven`
Notifies when `BasePlayer.SendRespawnOptions` runs (`OnRespawnInformationGiven`).
```c#
private void OnRespawnInformationGiven() {  }
```

#### `OnRunPlayerMetabolism`
Intercepts/can cancel `PlayerMetabolism.RunMetabolism` runs (`OnRunPlayerMetabolism`).
```c#
private object? OnRunPlayerMetabolism(BaseCombatEntity ownerEntity, Single delta) { return null; }
```

#### `OnSendMarkersToClient`
Notifies when `BasePlayer.SendMarkersToClient` runs (`OnSendMarkersToClient`).
```c#
private void OnSendMarkersToClient() {  }
```

#### `OnSendModelState`
Notifies when `BasePlayer.SendModelState` runs (`OnSendModelState`).
```c#
private void OnSendModelState(Boolean force) {  }
```

#### `OnSignalBroadcast`
Intercepts/can cancel `BaseEntity.SignalBroadcast` runs (`OnSignalBroadcast`).
```c#
private object? OnSignalBroadcast(Signal signal, String arg, Connection sourceConnection) { return null; }
```

#### `OnSpinWheel`
Intercepts/can cancel `SpinnerWheel.RPC_Spin` runs (`OnSpinWheel`).
```c#
private object? OnSpinWheel(RPCMessage rpc) { return null; }
```

#### `OnSteamInventoryUpdated`
Notifies when `SteamInventory/<UpdateSteamInventory>d__12.MoveNext` runs (`OnSteamInventoryUpdated`).
```c#
private void OnSteamInventoryUpdated() {  }
```

#### `OnTattooApplied`
Notifies when `BasePlayer.ApplyTattoo` runs (`OnTattooApplied`).
```c#
private void OnTattooApplied(BasePlayer artist, Byte[] headPng, Byte[] bodyPng, Byte[] headOriginal, Byte[] bodyOriginal, Boolean moderate) {  }
```

#### `OnThreatLevelUpdate`
Intercepts/can cancel `BasePlayer.EnsureUpdated` runs (`OnThreatLevelUpdate`).
```c#
private object? OnThreatLevelUpdate() { return null; }
```

#### `OnTryLootEntity`
Intercepts/can cancel `RidableHorse2.SERVER_OpenLoot` runs (`OnTryLootEntity`).
```c#
private object? OnTryLootEntity(BaseEntity/RPCMessage) { return null; }
```

#### `OnWireClear`
Notifies when `WireTool.AttemptClearSlot` runs (`OnWireClear`).
```c#
private void OnWireClear(BaseNetworkable clearEnt, BasePlayer ply, Int32 clearIndex, Boolean isInput) {  }
```

#### `OnWireConnect`
Intercepts/can cancel `WireTool.RPC_MakeConnection` runs (`OnWireConnect`).
```c#
private object? OnWireConnect(RPCMessage rpc) { return null; }
```

### Primitive (7)

#### `OnCatapultFireForce`
Intercepts/can cancel `Catapult.Fire` runs (`OnCatapultFireForce`).
```c#
private object? OnCatapultFireForce(BasePlayer shooter, Single force) { return null; }
```

#### `OnMountedWeaponReload`
Intercepts/can cancel `BaseMountedWeapon.ServerStartReload` runs (`OnMountedWeaponReload`).
```c#
private object? OnMountedWeaponReload(BasePlayer player) { return null; }
```

#### `OnSiegeWeaponDoorClose`
Intercepts/can cancel `BatteringRam.RPC_CloseDoor` runs (`OnSiegeWeaponDoorClose`).
```c#
private object? OnSiegeWeaponDoorClose(RPCMessage rpc) { return null; }
```

#### `OnSiegeWeaponDoorOpen`
Intercepts/can cancel `BatteringRam.RPC_OpenDoor` runs (`OnSiegeWeaponDoorOpen`).
```c#
private object? OnSiegeWeaponDoorOpen(RPCMessage rpc) { return null; }
```

#### `OnSiegeWeaponFire`
Intercepts/can cancel `Catapult.SERVER_WantsFire` runs (`OnSiegeWeaponFire`).
```c#
private object? OnSiegeWeaponFire(RPCMessage msg) { return null; }
```

#### `OnSiegeWeaponFire`
Intercepts/can cancel `BatteringRam.SERVER_WantsAttack` runs (`OnSiegeWeaponFire`).
```c#
private object? OnSiegeWeaponFire(RPCMessage msg) { return null; }
```

#### `OnSiegeWeaponPull`
Intercepts/can cancel `BaseSiegeWeapon.SERVER_StartPulling` runs (`OnSiegeWeaponPull`).
```c#
private object? OnSiegeWeaponPull(RPCMessage msg) { return null; }
```

### Queue (4)

#### `OnConnectionDequeue`
Intercepts/can cancel `ConnectionQueue.RemoveConnection` runs (`OnConnectionDequeue`).
```c#
private object? OnConnectionDequeue(Connection connection) { return null; }
```

#### `OnConnectionQueue`
Intercepts/can cancel `ConnectionQueue.Join` runs (`OnConnectionQueue`).
```c#
private object? OnConnectionQueue(Connection connection) { return null; }
```

#### `OnQueueCycle`
Intercepts/can cancel `ConnectionQueue.Cycle` runs (`OnQueueCycle`).
```c#
private object? OnQueueCycle(Int32 availableSlots) { return null; }
```

#### `OnQueueUpdate`
Intercepts/can cancel `ConnectionQueue.SendQueueUpdate` runs (`OnQueueUpdate`).
```c#
private object? OnQueueUpdate(Connection c, Int32 position) { return null; }
```

### Radio (24)

#### `OnBoomboxIsStationValid`
Notifies when `BoomBox.IsStationValid` runs (`OnBoomboxIsStationValid`).
```c#
private void OnBoomboxIsStationValid(String url) {  }
```

#### `OnBoomboxPlayToggle`
Notifies when `BoomBox.ServerTogglePlay` runs (`OnBoomboxPlayToggle`).
```c#
private void OnBoomboxPlayToggle(Boolean play) {  }
```

#### `OnBoomboxRadioIPUpdate`
Notifies when `BoomBox.Server_UpdateRadioIP` runs (`OnBoomboxRadioIPUpdate`).
```c#
private void OnBoomboxRadioIPUpdate(RPCMessage msg) {  }
```

#### `OnBoomboxStationUpdate`
Intercepts/can cancel `BoomBox.Server_UpdateRadioIP` runs (`OnBoomboxStationUpdate`).
```c#
private object? OnBoomboxStationUpdate(RPCMessage msg) { return null; }
```

#### `OnBoomboxStationUpdated`
Notifies when `BoomBox.Server_UpdateRadioIP` runs (`OnBoomboxStationUpdated`).
```c#
private void OnBoomboxStationUpdated(RPCMessage msg) {  }
```

#### `OnBoomboxStationValidate`
Intercepts/can cancel `BoomBox.IsStationValid` runs (`OnBoomboxStationValidate`).
```c#
private object? OnBoomboxStationValidate(String url) { return null; }
```

#### `OnBoomboxToggle`
Intercepts/can cancel `BoomBox.ServerTogglePlay` runs (`OnBoomboxToggle`).
```c#
private object? OnBoomboxToggle(RPCMessage msg, Boolean bypassPower) { return null; }
```

#### `OnRfBroadcasterAdd`
Intercepts/can cancel `RFManager.AddBroadcaster` runs (`OnRfBroadcasterAdd`).
```c#
private object? OnRfBroadcasterAdd(Int32 frequency, IRFObject obj) { return null; }
```

#### `OnRfBroadcasterAdded`
Notifies when `RFManager.AddBroadcaster` runs (`OnRfBroadcasterAdded`).
```c#
private void OnRfBroadcasterAdded(Int32 frequency, IRFObject obj) {  }
```

#### `OnRfBroadcasterRemove`
Intercepts/can cancel `RFManager.RemoveBroadcaster` runs (`OnRfBroadcasterRemove`).
```c#
private object? OnRfBroadcasterRemove(Int32 frequency, IRFObject obj) { return null; }
```

#### `OnRfBroadcasterRemoved`
Notifies when `RFManager.RemoveBroadcaster` runs (`OnRfBroadcasterRemoved`).
```c#
private void OnRfBroadcasterRemoved(Int32 frequency, IRFObject obj) {  }
```

#### `OnRfFrequencyChange`
Intercepts/can cancel `RFBroadcaster.ServerSetFrequency` runs (`OnRfFrequencyChange`).
```c#
private object? OnRfFrequencyChange(RPCMessage msg) { return null; }
```

#### `OnRfFrequencyChange`
Intercepts/can cancel `RFReceiver.ServerSetFrequency` runs (`OnRfFrequencyChange`).
```c#
private object? OnRfFrequencyChange(RPCMessage msg) { return null; }
```

#### `OnRfFrequencyChange`
Intercepts/can cancel `Detonator.ServerSetFrequency` runs (`OnRfFrequencyChange`).
```c#
private object? OnRfFrequencyChange(BasePlayer player, Int32 freq) { return null; }
```

#### `OnRfFrequencyChange`
Intercepts/can cancel `PagerEntity.ServerSetFrequency` runs (`OnRfFrequencyChange`).
```c#
private object? OnRfFrequencyChange(RPCMessage msg) { return null; }
```

#### `OnRfFrequencyChanged`
Notifies when `RFBroadcaster.ServerSetFrequency` runs (`OnRfFrequencyChanged`).
```c#
private void OnRfFrequencyChanged(RPCMessage msg) {  }
```

#### `OnRfFrequencyChanged`
Notifies when `RFReceiver.ServerSetFrequency` runs (`OnRfFrequencyChanged`).
```c#
private void OnRfFrequencyChanged(RPCMessage msg) {  }
```

#### `OnRfFrequencyChanged`
Notifies when `Detonator.ServerSetFrequency` runs (`OnRfFrequencyChanged`).
```c#
private void OnRfFrequencyChanged(BasePlayer player, Int32 freq) {  }
```

#### `OnRfFrequencyChanged`
Notifies when `PagerEntity.ServerSetFrequency` runs (`OnRfFrequencyChanged`).
```c#
private void OnRfFrequencyChanged(RPCMessage msg) {  }
```

#### `OnRfListenerAdd`
Intercepts/can cancel `RFManager.AddListener` runs (`OnRfListenerAdd`).
```c#
private object? OnRfListenerAdd(Int32 frequency, IRFObject obj) { return null; }
```

#### `OnRfListenerAdded`
Notifies when `RFManager.AddListener` runs (`OnRfListenerAdded`).
```c#
private void OnRfListenerAdded(Int32 frequency, IRFObject obj) {  }
```

#### `OnRfListenerRemove`
Intercepts/can cancel `RFManager.RemoveListener` runs (`OnRfListenerRemove`).
```c#
private object? OnRfListenerRemove(Int32 frequency, IRFObject obj) { return null; }
```

#### `OnRfListenerRemoved`
Notifies when `RFManager.RemoveListener` runs (`OnRfListenerRemoved`).
```c#
private void OnRfListenerRemoved(Int32 frequency, IRFObject obj) {  }
```

#### `OnRfListenerRemoved`
Notifies when `RFManager.RemoveListener` runs (`OnRfListenerRemoved`).
```c#
private void OnRfListenerRemoved(Int32 frequency, IRFObject obj) {  }
```

### Resource (29)

#### `OnCoalingTowerGather`
Notifies when `CoalingTower.EmptyTenPercent` runs (`OnCoalingTowerGather`).
```c#
private void OnCoalingTowerGather() {  }
```

#### `OnCoalingTowerStart`
Intercepts/can cancel `CoalingTower.RPC_Unload` runs (`OnCoalingTowerStart`).
```c#
private object? OnCoalingTowerStart(RPCMessage msg) { return null; }
```

#### `OnCollectiblePickedup`
Notifies when `CollectibleEntity.DoPickup` runs (`OnCollectiblePickedup`).
```c#
private void OnCollectiblePickedup(BasePlayer reciever, Boolean eat) {  }
```

#### `OnCollectiblePickup`
Intercepts/can cancel `CollectibleEntity.DoPickup` runs (`OnCollectiblePickup`).
```c#
private object? OnCollectiblePickup(BasePlayer reciever, Boolean eat) { return null; }
```

#### `OnDispenserBonus`
Intercepts/can cancel `ResourceDispenser.AssignFinishBonus` runs (`OnDispenserBonus`).
```c#
private object? OnDispenserBonus(BasePlayer player, Single fraction, AttackEntity weapon) { return null; }
```

#### `OnDispenserBonusReceived`
Notifies when `ResourceDispenser.AssignFinishBonus` runs (`OnDispenserBonusReceived`).
```c#
private void OnDispenserBonusReceived(BasePlayer player, Single fraction, AttackEntity weapon) {  }
```

#### `OnDispenserGather`
Intercepts/can cancel `ResourceDispenser.GiveResourceFromItem` runs (`OnDispenserGather`).
```c#
private object? OnDispenserGather(BasePlayer entity, ItemAmount itemAmt, Single gatherDamage, Single destroyFraction, AttackEntity attackWeapon) { return null; }
```

#### `OnDispenserGathered`
Notifies when `ResourceDispenser.GiveResourceFromItem` runs (`OnDispenserGathered`).
```c#
private void OnDispenserGathered(BasePlayer entity, ItemAmount itemAmt, Single gatherDamage, Single destroyFraction, AttackEntity attackWeapon) {  }
```

#### `OnExcavatorGather`
Intercepts/can cancel `ExcavatorArm.ProduceResources` runs (`OnExcavatorGather`).
```c#
private object? OnExcavatorGather() { return null; }
```

#### `OnExcavatorMiningToggled`
Notifies when `ExcavatorArm.BeginMining` runs (`OnExcavatorMiningToggled`).
```c#
private void OnExcavatorMiningToggled() {  }
```

#### `OnExcavatorMiningToggled`
Notifies when `ExcavatorArm.StopMining` runs (`OnExcavatorMiningToggled`).
```c#
private void OnExcavatorMiningToggled() {  }
```

#### `OnExcavatorResourceSet`
Intercepts/can cancel `ExcavatorArm.RPC_SetResourceTarget` runs (`OnExcavatorResourceSet`).
```c#
private object? OnExcavatorResourceSet(RPCMessage msg) { return null; }
```

#### `OnGrowableGather`
Intercepts/can cancel `GrowableEntity.PickFruit` runs (`OnGrowableGather`).
```c#
private object? OnGrowableGather(BasePlayer player, Boolean eat) { return null; }
```

#### `OnGrowableGathered`
Notifies when `GrowableEntity.GiveFruit` runs (`OnGrowableGathered`).
```c#
private void OnGrowableGathered(BasePlayer player, Int32 amount, Boolean applyCondition, Boolean eat) {  }
```

#### `OnGrowableStateChange`
Intercepts/can cancel `GrowableEntity.ChangeState` runs (`OnGrowableStateChange`).
```c#
private object? OnGrowableStateChange(State state, Boolean resetAge, Boolean loading) { return null; }
```

#### `OnLootSpawn`
Intercepts/can cancel `LootContainer.SpawnLoot` runs (`OnLootSpawn`).
```c#
private object? OnLootSpawn() { return null; }
```

#### `OnLootSpawn`
Intercepts/can cancel `LootFill.DelayFill` runs (`OnLootSpawn`).
```c#
private object? OnLootSpawn() { return null; }
```

#### `OnQuarryConsumeFuel`
Intercepts/can cancel `MiningQuarry.FuelCheck` runs (`OnQuarryConsumeFuel`).
```c#
private object? OnQuarryConsumeFuel() { return null; }
```

#### `OnQuarryGather`
Notifies when `MiningQuarry.ProcessResources` runs (`OnQuarryGather`).
```c#
private void OnQuarryGather() {  }
```

#### `OnQuarryToggle`
Intercepts/can cancel `EngineSwitch.StartEngine` runs (`OnQuarryToggle`).
```c#
private object? OnQuarryToggle(RPCMessage msg) { return null; }
```

#### `OnQuarryToggle`
Intercepts/can cancel `EngineSwitch.StopEngine` runs (`OnQuarryToggle`).
```c#
private object? OnQuarryToggle(RPCMessage msg) { return null; }
```

#### `OnQuarryToggled`
Notifies when `EngineSwitch.StopEngine` runs (`OnQuarryToggled`).
```c#
private void OnQuarryToggled(RPCMessage msg) {  }
```

#### `OnQuarryToggled`
Notifies when `EngineSwitch.StopEngine` runs (`OnQuarryToggled`).
```c#
private void OnQuarryToggled(RPCMessage msg) {  }
```

#### `OnQuarryToggled`
Notifies when `EngineSwitch.StartEngine` runs (`OnQuarryToggled`).
```c#
private void OnQuarryToggled(RPCMessage msg) {  }
```

#### `OnQuarryToggled`
Notifies when `EngineSwitch.StartEngine` runs (`OnQuarryToggled`).
```c#
private void OnQuarryToggled(RPCMessage msg) {  }
```

#### `OnRandomItemAward`
Notifies when `RandomItemDispenser.TryAward` runs (`OnRandomItemAward`).
```c#
private void OnRandomItemAward(RandomItemChance itemChance, BasePlayer forPlayer, Vector3 distributorPosition) {  }
```

#### `OnRemoveDying`
Intercepts/can cancel `GrowableEntity.RemoveDying` runs (`OnRemoveDying`).
```c#
private object? OnRemoveDying(BasePlayer receiver) { return null; }
```

#### `OnResourceDepositCreated`
Notifies when `ResourceDepositManager.CreateFromPosition` runs (`OnResourceDepositCreated`).
```c#
private void OnResourceDepositCreated(Vector3 pos) {  }
```

#### `OnSurveyGather`
Notifies when `SurveyCharge.Explode` runs (`OnSurveyGather`).
```c#
private void OnSurveyGather() {  }
```

### Seasonal (9)

#### `CanBeAwardedAdventGift`
Notifies when `AdventCalendar.WasAwardedTodaysGift` runs (`CanBeAwardedAdventGift`).
```c#
private void CanBeAwardedAdventGift(BasePlayer player) {  }
```

#### `OnAdventGiftAward`
Intercepts/can cancel `AdventCalendar.AwardGift` runs (`OnAdventGiftAward`).
```c#
private object? OnAdventGiftAward(BasePlayer player) { return null; }
```

#### `OnAdventGiftAwarded`
Notifies when `AdventCalendar.AwardGift` runs (`OnAdventGiftAwarded`).
```c#
private void OnAdventGiftAwarded(BasePlayer player) {  }
```

#### `OnEventCollectablePickup`
Intercepts/can cancel `CollectableEasterEgg.RPC_PickUp` runs (`OnEventCollectablePickup`).
```c#
private object? OnEventCollectablePickup(RPCMessage msg) { return null; }
```

#### `OnHuntEventEnd`
Intercepts/can cancel `EggHuntEvent.Update` runs (`OnHuntEventEnd`).
```c#
private object? OnHuntEventEnd() { return null; }
```

#### `OnHuntEventStart`
Intercepts/can cancel `EggHuntEvent.StartEvent` runs (`OnHuntEventStart`).
```c#
private object? OnHuntEventStart() { return null; }
```

#### `OnXmasGiftsDistribute`
Notifies when `XMasRefill.DistributeGiftsForPlayer` runs (`OnXmasGiftsDistribute`).
```c#
private void OnXmasGiftsDistribute(BasePlayer player) {  }
```

#### `OnXmasLootDistribute`
Intercepts/can cancel `XMasRefill.ServerInit` runs (`OnXmasLootDistribute`).
```c#
private object? OnXmasLootDistribute() { return null; }
```

#### `OnXmasStockingFill`
Intercepts/can cancel `Stocking.SpawnLoot` runs (`OnXmasStockingFill`).
```c#
private object? OnXmasStockingFill() { return null; }
```

### Server (25)

#### `InitLogging`
Notifies when `Bootstrap.StartupShared` runs (`InitLogging`).
```c#
private void InitLogging() {  }
```

#### `IOnRconInitialize`
Intercepts/can cancel `Facepunch.RCon.Initialize` runs (`IOnRconInitialize`).
```c#
private object? IOnRconInitialize() { return null; }
```

#### `IOnServerInitialized`
Notifies when `ServerMgr.OpenConnection` runs (`IOnServerInitialized`).
```c#
private void IOnServerInitialized(Boolean useSteamServer) {  }
```

#### `IOnServerShutdown`
Notifies when `ServerMgr.Shutdown` runs (`IOnServerShutdown`).
```c#
private void IOnServerShutdown() {  }
```

#### `OnBroadcastCommand`
Intercepts/can cancel `ConsoleNetwork.BroadcastToAllClients` runs (`OnBroadcastCommand`).
```c#
private object? OnBroadcastCommand(String strCommand, Object[] args) { return null; }
```

#### `OnMessagePlayer`
Intercepts/can cancel `BasePlayer.ChatMessage` runs (`OnMessagePlayer`).
```c#
private object? OnMessagePlayer(String msg) { return null; }
```

#### `OnNewSave`
Notifies when `SaveRestore.Load` runs (`OnNewSave`).
```c#
private void OnNewSave(String strFilename, Boolean allowOutOfDateSaves) {  }
```

#### `OnPlayerActionBroadcast`
Intercepts/can cancel `ConVar.Chat.BroadcastPlayerAction` runs (`OnPlayerActionBroadcast`).
```c#
private object? OnPlayerActionBroadcast(BasePlayer subject, String action) { return null; }
```

#### `OnPlayerActionBroadcast`
Intercepts/can cancel `ConVar.Chat.BroadcastPlayerAction` runs (`OnPlayerActionBroadcast`).
```c#
private object? OnPlayerActionBroadcast(BasePlayer subjectA, String middle, BasePlayer subjectB, String suffix) { return null; }
```

#### `OnRconConnection`
Notifies when `Facepunch.RCon/RConListener.ProcessConnections` runs (`OnRconConnection`).
```c#
private void OnRconConnection() {  }
```

#### `OnSaveLoad`
Intercepts/can cancel `SaveRestore.Load` runs (`OnSaveLoad`).
```c#
private object? OnSaveLoad(String strFilename, Boolean allowOutOfDateSaves) { return null; }
```

#### `OnSendCommand`
Intercepts/can cancel `ConsoleNetwork.SendClientCommand` runs (`OnSendCommand`).
```c#
private object? OnSendCommand(Connection cn, String strCommand, Object[] args) { return null; }
```

#### `OnSendCommand`
Intercepts/can cancel `ConsoleNetwork.SendClientCommand` runs (`OnSendCommand`).
```c#
private object? OnSendCommand(Connection cn, String strCommand, Object[] args) { return null; }
```

#### `OnServerInformationUpdated`
Notifies when `ServerMgr.UpdateServerInformation` runs (`OnServerInformationUpdated`).
```c#
private void OnServerInformationUpdated() {  }
```

#### `OnServerInitialize`
Notifies when `ServerMgr.Initialize` runs (`OnServerInitialize`).
```c#
private void OnServerInitialize(Boolean loadSave, String saveFile, Boolean allowOutOfDateSaves, Boolean skipInitialSpawn) {  }
```

#### `OnServerMessage`
Intercepts/can cancel `ConVar.Chat.Broadcast` runs (`OnServerMessage`).
```c#
private object? OnServerMessage(String message, String username, String color, UInt64 userid) { return null; }
```

#### `OnServerRestart`
Intercepts/can cancel `ServerMgr.RestartServer` runs (`OnServerRestart`).
```c#
private object? OnServerRestart(String strNotice, Int32 iSeconds) { return null; }
```

#### `OnServerRestartInterrupt`
Intercepts/can cancel `ServerMgr.RestartServer` runs (`OnServerRestartInterrupt`).
```c#
private object? OnServerRestartInterrupt(String strNotice, Int32 iSeconds) { return null; }
```

#### `OnServerSave`
Notifies when `SaveRestore.DoAutomatedSave` runs (`OnServerSave`).
```c#
private void OnServerSave(Boolean AndWait) {  }
```

#### `OnServerUserRemove`
Notifies when `ServerUsers.Remove` runs (`OnServerUserRemove`).
```c#
private void OnServerUserRemove(UInt64 uid) {  }
```

#### `OnServerUserSet`
Notifies when `ServerUsers.Set` runs (`OnServerUserSet`).
```c#
private void OnServerUserSet(UInt64 uid, UserGroup group, String username, String notes, Int64 expiry) {  }
```

#### `OnShutdown`
Notifies when `ServerMgr.Shutdown` runs (`OnShutdown`).
```c#
private void OnShutdown() {  }
```

#### `OnStartup`
Notifies when `ServerMgr.OpenConnection` runs (`OnStartup`).
```c#
private void OnStartup(Boolean useSteamServer) {  }
```

#### `OnTick`
Notifies when `ServerMgr.Update` runs (`OnTick`).
```c#
private void OnTick() {  }
```

#### `OnTick`
Notifies when `ServerMgr.DoTick` runs (`OnTick`).
```c#
private void OnTick() {  }
```

### Shop (3)

#### `OnShopAcceptClick`
Intercepts/can cancel `ShopFront.AcceptClicked` runs (`OnShopAcceptClick`).
```c#
private object? OnShopAcceptClick(RPCMessage msg) { return null; }
```

#### `OnShopCancelClick`
Intercepts/can cancel `ShopFront.CancelClicked` runs (`OnShopCancelClick`).
```c#
private object? OnShopCancelClick(RPCMessage msg) { return null; }
```

#### `OnShopCompleteTrade`
Intercepts/can cancel `ShopFront.CompleteTrade` runs (`OnShopCompleteTrade`).
```c#
private object? OnShopCompleteTrade() { return null; }
```

### Structure (42)

#### `CanAffordToPlace`
Intercepts/can cancel `Planner.CanAffordToPlace` runs (`CanAffordToPlace`).
```c#
private object? CanAffordToPlace(Construction component) { return null; }
```

#### `CanAffordUpgrade`
Intercepts/can cancel `BuildingBlock.CanAffordUpgrade` runs (`CanAffordUpgrade`).
```c#
private object? CanAffordUpgrade(Enum iGrade, UInt64 iSkin, BasePlayer player) { return null; }
```

#### `CanBuild`
Intercepts/can cancel `Planner.DoBuild` runs (`CanBuild`).
```c#
private object? CanBuild(CreateBuilding msg) { return null; }
```

#### `CanChangeGrade`
Intercepts/can cancel `BuildingBlock.CanChangeToGrade` runs (`CanChangeGrade`).
```c#
private object? CanChangeGrade(Enum iGrade, UInt64 iSkin, BasePlayer player) { return null; }
```

#### `CanDemolish`
Intercepts/can cancel `DecayEntity.CanDemolish` runs (`CanDemolish`).
```c#
private object? CanDemolish(BasePlayer player) { return null; }
```

#### `IOnCupboardAuthorize`
Intercepts/can cancel `BuildingPrivlidge.AddAuthorize` runs (`IOnCupboardAuthorize`).
```c#
private object? IOnCupboardAuthorize(RPCMessage rpc) { return null; }
```

#### `OnBuildingMerge`
Notifies when `ServerBuildingManager.Merge` runs (`OnBuildingMerge`).
```c#
private void OnBuildingMerge(Building building1, Building building2) {  }
```

#### `OnBuildingSplit`
Notifies when `ServerBuildingManager.Split` runs (`OnBuildingSplit`).
```c#
private void OnBuildingSplit(Building oldBuilding, DecayEntity removed, List`1 pieces) {  }
```

#### `OnCodeChanged`
Notifies when `CodeLock.RPC_ChangeCode` runs (`OnCodeChanged`).
```c#
private void OnCodeChanged(RPCMessage rpc) {  }
```

#### `OnCodeEntered`
Intercepts/can cancel `CodeLock.UnlockWithCode` runs (`OnCodeEntered`).
```c#
private object? OnCodeEntered(RPCMessage rpc) { return null; }
```

#### `OnConstructionPlace`
Notifies when `Planner.DoPlacement` runs (`OnConstructionPlace`).
```c#
private void OnConstructionPlace(Target placement, Construction component) {  }
```

#### `OnCupboardAuthorize`
Intercepts/can cancel `ItemModDeployable.OnDeployed` runs (`OnCupboardAuthorize`).
```c#
private object? OnCupboardAuthorize(BaseEntity ent, BasePlayer player) { return null; }
```

#### `OnCupboardAuthorize`
Notifies when `BuildingPrivlidge.AddAuthorize` runs (`OnCupboardAuthorize`).
```c#
private void OnCupboardAuthorize(RPCMessage rpc) {  }
```

#### `OnCupboardClearList`
Intercepts/can cancel `BuildingPrivlidge.ClearList` runs (`OnCupboardClearList`).
```c#
private object? OnCupboardClearList(RPCMessage rpc) { return null; }
```

#### `OnCupboardDeauthorize`
Intercepts/can cancel `BuildingPrivlidge.RemoveSelfAuthorize` runs (`OnCupboardDeauthorize`).
```c#
private object? OnCupboardDeauthorize(RPCMessage rpc) { return null; }
```

#### `OnCupboardProtectionCalculated`
Notifies when `BuildingPrivlidge.GetProtectedMinutes` runs (`OnCupboardProtectionCalculated`).
```c#
private void OnCupboardProtectionCalculated(Boolean force) {  }
```

#### `OnDoorClosed`
Notifies when `Door.RPC_CloseDoor` runs (`OnDoorClosed`).
```c#
private void OnDoorClosed(RPCMessage rpc) {  }
```

#### `OnDoorKnocked`
Notifies when `Door.RPC_KnockDoor` runs (`OnDoorKnocked`).
```c#
private void OnDoorKnocked(RPCMessage rpc) {  }
```

#### `OnDoorKnocked`
Notifies when `DoorKnocker.Knock` runs (`OnDoorKnocked`).
```c#
private void OnDoorKnocked(BasePlayer player) {  }
```

#### `OnDoorOpened`
Notifies when `Door.RPC_OpenDoor` runs (`OnDoorOpened`).
```c#
private void OnDoorOpened(RPCMessage rpc) {  }
```

#### `OnEntityBuilt`
Notifies when `Planner.DoBuild` runs (`OnEntityBuilt`).
```c#
private void OnEntityBuilt(Target target, Construction component) {  }
```

#### `OnHammerHit`
Intercepts/can cancel `Hammer.DoAttackShared` runs (`OnHammerHit`).
```c#
private object? OnHammerHit(HitInfo info) { return null; }
```

#### `OnLockerSwap`
Intercepts/can cancel `Locker.RPC_Equip` runs (`OnLockerSwap`).
```c#
private object? OnLockerSwap(RPCMessage msg) { return null; }
```

#### `OnPlayerPveDamage`
Intercepts/can cancel `BuildingBlock.Hurt` runs (`OnPlayerPveDamage`).
```c#
private object? OnPlayerPveDamage(HitInfo info) { return null; }
```

#### `OnPoweredLightsPointAdd`
Intercepts/can cancel `StringLights.SERVER_AddPoint` runs (`OnPoweredLightsPointAdd`).
```c#
private object? OnPoweredLightsPointAdd(RPCMessage msg) { return null; }
```

#### `OnPvePlayerDamage`
Intercepts/can cancel `BuildingBlock.Hurt` runs (`OnPvePlayerDamage`).
```c#
private object? OnPvePlayerDamage(HitInfo info) { return null; }
```

#### `OnRemoveWallpaper`
Intercepts/can cancel `BuildingBlock.RemoveWallpaper` runs (`OnRemoveWallpaper`).
```c#
private object? OnRemoveWallpaper() { return null; }
```

#### `OnSetWallpaper`
Intercepts/can cancel `BuildingBlock.SetWallpaper` runs (`OnSetWallpaper`).
```c#
private object? OnSetWallpaper(System.UInt64) { return null; }
```

#### `OnSignContentCopied`
Notifies when `SignContent.CopyInfoToSign` runs (`OnSignContentCopied`).
```c#
private void OnSignContentCopied(ISignage s, IUGCBrowserEntity b) {  }
```

#### `OnSignLocked`
Notifies when `Signage.LockSign` runs (`OnSignLocked`).
```c#
private void OnSignLocked(RPCMessage msg) {  }
```

#### `OnSignLocked`
Notifies when `PhotoFrame.LockSign` runs (`OnSignLocked`).
```c#
private void OnSignLocked(RPCMessage msg) {  }
```

#### `OnSignUpdated`
Notifies when `Signage.UpdateSign` runs (`OnSignUpdated`).
```c#
private void OnSignUpdated(RPCMessage msg) {  }
```

#### `OnSignUpdated`
Notifies when `PhotoFrame.UpdateSign` runs (`OnSignUpdated`).
```c#
private void OnSignUpdated(RPCMessage msg) {  }
```

#### `OnSignUpdated`
Notifies when `CarvablePumpkin.UpdateSign` runs (`OnSignUpdated`).
```c#
private void OnSignUpdated(RPCMessage msg) {  }
```

#### `OnStructureDemolish`
Intercepts/can cancel `DecayEntity.DoImmediateDemolish` runs (`OnStructureDemolish`).
```c#
private object? OnStructureDemolish(RPCMessage msg) { return null; }
```

#### `OnStructureDemolish`
Intercepts/can cancel `DecayEntity.DoDemolish` runs (`OnStructureDemolish`).
```c#
private object? OnStructureDemolish(RPCMessage msg) { return null; }
```

#### `OnStructureRepair`
Intercepts/can cancel `BaseCombatEntity.DoRepair` runs (`OnStructureRepair`).
```c#
private object? OnStructureRepair(BasePlayer player) { return null; }
```

#### `OnStructureRotate`
Intercepts/can cancel `BuildingBlock.DoRotation` runs (`OnStructureRotate`).
```c#
private object? OnStructureRotate(RPCMessage msg) { return null; }
```

#### `OnStructureUpgrade`
Intercepts/can cancel `BuildingBlock.TryUpgradeToGrade` runs (`OnStructureUpgrade`).
```c#
private object? OnStructureUpgrade(ConstructionGrade g, BasePlayer player, Boolean requireOwnedSkin) { return null; }
```

#### `OnStructureUpgraded`
Notifies when `BuildingBlock.TryUpgradeToGrade` runs (`OnStructureUpgraded`).
```c#
private void OnStructureUpgraded(ConstructionGrade g, BasePlayer player, Boolean requireOwnedSkin) {  }
```

#### `OnWallpaperRemove`
Intercepts/can cancel `BuildingBlock.RemoveWallpaper` runs (`OnWallpaperRemove`).
```c#
private object? OnWallpaperRemove(Int32 side) { return null; }
```

#### `OnWallpaperSet`
Intercepts/can cancel `BuildingBlock.SetWallpaper` runs (`OnWallpaperSet`).
```c#
private object? OnWallpaperSet(UInt64 id, Int32 side, Single rotation) { return null; }
```

### Team (13)

#### `OnTeamAcceptInvite`
Intercepts/can cancel `RelationshipManager.acceptinvite` runs (`OnTeamAcceptInvite`).
```c#
private object? OnTeamAcceptInvite(Arg arg) { return null; }
```

#### `OnTeamCreate`
Intercepts/can cancel `RelationshipManager.TryCreateTeam` runs (`OnTeamCreate`).
```c#
private object? OnTeamCreate(RPCMessage rpc) { return null; }
```

#### `OnTeamCreated`
Notifies when `RelationshipManager.TryCreateTeam` runs (`OnTeamCreated`).
```c#
private void OnTeamCreated(RPCMessage rpc) {  }
```

#### `OnTeamDisband`
Intercepts/can cancel `RelationshipManager.DisbandTeam` runs (`OnTeamDisband`).
```c#
private object? OnTeamDisband(PlayerTeam teamToDisband) { return null; }
```

#### `OnTeamDisbanded`
Notifies when `RelationshipManager.DisbandTeam` runs (`OnTeamDisbanded`).
```c#
private void OnTeamDisbanded(PlayerTeam teamToDisband) {  }
```

#### `OnTeamKick`
Intercepts/can cancel `RelationshipManager.kickmember` runs (`OnTeamKick`).
```c#
private object? OnTeamKick(Arg arg) { return null; }
```

#### `OnTeamLeave`
Intercepts/can cancel `RelationshipManager.leaveteam` runs (`OnTeamLeave`).
```c#
private object? OnTeamLeave(Arg arg) { return null; }
```

#### `OnTeamMemberInvite`
Intercepts/can cancel `RelationshipManager.sendofflineinvite` runs (`OnTeamMemberInvite`).
```c#
private object? OnTeamMemberInvite(Arg arg) { return null; }
```

#### `OnTeamMemberInvite`
Notifies when `RelationshipManager.sendinvite` runs (`OnTeamMemberInvite`).
```c#
private void OnTeamMemberInvite(Arg arg) {  }
```

#### `OnTeamMemberPromote`
Intercepts/can cancel `RelationshipManager/PlayerTeam.SetTeamLeader` runs (`OnTeamMemberPromote`).
```c#
private object? OnTeamMemberPromote(System.UInt64) { return null; }
```

#### `OnTeamRejectInvite`
Intercepts/can cancel `RelationshipManager.rejectinvite` runs (`OnTeamRejectInvite`).
```c#
private object? OnTeamRejectInvite(Arg arg) { return null; }
```

#### `OnTeamUpdate`
Intercepts/can cancel `BasePlayer.UpdateTeam` runs (`OnTeamUpdate`).
```c#
private object? OnTeamUpdate(UInt64 newTeam) { return null; }
```

#### `OnTeamUpdated`
Intercepts/can cancel `BasePlayer.TeamUpdate` runs (`OnTeamUpdated`).
```c#
private object? OnTeamUpdated(Boolean fullTeamUpdate) { return null; }
```

### TechTree (2)

#### `OnTechTreeNodeUnlock`
Intercepts/can cancel `Workbench.RPC_TechTreeUnlock` runs (`OnTechTreeNodeUnlock`).
```c#
private object? OnTechTreeNodeUnlock(RPCMessage msg) { return null; }
```

#### `OnTechTreeNodeUnlocked`
Notifies when `Workbench.RPC_TechTreeUnlock` runs (`OnTechTreeNodeUnlocked`).
```c#
private void OnTechTreeNodeUnlocked(RPCMessage msg) {  }
```

### Traps (7)

#### `OnTrapArm`
Intercepts/can cancel `BearTrap.RPC_Arm` runs (`OnTrapArm`).
```c#
private object? OnTrapArm(RPCMessage rpc) { return null; }
```

#### `OnTrapDisarm`
Intercepts/can cancel `Landmine.RPC_Disarm` runs (`OnTrapDisarm`).
```c#
private object? OnTrapDisarm(RPCMessage rpc) { return null; }
```

#### `OnTrapSnapped`
Notifies when `BaseTrapTrigger.OnObjectAdded` runs (`OnTrapSnapped`).
```c#
private void OnTrapSnapped(GameObject obj, Collider col) {  }
```

#### `OnTrapTrigger`
Intercepts/can cancel `BearTrap.ObjectEntered` runs (`OnTrapTrigger`).
```c#
private object? OnTrapTrigger(GameObject obj) { return null; }
```

#### `OnTrapTrigger`
Intercepts/can cancel `Landmine.ObjectEntered` runs (`OnTrapTrigger`).
```c#
private object? OnTrapTrigger(GameObject obj) { return null; }
```

#### `OnWildlifeTrap`
Intercepts/can cancel `WildlifeTrap.TrapWildlife` runs (`OnWildlifeTrap`).
```c#
private object? OnWildlifeTrap(TrappableWildlife trapped) { return null; }
```

#### `OnWildlifeTrap`
Intercepts/can cancel `SurvivalFishTrap.TrapThink` runs (`OnWildlifeTrap`).
```c#
private object? OnWildlifeTrap() { return null; }
```

### Turret (18)

#### `OnInterferenceUpdate`
Intercepts/can cancel `AutoTurret.RecalculateInterference` runs (`OnInterferenceUpdate`).
```c#
private object? OnInterferenceUpdate() { return null; }
```

#### `OnNearbyTurretsScan`
Notifies when `AutoTurret.AddNearbyTurrets` runs (`OnNearbyTurretsScan`).
```c#
private void OnNearbyTurretsScan() {  }
```

#### `OnTurretAssign`
Intercepts/can cancel `AutoTurret.AssignToFriend` runs (`OnTurretAssign`).
```c#
private object? OnTurretAssign(RPCMessage msg) { return null; }
```

#### `OnTurretAssigned`
Notifies when `AutoTurret.AssignToFriend` runs (`OnTurretAssigned`).
```c#
private void OnTurretAssigned(RPCMessage msg) {  }
```

#### `OnTurretAuthorize`
Intercepts/can cancel `AutoTurret.AddSelfAuthorize` runs (`OnTurretAuthorize`).
```c#
private object? OnTurretAuthorize(RPCMessage rpc) { return null; }
```

#### `OnTurretCheckHostile`
Intercepts/can cancel `AutoTurret.IsEntityHostile` runs (`OnTurretCheckHostile`).
```c#
private object? OnTurretCheckHostile(BaseCombatEntity ent) { return null; }
```

#### `OnTurretCheckHostile`
Intercepts/can cancel `NPCAutoTurret.IsEntityHostile` runs (`OnTurretCheckHostile`).
```c#
private object? OnTurretCheckHostile(BaseCombatEntity ent) { return null; }
```

#### `OnTurretClearList`
Intercepts/can cancel `AutoTurret.ClearList` runs (`OnTurretClearList`).
```c#
private object? OnTurretClearList(RPCMessage rpc) { return null; }
```

#### `OnTurretDeauthorize`
Intercepts/can cancel `AutoTurret.RemoveSelfAuthorize` runs (`OnTurretDeauthorize`).
```c#
private object? OnTurretDeauthorize(RPCMessage rpc) { return null; }
```

#### `OnTurretIdentifierSet`
Intercepts/can cancel `AutoTurret.SetID` runs (`OnTurretIdentifierSet`).
```c#
private object? OnTurretIdentifierSet(BasePlayer player, String oldID, String newID, Boolean bypassChecks) { return null; }
```

#### `OnTurretModeToggle`
Intercepts/can cancel `AutoTurret.SERVER_Peacekeeper` runs (`OnTurretModeToggle`).
```c#
private object? OnTurretModeToggle(RPCMessage rpc) { return null; }
```

#### `OnTurretModeToggle`
Intercepts/can cancel `AutoTurret.SERVER_AttackAll` runs (`OnTurretModeToggle`).
```c#
private object? OnTurretModeToggle(RPCMessage rpc) { return null; }
```

#### `OnTurretRotate`
Intercepts/can cancel `AutoTurret.FlipAim` runs (`OnTurretRotate`).
```c#
private object? OnTurretRotate(RPCMessage rpc) { return null; }
```

#### `OnTurretShouldTarget`
Intercepts/can cancel `AutoTurret.ShouldTarget` runs (`OnTurretShouldTarget`).
```c#
private object? OnTurretShouldTarget(BaseCombatEntity targ) { return null; }
```

#### `OnTurretShutdown`
Intercepts/can cancel `AutoTurret.InitiateShutdown` runs (`OnTurretShutdown`).
```c#
private object? OnTurretShutdown() { return null; }
```

#### `OnTurretStartup`
Intercepts/can cancel `AutoTurret.InitiateStartup` runs (`OnTurretStartup`).
```c#
private object? OnTurretStartup() { return null; }
```

#### `OnTurretTarget`
Intercepts/can cancel `AutoTurret.SetTarget` runs (`OnTurretTarget`).
```c#
private object? OnTurretTarget(BaseCombatEntity targ) { return null; }
```

#### `OnTurretToggle`
Intercepts/can cancel `AutoTurret.SetIsOnline` runs (`OnTurretToggle`).
```c#
private object? OnTurretToggle(Boolean online) { return null; }
```

### Vehicle (98)

#### `CanBradleyApcTarget`
Intercepts/can cancel `BradleyAPC.VisibilityTest` runs (`CanBradleyApcTarget`).
```c#
private object? CanBradleyApcTarget(BaseEntity ent) { return null; }
```

#### `CanDestroyLock`
Intercepts/can cancel `ModularCar.PlayerCanDestroyLock` runs (`CanDestroyLock`).
```c#
private object? CanDestroyLock(BasePlayer player, BaseVehicleModule viaModule) { return null; }
```

#### `CanHelicopterDropCrate`
Intercepts/can cancel `CH47HelicopterAIController.CanDropCrate` runs (`CanHelicopterDropCrate`).
```c#
private object? CanHelicopterDropCrate() { return null; }
```

#### `CanHelicopterStrafe`
Intercepts/can cancel `PatrolHelicopterAI.CanStrafe` runs (`CanHelicopterStrafe`).
```c#
private object? CanHelicopterStrafe() { return null; }
```

#### `CanHelicopterStrafeTarget`
Intercepts/can cancel `PatrolHelicopterAI.ValidRocketTarget` runs (`CanHelicopterStrafeTarget`).
```c#
private object? CanHelicopterStrafeTarget(BasePlayer ply) { return null; }
```

#### `CanHelicopterTarget`
Intercepts/can cancel `PatrolHelicopterAI.PlayerVisible` runs (`CanHelicopterTarget`).
```c#
private object? CanHelicopterTarget(BasePlayer ply) { return null; }
```

#### `CanHelicopterUseNapalm`
Intercepts/can cancel `PatrolHelicopterAI.CanUseNapalm` runs (`CanHelicopterUseNapalm`).
```c#
private object? CanHelicopterUseNapalm() { return null; }
```

#### `CanLock`
Intercepts/can cancel `ModularCarCodeLock.HasLockPermission` runs (`CanLock`).
```c#
private object? CanLock(UInt64 steamId) { return null; }
```

#### `CanTrainCarCouple`
Intercepts/can cancel `TrainCoupling.TryCouple` runs (`CanTrainCarCouple`).
```c#
private object? CanTrainCarCouple(TrainCoupling theirCoupling, Boolean reflect) { return null; }
```

#### `CanUseHelicopter`
Intercepts/can cancel `CH47HelicopterAIController.AttemptMount` runs (`CanUseHelicopter`).
```c#
private object? CanUseHelicopter(BasePlayer player, Boolean doMountChecks) { return null; }
```

#### `OnBaseSubmarineAntiHackVelocity`
Notifies when `BaseSubmarine.AntiHackVelocity` runs (`OnBaseSubmarineAntiHackVelocity`).
```c#
private void OnBaseSubmarineAntiHackVelocity() {  }
```

#### `OnBaseSubmarineDoServerDestroy`
Notifies when `BaseSubmarine.DoServerDestroy` runs (`OnBaseSubmarineDoServerDestroy`).
```c#
private void OnBaseSubmarineDoServerDestroy() {  }
```

#### `OnBaseSubmarineOnChildAdded`
Notifies when `BaseSubmarine.OnChildAdded` runs (`OnBaseSubmarineOnChildAdded`).
```c#
private void OnBaseSubmarineOnChildAdded(BaseEntity child) {  }
```

#### `OnBaseSubmarineOnCollisionEnter`
Notifies when `BaseSubmarine.OnCollisionEnter` runs (`OnBaseSubmarineOnCollisionEnter`).
```c#
private void OnBaseSubmarineOnCollisionEnter(Collision collision) {  }
```

#### `OnBaseSubmarineServerFlagsChanged`
Notifies when `BaseSubmarine.ServerFlagsChanged` runs (`OnBaseSubmarineServerFlagsChanged`).
```c#
private void OnBaseSubmarineServerFlagsChanged(Flags old, Flags next) {  }
```

#### `OnBoatPathGenerate`
Intercepts/can cancel `BaseBoat.GenerateOceanPatrolPath` runs (`OnBoatPathGenerate`).
```c#
private object? OnBoatPathGenerate(Single minDistanceFromShore, Single minWaterDepth) { return null; }
```

#### `OnBradleyApcHunt`
Intercepts/can cancel `BradleyAPC.UpdateMovement_Hunt` runs (`OnBradleyApcHunt`).
```c#
private object? OnBradleyApcHunt() { return null; }
```

#### `OnBradleyApcInitialize`
Intercepts/can cancel `BradleyAPC.Initialize` runs (`OnBradleyApcInitialize`).
```c#
private object? OnBradleyApcInitialize() { return null; }
```

#### `OnBradleyApcPatrol`
Intercepts/can cancel `BradleyAPC.UpdateMovement_Patrol` runs (`OnBradleyApcPatrol`).
```c#
private object? OnBradleyApcPatrol() { return null; }
```

#### `OnBradleyApcThink`
Intercepts/can cancel `BradleyAPC.DoSimpleAI` runs (`OnBradleyApcThink`).
```c#
private object? OnBradleyApcThink() { return null; }
```

#### `OnCatapultFire`
Intercepts/can cancel `Catapult.Fire` runs (`OnCatapultFire`).
```c#
private object? OnCatapultFire(BasePlayer shooter, Single force) { return null; }
```

#### `OnCodeChange`
Intercepts/can cancel `ModularCarGarage.RPC_RequestNewCode` runs (`OnCodeChange`).
```c#
private object? OnCodeChange(RPCMessage msg) { return null; }
```

#### `OnCupboardAuthorize`
Intercepts/can cancel `VehiclePrivilege.AddSelfAuthorize` runs (`OnCupboardAuthorize`).
```c#
private object? OnCupboardAuthorize(RPCMessage rpc) { return null; }
```

#### `OnCupboardClearList`
Intercepts/can cancel `VehiclePrivilege.ClearList` runs (`OnCupboardClearList`).
```c#
private object? OnCupboardClearList(RPCMessage rpc) { return null; }
```

#### `OnCupboardDeauthorize`
Intercepts/can cancel `VehiclePrivilege.RemoveSelfAuthorize` runs (`OnCupboardDeauthorize`).
```c#
private object? OnCupboardDeauthorize(RPCMessage rpc) { return null; }
```

#### `OnEngineLoadoutRefresh`
Intercepts/can cancel `Rust.Modular.EngineStorage.RefreshLoadoutData` runs (`OnEngineLoadoutRefresh`).
```c#
private object? OnEngineLoadoutRefresh() { return null; }
```

#### `OnEngineStart`
Notifies when `MotorRowboat.EngineToggle` runs (`OnEngineStart`).
```c#
private void OnEngineStart(Boolean wantsOn) {  }
```

#### `OnEngineStart`
Notifies when `VehicleEngineController`1.TryStartEngine` runs (`OnEngineStart`).
```c#
private void OnEngineStart(BasePlayer player) {  }
```

#### `OnEngineStarted`
Notifies when `VehicleEngineController`1.TryStartEngine` runs (`OnEngineStarted`).
```c#
private void OnEngineStarted(BasePlayer player) {  }
```

#### `OnEngineStarted`
Notifies when `MotorRowboat.EngineToggle` runs (`OnEngineStarted`).
```c#
private void OnEngineStarted(Boolean wantsOn) {  }
```

#### `OnEngineStartFinished`
Notifies when `VehicleEngineController`1.FinishStartingEngine` runs (`OnEngineStartFinished`).
```c#
private void OnEngineStartFinished() {  }
```

#### `OnEngineStatsRefresh`
Intercepts/can cancel `VehicleModuleEngine.RefreshPerformanceStats` runs (`OnEngineStatsRefresh`).
```c#
private object? OnEngineStatsRefresh(EngineStorage engineStorage) { return null; }
```

#### `OnEngineStatsRefreshed`
Notifies when `VehicleModuleEngine.RefreshPerformanceStats` runs (`OnEngineStatsRefreshed`).
```c#
private void OnEngineStatsRefreshed(EngineStorage engineStorage) {  }
```

#### `OnEngineStop`
Notifies when `VehicleEngineController`1.StopEngine` runs (`OnEngineStop`).
```c#
private void OnEngineStop() {  }
```

#### `OnEngineStopped`
Notifies when `VehicleEngineController`1.StopEngine` runs (`OnEngineStopped`).
```c#
private void OnEngineStopped() {  }
```

#### `OnHelicopterAttack`
Intercepts/can cancel `CH47HelicopterAIController.OnAttacked` runs (`OnHelicopterAttack`).
```c#
private object? OnHelicopterAttack(HitInfo info) { return null; }
```

#### `OnHelicopterDropCrate`
Notifies when `CH47HelicopterAIController.DropCrate` runs (`OnHelicopterDropCrate`).
```c#
private void OnHelicopterDropCrate() {  }
```

#### `OnHelicopterDropDoorOpen`
Intercepts/can cancel `CH47HelicopterAIController.SetDropDoorOpen` runs (`OnHelicopterDropDoorOpen`).
```c#
private object? OnHelicopterDropDoorOpen(Boolean open) { return null; }
```

#### `OnHelicopterOutOfCrates`
Intercepts/can cancel `CH47HelicopterAIController.OutOfCrates` runs (`OnHelicopterOutOfCrates`).
```c#
private object? OnHelicopterOutOfCrates() { return null; }
```

#### `OnHelicopterRetire`
Intercepts/can cancel `PatrolHelicopterAI.Retire` runs (`OnHelicopterRetire`).
```c#
private object? OnHelicopterRetire() { return null; }
```

#### `OnHelicopterStrafeEnter`
Intercepts/can cancel `PatrolHelicopterAI.StartStrafe` runs (`OnHelicopterStrafeEnter`).
```c#
private object? OnHelicopterStrafeEnter(BasePlayer strafeTarget, Boolean shouldUseNapalm) { return null; }
```

#### `OnHelicopterTarget`
Intercepts/can cancel `HelicopterTurret.SetTarget` runs (`OnHelicopterTarget`).
```c#
private object? OnHelicopterTarget(BaseCombatEntity newTarget) { return null; }
```

#### `OnHotAirBalloonCanModifyEquipment`
Notifies when `HotAirBalloon.CanModifyEquipment` runs (`OnHotAirBalloonCanModifyEquipment`).
```c#
private void OnHotAirBalloonCanModifyEquipment() {  }
```

#### `OnHotAirBalloonDelayNextUpgrade`
Notifies when `HotAirBalloon.DelayNextUpgrade` runs (`OnHotAirBalloonDelayNextUpgrade`).
```c#
private void OnHotAirBalloonDelayNextUpgrade(Single delay) {  }
```

#### `OnHotAirBalloonGetEquipmentCount`
Notifies when `HotAirBalloon.GetEquipmentCount` runs (`OnHotAirBalloonGetEquipmentCount`).
```c#
private void OnHotAirBalloonGetEquipmentCount(ItemModHABEquipment item) {  }
```

#### `OnHotAirBalloonInitShared`
Notifies when `HotAirBalloon.InitShared` runs (`OnHotAirBalloonInitShared`).
```c#
private void OnHotAirBalloonInitShared() {  }
```

#### `OnHotAirBalloonRemoveItemsOfType`
Notifies when `HotAirBalloon.RemoveItemsOfType` runs (`OnHotAirBalloonRemoveItemsOfType`).
```c#
private void OnHotAirBalloonRemoveItemsOfType(ItemModHABEquipment item) {  }
```

#### `OnLockRemove`
Intercepts/can cancel `ModularCarGarage.RPC_RequestRemoveLock` runs (`OnLockRemove`).
```c#
private object? OnLockRemove(RPCMessage msg) { return null; }
```

#### `OnMlrsFire`
Intercepts/can cancel `MLRS.Fire` runs (`OnMlrsFire`).
```c#
private object? OnMlrsFire(BasePlayer owner) { return null; }
```

#### `OnMlrsFired`
Notifies when `MLRS.Fire` runs (`OnMlrsFired`).
```c#
private void OnMlrsFired(BasePlayer owner) {  }
```

#### `OnMlrsFiringEnded`
Notifies when `MLRS.EndFiring` runs (`OnMlrsFiringEnded`).
```c#
private void OnMlrsFiringEnded() {  }
```

#### `OnMlrsRocketFired`
Notifies when `MLRS.FireNextRocket` runs (`OnMlrsRocketFired`).
```c#
private void OnMlrsRocketFired() {  }
```

#### `OnMlrsTarget`
Intercepts/can cancel `MLRS.SetUserTargetHitPos` runs (`OnMlrsTarget`).
```c#
private object? OnMlrsTarget(Vector3 worldPos) { return null; }
```

#### `OnMlrsTargetSet`
Notifies when `MLRS.SetUserTargetHitPos` runs (`OnMlrsTargetSet`).
```c#
private void OnMlrsTargetSet(Vector3 worldPos) {  }
```

#### `OnModularCarDoServerDestroy`
Notifies when `ModularCar.DoServerDestroy` runs (`OnModularCarDoServerDestroy`).
```c#
private void OnModularCarDoServerDestroy() {  }
```

#### `OnModularCarGetHandbrakeInput`
Notifies when `ModularCar.GetHandbrakeInput` runs (`OnModularCarGetHandbrakeInput`).
```c#
private void OnModularCarGetHandbrakeInput() {  }
```

#### `OnModularCarGetSteerInput`
Notifies when `ModularCar.GetSteerInput` runs (`OnModularCarGetSteerInput`).
```c#
private void OnModularCarGetSteerInput() {  }
```

#### `OnModularCarGetSteerMaxMult`
Notifies when `ModularCar.GetSteerMaxMult` runs (`OnModularCarGetSteerMaxMult`).
```c#
private void OnModularCarGetSteerMaxMult(Single speed) {  }
```

#### `OnModularCarGetSteerSpeedMod`
Notifies when `ModularCar.GetSteerSpeedMod` runs (`OnModularCarGetSteerSpeedMod`).
```c#
private void OnModularCarGetSteerSpeedMod(Single speed) {  }
```

#### `OnMotorRowboatDoServerDestroy`
Notifies when `MotorRowboat.DoServerDestroy` runs (`OnMotorRowboatDoServerDestroy`).
```c#
private void OnMotorRowboatDoServerDestroy() {  }
```

#### `OnMotorRowboatGetFuelSystem`
Notifies when `MotorRowboat.GetFuelSystem` runs (`OnMotorRowboatGetFuelSystem`).
```c#
private void OnMotorRowboatGetFuelSystem() {  }
```

#### `OnMotorRowboatInitShared`
Notifies when `MotorRowboat.InitShared` runs (`OnMotorRowboatInitShared`).
```c#
private void OnMotorRowboatInitShared() {  }
```

#### `OnMotorRowboatOnChildAdded`
Notifies when `MotorRowboat.OnChildAdded` runs (`OnMotorRowboatOnChildAdded`).
```c#
private void OnMotorRowboatOnChildAdded(BaseEntity child) {  }
```

#### `OnMotorRowboatStartingFuelUnits`
Notifies when `MotorRowboat.StartingFuelUnits` runs (`OnMotorRowboatStartingFuelUnits`).
```c#
private void OnMotorRowboatStartingFuelUnits() {  }
```

#### `OnRHIBDriverInput`
Notifies when `RHIB.DriverInput` runs (`OnRHIBDriverInput`).
```c#
private void OnRHIBDriverInput(InputState inputState, BasePlayer player) {  }
```

#### `OnRHIBEngineOn`
Notifies when `RHIB.EngineOn` runs (`OnRHIBEngineOn`).
```c#
private void OnRHIBEngineOn() {  }
```

#### `OnRHIBLightToggle`
Notifies when `RHIB.LightToggle` runs (`OnRHIBLightToggle`).
```c#
private void OnRHIBLightToggle(BasePlayer player) {  }
```

#### `OnRHIBServer_Release`
Notifies when `RHIB.Server_Release` runs (`OnRHIBServer_Release`).
```c#
private void OnRHIBServer_Release(RPCMessage msg) {  }
```

#### `OnRHIBVehicleFixedUpdate`
Notifies when `RHIB.VehicleFixedUpdate` runs (`OnRHIBVehicleFixedUpdate`).
```c#
private void OnRHIBVehicleFixedUpdate() {  }
```

#### `OnScrapTransportHelicopterDelayedNetworking`
Notifies when `ScrapTransportHelicopter.DelayedNetworking` runs (`OnScrapTransportHelicopterDelayedNetworking`).
```c#
private void OnScrapTransportHelicopterDelayedNetworking() {  }
```

#### `OnScrapTransportHelicopterGetDamageMultiplier`
Notifies when `ScrapTransportHelicopter.GetDamageMultiplier` runs (`OnScrapTransportHelicopterGetDamageMultiplier`).
```c#
private void OnScrapTransportHelicopterGetDamageMultiplier(BaseEntity ent) {  }
```

#### `OnScrapTransportHelicopterOnFlagsChanged`
Notifies when `ScrapTransportHelicopter.OnFlagsChanged` runs (`OnScrapTransportHelicopterOnFlagsChanged`).
```c#
private void OnScrapTransportHelicopterOnFlagsChanged(Flags old, Flags next) {  }
```

#### `OnScrapTransportHelicopterOnHealthChanged`
Notifies when `ScrapTransportHelicopter.OnHealthChanged` runs (`OnScrapTransportHelicopterOnHealthChanged`).
```c#
private void OnScrapTransportHelicopterOnHealthChanged(Single oldvalue, Single newvalue) {  }
```

#### `OnScrapTransportHelicopterOnHurtTriggerOccupant`
Notifies when `ScrapTransportHelicopter.OnHurtTriggerOccupant` runs (`OnScrapTransportHelicopterOnHurtTriggerOccupant`).
```c#
private void OnScrapTransportHelicopterOnHurtTriggerOccupant(BaseEntity hurtEntity, DamageType damageType, Single damageTotal) {  }
```

#### `OnTrainCarUncouple`
Intercepts/can cancel `TrainCar.RPC_WantsUncouple` runs (`OnTrainCarUncouple`).
```c#
private object? OnTrainCarUncouple(RPCMessage msg) { return null; }
```

#### `OnTrainEngineGetFuelSystem`
Notifies when `TrainEngine.GetFuelSystem` runs (`OnTrainEngineGetFuelSystem`).
```c#
private void OnTrainEngineGetFuelSystem() {  }
```

#### `OnTrainEngineLightToggle`
Notifies when `TrainEngine.LightToggle` runs (`OnTrainEngineLightToggle`).
```c#
private void OnTrainEngineLightToggle(BasePlayer player) {  }
```

#### `OnTrainEngineOnAttacked`
Notifies when `TrainEngine.OnAttacked` runs (`OnTrainEngineOnAttacked`).
```c#
private void OnTrainEngineOnAttacked(HitInfo info) {  }
```

#### `OnTrainEngineOnChildAdded`
Notifies when `TrainEngine.OnChildAdded` runs (`OnTrainEngineOnChildAdded`).
```c#
private void OnTrainEngineOnChildAdded(BaseEntity child) {  }
```

#### `OnTrainEngineVehicleFixedUpdate`
Notifies when `TrainEngine.VehicleFixedUpdate` runs (`OnTrainEngineVehicleFixedUpdate`).
```c#
private void OnTrainEngineVehicleFixedUpdate() {  }
```

#### `OnTugboatAntiHackVelocity`
Notifies when `Tugboat.AntiHackVelocity` runs (`OnTugboatAntiHackVelocity`).
```c#
private void OnTugboatAntiHackVelocity() {  }
```

#### `OnTugboatBoatDecay`
Notifies when `Tugboat.BoatDecay` runs (`OnTugboatBoatDecay`).
```c#
private void OnTugboatBoatDecay() {  }
```

#### `OnTugboatLightToggle`
Notifies when `Tugboat.LightToggle` runs (`OnTugboatLightToggle`).
```c#
private void OnTugboatLightToggle(BasePlayer player) {  }
```

#### `OnTugboatStartingFuelUnits`
Notifies when `Tugboat.StartingFuelUnits` runs (`OnTugboatStartingFuelUnits`).
```c#
private void OnTugboatStartingFuelUnits() {  }
```

#### `OnTugboatVehicleFixedUpdate`
Notifies when `Tugboat.VehicleFixedUpdate` runs (`OnTugboatVehicleFixedUpdate`).
```c#
private void OnTugboatVehicleFixedUpdate() {  }
```

#### `OnVehicleHornPressed`
Notifies when `VehicleModuleSeating.PlayerServerInput` runs (`OnVehicleHornPressed`).
```c#
private void OnVehicleHornPressed(InputState inputState, BasePlayer player) {  }
```

#### `OnVehicleLockableCheck`
Intercepts/can cancel `ModularCarCodeLock.CanHaveALock` runs (`OnVehicleLockableCheck`).
```c#
private object? OnVehicleLockableCheck() { return null; }
```

#### `OnVehicleLockRequest`
Intercepts/can cancel `ModularCarGarage.RPC_RequestAddLock` runs (`OnVehicleLockRequest`).
```c#
private object? OnVehicleLockRequest(RPCMessage msg) { return null; }
```

#### `OnVehicleModuleDeselected`
Notifies when `ModularCarGarage.RPC_DeselectedLootItem` runs (`OnVehicleModuleDeselected`).
```c#
private void OnVehicleModuleDeselected(RPCMessage msg) {  }
```

#### `OnVehicleModuleMove`
Intercepts/can cancel `BaseModularVehicle.CanMoveFrom` runs (`OnVehicleModuleMove`).
```c#
private object? OnVehicleModuleMove(BasePlayer player, Item item) { return null; }
```

#### `OnVehicleModulesAssign`
Intercepts/can cancel `ModularCar.SpawnPreassignedModules` runs (`OnVehicleModulesAssign`).
```c#
private object? OnVehicleModulesAssign() { return null; }
```

#### `OnVehicleModulesAssigned`
Notifies when `ModularCar.SpawnPreassignedModules` runs (`OnVehicleModulesAssigned`).
```c#
private void OnVehicleModulesAssigned() {  }
```

#### `OnVehicleModuleSelect`
Intercepts/can cancel `ModularCarGarage.RPC_SelectedLootItem` runs (`OnVehicleModuleSelect`).
```c#
private object? OnVehicleModuleSelect(RPCMessage msg) { return null; }
```

#### `OnVehicleModuleSelected`
Notifies when `ModularCarGarage.RPC_SelectedLootItem` runs (`OnVehicleModuleSelected`).
```c#
private void OnVehicleModuleSelected(RPCMessage msg) {  }
```

#### `OnVehicleModuleSelectedFix`
Notifies when `ModularCarGarage.RPC_SelectedLootItem` runs (`OnVehicleModuleSelectedFix`).
```c#
private void OnVehicleModuleSelectedFix(RPCMessage msg) {  }
```

#### `OnVehicleNewLockRequest`
Intercepts/can cancel `ModularCarGarage.RPC_RequestNewCode` runs (`OnVehicleNewLockRequest`).
```c#
private object? OnVehicleNewLockRequest(RPCMessage msg) { return null; }
```

#### `OnVehiclePush`
Intercepts/can cancel `BaseVehicle.RPC_WantsPush` runs (`OnVehiclePush`).
```c#
private object? OnVehiclePush(RPCMessage msg) { return null; }
```

#### `OnVehicleRemoveLockRequest`
Intercepts/can cancel `ModularCarGarage.RPC_RequestRemoveLock` runs (`OnVehicleRemoveLockRequest`).
```c#
private object? OnVehicleRemoveLockRequest(RPCMessage msg) { return null; }
```

### Vending (24)

#### `CanAccessVendingMachine`
Intercepts/can cancel `MarketTerminal.<GetDeliveryEligibleVendingMachines>g__IsEligible|27_0` runs (`CanAccessVendingMachine`).
```c#
private object? CanAccessVendingMachine(VendingMachine vendingMachine, Vector3 offset, Int32 n) { return null; }
```

#### `CanAdministerVending`
Intercepts/can cancel `VendingMachine.CanPlayerAdmin` runs (`CanAdministerVending`).
```c#
private object? CanAdministerVending(BasePlayer player) { return null; }
```

#### `CanAdministerVending`
Intercepts/can cancel `NPCVendingMachine.CanPlayerAdmin` runs (`CanAdministerVending`).
```c#
private object? CanAdministerVending(BasePlayer player) { return null; }
```

#### `CanPurchaseItem`
Intercepts/can cancel `VendingMachine.DoTransaction` runs (`CanPurchaseItem`).
```c#
private object? CanPurchaseItem(BasePlayer buyer, Int32 sellOrderId, Int32 numberOfTransactions, ItemContainer targetContainer, Action`2 onCurrencyRemoved, Action`2 onItemPurchased, MarketTerminal droneMarketTerminal) { return null; }
```

#### `CanUseVending`
Intercepts/can cancel `VendingMachine.CanOpenLootPanel` runs (`CanUseVending`).
```c#
private object? CanUseVending(BasePlayer player, String panelName) { return null; }
```

#### `CanVendingAcceptItem`
Intercepts/can cancel `VendingMachine.CanAcceptItem` runs (`CanVendingAcceptItem`).
```c#
private object? CanVendingAcceptItem(BasePlayer player, Item item, Int32 targetSlot) { return null; }
```

#### `OnAddVendingOffer`
Notifies when `VendingMachine.AddSellOrder` runs (`OnAddVendingOffer`).
```c#
private void OnAddVendingOffer(Int32 itemToSellID, Int32 itemToSellAmount, Int32 currencyToUseID, Int32 currencyAmount, Byte bpState, UInt64 sellSkinId, UInt64 costSkinId) {  }
```

#### `OnBuyVendingItem`
Intercepts/can cancel `VendingMachine.BuyItem` runs (`OnBuyVendingItem`).
```c#
private object? OnBuyVendingItem(RPCMessage rpc) { return null; }
```

#### `OnDeleteVendingOffer`
Notifies when `VendingMachine.RPC_DeleteSellOrder` runs (`OnDeleteVendingOffer`).
```c#
private void OnDeleteVendingOffer(RPCMessage msg) {  }
```

#### `OnGiveSoldItem`
Intercepts/can cancel `VendingMachine.GiveSoldItem` runs (`OnGiveSoldItem`).
```c#
private object? OnGiveSoldItem(Item soldItem, BasePlayer buyer) { return null; }
```

#### `OnOpenVendingAdmin`
Notifies when `VendingMachine.RPC_OpenAdmin` runs (`OnOpenVendingAdmin`).
```c#
private void OnOpenVendingAdmin(RPCMessage msg) {  }
```

#### `OnRefreshVendingStock`
Notifies when `VendingMachine.RefreshSellOrderStockLevel` runs (`OnRefreshVendingStock`).
```c#
private void OnRefreshVendingStock(ItemDefinition itemDef) {  }
```

#### `OnRotateVendingMachine`
Intercepts/can cancel `VendingMachine.RPC_RotateVM` runs (`OnRotateVendingMachine`).
```c#
private object? OnRotateVendingMachine(RPCMessage msg) { return null; }
```

#### `OnTakeCurrencyItem`
Intercepts/can cancel `VendingMachine.TakeCurrencyItem` runs (`OnTakeCurrencyItem`).
```c#
private object? OnTakeCurrencyItem(Item takenCurrencyItem) { return null; }
```

#### `OnTakeCurrencyItem`
Intercepts/can cancel `NPCVendingMachine.TakeCurrencyItem` runs (`OnTakeCurrencyItem`).
```c#
private object? OnTakeCurrencyItem(Item takenCurrencyItem) { return null; }
```

#### `OnToggleVendingBroadcast`
Notifies when `VendingMachine.RPC_Broadcast` runs (`OnToggleVendingBroadcast`).
```c#
private void OnToggleVendingBroadcast(RPCMessage msg) {  }
```

#### `OnVendingShopOpen`
Intercepts/can cancel `VendingMachine.RPC_OpenShop` runs (`OnVendingShopOpen`).
```c#
private object? OnVendingShopOpen(RPCMessage msg) { return null; }
```

#### `OnVendingShopOpen`
Intercepts/can cancel `NPCTalking.OnConversationAction` runs (`OnVendingShopOpen`).
```c#
private object? OnVendingShopOpen(BasePlayer player, String action) { return null; }
```

#### `OnVendingShopOpen`
Intercepts/can cancel `TravellingVendor.SV_OpenMenu` runs (`OnVendingShopOpen`).
```c#
private object? OnVendingShopOpen(RPCMessage msg) { return null; }
```

#### `OnVendingShopOpened`
Notifies when `VendingMachine.RPC_OpenShop` runs (`OnVendingShopOpened`).
```c#
private void OnVendingShopOpened(RPCMessage msg) {  }
```

#### `OnVendingShopOpened`
Notifies when `NPCTalking.OnConversationAction` runs (`OnVendingShopOpened`).
```c#
private void OnVendingShopOpened(BasePlayer player, String action) {  }
```

#### `OnVendingShopOpened`
Notifies when `TravellingVendor.SV_OpenMenu` runs (`OnVendingShopOpened`).
```c#
private void OnVendingShopOpened(RPCMessage msg) {  }
```

#### `OnVendingShopRename`
Intercepts/can cancel `VendingMachine.RPC_UpdateShopName` runs (`OnVendingShopRename`).
```c#
private object? OnVendingShopRename(RPCMessage msg) { return null; }
```

#### `OnVendingTransaction`
Intercepts/can cancel `VendingMachine.DoTransaction` runs (`OnVendingTransaction`).
```c#
private object? OnVendingTransaction(BasePlayer buyer, Int32 sellOrderId, Int32 numberOfTransactions, ItemContainer targetContainer, Action`2 onCurrencyRemoved, Action`2 onItemPurchased, MarketTerminal droneMarketTerminal) { return null; }
```

### Weapon (29)

#### `CanBeHomingTargeted`
Intercepts/can cancel `BaseHelicopter.IsValidHomingTarget` runs (`CanBeHomingTargeted`).
```c#
private object? CanBeHomingTargeted() { return null; }
```

#### `CanBeHomingTargeted`
Intercepts/can cancel `CH47Helicopter.IsValidHomingTarget` runs (`CanBeHomingTargeted`).
```c#
private object? CanBeHomingTargeted() { return null; }
```

#### `CanBeHomingTargeted`
Intercepts/can cancel `PlayerHelicopter.IsValidHomingTarget` runs (`CanBeHomingTargeted`).
```c#
private object? CanBeHomingTargeted() { return null; }
```

#### `CanBeHomingTargeted`
Intercepts/can cancel `PatrolHelicopter.IsValidHomingTarget` runs (`CanBeHomingTargeted`).
```c#
private object? CanBeHomingTargeted() { return null; }
```

#### `CanBeHomingTargeted`
Intercepts/can cancel `HeliPilotFlare.IsValidHomingTarget` runs (`CanBeHomingTargeted`).
```c#
private object? CanBeHomingTargeted() { return null; }
```

#### `CanCreateWorldProjectile`
Intercepts/can cancel `BasePlayer.CreateWorldProjectile` runs (`CanCreateWorldProjectile`).
```c#
private object? CanCreateWorldProjectile(HitInfo info, ItemDefinition itemDef, ItemModProjectile itemMod, Projectile projectilePrefab, Item recycleItem) { return null; }
```

#### `CanFireLiquidWeapon`
Intercepts/can cancel `LiquidWeapon.CanFire` runs (`CanFireLiquidWeapon`).
```c#
private object? CanFireLiquidWeapon(BasePlayer player) { return null; }
```

#### `OnAmmoSwitch`
Intercepts/can cancel `BaseProjectile.SwitchAmmoTo` runs (`OnAmmoSwitch`).
```c#
private object? OnAmmoSwitch(RPCMessage msg) { return null; }
```

#### `OnAmmoUnload`
Intercepts/can cancel `BaseProjectile.UnloadAmmo` runs (`OnAmmoUnload`).
```c#
private object? OnAmmoUnload(Item item, BasePlayer player) { return null; }
```

#### `OnExplosiveDropped`
Notifies when `ThrownWeapon.DoDrop` runs (`OnExplosiveDropped`).
```c#
private void OnExplosiveDropped(RPCMessage msg) {  }
```

#### `OnExplosiveDud`
Notifies when `DudTimedExplosive.Explode` runs (`OnExplosiveDud`).
```c#
private void OnExplosiveDud() {  }
```

#### `OnExplosiveFuseSet`
Intercepts/can cancel `TimedExplosive.SetFuse` runs (`OnExplosiveFuseSet`).
```c#
private object? OnExplosiveFuseSet(Single fuseLength) { return null; }
```

#### `OnExplosiveThrown`
Notifies when `ThrownWeapon.DoThrow` runs (`OnExplosiveThrown`).
```c#
private void OnExplosiveThrown(RPCMessage msg) {  }
```

#### `OnFireBallDamage`
Notifies when `FireBall.DoRadialDamage` runs (`OnFireBallDamage`).
```c#
private void OnFireBallDamage() {  }
```

#### `OnFireBallSpread`
Notifies when `FireBall.TryToSpread` runs (`OnFireBallSpread`).
```c#
private void OnFireBallSpread() {  }
```

#### `OnFlameExplosion`
Notifies when `FlameExplosive.FlameExplode` runs (`OnFlameExplosion`).
```c#
private void OnFlameExplosion(Vector3 surfaceNormal) {  }
```

#### `OnFlameThrowerBurn`
Notifies when `FlameThrower.FlameTick` runs (`OnFlameThrowerBurn`).
```c#
private void OnFlameThrowerBurn() {  }
```

#### `OnImpactEffectCreate`
Intercepts/can cancel `Effect/server.ImpactEffect` runs (`OnImpactEffectCreate`).
```c#
private object? OnImpactEffectCreate(HitInfo, System.String) { return null; }
```

#### `OnLiquidWeaponFired`
Notifies when `LiquidWeapon.StartFiring` runs (`OnLiquidWeaponFired`).
```c#
private void OnLiquidWeaponFired(RPCMessage msg) {  }
```

#### `OnLiquidWeaponFiringStopped`
Notifies when `LiquidWeapon.StopFiring` runs (`OnLiquidWeaponFiringStopped`).
```c#
private void OnLiquidWeaponFiringStopped() {  }
```

#### `OnMagazineReload`
Intercepts/can cancel `BaseProjectile.TryReloadMagazine` runs (`OnMagazineReload`).
```c#
private object? OnMagazineReload(IAmmoContainer ammoSource, Int32 desiredAmount, Boolean shouldUpdateShieldState) { return null; }
```

#### `OnMeleeThrown`
Notifies when `BaseMelee.CLProject` runs (`OnMeleeThrown`).
```c#
private void OnMeleeThrown(RPCMessage msg) {  }
```

#### `OnProjectileRicochet`
Intercepts/can cancel `BasePlayer.OnProjectileRicochet` runs (`OnProjectileRicochet`).
```c#
private object? OnProjectileRicochet(RPCMessage msg) { return null; }
```

#### `OnRocketLaunched`
Notifies when `BaseLauncher.SV_Launch` runs (`OnRocketLaunched`).
```c#
private void OnRocketLaunched(RPCMessage msg) {  }
```

#### `OnTimedExplosiveExplode`
Intercepts/can cancel `TimedExplosive.Explode` runs (`OnTimedExplosiveExplode`).
```c#
private object? OnTimedExplosiveExplode(Vector3 explosionFxPos) { return null; }
```

#### `OnWeaponFired`
Notifies when `BaseProjectile.ProcessCLProject` runs (`OnWeaponFired`).
```c#
private void OnWeaponFired(RPCMessage msg, Boolean verified, BaseMountable mount) {  }
```

#### `OnWeaponModChange`
Intercepts/can cancel `BaseProjectile.DelayedModsChanged` runs (`OnWeaponModChange`).
```c#
private object? OnWeaponModChange() { return null; }
```

#### `OnWeaponReload`
Intercepts/can cancel `BaseProjectile.ProcessStartReload` runs (`OnWeaponReload`).
```c#
private object? OnWeaponReload(RPCMessage msg, Boolean verified) { return null; }
```

#### `OnWorldProjectileCreate`
Intercepts/can cancel `BasePlayer.CreateWorldProjectile` runs (`OnWorldProjectileCreate`).
```c#
private object? OnWorldProjectileCreate(HitInfo info, ItemDefinition itemDef, ItemModProjectile itemMod, Projectile projectilePrefab, Item recycleItem) { return null; }
```

### World (8)

#### `OnTerrainCreate`
Notifies when `TerrainGenerator.CreateTerrain` runs (`OnTerrainCreate`).
```c#
private void OnTerrainCreate(Int32 heightmapResolution, Int32 alphamapResolution) {  }
```

#### `OnTerrainInitialized`
Notifies when `TerrainMeta.PostSetupComponents` runs (`OnTerrainInitialized`).
```c#
private void OnTerrainInitialized() {  }
```

#### `OnWorldPrefabSpawned`
Notifies when `World.SpawnPrefab` runs (`OnWorldPrefabSpawned`).
```c#
private void OnWorldPrefabSpawned(String category, Prefab prefab, Vector3 position, Quaternion rotation, Vector3 scale) {  }
```

#### `OnZiplineMountableAntiHackVelocity`
Notifies when `ZiplineMountable.AntiHackVelocity` runs (`OnZiplineMountableAntiHackVelocity`).
```c#
private void OnZiplineMountableAntiHackVelocity() {  }
```

#### `OnZiplineMountableGetLineEndPoint`
Notifies when `ZiplineMountable.GetLineEndPoint` runs (`OnZiplineMountableGetLineEndPoint`).
```c#
private void OnZiplineMountableGetLineEndPoint(Boolean applyDismountOffset) {  }
```

#### `OnZiplineMountableGetNextLinePoint`
Notifies when `ZiplineMountable.GetNextLinePoint` runs (`OnZiplineMountableGetNextLinePoint`).
```c#
private void OnZiplineMountableGetNextLinePoint(Transform forTransform) {  }
```

#### `OnZiplineMountableProcessBezierMovement`
Notifies when `ZiplineMountable.ProcessBezierMovement` runs (`OnZiplineMountableProcessBezierMovement`).
```c#
private void OnZiplineMountableProcessBezierMovement(Single distanceToTravel) {  }
```

#### `OnZiplineMountableSetDestination`
Notifies when `ZiplineMountable.SetDestination` runs (`OnZiplineMountableSetDestination`).
```c#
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
