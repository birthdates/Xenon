// Auto-generated from Oxide.Rust + open/closed PRs + Xenon modern Rust hooks
namespace Xenon.Runtime.Hooks;

public static class UmodHooks
{
    public const string OnProfilerSpike = "OnProfilerSpike";
    public const string OnCircuitBreakerTripped = "OnCircuitBreakerTripped";
    public const string OnSecurityWarning = "OnSecurityWarning";
    public const string OnStartup = "OnStartup";
    public const string OnTick = "OnTick";
    public const string OnShutdown = "OnShutdown";
    public const string InitLogging = "InitLogging";
    public const string OnPlayerDisconnected = "OnPlayerDisconnected";
    public const string OnItemRemovedFromContainer = "OnItemRemovedFromContainer";
    public const string OnItemAddedToContainer = "OnItemAddedToContainer";
    public const string OnEntitySpawned = "OnEntitySpawned";
    public const string CanUseLockedEntity = "CanUseLockedEntity";
    public const string OnItemCraft = "OnItemCraft";
    public const string OnLootEntity = "OnLootEntity";
    public const string OnLootItem = "OnLootItem";
    public const string OnEntityEnter = "OnEntityEnter";
    public const string OnEntityLeave = "OnEntityLeave";
    public const string OnItemDeployed = "OnItemDeployed";
    public const string IOnBaseCombatEntityHurt = "IOnBaseCombatEntityHurt";
    public const string OnDispenserGather = "OnDispenserGather";
    public const string OnPlayerAttack = "OnPlayerAttack";
    public const string OnRunPlayerMetabolism = "OnRunPlayerMetabolism";
    public const string IOnUserApprove = "IOnUserApprove";
    public const string OnWallpaperSet = "OnWallpaperSet";
    public const string OnWallpaperRemove = "OnWallpaperRemove";
    public const string OnStructureUpgrade = "OnStructureUpgrade";
    public const string OnStructureDemolish = "OnStructureDemolish";
    public const string OnStructureRotate = "OnStructureRotate";
    public const string OnFuelConsume = "OnFuelConsume";
    public const string CanUpdateSign = "CanUpdateSign";
    public const string OnSignLocked = "OnSignLocked";
    public const string OnSignUpdated = "OnSignUpdated";
    public const string IOnLoseCondition = "IOnLoseCondition";
    public const string OnPlayerSleepEnd = "OnPlayerSleepEnd";
    public const string OnEntityGroundMissing = "OnEntityGroundMissing";
    public const string OnDoorOpened = "OnDoorOpened";
    public const string OnDoorClosed = "OnDoorClosed";
    public const string OnPlayerTick = "OnPlayerTick";
    public const string IOnBasePlayerAttacked = "IOnBasePlayerAttacked";
    public const string IOnBasePlayerHurt = "IOnBasePlayerHurt";
    public const string OnExplosiveThrown = "OnExplosiveThrown";
    public const string OnMeleeThrown = "OnMeleeThrown";
    public const string OnItemCraftFinished = "OnItemCraftFinished";
    public const string OnHealingItemUse = "OnHealingItemUse";
    public const string CanResearchItem = "CanResearchItem";
    public const string OnItemResearch = "OnItemResearch";
    public const string OnItemResearched = "OnItemResearched";
    public const string CanLootPlayer = "CanLootPlayer";
    public const string CanBeWounded = "CanBeWounded";
    public const string OnRocketLaunched = "OnRocketLaunched";
    public const string OnWeaponFired = "OnWeaponFired";
    public const string OnItemUse = "OnItemUse";
    public const string OnHammerHit = "OnHammerHit";
    public const string OnSurveyGather = "OnSurveyGather";
    public const string OnAirdrop = "OnAirdrop";
    public const string OnStructureRepair = "OnStructureRepair";
    public const string OnItemRepair = "OnItemRepair";
    public const string OnTrapSnapped = "OnTrapSnapped";
    public const string OnTrapDisarm = "OnTrapDisarm";
    public const string OnTrapArm = "OnTrapArm";
    public const string OnMapImageUpdated = "OnMapImageUpdated";
    public const string OnItemCraftCancelled = "OnItemCraftCancelled";
    public const string OnResourceDepositCreated = "OnResourceDepositCreated";
    public const string OnItemUpgrade = "OnItemUpgrade";
    public const string OnCupboardDeauthorize = "OnCupboardDeauthorize";
    public const string CanNetworkTo = "CanNetworkTo";
    public const string OnTurretTarget = "OnTurretTarget";
    public const string CanBeTargeted = "CanBeTargeted";
    public const string OnHelicopterTarget = "OnHelicopterTarget";
    public const string CanBuild = "CanBuild";
    public const string CanEquipItem = "CanEquipItem";
    public const string CanWearItem = "CanWearItem";
    public const string CanAcceptItem = "CanAcceptItem";
    public const string OnPlayerLootEnd = "OnPlayerLootEnd";
    public const string OnItemSplit = "OnItemSplit";
    public const string OnCupboardClearList = "OnCupboardClearList";
    public const string OnLootEntityEnd = "OnLootEntityEnd";
    public const string CanCreateWorldProjectile = "CanCreateWorldProjectile";
    public const string OnItemPickup = "OnItemPickup";
    public const string CanBypassQueue = "CanBypassQueue";
    public const string OnEntityKill = "OnEntityKill";
    public const string OnPlayerRespawned = "OnPlayerRespawned";
    public const string OnMessagePlayer = "OnMessagePlayer";
    public const string OnServerMessage = "OnServerMessage";
    public const string OnPlayerActionBroadcast = "OnPlayerActionBroadcast";
    public const string OnRconConnection = "OnRconConnection";
    public const string OnClientAuth = "OnClientAuth";
    public const string OnNewSave = "OnNewSave";
    public const string IOnServerShutdown = "IOnServerShutdown";
    public const string OnSaveLoad = "OnSaveLoad";
    public const string OnPlayerSpectate = "OnPlayerSpectate";
    public const string OnPlayerSpectateEnd = "OnPlayerSpectateEnd";
    public const string OnPlayerHealthChange = "OnPlayerHealthChange";
    public const string OnTurretStartup = "OnTurretStartup";
    public const string OnTurretShutdown = "OnTurretShutdown";
    public const string OnTurretToggle = "OnTurretToggle";
    public const string OnPlayerSleep = "OnPlayerSleep";
    public const string OnPlayerDeath = "OnPlayerDeath";
    public const string OnOvenToggle = "OnOvenToggle";
    public const string OnTrapTrigger = "OnTrapTrigger";
    public const string OnTerrainInitialized = "OnTerrainInitialized";
    public const string OnFindBurnable = "OnFindBurnable";
    public const string CanStackItem = "CanStackItem";
    public const string OnExplosiveDropped = "OnExplosiveDropped";
    public const string OnBuyVendingItem = "OnBuyVendingItem";
    public const string CanUseVending = "CanUseVending";
    public const string CanAdministerVending = "CanAdministerVending";
    public const string OnRefreshVendingStock = "OnRefreshVendingStock";
    public const string OnToggleVendingBroadcast = "OnToggleVendingBroadcast";
    public const string OnDeleteVendingOffer = "OnDeleteVendingOffer";
    public const string OnOpenVendingAdmin = "OnOpenVendingAdmin";
    public const string OnVendingShopOpen = "OnVendingShopOpen";
    public const string OnRotateVendingMachine = "OnRotateVendingMachine";
    public const string CanPickupEntity = "CanPickupEntity";
    public const string OnServerUserSet = "OnServerUserSet";
    public const string OnServerSave = "OnServerSave";
    public const string OnItemAction = "OnItemAction";
    public const string CanAssignBed = "CanAssignBed";
    public const string OnCodeEntered = "OnCodeEntered";
    public const string CanUnlock = "CanUnlock";
    public const string CanLock = "CanLock";
    public const string CanChangeCode = "CanChangeCode";
    public const string OnRecyclerToggle = "OnRecyclerToggle";
    public const string CanRecycle = "CanRecycle";
    public const string OnItemRecycle = "OnItemRecycle";
    public const string OnTurretDeauthorize = "OnTurretDeauthorize";
    public const string CanSetBedPublic = "CanSetBedPublic";
    public const string CanCraft = "CanCraft";
    public const string CanHelicopterStrafeTarget = "CanHelicopterStrafeTarget";
    public const string OnItemDropped = "OnItemDropped";
    public const string CanMoveItem = "CanMoveItem";
    public const string CanHideStash = "CanHideStash";
    public const string CanCombineDroppedItem = "CanCombineDroppedItem";
    public const string OnContainerDropItems = "OnContainerDropItems";
    public const string CanNpcEat = "CanNpcEat";
    public const string OnMeleeAttack = "OnMeleeAttack";
    public const string OnPlayerViolation = "OnPlayerViolation";
    public const string CanChangeGrade = "CanChangeGrade";
    public const string CanAffordUpgrade = "CanAffordUpgrade";
    public const string CanDemolish = "CanDemolish";
    public const string CanUseMailbox = "CanUseMailbox";
    public const string OnSpinWheel = "OnSpinWheel";
    public const string IOnRconInitialize = "IOnRconInitialize";
    public const string OnMaxStackable = "OnMaxStackable";
    public const string OnWeaponReload = "OnWeaponReload";
    public const string OnPlayerRespawn = "OnPlayerRespawn";
    public const string CanPickupLock = "CanPickupLock";
    public const string OnDispenserBonus = "OnDispenserBonus";
    public const string CanVendingAcceptItem = "CanVendingAcceptItem";
    public const string OnLiftUse = "OnLiftUse";
    public const string OnServerUserRemove = "OnServerUserRemove";
    public const string OnPlayerKicked = "OnPlayerKicked";
    public const string CanBradleyApcTarget = "CanBradleyApcTarget";
    public const string OnBradleyApcInitialize = "OnBradleyApcInitialize";
    public const string OnBradleyApcHunt = "OnBradleyApcHunt";
    public const string OnBradleyApcPatrol = "OnBradleyApcPatrol";
    public const string OnShopCompleteTrade = "OnShopCompleteTrade";
    public const string CanHelicopterUseNapalm = "CanHelicopterUseNapalm";
    public const string CanHelicopterStrafe = "CanHelicopterStrafe";
    public const string CanHelicopterTarget = "CanHelicopterTarget";
    public const string CanDismountEntity = "CanDismountEntity";
    public const string OnEntityDismounted = "OnEntityDismounted";
    public const string CanMountEntity = "CanMountEntity";
    public const string OnEntityMounted = "OnEntityMounted";
    public const string OnResearchCostDetermine = "OnResearchCostDetermine";
    public const string OnLootSpawn = "OnLootSpawn";
    public const string CanDropActiveItem = "CanDropActiveItem";
    public const string OnPlayerActiveShieldDrop = "OnPlayerActiveShieldDrop";
    public const string OnTurretClearList = "OnTurretClearList";
    public const string OnTurretModeToggle = "OnTurretModeToggle";
    public const string OnWorldProjectileCreate = "OnWorldProjectileCreate";
    public const string OnActiveItemChange = "OnActiveItemChange";
    public const string OnAmmoSwitch = "OnAmmoSwitch";
    public const string CanLootEntity = "CanLootEntity";
    public const string OnEntityBuilt = "OnEntityBuilt";
    public const string OnDoorKnocked = "OnDoorKnocked";
    public const string OnPlayerInput = "OnPlayerInput";
    public const string CanHackCrate = "CanHackCrate";
    public const string OnCrateHack = "OnCrateHack";
    public const string OnCrateHackEnd = "OnCrateHackEnd";
    public const string OnCrateLanded = "OnCrateLanded";
    public const string OnCrateDropped = "OnCrateDropped";
    public const string CanHelicopterDropCrate = "CanHelicopterDropCrate";
    public const string OnHelicopterDropCrate = "OnHelicopterDropCrate";
    public const string OnHelicopterAttack = "OnHelicopterAttack";
    public const string OnEntityDestroy = "OnEntityDestroy";
    public const string OnHelicopterOutOfCrates = "OnHelicopterOutOfCrates";
    public const string OnHelicopterDropDoorOpen = "OnHelicopterDropDoorOpen";
    public const string CanRenameBed = "CanRenameBed";
    public const string OnAddVendingOffer = "OnAddVendingOffer";
    public const string OnLootPlayer = "OnLootPlayer";
    public const string OnFlameThrowerBurn = "OnFlameThrowerBurn";
    public const string OnFireBallDamage = "OnFireBallDamage";
    public const string OnFireBallSpread = "OnFireBallSpread";
    public const string OnPlayerMetabolize = "OnPlayerMetabolize";
    public const string OnEntityMarkHostile = "OnEntityMarkHostile";
    public const string OnArcadeScoreAdded = "OnArcadeScoreAdded";
    public const string CanEntityBeHostile = "CanEntityBeHostile";
    public const string OnItemRemove = "OnItemRemove";
    public const string ICanPickupEntity = "ICanPickupEntity";
    public const string OnTeamCreate = "OnTeamCreate";
    public const string OnTeamRejectInvite = "OnTeamRejectInvite";
    public const string OnTeamLeave = "OnTeamLeave";
    public const string OnTeamKick = "OnTeamKick";
    public const string OnTeamAcceptInvite = "OnTeamAcceptInvite";
    public const string OnTeamDisband = "OnTeamDisband";
    public const string OnTeamCreated = "OnTeamCreated";
    public const string OnTeamDisbanded = "OnTeamDisbanded";
    public const string OnPlayerLand = "OnPlayerLand";
    public const string OnPlayerLanded = "OnPlayerLanded";
    public const string CanDeployItem = "CanDeployItem";
    public const string CanSamSiteShoot = "CanSamSiteShoot";
    public const string OnWorldPrefabSpawned = "OnWorldPrefabSpawned";
    public const string OnBoatPathGenerate = "OnBoatPathGenerate";
    public const string OnCollectiblePickup = "OnCollectiblePickup";
    public const string OnProjectileRicochet = "OnProjectileRicochet";
    public const string CanAffordToPlace = "CanAffordToPlace";
    public const string CanSpectateTarget = "CanSpectateTarget";
    public const string OnSwitchToggle = "OnSwitchToggle";
    public const string OnShopAcceptClick = "OnShopAcceptClick";
    public const string OnShopCancelClick = "OnShopCancelClick";
    public const string OnGiveSoldItem = "OnGiveSoldItem";
    public const string CanTakeCutting = "CanTakeCutting";
    public const string OnCuttingTake = "OnCuttingTake";
    public const string OnSendCommand = "OnSendCommand";
    public const string OnBroadcastCommand = "OnBroadcastCommand";
    public const string OnVendingShopRename = "OnVendingShopRename";
    public const string OnNpcGiveSoldItem = "OnNpcGiveSoldItem";
    public const string OnExcavatorGather = "OnExcavatorGather";
    public const string OnEntityTakeDamage = "OnEntityTakeDamage";
    public const string OnSupplyDropLanded = "OnSupplyDropLanded";
    public const string OnHelicopterStrafeEnter = "OnHelicopterStrafeEnter";
    public const string OnPlayerSetInfo = "OnPlayerSetInfo";
    public const string OnTakeCurrencyItem = "OnTakeCurrencyItem";
    public const string OnEntityStabilityCheck = "OnEntityStabilityCheck";
    public const string OnPayForUpgrade = "OnPayForUpgrade";
    public const string OnPayForPlacement = "OnPayForPlacement";
    public const string OnEntityDeath = "OnEntityDeath";
    public const string OnTeamUpdate = "OnTeamUpdate";
    public const string OnTeamUpdated = "OnTeamUpdated";
    public const string OnExplosiveFuseSet = "OnExplosiveFuseSet";
    public const string OnExplosiveDud = "OnExplosiveDud";
    public const string OnPlayerAssist = "OnPlayerAssist";
    public const string OnPlayerKeepAlive = "OnPlayerKeepAlive";
    public const string OnExcavatorMiningToggled = "OnExcavatorMiningToggled";
    public const string OnExcavatorResourceSet = "OnExcavatorResourceSet";
    public const string OnDieselEngineToggled = "OnDieselEngineToggled";
    public const string OnDieselEngineToggle = "OnDieselEngineToggle";
    public const string OnActiveItemChanged = "OnActiveItemChanged";
    public const string OnAmmoUnload = "OnAmmoUnload";
    public const string OnOutputUpdate = "OnOutputUpdate";
    public const string OnInputUpdate = "OnInputUpdate";
    public const string OnCardSwipe = "OnCardSwipe";
    public const string OnDigitalClockRing = "OnDigitalClockRing";
    public const string OnDigitalClockRingStop = "OnDigitalClockRingStop";
    public const string OnDigitalClockAlarmsSet = "OnDigitalClockAlarmsSet";
    public const string OnButtonPress = "OnButtonPress";
    public const string OnMapMarkersClear = "OnMapMarkersClear";
    public const string OnMapMarkersCleared = "OnMapMarkersCleared";
    public const string OnWireConnect = "OnWireConnect";
    public const string OnWireClear = "OnWireClear";
    public const string CanUseWires = "CanUseWires";
    public const string OnHorseLead = "OnHorseLead";
    public const string OnPhoneNameUpdate = "OnPhoneNameUpdate";
    public const string OnBuildingPrivilege = "OnBuildingPrivilege";
    public const string OnHelicopterRetire = "OnHelicopterRetire";
    public const string OnCupboardProtectionCalculated = "OnCupboardProtectionCalculated";
    public const string OnCargoShipEgress = "OnCargoShipEgress";
    public const string OnCargoShipSpawnCrate = "OnCargoShipSpawnCrate";
    public const string OnNpcRadioChatter = "OnNpcRadioChatter";
    public const string OnNpcAlert = "OnNpcAlert";
    public const string OnNpcEquipWeapon = "OnNpcEquipWeapon";
    public const string OnNpcDuck = "OnNpcDuck";
    public const string OnPlayerWantsDismount = "OnPlayerWantsDismount";
    public const string OnPlayerWantsMount = "OnPlayerWantsMount";
    public const string OnPlayerStudyBlueprint = "OnPlayerStudyBlueprint";
    public const string IOnPlayerConnected = "IOnPlayerConnected";
    public const string OnBuildingSplit = "OnBuildingSplit";
    public const string OnMapMarkerRemove = "OnMapMarkerRemove";
    public const string OnGrowableGathered = "OnGrowableGathered";
    public const string OnQuarryConsumeFuel = "OnQuarryConsumeFuel";
    public const string OnEntityActiveCheck = "OnEntityActiveCheck";
    public const string OnEntityFromOwnerCheck = "OnEntityFromOwnerCheck";
    public const string OnSamSiteTarget = "OnSamSiteTarget";
    public const string OnEntityVisibilityCheck = "OnEntityVisibilityCheck";
    public const string OnEntityDistanceCheck = "OnEntityDistanceCheck";
    public const string OnGrowableGather = "OnGrowableGather";
    public const string OnQuarryGather = "OnQuarryGather";
    public const string OnItemSkinChange = "OnItemSkinChange";
    public const string NoLimboGroupForPlayers = "NoLimboGroupForPlayers";
    public const string OnMapMarkerAdd = "OnMapMarkerAdd";
    public const string OnMapMarkerAdded = "OnMapMarkerAdded";
    public const string OnClothingItemChanged = "OnClothingItemChanged";
    public const string OnHorseHitch = "OnHorseHitch";
    public const string OnHorseUnhitch = "OnHorseUnhitch";
    public const string FixItemKeyId = "FixItemKeyId";
    public const string OnVehiclePush = "OnVehiclePush";
    public const string OnEngineReverse = "OnEngineReverse";
    public const string CanRotateSail = "CanRotateSail";
    public const string CanRaiseSail = "CanRaiseSail";
    public const string CanLowerSail = "CanLowerSail";
    public const string OnBoatGroupSpawn = "OnBoatGroupSpawn";
    public const string OnDeepSeaTeleport = "OnDeepSeaTeleport";
    public const string OnMountedWeaponReload = "OnMountedWeaponReload";
    public const string CanLightCannonFuse = "CanLightCannonFuse";
    public const string OnEngineStart = "OnEngineStart";
    public const string OnEngineStop = "OnEngineStop";
    public const string OnPlayerBoatCollide = "OnPlayerBoatCollide";
    public const string OnDeepSeaClosed = "OnDeepSeaClosed";
    public const string OnDeepSeaOpened = "OnDeepSeaOpened";
    public const string CanRagdollDismount = "CanRagdollDismount";
    public const string OnCatapultFireForce = "OnCatapultFireForce";
    public const string OnStashHidden = "OnStashHidden";
    public const string OnMixingTableToggle = "OnMixingTableToggle";
    public const string OnBookmarkControl = "OnBookmarkControl";
    public const string OnBookmarkAdd = "OnBookmarkAdd";
    public const string OnBookmarksSendControl = "OnBookmarksSendControl";
    public const string OnBookmarkControlEnd = "OnBookmarkControlEnd";
    public const string OnSolarPanelSunUpdate = "OnSolarPanelSunUpdate";
    public const string OnServerInitialize = "OnServerInitialize";
    public const string OnDefaultItemsReceive = "OnDefaultItemsReceive";
    public const string OnDefaultItemsReceived = "OnDefaultItemsReceived";
    public const string IOnPlayerBanned = "IOnPlayerBanned";
    public const string OnPlayerSpawn = "OnPlayerSpawn";
    public const string OnBonusItemDrop = "OnBonusItemDrop";
    public const string OnPlayerCorpseSpawn = "OnPlayerCorpseSpawn";
    public const string OnPlayerCorpseSpawned = "OnPlayerCorpseSpawned";
    public const string OnItemRefill = "OnItemRefill";
    public const string OnRfListenerAdd = "OnRfListenerAdd";
    public const string OnRfListenerRemove = "OnRfListenerRemove";
    public const string OnRfBroadcasterAdd = "OnRfBroadcasterAdd";
    public const string OnRfBroadcasterRemove = "OnRfBroadcasterRemove";
    public const string OnRfBroadcasterAdded = "OnRfBroadcasterAdded";
    public const string OnRfListenerRemoved = "OnRfListenerRemoved";
    public const string OnRfListenerAdded = "OnRfListenerAdded";
    public const string OnRfBroadcasterRemoved = "OnRfBroadcasterRemoved";
    public const string OnRfFrequencyChange = "OnRfFrequencyChange";
    public const string OnRfFrequencyChanged = "OnRfFrequencyChanged";
    public const string OnBonusItemDropped = "OnBonusItemDropped";
    public const string OnRemoveDying = "OnRemoveDying";
    public const string OnSleepingBagDestroy = "OnSleepingBagDestroy";
    public const string OnSleepingBagDestroyed = "OnSleepingBagDestroyed";
    public const string OnConstructionPlace = "OnConstructionPlace";
    public const string OnAnalysisComplete = "OnAnalysisComplete";
    public const string OnBookmarkInput = "OnBookmarkInput";
    public const string IOnServerInitialized = "IOnServerInitialized";
    public const string OnEntityControl = "OnEntityControl";
    public const string OnItemLock = "OnItemLock";
    public const string OnItemUnlock = "OnItemUnlock";
    public const string OnTurretRotate = "OnTurretRotate";
    public const string OnCounterTargetChange = "OnCounterTargetChange";
    public const string OnCounterModeToggle = "OnCounterModeToggle";
    public const string OnSwitchToggled = "OnSwitchToggled";
    public const string OnEngineStatsRefresh = "OnEngineStatsRefresh";
    public const string OnEngineStatsRefreshed = "OnEngineStatsRefreshed";
    public const string OnVehicleModulesAssign = "OnVehicleModulesAssign";
    public const string OnVehicleModulesAssigned = "OnVehicleModulesAssigned";
    public const string OnVehicleModuleSelect = "OnVehicleModuleSelect";
    public const string OnVehicleModuleSelected = "OnVehicleModuleSelected";
    public const string OnVehicleModuleSelectedFix = "OnVehicleModuleSelectedFix";
    public const string OnVehicleModuleDeselected = "OnVehicleModuleDeselected";
    public const string OnNpcConversationRespond = "OnNpcConversationRespond";
    public const string OnNpcConversationResponded = "OnNpcConversationResponded";
    public const string OnVehicleLockableCheck = "OnVehicleLockableCheck";
    public const string OnElevatorCall = "OnElevatorCall";
    public const string OnElevatorMove = "OnElevatorMove";
    public const string OnHotAirBalloonToggle = "OnHotAirBalloonToggle";
    public const string OnHotAirBalloonToggled = "OnHotAirBalloonToggled";
    public const string OnEngineLoadoutRefresh = "OnEngineLoadoutRefresh";
    public const string OnReactiveTargetReset = "OnReactiveTargetReset";
    public const string OnVehicleModuleMove = "OnVehicleModuleMove";
    public const string CanSwapToSeat = "CanSwapToSeat";
    public const string OnRidableAnimalClaim = "OnRidableAnimalClaim";
    public const string OnRidableAnimalClaimed = "OnRidableAnimalClaimed";
    public const string OnPhoneNameUpdated = "OnPhoneNameUpdated";
    public const string IOnEntitySaved = "IOnEntitySaved";
    public const string OnEntitySnapshot = "OnEntitySnapshot";
    public const string OnNetworkGroupEntered = "OnNetworkGroupEntered";
    public const string OnNetworkGroupLeft = "OnNetworkGroupLeft";
    public const string OnDemoRecordingStart = "OnDemoRecordingStart";
    public const string OnDemoRecordingStarted = "OnDemoRecordingStarted";
    public const string OnDemoRecordingStop = "OnDemoRecordingStop";
    public const string OnDemoRecordingStopped = "OnDemoRecordingStopped";
    public const string OnOvenCook = "OnOvenCook";
    public const string OnOvenCooked = "OnOvenCooked";
    public const string OnFuelConsumed = "OnFuelConsumed";
    public const string OnFuelAmountCheck = "OnFuelAmountCheck";
    public const string OnFuelItemCheck = "OnFuelItemCheck";
    public const string OnFuelCheck = "OnFuelCheck";
    public const string CanCheckFuel = "CanCheckFuel";
    public const string CanUseFuel = "CanUseFuel";
    public const string OnIORefCleared = "OnIORefCleared";
    public const string OnTechTreeNodeUnlock = "OnTechTreeNodeUnlock";
    public const string OnTechTreeNodeUnlocked = "OnTechTreeNodeUnlocked";
    public const string OnPhoneAnswer = "OnPhoneAnswer";
    public const string OnPhoneCallStart = "OnPhoneCallStart";
    public const string OnPhoneCallStarted = "OnPhoneCallStarted";
    public const string CanReceiveCall = "CanReceiveCall";
    public const string OnPhoneDial = "OnPhoneDial";
    public const string OnPhoneDialFail = "OnPhoneDialFail";
    public const string OnPhoneDialTimeout = "OnPhoneDialTimeout";
    public const string OnPhoneDialFailed = "OnPhoneDialFailed";
    public const string OnPhoneDialTimedOut = "OnPhoneDialTimedOut";
    public const string OnPhoneAnswered = "OnPhoneAnswered";
    public const string OnInventoryNetworkUpdate = "OnInventoryNetworkUpdate";
    public const string OnEntityFlagsNetworkUpdate = "OnEntityFlagsNetworkUpdate";
    public const string OnLootNetworkUpdate = "OnLootNetworkUpdate";
    public const string OnVendingTransaction = "OnVendingTransaction";
    public const string OnFindSpawnPoint = "OnFindSpawnPoint";
    public const string OnBookmarkControlStarted = "OnBookmarkControlStarted";
    public const string OnBookmarkControlEnded = "OnBookmarkControlEnded";
    public const string OnPlayerAddModifiers = "OnPlayerAddModifiers";
    public const string OnCargoPlaneSignaled = "OnCargoPlaneSignaled";
    public const string OnSupplyDropDropped = "OnSupplyDropDropped";
    public const string OnItemSubmit = "OnItemSubmit";
    public const string OnItemStacked = "OnItemStacked";
    public const string OnThreatLevelUpdate = "OnThreatLevelUpdate";
    public const string OnWaterPurify = "OnWaterPurify";
    public const string OnWaterPurified = "OnWaterPurified";
    public const string CanUseGesture = "CanUseGesture";
    public const string OnClientDisconnect = "OnClientDisconnect";
    public const string OnIngredientsCollect = "OnIngredientsCollect";
    public const string OnRespawnInformationGiven = "OnRespawnInformationGiven";
    public const string OnCentralizedBanCheck = "OnCentralizedBanCheck";
    public const string OnClientCommand = "OnClientCommand";
    public const string OnSleepingBagValidCheck = "OnSleepingBagValidCheck";
    public const string OnCupboardAuthorize = "OnCupboardAuthorize";
    public const string OnNpcTarget = "OnNpcTarget";
    public const string ContinueTargetScan = "ContinueTargetScan";
    public const string OnWaterCollect = "OnWaterCollect";
    public const string OnLiquidVesselFill = "OnLiquidVesselFill";
    public const string OnCCTVDirectionChange = "OnCCTVDirectionChange";
    public const string CanSetRelationship = "CanSetRelationship";
    public const string OnPlayerRecover = "OnPlayerRecover";
    public const string OnPlayerWound = "OnPlayerWound";
    public const string OnPlayerRecovered = "OnPlayerRecovered";
    public const string OnPlayerDismountFailed = "OnPlayerDismountFailed";
    public const string CanAccessVendingMachine = "CanAccessVendingMachine";
    public const string ConsumptionAmountField = "ConsumptionAmountField";
    public const string OnDecayHeal = "OnDecayHeal";
    public const string OnDecayDamage = "OnDecayDamage";
    public const string OnWindmillUpdate = "OnWindmillUpdate";
    public const string OnWindmillUpdated = "OnWindmillUpdated";
    public const string CanMannequinChangePose = "CanMannequinChangePose";
    public const string CanMannequinSwap = "CanMannequinSwap";
    public const string CanElevatorLiftMove = "CanElevatorLiftMove";
    public const string OnGrowableStateChange = "OnGrowableStateChange";
    public const string CanBeRecycled = "CanBeRecycled";
    public const string OnBigWheelLoss = "OnBigWheelLoss";
    public const string OnBigWheelWin = "OnBigWheelWin";
    public const string OnEntityPickedUp = "OnEntityPickedUp";
    public const string OnServerRestartInterrupt = "OnServerRestartInterrupt";
    public const string OnServerRestart = "OnServerRestart";
    public const string CanUseHelicopter = "CanUseHelicopter";
    public const string AllowNpcNonAdminHeliUse = "AllowNpcNonAdminHeliUse";
    public const string OnWildlifeTrap = "OnWildlifeTrap";
    public const string OnFishingStopped = "OnFishingStopped";
    public const string CanCastFishingRod = "CanCastFishingRod";
    public const string CanCatchFish = "CanCatchFish";
    public const string OnFishingRodCast = "OnFishingRodCast";
    public const string OnTurretAuthorize = "OnTurretAuthorize";
    public const string OnFishCatch = "OnFishCatch";
    public const string OnFishCaught = "OnFishCaught";
    public const string OnPlayerDrink = "OnPlayerDrink";
    public const string CanPurchaseItem = "CanPurchaseItem";
    public const string OnTurretAssign = "OnTurretAssign";
    public const string OnTurretAssigned = "OnTurretAssigned";
    public const string OnMissionFailed = "OnMissionFailed";
    public const string OnMissionSucceeded = "OnMissionSucceeded";
    public const string OnMissionStart = "OnMissionStart";
    public const string CanAssignMission = "CanAssignMission";
    public const string OnMissionAssigned = "OnMissionAssigned";
    public const string OnMissionStarted = "OnMissionStarted";
    public const string OnFlameExplosion = "OnFlameExplosion";
    public const string OnEyePosValidate = "OnEyePosValidate";
    public const string OnImpactEffectCreate = "OnImpactEffectCreate";
    public const string OnSamSiteTargetScan = "OnSamSiteTargetScan";
    public const string OnItemUnwrap = "OnItemUnwrap";
    public const string OnSendModelState = "OnSendModelState";
    public const string OnEngineStarted = "OnEngineStarted";
    public const string OnEngineStopped = "OnEngineStopped";
    public const string OnXmasLootDistribute = "OnXmasLootDistribute";
    public const string OnXmasStockingFill = "OnXmasStockingFill";
    public const string OnXmasGiftsDistribute = "OnXmasGiftsDistribute";
    public const string OnBradleyApcThink = "OnBradleyApcThink";
    public const string OnTerrainCreate = "OnTerrainCreate";
    public const string OnPlayerColliderEnable = "OnPlayerColliderEnable";
    public const string OnPlayerSleepEnded = "OnPlayerSleepEnded";
    public const string OnExcavatorSuppliesRequest = "OnExcavatorSuppliesRequest";
    public const string OnExcavatorSuppliesRequested = "OnExcavatorSuppliesRequested";
    public const string OnClientProjectileEffectCreate = "OnClientProjectileEffectCreate";
    public const string CanDesignFirework = "CanDesignFirework";
    public const string OnFireworkStarted = "OnFireworkStarted";
    public const string OnFireworkExhausted = "OnFireworkExhausted";
    public const string OnFireworkDamage = "OnFireworkDamage";
    public const string OnFireworkDesignChange = "OnFireworkDesignChange";
    public const string OnFireworkDesignChanged = "OnFireworkDesignChanged";
    public const string OnServerInformationUpdated = "OnServerInformationUpdated";
    public const string OnMlrsFire = "OnMlrsFire";
    public const string OnMlrsFired = "OnMlrsFired";
    public const string OnMlrsRocketFired = "OnMlrsRocketFired";
    public const string OnMlrsFiringEnded = "OnMlrsFiringEnded";
    public const string OnMlrsTarget = "OnMlrsTarget";
    public const string OnMlrsTargetSet = "OnMlrsTargetSet";
    public const string OnEntityReskin = "OnEntityReskin";
    public const string OnEntityReskinned = "OnEntityReskinned";
    public const string OnConnectionDequeue = "OnConnectionDequeue";
    public const string OnConnectionQueue = "OnConnectionQueue";
    public const string OnQueueUpdate = "OnQueueUpdate";
    public const string OnQueueCycle = "OnQueueCycle";
    public const string OnSprinklerSplashed = "OnSprinklerSplashed";
    public const string CanWaterBallSplash = "CanWaterBallSplash";
    public const string CanBeSplashed = "CanBeSplashed";
    public const string CanStartTattooSession = "CanStartTattooSession";
    public const string OnTattooApplied = "OnTattooApplied";
    public const string CanFireLiquidWeapon = "CanFireLiquidWeapon";
    public const string OnLiquidWeaponFired = "OnLiquidWeaponFired";
    public const string OnLiquidWeaponFiringStopped = "OnLiquidWeaponFiringStopped";
    public const string OnPhotoCapture = "OnPhotoCapture";
    public const string OnPhotoCaptured = "OnPhotoCaptured";
    public const string OnNpcTargetSense = "OnNpcTargetSense";
    public const string OnTreeMarkerHit = "OnTreeMarkerHit";
    public const string OnEngineStartFinished = "OnEngineStartFinished";
    public const string OnNetworkSubscriptionsGather = "OnNetworkSubscriptionsGather";
    public const string OnVendingShopOpened = "OnVendingShopOpened";
    public const string OnAdventGiftAward = "OnAdventGiftAward";
    public const string OnAdventGiftAwarded = "OnAdventGiftAwarded";
    public const string CanBeAwardedAdventGift = "CanBeAwardedAdventGift";
    public const string OnItemPainted = "OnItemPainted";
    public const string OnItemRecycleAmount = "OnItemRecycleAmount";
    public const string OnTrainCarUncouple = "OnTrainCarUncouple";
    public const string CanTrainCarCouple = "CanTrainCarCouple";
    public const string OnSamSiteModeToggle = "OnSamSiteModeToggle";
    public const string OnSprayCreate = "OnSprayCreate";
    public const string OnLockerSwap = "OnLockerSwap";
    public const string OnWeaponModChange = "OnWeaponModChange";
    public const string OnSprayRemove = "OnSprayRemove";
    public const string SplashThresholdField = "SplashThresholdField";
    public const string OnInventoryItemsCount = "OnInventoryItemsCount";
    public const string OnInventoryItemsTake = "OnInventoryItemsTake";
    public const string OnInventoryItemsFind = "OnInventoryItemsFind";
    public const string OnInventoryAmmoFind = "OnInventoryAmmoFind";
    public const string OnBackpackDrop = "OnBackpackDrop";
    public const string OnDroppedItemCombined = "OnDroppedItemCombined";
    public const string OnRandomItemAward = "OnRandomItemAward";
    public const string OnRemoteIdentifierUpdate = "OnRemoteIdentifierUpdate";
    public const string OnOvenStart = "OnOvenStart";
    public const string OnOvenStarted = "OnOvenStarted";
    public const string OnPlayerBanned = "OnPlayerBanned";
    public const string OnOvenTemperature = "OnOvenTemperature";
    public const string OnBuildingMerge = "OnBuildingMerge";
    public const string OnPortalUse = "OnPortalUse";
    public const string OnPortalUsed = "OnPortalUsed";
    public const string OnItemDespawn = "OnItemDespawn";
    public const string OnVehicleLockRequest = "OnVehicleLockRequest";
    public const string OnConveyorFiltersChange = "OnConveyorFiltersChange";
    public const string OnVehicleHornPressed = "OnVehicleHornPressed";
    public const string CanExplosiveStick = "CanExplosiveStick";
    public const string OnInventoryAmmoItemFind = "OnInventoryAmmoItemFind";
    public const string OnStashOcclude = "OnStashOcclude";
    public const string OnBedMade = "OnBedMade";
    public const string IOnPlayerChat = "IOnPlayerChat";
    public const string OnCodeChanged = "OnCodeChanged";
    public const string OnMagazineReload = "OnMagazineReload";
    public const string OnRackedWeaponMount = "OnRackedWeaponMount";
    public const string OnRackedWeaponMounted = "OnRackedWeaponMounted";
    public const string OnRackedWeaponSwap = "OnRackedWeaponSwap";
    public const string OnRackedWeaponSwapped = "OnRackedWeaponSwapped";
    public const string OnRackedWeaponTake = "OnRackedWeaponTake";
    public const string OnRackedWeaponTaken = "OnRackedWeaponTaken";
    public const string OnRackedWeaponUnload = "OnRackedWeaponUnload";
    public const string OnRackedWeaponUnloaded = "OnRackedWeaponUnloaded";
    public const string OnRackedWeaponLoad = "OnRackedWeaponLoad";
    public const string OnRackedWeaponLoaded = "OnRackedWeaponLoaded";
    public const string OnEntityLoaded = "OnEntityLoaded";
    public const string OnTimedExplosiveExplode = "OnTimedExplosiveExplode";
    public const string CanFastTrackCraftTask = "CanFastTrackCraftTask";
    public const string CanBeHomingTargeted = "CanBeHomingTargeted";
    public const string OnInterferenceUpdate = "OnInterferenceUpdate";
    public const string OnEventCollectablePickup = "OnEventCollectablePickup";
    public const string OnHuntEventStart = "OnHuntEventStart";
    public const string OnHuntEventEnd = "OnHuntEventEnd";
    public const string OnPatrolHelicopterTakeDamage = "OnPatrolHelicopterTakeDamage";
    public const string CanLockerAcceptItem = "CanLockerAcceptItem";
    public const string OnCoalingTowerStart = "OnCoalingTowerStart";
    public const string OnCoalingTowerGather = "OnCoalingTowerGather";
    public const string OnPatrolHelicopterKill = "OnPatrolHelicopterKill";
    public const string OnPlayerDig = "OnPlayerDig";
    public const string OnPlayerDigComplete = "OnPlayerDigComplete";
    public const string OnPoweredLightsPointAdd = "OnPoweredLightsPointAdd";
    public const string OnSignContentCopied = "OnSignContentCopied";
    public const string OnNearbyTurretsScan = "OnNearbyTurretsScan";
    public const string OnQuarryToggle = "OnQuarryToggle";
    public const string OnQuarryToggled = "OnQuarryToggled";
    public const string OnNpcConversationEnded = "OnNpcConversationEnded";
    public const string OnNpcConversationStart = "OnNpcConversationStart";
    public const string OnDispenserGathered = "OnDispenserGathered";
    public const string OnCollectiblePickedup = "OnCollectiblePickedup";
    public const string OnDispenserBonusReceived = "OnDispenserBonusReceived";
    public const string OnItemFilter = "OnItemFilter";
    public const string OnPlanterBoxFertilize = "OnPlanterBoxFertilize";
    public const string OnPlayerMarkersSend = "OnPlayerMarkersSend";
    public const string OnPlayerPingsSend = "OnPlayerPingsSend";
    public const string OnBoomboxStationValidate = "OnBoomboxStationValidate";
    public const string OnBoomboxToggle = "OnBoomboxToggle";
    public const string OnBoomboxStationUpdate = "OnBoomboxStationUpdate";
    public const string OnBoomboxStationUpdated = "OnBoomboxStationUpdated";
    public const string OnAIBrainStateSwitch = "OnAIBrainStateSwitch";
    public const string OnAIBrainStateSwitched = "OnAIBrainStateSwitched";
    public const string OnCrateLaptopAttack = "OnCrateLaptopAttack";
    public const string CanSeeStash = "CanSeeStash";
    public const string OnStashExposed = "OnStashExposed";
    public const string OnMetalDetectorFlagRequest = "OnMetalDetectorFlagRequest";
    public const string OnCargoShipHarborApproach = "OnCargoShipHarborApproach";
    public const string OnCargoShipHarborArrived = "OnCargoShipHarborArrived";
    public const string OnCargoShipHarborLeave = "OnCargoShipHarborLeave";
    public const string OnNoGoZoneAdded = "OnNoGoZoneAdded";
    public const string CanUseHBHFSensor = "CanUseHBHFSensor";
    public const string OnElevatorButtonPress = "OnElevatorButtonPress";
    public const string OnEventTrigger = "OnEventTrigger";
    public const string OnPlayerPveDamage = "OnPlayerPveDamage";
    public const string IOnCupboardAuthorize = "IOnCupboardAuthorize";
    public const string OnStructureUpgraded = "OnStructureUpgraded";
    public const string CanDeployScientists = "CanDeployScientists";
    public const string OnScientistInitialized = "OnScientistInitialized";
    public const string OnScientistRecalled = "OnScientistRecalled";
    public const string OnLockRemove = "OnLockRemove";
    public const string OnCodeChange = "OnCodeChange";
    public const string CanDestroyLock = "CanDestroyLock";
    public const string OnDebrisSpawn = "OnDebrisSpawn";
    public const string OnCorpsePopulate = "OnCorpsePopulate";
    public const string OnInventoryItemFind = "OnInventoryItemFind";
    public const string OnPlayerHandcuff = "OnPlayerHandcuff";
    public const string OnPlayerHandcuffed = "OnPlayerHandcuffed";
    public const string IOnNpcTarget = "IOnNpcTarget";
    public const string OnPlayerVanish = "OnPlayerVanish";
    public const string OnPlayerVanished = "OnPlayerVanished";
    public const string OnPlayerDropActiveItem = "OnPlayerDropActiveItem";
    public const string OnFrankensteinPetWake = "OnFrankensteinPetWake";
    public const string OnFrankensteinPetSleep = "OnFrankensteinPetSleep";
    public const string OnFreeableContainerRelease = "OnFreeableContainerRelease";
    public const string OnFreeableContainerReleased = "OnFreeableContainerReleased";
    public const string OnFreeableContainerReleaseStarted = "OnFreeableContainerReleaseStarted";
    public const string OnSiegeWeaponFire = "OnSiegeWeaponFire";
    public const string OnAnimalDungProduce = "OnAnimalDungProduce";
    public const string OnAnimalDungProduced = "OnAnimalDungProduced";
    public const string OnActiveTelephoneUpdated = "OnActiveTelephoneUpdated";
    public const string OnSiegeWeaponDoorOpen = "OnSiegeWeaponDoorOpen";
    public const string OnSiegeWeaponDoorClose = "OnSiegeWeaponDoorClose";
    public const string OnSiegeWeaponPull = "OnSiegeWeaponPull";
    public const string OnGibsSpawned = "OnGibsSpawned";
    public const string OnCrateSpawned = "OnCrateSpawned";
    public const string OnFeedbackReported = "OnFeedbackReported";
    public const string OnPlayerReported = "OnPlayerReported";
    public const string OnTeamMemberPromote = "OnTeamMemberPromote";
    public const string OnSteamInventoryUpdated = "OnSteamInventoryUpdated";
    public const string OnTeamMemberInvite = "OnTeamMemberInvite";
    public const string OnBookmarkDelete = "OnBookmarkDelete";
    public const string OnMixingTableFinished = "OnMixingTableFinished";
    public const string OnCuiDraggableDrag = "OnCuiDraggableDrag";
    public const string OnCuiDraggableDrop = "OnCuiDraggableDrop";
    public const string OnTurretIdentifierSet = "OnTurretIdentifierSet";
    public const string OnPlayerRevive = "OnPlayerRevive";
    public const string OnPlayerUnvanish = "OnPlayerUnvanish";
    public const string OnPlayerUnvanished = "OnPlayerUnvanished";
    public const string OnSignalBroadcast = "OnSignalBroadcast";
    public const string LimitNetworkingSignalBroadcast = "LimitNetworkingSignalBroadcast";
    public const string CanTeleportDeepSea = "CanTeleportDeepSea";
    public const string OnBoatGroupSpawned = "OnBoatGroupSpawned";
    public const string OnPlayerBoatEditStarted = "OnPlayerBoatEditStarted";
    public const string CanEditPlayerBoat = "CanEditPlayerBoat";
    public const string OnDeepSeaOpen = "OnDeepSeaOpen";
    public const string OnDeepSeaClose = "OnDeepSeaClose";
    public const string OnFogOfWarStale = "OnFogOfWarStale";
    public const string OnFogOfWarCleared = "OnFogOfWarCleared";
    public const string OnFogOfWarImageUpdate = "OnFogOfWarImageUpdate";
    public const string OnSensorDetect = "OnSensorDetect";
    public const string OnRentableShopClose = "OnRentableShopClose";
    public const string OnRentableShopClosed = "OnRentableShopClosed";
    public const string OnRentableShopOpened = "OnRentableShopOpened";
    public const string OnRentableShopBreakInComplete = "OnRentableShopBreakInComplete";
    public const string OnApartmentRoomBreakInComplete = "OnApartmentRoomBreakInComplete";
    public const string OnApartmentRoomUpgrade = "OnApartmentRoomUpgrade";
    public const string OnRentableShopOpen = "OnRentableShopOpen";
    public const string OnApartmentRoomCheckout = "OnApartmentRoomCheckout";
    public const string OnApartmentRoomCheckedout = "OnApartmentRoomCheckedout";
    public const string OnApartmentRoomPurchase = "OnApartmentRoomPurchase";
    public const string OnApartmentRoomUpgraded = "OnApartmentRoomUpgraded";
    public const string OnApartmentRoomPurchased = "OnApartmentRoomPurchased";
    public const string OnApartmentRoomBreakInCompleted = "OnApartmentRoomBreakInCompleted";
    public const string OnRentableShopBreakInCompleted = "OnRentableShopBreakInCompleted";
    public const string OnApartmentMasterKeyPurchase = "OnApartmentMasterKeyPurchase";
    public const string CanAffordApartmentMasterKey = "CanAffordApartmentMasterKey";
    public const string OnPlayerVoice = "OnPlayerVoice";
    public const string OnApartmentMasterKeyPurchased = "OnApartmentMasterKeyPurchased";
    public const string OnPowergridStageChange = "OnPowergridStageChange";
    public const string OnPowergridStageChanged = "OnPowergridStageChanged";
    public const string OnCuttingTaken = "OnCuttingTaken";
    public const string OnLivestockAnimalFamiliarityAdd = "OnLivestockAnimalFamiliarityAdd";
    public const string OnLivestockAnimalFamiliarityAdded = "OnLivestockAnimalFamiliarityAdded";
    public const string CanLivestockAnimalRefuseTarget = "CanLivestockAnimalRefuseTarget";
    public const string OnLivestockAnimalClaim = "OnLivestockAnimalClaim";
    public const string OnCowMilk = "OnCowMilk";
    public const string OnCowMilked = "OnCowMilked";
    public const string OnLivestockAnimalGrown = "OnLivestockAnimalGrown";
    public const string OnLivestockVendorOfferAccept = "OnLivestockVendorOfferAccept";
    public const string OnSheepShear = "OnSheepShear";
    public const string OnSheepSheared = "OnSheepSheared";
    public const string ModificationID = "ModificationID";
    public const string OnNpcGetBestRoamPoint = "OnNpcGetBestRoamPoint";
    public const string OnAICaresAbout = "OnAICaresAbout";
    public const string OnTurretCheckHostile = "OnTurretCheckHostile";
    public const string OnTurretShouldTarget = "OnTurretShouldTarget";
    public const string OnAIInitialize = "OnAIInitialize";
    public const string OnSendMarkersToClient = "OnSendMarkersToClient";
    public const string OnBoomboxIsStationValid = "OnBoomboxIsStationValid";
    public const string OnBoomboxPlayToggle = "OnBoomboxPlayToggle";
    public const string OnBoomboxRadioIPUpdate = "OnBoomboxRadioIPUpdate";
    public const string OnRequestFlag = "OnRequestFlag";
    public const string OnCargoShipApproachingHarbor = "OnCargoShipApproachingHarbor";
    public const string OnCargoShipArrivedAtHarbor = "OnCargoShipArrivedAtHarbor";
    public const string OnCargoShipLeavingHarbor = "OnCargoShipLeavingHarbor";
    public const string OnPvePlayerDamage = "OnPvePlayerDamage";
    public const string OnBradleyScientistInitialized = "OnBradleyScientistInitialized";
    public const string OnBradleyScientistRecalled = "OnBradleyScientistRecalled";
    public const string CanBradleyDeployScientists = "CanBradleyDeployScientists";
    public const string OnVehicleRemoveLockRequest = "OnVehicleRemoveLockRequest";
    public const string OnVehicleNewLockRequest = "OnVehicleNewLockRequest";
    public const string OnEntityFlagsChanged = "OnEntityFlagsChanged";
    public const string OnSpawnDebris = "OnSpawnDebris";
    public const string OnArcadeAddScore = "OnArcadeAddScore";
    public const string OnSetWallpaper = "OnSetWallpaper";
    public const string OnRemoveWallpaper = "OnRemoveWallpaper";
    public const string OnDigitalClockStopRinging = "OnDigitalClockStopRinging";
    public const string OnDigitalClockSetAlarms = "OnDigitalClockSetAlarms";
    public const string OnWakeFrankenstein = "OnWakeFrankenstein";
    public const string OnSleepFrankenstein = "OnSleepFrankenstein";
    public const string OnDungProduction = "OnDungProduction";
    public const string OnDungProduced = "OnDungProduced";
    public const string ItemGiveMsg = "ItemGiveMsg";
    public const string OnCatapultFire = "OnCatapultFire";
    public const string OnRidableAnimalLead = "OnRidableAnimalLead";
    public const string OnRidableAnimalTow = "OnRidableAnimalTow";
    public const string OnRidableAnimalDetach = "OnRidableAnimalDetach";
    public const string OnSaddleSwap = "OnSaddleSwap";
    public const string OnTryLootEntity = "OnTryLootEntity";
    public const string OnEntityGibsCreated = "OnEntityGibsCreated";
    public const string OnEntityCrateSpawned = "OnEntityCrateSpawned";
    public const string OnHorseDungUpdate = "OnHorseDungUpdate";
    public const string OnHorseStaminaUpdate = "OnHorseStaminaUpdate";
    public const string OnIndustrialConveyorRun = "OnIndustrialConveyorRun";
    public const string OnIndustrialConveyorFiltersSet = "OnIndustrialConveyorFiltersSet";
    public const string OnIndustrialConveyorSwitch = "OnIndustrialConveyorSwitch";
    public const string OnIndustrialCrafterOnFlagsChanged = "OnIndustrialCrafterOnFlagsChanged";
    public const string OnIndustrialCrafterIItemContainerEntity_get_inventory = "OnIndustrialCrafterIItemContainerEntity.get_inventory";
    public const string OnIndustrialCrafterIItemContainerEntity_get_Transform = "OnIndustrialCrafterIItemContainerEntity.get_Transform";
    public const string OnIndustrialCrafterIItemContainerEntity_get_DropsLoot = "OnIndustrialCrafterIItemContainerEntity.get_DropsLoot";
    public const string OnIndustrialCrafterIItemContainerEntity_get_DestroyLootPercent = "OnIndustrialCrafterIItemContainerEntity.get_DestroyLootPercent";
    public const string OnClanManagerServer_CreateClan = "OnClanManagerServer_CreateClan";
    public const string OnClanManagerServer_GetClan = "OnClanManagerServer_GetClan";
    public const string OnClanManagerServer_GetLogs = "OnClanManagerServer_GetLogs";
    public const string OnClanManagerServer_GetScoreEvents = "OnClanManagerServer_GetScoreEvents";
    public const string OnClanManagerServer_GetInvitations = "OnClanManagerServer_GetInvitations";
    public const string OnTugboatAntiHackVelocity = "OnTugboatAntiHackVelocity";
    public const string OnTugboatVehicleFixedUpdate = "OnTugboatVehicleFixedUpdate";
    public const string OnTugboatBoatDecay = "OnTugboatBoatDecay";
    public const string OnTugboatStartingFuelUnits = "OnTugboatStartingFuelUnits";
    public const string OnTugboatLightToggle = "OnTugboatLightToggle";
    public const string OnModularCarDoServerDestroy = "OnModularCarDoServerDestroy";
    public const string OnModularCarGetSteerInput = "OnModularCarGetSteerInput";
    public const string OnModularCarGetSteerSpeedMod = "OnModularCarGetSteerSpeedMod";
    public const string OnModularCarGetSteerMaxMult = "OnModularCarGetSteerMaxMult";
    public const string OnModularCarGetHandbrakeInput = "OnModularCarGetHandbrakeInput";
    public const string OnBaseSubmarineOnChildAdded = "OnBaseSubmarineOnChildAdded";
    public const string OnBaseSubmarineServerFlagsChanged = "OnBaseSubmarineServerFlagsChanged";
    public const string OnBaseSubmarineDoServerDestroy = "OnBaseSubmarineDoServerDestroy";
    public const string OnBaseSubmarineOnCollisionEnter = "OnBaseSubmarineOnCollisionEnter";
    public const string OnBaseSubmarineAntiHackVelocity = "OnBaseSubmarineAntiHackVelocity";
    public const string OnTrainEngineOnAttacked = "OnTrainEngineOnAttacked";
    public const string OnTrainEngineOnChildAdded = "OnTrainEngineOnChildAdded";
    public const string OnTrainEngineVehicleFixedUpdate = "OnTrainEngineVehicleFixedUpdate";
    public const string OnTrainEngineGetFuelSystem = "OnTrainEngineGetFuelSystem";
    public const string OnTrainEngineLightToggle = "OnTrainEngineLightToggle";
    public const string OnScrapTransportHelicopterOnHealthChanged = "OnScrapTransportHelicopterOnHealthChanged";
    public const string OnScrapTransportHelicopterDelayedNetworking = "OnScrapTransportHelicopterDelayedNetworking";
    public const string OnScrapTransportHelicopterOnFlagsChanged = "OnScrapTransportHelicopterOnFlagsChanged";
    public const string OnScrapTransportHelicopterGetDamageMultiplier = "OnScrapTransportHelicopterGetDamageMultiplier";
    public const string OnScrapTransportHelicopterOnHurtTriggerOccupant = "OnScrapTransportHelicopterOnHurtTriggerOccupant";
    public const string OnHotAirBalloonInitShared = "OnHotAirBalloonInitShared";
    public const string OnHotAirBalloonCanModifyEquipment = "OnHotAirBalloonCanModifyEquipment";
    public const string OnHotAirBalloonDelayNextUpgrade = "OnHotAirBalloonDelayNextUpgrade";
    public const string OnHotAirBalloonGetEquipmentCount = "OnHotAirBalloonGetEquipmentCount";
    public const string OnHotAirBalloonRemoveItemsOfType = "OnHotAirBalloonRemoveItemsOfType";
    public const string OnMotorRowboatInitShared = "OnMotorRowboatInitShared";
    public const string OnMotorRowboatOnChildAdded = "OnMotorRowboatOnChildAdded";
    public const string OnMotorRowboatDoServerDestroy = "OnMotorRowboatDoServerDestroy";
    public const string OnMotorRowboatGetFuelSystem = "OnMotorRowboatGetFuelSystem";
    public const string OnMotorRowboatStartingFuelUnits = "OnMotorRowboatStartingFuelUnits";
    public const string OnRHIBServer_Release = "OnRHIBServer_Release";
    public const string OnRHIBVehicleFixedUpdate = "OnRHIBVehicleFixedUpdate";
    public const string OnRHIBEngineOn = "OnRHIBEngineOn";
    public const string OnRHIBLightToggle = "OnRHIBLightToggle";
    public const string OnRHIBDriverInput = "OnRHIBDriverInput";
    public const string OnRidableHorseApplyBreed = "OnRidableHorseApplyBreed";
    public const string OnRidableHorseApplyBreedInternal = "OnRidableHorseApplyBreedInternal";
    public const string OnRidableHorseGetBreed = "OnRidableHorseGetBreed";
    public const string OnRidableHorseSetBreed = "OnRidableHorseSetBreed";
    public const string OnRidableHorseItemIsSaddle = "OnRidableHorseItemIsSaddle";
    public const string OnMixingTableCanAcceptItem = "OnMixingTableCanAcceptItem";
    public const string OnMixingTableOnInventoryDirty = "OnMixingTableOnInventoryDirty";
    public const string OnMixingTableSV_FillInventoryForRecipe = "OnMixingTableSV_FillInventoryForRecipe";
    public const string OnMixingTableTryFillInventoryForRecipe = "OnMixingTableTryFillInventoryForRecipe";
    public const string OnMixingTableReturnInventory = "OnMixingTableReturnInventory";
    public const string OnBoomBoxClearRadioByUser = "OnBoomBoxClearRadioByUser";
    public const string OnBoomBoxLoadStations = "OnBoomBoxLoadStations";
    public const string OnBoomBoxGetStationData = "OnBoomBoxGetStationData";
    public const string OnBoomBoxParseServerUrlList = "OnBoomBoxParseServerUrlList";
    public const string OnBoomBoxClearRadioByUserId = "OnBoomBoxClearRadioByUserId";
    public const string OnTelephoneDoServerDestroy = "OnTelephoneDoServerDestroy";
    public const string OnTelephoneClearCurrentUser = "OnTelephoneClearCurrentUser";
    public const string OnTelephoneSetCurrentUser = "OnTelephoneSetCurrentUser";
    public const string OnTelephoneInitiateCall = "OnTelephoneInitiateCall";
    public const string OnTelephoneAnswerPhone = "OnTelephoneAnswerPhone";
    public const string OnElevatorConsumptionAmount = "OnElevatorConsumptionAmount";
    public const string OnElevatorOnDeployed = "OnElevatorOnDeployed";
    public const string OnElevatorCallElevator = "OnElevatorCallElevator";
    public const string OnElevatorServer_RaiseLowerElevator = "OnElevatorServer_RaiseLowerElevator";
    public const string OnElevatorOpenLiftDoors = "OnElevatorOpenLiftDoors";
    public const string OnNeonSignConsumptionAmount = "OnNeonSignConsumptionAmount";
    public const string OnNeonSignUpdateHasPower = "OnNeonSignUpdateHasPower";
    public const string OnNeonSignUpdateFromInput = "OnNeonSignUpdateFromInput";
    public const string OnNeonSignDesiredPower = "OnNeonSignDesiredPower";
    public const string OnNeonSignSwitchToFrame = "OnNeonSignSwitchToFrame";
    public const string OnElectricSwitchWantsPower = "OnElectricSwitchWantsPower";
    public const string OnElectricSwitchConsumptionAmount = "OnElectricSwitchConsumptionAmount";
    public const string OnElectricSwitchResetIOState = "OnElectricSwitchResetIOState";
    public const string OnElectricSwitchGetPassthroughAmount = "OnElectricSwitchGetPassthroughAmount";
    public const string OnElectricSwitchCalculateCurrentEnergy = "OnElectricSwitchCalculateCurrentEnergy";
    public const string OnRFBroadcasterCanChangeFrequency = "OnRFBroadcasterCanChangeFrequency";
    public const string OnRFBroadcasterGetFrequency = "OnRFBroadcasterGetFrequency";
    public const string OnRFBroadcasterGetPosition = "OnRFBroadcasterGetPosition";
    public const string OnRFBroadcasterGetMaxRange = "OnRFBroadcasterGetMaxRange";
    public const string OnRFBroadcasterRFSignalUpdate = "OnRFBroadcasterRFSignalUpdate";
    public const string OnRFReceiverCanChangeFrequency = "OnRFReceiverCanChangeFrequency";
    public const string OnRFReceiverGetFrequency = "OnRFReceiverGetFrequency";
    public const string OnRFReceiverGetPosition = "OnRFReceiverGetPosition";
    public const string OnRFReceiverGetMaxRange = "OnRFReceiverGetMaxRange";
    public const string OnRFReceiverRFSignalUpdate = "OnRFReceiverRFSignalUpdate";
    public const string OnRecyclerIPowergridEntity_Server_ShouldConnectToPowergrid = "OnRecyclerIPowergridEntity.Server_ShouldConnectToPowergrid";
    public const string OnRecyclerIPowergridEntity_Server_OnPowergridStageChanged = "OnRecyclerIPowergridEntity.Server_OnPowergridStageChanged";
    public const string OnRecyclerServer_RefreshPowergridState = "OnRecyclerServer_RefreshPowergridState";
    public const string OnRecyclerOnItemAddedRemoved = "OnRecyclerOnItemAddedRemoved";
    public const string OnRecyclerRecyclerItemFilter = "OnRecyclerRecyclerItemFilter";
    public const string OnExcavatorArmIsPowered = "OnExcavatorArmIsPowered";
    public const string OnExcavatorArmIsMining = "OnExcavatorArmIsMining";
    public const string OnExcavatorArmGetNetworkTime = "OnExcavatorArmGetNetworkTime";
    public const string OnExcavatorArmFixedUpdate = "OnExcavatorArmFixedUpdate";
    public const string OnExcavatorArmOnEntityMessage = "OnExcavatorArmOnEntityMessage";
    public const string OnGrowableEntityQueueForQualityUpdate = "OnGrowableEntityQueueForQualityUpdate";
    public const string OnGrowableEntitySetGodQuality = "OnGrowableEntitySetGodQuality";
    public const string OnGrowableEntityCalculateQualities = "OnGrowableEntityCalculateQualities";
    public const string OnGrowableEntityCalculateQualities_Water = "OnGrowableEntityCalculateQualities_Water";
    public const string OnGrowableEntityCalculateLightQuality = "OnGrowableEntityCalculateLightQuality";
    public const string OnPlanterBoxOnParentChanging = "OnPlanterBoxOnParentChanging";
    public const string OnPlanterBoxOnDeployed = "OnPlanterBoxOnDeployed";
    public const string OnPlanterBoxDoServerDestroy = "OnPlanterBoxDoServerDestroy";
    public const string OnPlanterBoxSetupTimeCaches = "OnPlanterBoxSetupTimeCaches";
    public const string OnPlanterBoxOnItemAddedOrRemoved = "OnPlanterBoxOnItemAddedOrRemoved";
    public const string OnWaterPurifierIsBoiling = "OnWaterPurifierIsBoiling";
    public const string OnWaterPurifierIChildIOEntityProvider_get_ChildIOEntityPrefab = "OnWaterPurifierIChildIOEntityProvider.get_ChildIOEntityPrefab";
    public const string OnWaterPurifierIChildIOEntityProvider_get_ChildIOEntityAnchor = "OnWaterPurifierIChildIOEntityProvider.get_ChildIOEntityAnchor";
    public const string OnWaterPurifierDoServerDestroy = "OnWaterPurifierDoServerDestroy";
    public const string OnWaterPurifierSpawnStorageEnt = "OnWaterPurifierSpawnStorageEnt";
    public const string OnSprinklerConsumptionAmount = "OnSprinklerConsumptionAmount";
    public const string OnSprinklerDesiredPower = "OnSprinklerDesiredPower";
    public const string OnSprinklerUpdateHasPower = "OnSprinklerUpdateHasPower";
    public const string OnSprinklerIOStateChanged = "OnSprinklerIOStateChanged";
    public const string OnSprinklerCalculateCurrentEnergy = "OnSprinklerCalculateCurrentEnergy";
    public const string OnAutoTurretPeacekeeperMode = "OnAutoTurretPeacekeeperMode";
    public const string OnAutoTurretShouldApplyInterference = "OnAutoTurretShouldApplyInterference";
    public const string OnAutoTurretServerInit_Interference = "OnAutoTurretServerInit_Interference";
    public const string OnAutoTurretServerDestroy_Interference = "OnAutoTurretServerDestroy_Interference";
    public const string OnAutoTurretPostServerLoad_Interference = "OnAutoTurretPostServerLoad_Interference";
    public const string OnSamSiteIsPowered = "OnSamSiteIsPowered";
    public const string OnSamSiteConsumptionAmount = "OnSamSiteConsumptionAmount";
    public const string OnSamSiteIsInDefenderMode = "OnSamSiteIsInDefenderMode";
    public const string OnSamSiteSetTarget = "OnSamSiteSetTarget";
    public const string OnSamSiteMarkIODirty = "OnSamSiteMarkIODirty";
    public const string OnBradleyAPCCheckForSplineStart = "OnBradleyAPCCheckForSplineStart";
    public const string OnBradleyAPCShouldJoinSpline = "OnBradleyAPCShouldJoinSpline";
    public const string OnBradleyAPCOnSplinePathTrigger = "OnBradleyAPCOnSplinePathTrigger";
    public const string OnBradleyAPCOnBasePathTrigger = "OnBradleyAPCOnBasePathTrigger";
    public const string OnBradleyAPCIsOnSpline = "OnBradleyAPCIsOnSpline";
    public const string OnPatrolHelicopterInitalizeWeakspots = "OnPatrolHelicopterInitalizeWeakspots";
    public const string OnPatrolHelicopterOnAttacked = "OnPatrolHelicopterOnAttacked";
    public const string OnPatrolHelicopterAntiHackVelocity = "OnPatrolHelicopterAntiHackVelocity";
    public const string OnPatrolHelicopterInitShared = "OnPatrolHelicopterInitShared";
    public const string OnPatrolHelicopterRadarLock = "OnPatrolHelicopterRadarLock";
    public const string OnCargoShipegress = "OnCargoShipegress";
    public const string OnCargoShipGetCargoApproachPath = "OnCargoShipGetCargoApproachPath";
    public const string OnCargoShipGetNetworkTime = "OnCargoShipGetNetworkTime";
    public const string OnCargoShipdebug_info = "OnCargoShipdebug_info";
    public const string OnCargoShipdebug_cargo_status = "OnCargoShipdebug_cargo_status";
    public const string OnHackableLockedCrateIsBeingHacked = "OnHackableLockedCrateIsBeingHacked";
    public const string OnHackableLockedCrateIsFullyHacked = "OnHackableLockedCrateIsFullyHacked";
    public const string OnHackableLockedCrateHasBeenLooted = "OnHackableLockedCrateHasBeenLooted";
    public const string OnHackableLockedCrateCreateMapMarker = "OnHackableLockedCrateCreateMapMarker";
    public const string OnHackableLockedCrateRefreshDecay = "OnHackableLockedCrateRefreshDecay";
    public const string OnVendingMachineClearAllVendingHistory = "OnVendingMachineClearAllVendingHistory";
    public const string OnVendingMachineClearAllVendingCustomerHistory = "OnVendingMachineClearAllVendingCustomerHistory";
    public const string OnVendingMachineSV_RequestLongTermData = "OnVendingMachineSV_RequestLongTermData";
    public const string OnVendingMachineSV_RequestPurchaseData = "OnVendingMachineSV_RequestPurchaseData";
    public const string OnVendingMachineAddPurchaseHistory = "OnVendingMachineAddPurchaseHistory";
    public const string OnWorkbenchIsUpgradeSlot = "OnWorkbenchIsUpgradeSlot";
    public const string OnWorkbenchRefreshPreventBuildingZones = "OnWorkbenchRefreshPreventBuildingZones";
    public const string OnWorkbenchGetTechTreeCostMultiplier = "OnWorkbenchGetTechTreeCostMultiplier";
    public const string OnWorkbenchIsUpgradeBlockedByClearanceZone = "OnWorkbenchIsUpgradeBlockedByClearanceZone";
    public const string OnWorkbenchIsUpgradeBlockedByClearanceZoneInternal = "OnWorkbenchIsUpgradeBlockedByClearanceZoneInternal";
    public const string OnResearchTableGetIdealSlot = "OnResearchTableGetIdealSlot";
    public const string OnResearchTableIsResearching = "OnResearchTableIsResearching";
    public const string OnResearchTableRarityMultiplier = "OnResearchTableRarityMultiplier";
    public const string OnResearchTableGetBlueprintStacksize = "OnResearchTableGetBlueprintStacksize";
    public const string OnResearchTableIsItemResearchable = "OnResearchTableIsItemResearchable";
    public const string OnZiplineMountableProcessBezierMovement = "OnZiplineMountableProcessBezierMovement";
    public const string OnZiplineMountableGetLineEndPoint = "OnZiplineMountableGetLineEndPoint";
    public const string OnZiplineMountableGetNextLinePoint = "OnZiplineMountableGetNextLinePoint";
    public const string OnZiplineMountableAntiHackVelocity = "OnZiplineMountableAntiHackVelocity";
    public const string OnZiplineMountableSetDestination = "OnZiplineMountableSetDestination";

