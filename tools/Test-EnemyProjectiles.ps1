param([switch]$NoBuild)

$ErrorActionPreference = 'Stop'
$repoRoot = Split-Path -Parent $PSScriptRoot
# The old generic arena suite assumes every firing profile emits EnemyShot.
# Native child controllers have their own lifecycle and require these focused cases.
$checks = @(
    'RideArmorTests',
    'RideArmorNativeFist',
    'RideArmorViewport',
    'ArmorSoldier',
    'RideArmorSourceTests',
    'CommonEnemyArtTests',
    'CommonEnemyInventoryTests',
    'NativeAim32Tests',
    'ProjectileKeepsItsLaunchVelocityAfterSpriteSpawnReset',
    'MissingProjectileArtCannotFallBackToTheEnemyBody',
    'MorgunFiresFlameFramesInsteadOfItsFullBodyPose',
    'TiranosEmitsTheOriginalEightPixelShotInsteadOfDinosaurPoses',
    'RayTrapKeepsTheLaserOrientationSelectedForItsTarget',
    'RayTrapUsesNativeIntegerSectorBoundariesBeforeDiscardingTheOddDirection',
    'WalkBlasterEmitsItsSmallShotInsteadOfTheRecoilBodyAnimation',
    'VictoroidLobsTheSmallOriginalGrenadeInsteadOfWalkingBodyPoses',
    'VictoroidCustomerFiresSmallBulletsInsteadOfRecoloredBodyPoses',
    'HammaHammaReleasesItsMaceInsteadOfACompleteRobotSprite',
    'BleckerProjectileAnimationDoesNotIncludeTheTurretBody',
    'RoadAttackerEmitsTheSharedBulletInsteadOfItsCarBody',
    'RideroidEmitsTheSharedBulletInsteadOfItsRideArmor',
    'HotareecaAimedShotDoesNotCycleThroughItsEntireBody',
    'LadderYadderDoesNotFireCopiesOfItsRetractedBody',
    'DodgeBlasterProjectileKeepsItsFacingAndOwnAnimationAfterSpawn',
    'X3SystemEvent10DoesNotSpawnTheMisidentifiedRayTrapperOrHotareecaCopy',
    'AllPrimaryFactoriesAreReachableThroughTheActualGameModules',
    'WindTurbineWaitsForOriginalProximityAndNeverFiresCopiesOfItsFan',
    'WindTurbineLiftsOnlyItsOriginalColumnWithoutChangingPlayerVelocity',
    'DiskBoyThrowsTheOriginalSpinningDiscWithoutMixingInItsHeldShieldPose',
    'HeadGunnerCustomerShotNeverChangesIntoItsDetachedArm',
    'CaterkillerFlightUsesItsReleasedEnergyInsteadOfTheChargingFlash',
    'WildTankShotKeepsItsOriginalInitialFormInsteadOfCyclingIntoDebris',
    'SnowRiderFiresTheIcePelletWithoutItsPlayerFreezeEffect',
    'SnowRiderPilotFiresItsSmallBulletInsteadOfVehicleAndEquipmentDebris',
    'RefleczerNativeBeamChangesFromChargeToItsSmallFlightSprite',
    'BariteLaserNativeBeamKeepsItsSelectedFlightFormAfterGrowth',
    'NotorBangerEmitsItsSmallNativeShotWithEachOriginalLaunchVector',
    'DrillWayingDoesNotTurnItsCosmeticDustIntoHorizontalBullets',
    'HelitMissileUsesItsNativeSpriteLateralSpeedAndLifetime',
    'HelitHighSubtypeMissileDropsBeforeTurningAtItsNativeHeight',
    'CrablasterShotIncludesItsOriginalThirdSparkWithoutTheParentLinkedBlast',
    'BladyRollsWithNativeVelocityGravityAndBodyFramesWithoutDustBoomerangs',
    'BladyDefersItsBusterTriggeredDeploymentUntilLandingThenUsesOriginalAcceleration',
    'BladyRetainsItsNativeFiniteWalkLifetime',
    'CragManLaunchesItsNativeRockWithClampedIntegerAimAndNoInventedBallisticArc'
)
$filter = ($checks | ForEach-Object { 'FullyQualifiedName~' + $_ }) -join '|'
$testArgs = @('test', 'XSharp.Tests/XSharp.Tests.csproj', '--nologo', '--filter', $filter, '-v', 'quiet')
if ($NoBuild) { $testArgs += '--no-build' }
Push-Location -LiteralPath $repoRoot
try {
    & dotnet @testArgs
    $result = $LASTEXITCODE
}
finally { Pop-Location }
exit $result
