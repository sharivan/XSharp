param([switch]$NoBuild)

$ErrorActionPreference = 'Stop'
$repoRoot = Split-Path -Parent $PSScriptRoot
# The old generic arena suite assumes every firing profile emits EnemyShot.
# Native child controllers have their own lifecycle and require these focused cases.
$checks = @(
    'RideArmor',
    'ArmorSoldier',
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
    'Victoroid',
    'HammaHammaReleasesItsMaceInsteadOfACompleteRobotSprite',
    'BleckerProjectileAnimationDoesNotIncludeTheTurretBody',
    'RoadAttackerEmitsTheSharedBulletInsteadOfItsCarBody',
    'RideroidEmitsTheSharedBulletInsteadOfItsRideArmor',
    'HotareecaAimedShotDoesNotCycleThroughItsEntireBody',
    'LadderYadderDoesNotFireCopiesOfItsRetractedBody',
    'DodgeBlasterProjectileKeepsItsFacingAndOwnAnimationAfterSpawn',
    'X3SystemEvent10DoesNotSpawnTheMisidentifiedRayTrapperOrHotareecaCopy',
    'AllPrimaryFactoriesAreReachableThroughTheActualGameModules',
    'WindTurbine',
    'DiskBoyThrowsTheOriginalSpinningDiscWithoutMixingInItsHeldShieldPose',
    'HeadGunnerCustomerShotNeverChangesIntoItsDetachedArm',
    'Caterkiller',
    'WildTankShotKeepsItsOriginalInitialFormInsteadOfCyclingIntoDebris',
    'SnowRider',
    'RefleczerNativeBeamChangesFromChargeToItsSmallFlightSprite',
    'BariteLaserNativeBeamKeepsItsSelectedFlightFormAfterGrowth',
    'NotorBangerEmitsItsSmallNativeShotWithEachOriginalLaunchVector',
    'DrillWayingDoesNotTurnItsCosmeticDustIntoHorizontalBullets',
    'HelitMissileUsesItsNativeSpriteLateralSpeedAndLifetime',
    'HelitHighSubtypeMissileDropsBeforeTurningAtItsNativeHeight',
    'Crablaster',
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