    public static readonly IReadOnlyList<string> All = new[]
    {
        "OnProfilerSpike",
        "OnCircuitBreakerTripped",
        "OnSecurityWarning",
        "OnStartup",
        "OnTick",
        "OnShutdown",
        "InitLogging",
        "OnPlayerDisconnected",
        "OnItemRemovedFromContainer",
        "OnItemAddedToContainer",
        "OnEntitySpawned",
        "CanUseLockedEntity",
        "OnItemCraft",
        "OnLootEntity",
        "OnLootItem",
        "OnEntityEnter",
        "OnEntityLeave",
        "OnItemDeployed",
        "IOnBaseCombatEntityHurt",
        "OnDispenserGather",
        "OnPlayerAttack",
        "OnRunPlayerMetabolism",
        "IOnUserApprove",
        "OnWallpaperSet",
        "OnWallpaperRemove",
        "OnStructureUpgrade",
        "OnStructureDemolish",
        "OnStructureRotate",
        "OnFuelConsume",
        "CanUpdateSign",
        "OnSignLocked",
        "OnSignUpdated",
        "IOnLoseCondition",
        "OnPlayerSleepEnd",
        "OnEntityGroundMissing",
        "OnDoorOpened",
        "OnDoorClosed",
        "OnPlayerTick",
        "IOnBasePlayerAttacked",
        "IOnBasePlayerHurt",
        "OnExplosiveThrown",
        "OnMeleeThrown",
        "OnItemCraftFinished",
        "OnHealingItemUse",
        "CanResearchItem",
        "OnItemResearch",
        "OnItemResearched",
        "CanLootPlayer",
        "CanBeWounded",
        "OnRocketLaunched",
        "OnWeaponFired",
        "OnItemUse",
        "OnHammerHit",
        "OnSurveyGather",
        "OnAirdrop",
        "OnStructureRepair",
        "OnItemRepair",
        "OnTrapSnapped",
        "OnTrapDisarm",
        "OnTrapArm",
        "OnMapImageUpdated",
        "OnItemCraftCancelled",
        "OnResourceDepositCreated",
        "OnItemUpgrade",
        "OnCupboardDeauthorize",
        "CanNetworkTo",
        "OnTurretTarget",
        "CanBeTargeted",
        "OnHelicopterTarget",
        "CanBuild",
        "CanEquipItem",
        "CanWearItem",
        "CanAcceptItem",
        "OnPlayerLootEnd",
        "OnItemSplit",
        "OnCupboardClearList",
        "OnLootEntityEnd",
        "CanCreateWorldProjectile",
        "OnItemPickup",
        "CanBypassQueue",
        "OnEntityKill",
        "OnPlayerRespawned",
        "OnMessagePlayer",
        "OnServerMessage",
        "OnPlayerActionBroadcast",
        "OnRconConnection",
        "OnClientAuth",
        "OnNewSave",
        "IOnServerShutdown",
        "OnSaveLoad",
        "OnPlayerSpectate",
        "OnPlayerSpectateEnd",
        "OnPlayerHealthChange",
        "OnTurretStartup",
        "OnTurretShutdown",
        "OnTurretToggle",
        "OnPlayerSleep",
        "OnPlayerDeath",
        "OnOvenToggle",
        "OnTrapTrigger",
        "OnTerrainInitialized",
        "OnFindBurnable",
        "CanStackItem",
        "OnExplosiveDropped",
        "OnBuyVendingItem",
        "CanUseVending",
        "CanAdministerVending",
        "OnRefreshVendingStock",
        "OnToggleVendingBroadcast",
        "OnDeleteVendingOffer",
        "OnOpenVendingAdmin",
        "OnVendingShopOpen",
        "OnRotateVendingMachine",
        "CanPickupEntity",
        "OnServerUserSet",
        "OnServerSave",
        "OnItemAction",
        "CanAssignBed",
        "OnCodeEntered",
        "CanUnlock",
        "CanLock",
        "CanChangeCode",
        "OnRecyclerToggle",
        "CanRecycle",
        "OnItemRecycle",
        "OnTurretDeauthorize",
        "CanSetBedPublic",
        "CanCraft",
        "CanHelicopterStrafeTarget",
        "OnItemDropped",
        "CanMoveItem",
        "CanHideStash",
        "CanCombineDroppedItem",
        "OnContainerDropItems",
        "CanNpcEat",
        "OnMeleeAttack",
        "OnPlayerViolation",
        "CanChangeGrade",
        "CanAffordUpgrade",
        "CanDemolish",
        "CanUseMailbox",
        "OnSpinWheel",
        "IOnRconInitialize",
        "OnMaxStackable",
        "OnWeaponReload",
        "OnPlayerRespawn",
        "CanPickupLock",
        "OnDispenserBonus",
        "CanVendingAcceptItem",
        "OnLiftUse",
        "OnServerUserRemove",
        "OnPlayerKicked",
        "CanBradleyApcTarget",
        "OnBradleyApcInitialize",
        "OnBradleyApcHunt",
        "OnBradleyApcPatrol",
        "OnShopCompleteTrade",
        "CanHelicopterUseNapalm",
        "CanHelicopterStrafe",
        "CanHelicopterTarget",
        "CanDismountEntity",
        "OnEntityDismounted",
        "CanMountEntity",
        "OnEntityMounted",
        "OnResearchCostDetermine",
        "OnLootSpawn",
        "CanDropActiveItem",
        "OnPlayerActiveShieldDrop",
        "OnTurretClearList",
        "OnTurretModeToggle",
        "OnWorldProjectileCreate",
        "OnActiveItemChange",
        "OnAmmoSwitch",
        "CanLootEntity",
        "OnEntityBuilt",
        "OnDoorKnocked",
        "OnPlayerInput",
        "CanHackCrate",
        "OnCrateHack",
        "OnCrateHackEnd",
        "OnCrateLanded",
        "OnCrateDropped",
        "CanHelicopterDropCrate",
        "OnHelicopterDropCrate",
        "OnHelicopterAttack",
        "OnEntityDestroy",
        "OnHelicopterOutOfCrates",
        "OnHelicopterDropDoorOpen",
        "CanRenameBed",
        "OnAddVendingOffer",
        "OnLootPlayer",
        "OnFlameThrowerBurn",
        "OnFireBallDamage",
        "OnFireBallSpread",
        "OnPlayerMetabolize",
        "OnEntityMarkHostile",
        "OnArcadeScoreAdded",
        "CanEntityBeHostile",
        "OnItemRemove",
        "ICanPickupEntity",
        "OnTeamCreate",
        "OnTeamRejectInvite",
        "OnTeamLeave",
        "OnTeamKick",
        "OnTeamAcceptInvite",
        "OnTeamDisband",
        "OnTeamCreated",
        "OnTeamDisbanded",
        "OnPlayerLand",
        "OnPlayerLanded",
        "CanDeployItem",
        "CanSamSiteShoot",
        "OnWorldPrefabSpawned",
        "OnBoatPathGenerate",
        "OnCollectiblePickup",
        "OnProjectileRicochet",
        "CanAffordToPlace",
        "CanSpectateTarget",
        "OnSwitchToggle",
        "OnShopAcceptClick",
        "OnShopCancelClick",
        "OnGiveSoldItem",
        "CanTakeCutting",
        "OnCuttingTake",
        "OnSendCommand",
        "OnBroadcastCommand",
        "OnVendingShopRename",
        "OnNpcGiveSoldItem",
        "OnExcavatorGather",
        "OnEntityTakeDamage",
        "OnSupplyDropLanded",
        "OnHelicopterStrafeEnter",
        "OnPlayerSetInfo",
        "OnTakeCurrencyItem",
        "OnEntityStabilityCheck",
        "OnPayForUpgrade",
        "OnPayForPlacement",
        "OnEntityDeath",
        "OnTeamUpdate",
        "OnTeamUpdated",
        "OnExplosiveFuseSet",
        "OnExplosiveDud",
        "OnPlayerAssist",
        "OnPlayerKeepAlive",
        "OnExcavatorMiningToggled",
        "OnExcavatorResourceSet",
        "OnDieselEngineToggled",
        "OnDieselEngineToggle",
        "OnActiveItemChanged",
        "OnAmmoUnload",
        "OnOutputUpdate",
        "OnInputUpdate",
        "OnCardSwipe",
        "OnDigitalClockRing",
        "OnDigitalClockRingStop",
        "OnDigitalClockAlarmsSet",
        "OnButtonPress",
        "OnMapMarkersClear",
        "OnMapMarkersCleared",
        "OnWireConnect",
        "OnWireClear",
        "CanUseWires",
        "OnHorseLead",
        "OnPhoneNameUpdate",
        "OnBuildingPrivilege",
        "OnHelicopterRetire",
        "OnCupboardProtectionCalculated",
        "OnCargoShipEgress",
        "OnCargoShipSpawnCrate",
        "OnNpcRadioChatter",
        "OnNpcAlert",
        "OnNpcEquipWeapon",
        "OnNpcDuck",
        "OnPlayerWantsDismount",
        "OnPlayerWantsMount",
        "OnPlayerStudyBlueprint",
        "IOnPlayerConnected",
        "OnBuildingSplit",
        "OnMapMarkerRemove",
        "OnGrowableGathered",
        "OnQuarryConsumeFuel",
        "OnEntityActiveCheck",
        "OnEntityFromOwnerCheck",
        "OnSamSiteTarget",
        "OnEntityVisibilityCheck",
        "OnEntityDistanceCheck",
        "OnGrowableGather",
        "OnQuarryGather",
        "OnItemSkinChange",
        "NoLimboGroupForPlayers",
        "OnMapMarkerAdd",
        "OnMapMarkerAdded",
        "OnClothingItemChanged",
        "OnHorseHitch",
        "OnHorseUnhitch",
        "FixItemKeyId",
        "OnVehiclePush",
        "OnEngineReverse",
        "CanRotateSail",
        "CanRaiseSail",
        "CanLowerSail",
        "OnBoatGroupSpawn",
        "OnDeepSeaTeleport",
        "OnMountedWeaponReload",
        "CanLightCannonFuse",
        "OnEngineStart",
        "OnEngineStop",
        "OnPlayerBoatCollide",
        "OnDeepSeaClosed",
        "OnDeepSeaOpened",
        "CanRagdollDismount",
        "OnCatapultFireForce",
        "OnStashHidden",
        "OnMixingTableToggle",
        "OnBookmarkControl",
        "OnBookmarkAdd",
        "OnBookmarksSendControl",
        "OnBookmarkControlEnd",
        "OnSolarPanelSunUpdate",
        "OnServerInitialize",
        "OnDefaultItemsReceive",
        "OnDefaultItemsReceived",
        "IOnPlayerBanned",
        "OnPlayerSpawn",
        "OnBonusItemDrop",
        "OnPlayerCorpseSpawn",
        "OnPlayerCorpseSpawned",
        "OnItemRefill",
        "OnRfListenerAdd",
        "OnRfListenerRemove",
        "OnRfBroadcasterAdd",
        "OnRfBroadcasterRemove",
        "OnRfBroadcasterAdded",
        "OnRfListenerRemoved",
        "OnRfListenerAdded",
        "OnRfBroadcasterRemoved",
        "OnRfFrequencyChange",
        "OnRfFrequencyChanged",
        "OnBonusItemDropped",
        "OnRemoveDying",
        "OnSleepingBagDestroy",
        "OnSleepingBagDestroyed",
        "OnConstructionPlace",
        "OnAnalysisComplete",
        "OnBookmarkInput",
        "IOnServerInitialized",
        "OnEntityControl",
        "OnItemLock",
        "OnItemUnlock",
        "OnTurretRotate",
        "OnCounterTargetChange",
        "OnCounterModeToggle",
        "OnSwitchToggled",
        "OnEngineStatsRefresh",
        "OnEngineStatsRefreshed",
        "OnVehicleModulesAssign",
        "OnVehicleModulesAssigned",
        "OnVehicleModuleSelect",
        "OnVehicleModuleSelected",
        "OnVehicleModuleSelectedFix",
        "OnVehicleModuleDeselected",
        "OnNpcConversationRespond",
        "OnNpcConversationResponded",
        "OnVehicleLockableCheck",
        "OnElevatorCall",
        "OnElevatorMove",
        "OnHotAirBalloonToggle",
        "OnHotAirBalloonToggled",
        "OnEngineLoadoutRefresh",
        "OnReactiveTargetReset",
        "OnVehicleModuleMove",
        "CanSwapToSeat",
        "OnRidableAnimalClaim",
        "OnRidableAnimalClaimed",
        "OnPhoneNameUpdated",
        "IOnEntitySaved",
        "OnEntitySnapshot",
        "OnNetworkGroupEntered",
        "OnNetworkGroupLeft",
        "OnDemoRecordingStart",
        "OnDemoRecordingStarted",
        "OnDemoRecordingStop",
        "OnDemoRecordingStopped",
        "OnOvenCook",
        "OnOvenCooked",
        "OnFuelConsumed",
        "OnFuelAmountCheck",
        "OnFuelItemCheck",
        "OnFuelCheck",
        "CanCheckFuel",
        "CanUseFuel",
        "OnIORefCleared",
        "OnTechTreeNodeUnlock",
        "OnTechTreeNodeUnlocked",
        "OnPhoneAnswer",
        "OnPhoneCallStart",
        "OnPhoneCallStarted",
        "CanReceiveCall",
        "OnPhoneDial",
        "OnPhoneDialFail",
        "OnPhoneDialTimeout",
        "OnPhoneDialFailed",
        "OnPhoneDialTimedOut",
        "OnPhoneAnswered",
        "OnInventoryNetworkUpdate",
        "OnEntityFlagsNetworkUpdate",
        "OnLootNetworkUpdate",
        "OnVendingTransaction",
        "OnFindSpawnPoint",
        "OnBookmarkControlStarted",
        "OnBookmarkControlEnded",
        "OnPlayerAddModifiers",
        "OnCargoPlaneSignaled",
        "OnSupplyDropDropped",
        "OnItemSubmit",
        "OnItemStacked",
        "OnThreatLevelUpdate",
        "OnWaterPurify",
        "OnWaterPurified",
        "CanUseGesture",
        "OnClientDisconnect",
        "OnIngredientsCollect",
        "OnRespawnInformationGiven",
        "OnCentralizedBanCheck",
        "OnClientCommand",
        "OnSleepingBagValidCheck",
        "OnCupboardAuthorize",
        "OnNpcTarget",
        "ContinueTargetScan",
        "OnWaterCollect",
        "OnLiquidVesselFill",
        "OnCCTVDirectionChange",
        "CanSetRelationship",
        "OnPlayerRecover",
        "OnPlayerWound",
        "OnPlayerRecovered",
        "OnPlayerDismountFailed",
        "CanAccessVendingMachine",
        "ConsumptionAmountField",
        "OnDecayHeal",
        "OnDecayDamage",
        "OnWindmillUpdate",
        "OnWindmillUpdated",
        "CanMannequinChangePose",
        "CanMannequinSwap",
        "CanElevatorLiftMove",
        "OnGrowableStateChange",
        "CanBeRecycled",
        "OnBigWheelLoss",
        "OnBigWheelWin",
        "OnEntityPickedUp",
        "OnServerRestartInterrupt",
        "OnServerRestart",
        "CanUseHelicopter",
        "AllowNpcNonAdminHeliUse",
        "OnWildlifeTrap",
        "OnFishingStopped",
        "CanCastFishingRod",
        "CanCatchFish",
        "OnFishingRodCast",
        "OnTurretAuthorize",
        "OnFishCatch",
        "OnFishCaught",
        "OnPlayerDrink",
        "CanPurchaseItem",
        "OnTurretAssign",
        "OnTurretAssigned",
        "OnMissionFailed",
        "OnMissionSucceeded",
        "OnMissionStart",
        "CanAssignMission",
        "OnMissionAssigned",
        "OnMissionStarted",
        "OnFlameExplosion",
        "OnEyePosValidate",
        "OnImpactEffectCreate",
        "OnSamSiteTargetScan",
        "OnItemUnwrap",
        "OnSendModelState",
        "OnEngineStarted",
        "OnEngineStopped",
        "OnXmasLootDistribute",
        "OnXmasStockingFill",
        "OnXmasGiftsDistribute",
        "OnBradleyApcThink",
        "OnTerrainCreate",
        "OnPlayerColliderEnable",
        "OnPlayerSleepEnded",
        "OnExcavatorSuppliesRequest",
        "OnExcavatorSuppliesRequested",
        "OnClientProjectileEffectCreate",
        "CanDesignFirework",
        "OnFireworkStarted",
        "OnFireworkExhausted",
        "OnFireworkDamage",
        "OnFireworkDesignChange",
        "OnFireworkDesignChanged",
        "OnServerInformationUpdated",
        "OnMlrsFire",
        "OnMlrsFired",
        "OnMlrsRocketFired",
        "OnMlrsFiringEnded",
        "OnMlrsTarget",
        "OnMlrsTargetSet",
        "OnEntityReskin",
        "OnEntityReskinned",
        "OnConnectionDequeue",
        "OnConnectionQueue",
        "OnQueueUpdate",
        "OnQueueCycle",
        "OnSprinklerSplashed",
        "CanWaterBallSplash",
        "CanBeSplashed",
        "CanStartTattooSession",
        "OnTattooApplied",
        "CanFireLiquidWeapon",
        "OnLiquidWeaponFired",
        "OnLiquidWeaponFiringStopped",
        "OnPhotoCapture",
        "OnPhotoCaptured",
        "OnNpcTargetSense",
        "OnTreeMarkerHit",
        "OnEngineStartFinished",
        "OnNetworkSubscriptionsGather",
        "OnVendingShopOpened",
        "OnAdventGiftAward",
        "OnAdventGiftAwarded",
        "CanBeAwardedAdventGift",
        "OnItemPainted",
        "OnItemRecycleAmount",
        "OnTrainCarUncouple",
        "CanTrainCarCouple",
        "OnSamSiteModeToggle",
        "OnSprayCreate",
        "OnLockerSwap",
        "OnWeaponModChange",
        "OnSprayRemove",
        "SplashThresholdField",
        "OnInventoryItemsCount",
        "OnInventoryItemsTake",
        "OnInventoryItemsFind",
        "OnInventoryAmmoFind",
        "OnBackpackDrop",
        "OnDroppedItemCombined",
        "OnRandomItemAward",
        "OnRemoteIdentifierUpdate",
        "OnOvenStart",
        "OnOvenStarted",
        "OnPlayerBanned",
        "OnOvenTemperature",
        "OnBuildingMerge",
        "OnPortalUse",
        "OnPortalUsed",
        "OnItemDespawn",
        "OnVehicleLockRequest",
        "OnConveyorFiltersChange",
        "OnVehicleHornPressed",
        "CanExplosiveStick",
        "OnInventoryAmmoItemFind",
        "OnStashOcclude",
        "OnBedMade",
        "IOnPlayerChat",
        "OnCodeChanged",
        "OnMagazineReload",
        "OnRackedWeaponMount",
        "OnRackedWeaponMounted",
        "OnRackedWeaponSwap",
        "OnRackedWeaponSwapped",
        "OnRackedWeaponTake",
        "OnRackedWeaponTaken",
        "OnRackedWeaponUnload",
        "OnRackedWeaponUnloaded",
        "OnRackedWeaponLoad",
        "OnRackedWeaponLoaded",
        "OnEntityLoaded",
        "OnTimedExplosiveExplode",
        "CanFastTrackCraftTask",
        "CanBeHomingTargeted",
        "OnInterferenceUpdate",
        "OnEventCollectablePickup",
        "OnHuntEventStart",
        "OnHuntEventEnd",
        "OnPatrolHelicopterTakeDamage",
        "CanLockerAcceptItem",
        "OnCoalingTowerStart",
        "OnCoalingTowerGather",
        "OnPatrolHelicopterKill",
        "OnPlayerDig",
        "OnPlayerDigComplete",
        "OnPoweredLightsPointAdd",
        "OnSignContentCopied",
        "OnNearbyTurretsScan",
        "OnQuarryToggle",
        "OnQuarryToggled",
        "OnNpcConversationEnded",
        "OnNpcConversationStart",
        "OnDispenserGathered",
        "OnCollectiblePickedup",
        "OnDispenserBonusReceived",
        "OnItemFilter",
        "OnPlanterBoxFertilize",
        "OnPlayerMarkersSend",
        "OnPlayerPingsSend",
        "OnBoomboxStationValidate",
        "OnBoomboxToggle",
        "OnBoomboxStationUpdate",
        "OnBoomboxStationUpdated",
        "OnAIBrainStateSwitch",
        "OnAIBrainStateSwitched",
        "OnCrateLaptopAttack",
        "CanSeeStash",
        "OnStashExposed",
        "OnMetalDetectorFlagRequest",
        "OnCargoShipHarborApproach",
        "OnCargoShipHarborArrived",
        "OnCargoShipHarborLeave",
        "OnNoGoZoneAdded",
        "CanUseHBHFSensor",
        "OnElevatorButtonPress",
        "OnEventTrigger",
        "OnPlayerPveDamage",
        "IOnCupboardAuthorize",
        "OnStructureUpgraded",
        "CanDeployScientists",
        "OnScientistInitialized",
        "OnScientistRecalled",
        "OnLockRemove",
        "OnCodeChange",
        "CanDestroyLock",
        "OnDebrisSpawn",
        "OnCorpsePopulate",
        "OnInventoryItemFind",
        "OnPlayerHandcuff",
        "OnPlayerHandcuffed",
        "IOnNpcTarget",
        "OnPlayerVanish",
        "OnPlayerVanished",
        "OnPlayerDropActiveItem",
        "OnFrankensteinPetWake",
        "OnFrankensteinPetSleep",
        "OnFreeableContainerRelease",
        "OnFreeableContainerReleased",
        "OnFreeableContainerReleaseStarted",
        "OnSiegeWeaponFire",
        "OnAnimalDungProduce",
        "OnAnimalDungProduced",
        "OnActiveTelephoneUpdated",
        "OnSiegeWeaponDoorOpen",
        "OnSiegeWeaponDoorClose",
        "OnSiegeWeaponPull",
        "OnGibsSpawned",
        "OnCrateSpawned",
        "OnFeedbackReported",
        "OnPlayerReported",
        "OnTeamMemberPromote",
        "OnSteamInventoryUpdated",
        "OnTeamMemberInvite",
        "OnBookmarkDelete",
        "OnMixingTableFinished",
        "OnCuiDraggableDrag",
        "OnCuiDraggableDrop",
        "OnTurretIdentifierSet",
        "OnPlayerRevive",
        "OnPlayerUnvanish",
        "OnPlayerUnvanished",
        "OnSignalBroadcast",
        "LimitNetworkingSignalBroadcast",
        "CanTeleportDeepSea",
        "OnBoatGroupSpawned",
        "OnPlayerBoatEditStarted",
        "CanEditPlayerBoat",
        "OnDeepSeaOpen",
        "OnDeepSeaClose",
        "OnFogOfWarStale",
        "OnFogOfWarCleared",
        "OnFogOfWarImageUpdate",
        "OnSensorDetect",
        "OnRentableShopClose",
        "OnRentableShopClosed",
        "OnRentableShopOpened",
        "OnRentableShopBreakInComplete",
        "OnApartmentRoomBreakInComplete",
        "OnApartmentRoomUpgrade",
        "OnRentableShopOpen",
        "OnApartmentRoomCheckout",
        "OnApartmentRoomCheckedout",
        "OnApartmentRoomPurchase",
        "OnApartmentRoomUpgraded",
        "OnApartmentRoomPurchased",
        "OnApartmentRoomBreakInCompleted",
        "OnRentableShopBreakInCompleted",
        "OnApartmentMasterKeyPurchase",
        "CanAffordApartmentMasterKey",
        "OnPlayerVoice",
        "OnApartmentMasterKeyPurchased",
        "OnPowergridStageChange",
        "OnPowergridStageChanged",
        "OnCuttingTaken",
        "OnLivestockAnimalFamiliarityAdd",
        "OnLivestockAnimalFamiliarityAdded",
        "CanLivestockAnimalRefuseTarget",
        "OnLivestockAnimalClaim",
        "OnCowMilk",
        "OnCowMilked",
        "OnLivestockAnimalGrown",
        "OnLivestockVendorOfferAccept",
        "OnSheepShear",
        "OnSheepSheared",
        "ModificationID",
        "OnNpcGetBestRoamPoint",
        "OnAICaresAbout",
        "OnTurretCheckHostile",
        "OnTurretShouldTarget",
        "OnAIInitialize",
        "OnSendMarkersToClient",
        "OnBoomboxIsStationValid",
        "OnBoomboxPlayToggle",
        "OnBoomboxRadioIPUpdate",
        "OnRequestFlag",
        "OnCargoShipApproachingHarbor",
        "OnCargoShipArrivedAtHarbor",
        "OnCargoShipLeavingHarbor",
        "OnPvePlayerDamage",
        "OnBradleyScientistInitialized",
        "OnBradleyScientistRecalled",
        "CanBradleyDeployScientists",
        "OnVehicleRemoveLockRequest",
        "OnVehicleNewLockRequest",
        "OnEntityFlagsChanged",
        "OnSpawnDebris",
        "OnArcadeAddScore",
        "OnSetWallpaper",
        "OnRemoveWallpaper",
        "OnDigitalClockStopRinging",
        "OnDigitalClockSetAlarms",
        "OnWakeFrankenstein",
        "OnSleepFrankenstein",
        "OnDungProduction",
        "OnDungProduced",
        "ItemGiveMsg",
        "OnCatapultFire",
        "OnRidableAnimalLead",
        "OnRidableAnimalTow",
        "OnRidableAnimalDetach",
        "OnSaddleSwap",
        "OnTryLootEntity",
        "OnEntityGibsCreated",
        "OnEntityCrateSpawned",
        "OnHorseDungUpdate",
        "OnHorseStaminaUpdate",
        "OnIndustrialConveyorRun",
        "OnIndustrialConveyorFiltersSet",
        "OnIndustrialConveyorSwitch",
        "OnIndustrialCrafterOnFlagsChanged",
        "OnIndustrialCrafterIItemContainerEntity.get_inventory",
        "OnIndustrialCrafterIItemContainerEntity.get_Transform",
        "OnIndustrialCrafterIItemContainerEntity.get_DropsLoot",
        "OnIndustrialCrafterIItemContainerEntity.get_DestroyLootPercent",
        "OnClanManagerServer_CreateClan",
        "OnClanManagerServer_GetClan",
        "OnClanManagerServer_GetLogs",
        "OnClanManagerServer_GetScoreEvents",
        "OnClanManagerServer_GetInvitations",
        "OnTugboatAntiHackVelocity",
        "OnTugboatVehicleFixedUpdate",
        "OnTugboatBoatDecay",
        "OnTugboatStartingFuelUnits",
        "OnTugboatLightToggle",
        "OnModularCarDoServerDestroy",
        "OnModularCarGetSteerInput",
        "OnModularCarGetSteerSpeedMod",
        "OnModularCarGetSteerMaxMult",
        "OnModularCarGetHandbrakeInput",
        "OnBaseSubmarineOnChildAdded",
        "OnBaseSubmarineServerFlagsChanged",
        "OnBaseSubmarineDoServerDestroy",
        "OnBaseSubmarineOnCollisionEnter",
        "OnBaseSubmarineAntiHackVelocity",
        "OnTrainEngineOnAttacked",
        "OnTrainEngineOnChildAdded",
        "OnTrainEngineVehicleFixedUpdate",
        "OnTrainEngineGetFuelSystem",
        "OnTrainEngineLightToggle",
        "OnScrapTransportHelicopterOnHealthChanged",
        "OnScrapTransportHelicopterDelayedNetworking",
        "OnScrapTransportHelicopterOnFlagsChanged",
        "OnScrapTransportHelicopterGetDamageMultiplier",
        "OnScrapTransportHelicopterOnHurtTriggerOccupant",
        "OnHotAirBalloonInitShared",
        "OnHotAirBalloonCanModifyEquipment",
        "OnHotAirBalloonDelayNextUpgrade",
        "OnHotAirBalloonGetEquipmentCount",
        "OnHotAirBalloonRemoveItemsOfType",
        "OnMotorRowboatInitShared",
        "OnMotorRowboatOnChildAdded",
        "OnMotorRowboatDoServerDestroy",
        "OnMotorRowboatGetFuelSystem",
        "OnMotorRowboatStartingFuelUnits",
        "OnRHIBServer_Release",
        "OnRHIBVehicleFixedUpdate",
        "OnRHIBEngineOn",
        "OnRHIBLightToggle",
        "OnRHIBDriverInput",
        "OnRidableHorseApplyBreed",
        "OnRidableHorseApplyBreedInternal",
        "OnRidableHorseGetBreed",
        "OnRidableHorseSetBreed",
        "OnRidableHorseItemIsSaddle",
        "OnMixingTableCanAcceptItem",
        "OnMixingTableOnInventoryDirty",
        "OnMixingTableSV_FillInventoryForRecipe",
        "OnMixingTableTryFillInventoryForRecipe",
        "OnMixingTableReturnInventory",
        "OnBoomBoxClearRadioByUser",
        "OnBoomBoxLoadStations",
        "OnBoomBoxGetStationData",
        "OnBoomBoxParseServerUrlList",
        "OnBoomBoxClearRadioByUserId",
        "OnTelephoneDoServerDestroy",
        "OnTelephoneClearCurrentUser",
        "OnTelephoneSetCurrentUser",
        "OnTelephoneInitiateCall",
        "OnTelephoneAnswerPhone",
        "OnElevatorConsumptionAmount",
        "OnElevatorOnDeployed",
        "OnElevatorCallElevator",
        "OnElevatorServer_RaiseLowerElevator",
        "OnElevatorOpenLiftDoors",
        "OnNeonSignConsumptionAmount",
        "OnNeonSignUpdateHasPower",
        "OnNeonSignUpdateFromInput",
        "OnNeonSignDesiredPower",
        "OnNeonSignSwitchToFrame",
        "OnElectricSwitchWantsPower",
        "OnElectricSwitchConsumptionAmount",
        "OnElectricSwitchResetIOState",
        "OnElectricSwitchGetPassthroughAmount",
        "OnElectricSwitchCalculateCurrentEnergy",
        "OnRFBroadcasterCanChangeFrequency",
        "OnRFBroadcasterGetFrequency",
        "OnRFBroadcasterGetPosition",
        "OnRFBroadcasterGetMaxRange",
        "OnRFBroadcasterRFSignalUpdate",
        "OnRFReceiverCanChangeFrequency",
        "OnRFReceiverGetFrequency",
        "OnRFReceiverGetPosition",
        "OnRFReceiverGetMaxRange",
        "OnRFReceiverRFSignalUpdate",
        "OnRecyclerIPowergridEntity.Server_ShouldConnectToPowergrid",
        "OnRecyclerIPowergridEntity.Server_OnPowergridStageChanged",
        "OnRecyclerServer_RefreshPowergridState",
        "OnRecyclerOnItemAddedRemoved",
        "OnRecyclerRecyclerItemFilter",
        "OnExcavatorArmIsPowered",
        "OnExcavatorArmIsMining",
        "OnExcavatorArmGetNetworkTime",
        "OnExcavatorArmFixedUpdate",
        "OnExcavatorArmOnEntityMessage",
        "OnGrowableEntityQueueForQualityUpdate",
        "OnGrowableEntitySetGodQuality",
        "OnGrowableEntityCalculateQualities",
        "OnGrowableEntityCalculateQualities_Water",
        "OnGrowableEntityCalculateLightQuality",
        "OnPlanterBoxOnParentChanging",
        "OnPlanterBoxOnDeployed",
        "OnPlanterBoxDoServerDestroy",
        "OnPlanterBoxSetupTimeCaches",
        "OnPlanterBoxOnItemAddedOrRemoved",
        "OnWaterPurifierIsBoiling",
        "OnWaterPurifierIChildIOEntityProvider.get_ChildIOEntityPrefab",
        "OnWaterPurifierIChildIOEntityProvider.get_ChildIOEntityAnchor",
        "OnWaterPurifierDoServerDestroy",
        "OnWaterPurifierSpawnStorageEnt",
        "OnSprinklerConsumptionAmount",
        "OnSprinklerDesiredPower",
        "OnSprinklerUpdateHasPower",
        "OnSprinklerIOStateChanged",
        "OnSprinklerCalculateCurrentEnergy",
        "OnAutoTurretPeacekeeperMode",
        "OnAutoTurretShouldApplyInterference",
        "OnAutoTurretServerInit_Interference",
        "OnAutoTurretServerDestroy_Interference",
        "OnAutoTurretPostServerLoad_Interference",
        "OnSamSiteIsPowered",
        "OnSamSiteConsumptionAmount",
        "OnSamSiteIsInDefenderMode",
        "OnSamSiteSetTarget",
        "OnSamSiteMarkIODirty",
        "OnBradleyAPCCheckForSplineStart",
        "OnBradleyAPCShouldJoinSpline",
        "OnBradleyAPCOnSplinePathTrigger",
        "OnBradleyAPCOnBasePathTrigger",
        "OnBradleyAPCIsOnSpline",
        "OnPatrolHelicopterInitalizeWeakspots",
        "OnPatrolHelicopterOnAttacked",
        "OnPatrolHelicopterAntiHackVelocity",
        "OnPatrolHelicopterInitShared",
        "OnPatrolHelicopterRadarLock",
        "OnCargoShipegress",
        "OnCargoShipGetCargoApproachPath",
        "OnCargoShipGetNetworkTime",
        "OnCargoShipdebug_info",
        "OnCargoShipdebug_cargo_status",
        "OnHackableLockedCrateIsBeingHacked",
        "OnHackableLockedCrateIsFullyHacked",
        "OnHackableLockedCrateHasBeenLooted",
        "OnHackableLockedCrateCreateMapMarker",
        "OnHackableLockedCrateRefreshDecay",
        "OnVendingMachineClearAllVendingHistory",
        "OnVendingMachineClearAllVendingCustomerHistory",
        "OnVendingMachineSV_RequestLongTermData",
        "OnVendingMachineSV_RequestPurchaseData",
        "OnVendingMachineAddPurchaseHistory",
        "OnWorkbenchIsUpgradeSlot",
        "OnWorkbenchRefreshPreventBuildingZones",
        "OnWorkbenchGetTechTreeCostMultiplier",
        "OnWorkbenchIsUpgradeBlockedByClearanceZone",
        "OnWorkbenchIsUpgradeBlockedByClearanceZoneInternal",
        "OnResearchTableGetIdealSlot",
        "OnResearchTableIsResearching",
        "OnResearchTableRarityMultiplier",
        "OnResearchTableGetBlueprintStacksize",
        "OnResearchTableIsItemResearchable",
        "OnZiplineMountableProcessBezierMovement",
        "OnZiplineMountableGetLineEndPoint",
        "OnZiplineMountableGetNextLinePoint",
        "OnZiplineMountableAntiHackVelocity",
        "OnZiplineMountableSetDestination",
    };
}
