#if UNITY_STANDALONE_OSX && !UNITY_EDITOR
using System.Collections;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
namespace Greywood
{
    public sealed partial class GameBootstrapper
    {
        IEnumerator Start()
        {
            if(System.Array.Exists(System.Environment.GetCommandLineArgs(),v=>v=="-mercyLastShiftSmoke")){yield return MercyLastShiftSmoke();yield break;}
            if(System.Array.Exists(System.Environment.GetCommandLineArgs(),v=>v=="-mercyReserveSmoke")){yield return MercyReserveSmoke();yield break;}
            if(System.Array.Exists(System.Environment.GetCommandLineArgs(),v=>v=="-mercyWardArtSmoke")){yield return MercyWardArtSmoke();yield break;}
            if(System.Array.Exists(System.Environment.GetCommandLineArgs(),v=>v=="-mercyEntryArtSmoke")){yield return MercyEntryArtSmoke();yield break;}
            if(System.Array.Exists(System.Environment.GetCommandLineArgs(),v=>v=="-mercyAdmissionsArtSmoke")){yield return MercyAdmissionsArtSmoke();yield break;}
            if(System.Array.Exists(System.Environment.GetCommandLineArgs(),v=>v=="-mercyTriageDoorSmoke")){yield return MercyTriageDoorSmoke();yield break;}
            bool cookingPracticeSmoke=System.Array.Exists(System.Environment.GetCommandLineArgs(),v=>v=="-cookingPracticeSmoke");
            bool morganRefugeSmoke=System.Array.Exists(System.Environment.GetCommandLineArgs(),v=>v=="-morganRefugeSmoke");
            bool originFabricDetailSmoke=System.Array.Exists(System.Environment.GetCommandLineArgs(),v=>v=="-originFabricDetailSmoke");
            bool residentHydrationHabitSmoke=System.Array.Exists(System.Environment.GetCommandLineArgs(),v=>v=="-residentHydrationHabitSmoke");
            bool irisDeliverySmoke=System.Array.Exists(System.Environment.GetCommandLineArgs(),v=>v=="-irisDeliverySmoke");
            bool blackridgeServiceSmoke=System.Array.Exists(System.Environment.GetCommandLineArgs(),v=>v=="-blackridgeServiceSmoke");
            bool civilianSeamSmoke=System.Array.Exists(System.Environment.GetCommandLineArgs(),v=>v=="-civilianSeamSmoke");
            bool infectedFabricPatternSmoke=System.Array.Exists(System.Environment.GetCommandLineArgs(),v=>v=="-infectedFabricPatternSmoke");
            bool inventorySortSmoke=System.Array.Exists(System.Environment.GetCommandLineArgs(),v=>v=="-inventorySortSmoke");
            bool stackTransferSmoke=System.Array.Exists(System.Environment.GetCommandLineArgs(),v=>v=="-stackTransferSmoke");
            bool noaWaystationSmoke=System.Array.Exists(System.Environment.GetCommandLineArgs(),v=>v=="-noaWaystationSmoke");
            bool morganLiningSmoke=System.Array.Exists(System.Environment.GetCommandLineArgs(),v=>v=="-morganLiningSmoke");
            bool woodlandDayAudioSmoke=System.Array.Exists(System.Environment.GetCommandLineArgs(),v=>v=="-woodlandDayAudioSmoke");
            bool foodPreservationSmoke=System.Array.Exists(System.Environment.GetCommandLineArgs(),v=>v=="-foodPreservationSmoke");
            bool mercyCubicleSmoke=System.Array.Exists(System.Environment.GetCommandLineArgs(),v=>v=="-mercyCubicleSmoke");
            bool calderStationSmoke=System.Array.Exists(System.Environment.GetCommandLineArgs(),v=>v=="-calderStationSmoke");
            bool shorelineStationSmoke=System.Array.Exists(System.Environment.GetCommandLineArgs(),v=>v=="-shorelineStationSmoke");
            bool policeInteriorDetailSmoke=System.Array.Exists(System.Environment.GetCommandLineArgs(),v=>v=="-policeInteriorDetailSmoke");
            bool residentShelterPoseSmoke=System.Array.Exists(System.Environment.GetCommandLineArgs(),v=>v=="-residentShelterPoseSmoke");
            bool residentColdRestSmoke=System.Array.Exists(System.Environment.GetCommandLineArgs(),v=>v=="-residentColdRestSmoke");
            bool gardenDroughtSmoke=System.Array.Exists(System.Environment.GetCommandLineArgs(),v=>v=="-gardenDroughtSmoke");
            bool coldChainReportSmoke=System.Array.Exists(System.Environment.GetCommandLineArgs(),v=>v=="-coldChainReportSmoke");
            bool schoolPersonalSmoke=System.Array.Exists(System.Environment.GetCommandLineArgs(),v=>v=="-schoolPersonalSmoke");
            bool vergeGrowthSmoke=System.Array.Exists(System.Environment.GetCommandLineArgs(),v=>v=="-vergeGrowthSmoke");
            bool gasStationFrontSmoke=System.Array.Exists(System.Environment.GetCommandLineArgs(),v=>v=="-gasStationFrontSmoke");
            bool willowPlaygroundSmoke=System.Array.Exists(System.Environment.GetCommandLineArgs(),v=>v=="-willowPlaygroundSmoke");
            bool morganLunchSmoke=System.Array.Exists(System.Environment.GetCommandLineArgs(),v=>v=="-morganLunchSmoke");
            bool maraFollowSmoke=System.Array.Exists(System.Environment.GetCommandLineArgs(),v=>v=="-maraFollowSmoke");
            bool irisExitSmoke=System.Array.Exists(System.Environment.GetCommandLineArgs(),v=>v=="-irisExitSmoke");
            bool calderMillSmoke=System.Array.Exists(System.Environment.GetCommandLineArgs(),v=>v=="-calderMillSmoke");
            bool eliWeatherSmoke=System.Array.Exists(System.Environment.GetCommandLineArgs(),v=>v=="-eliWeatherSmoke");
            bool noaWinterSmoke=System.Array.Exists(System.Environment.GetCommandLineArgs(),v=>v=="-noaWinterSmoke");
            bool alderPaperMapSmoke=System.Array.Exists(System.Environment.GetCommandLineArgs(),v=>v=="-alderPaperMapSmoke");
            bool inezRouteSmoke=System.Array.Exists(System.Environment.GetCommandLineArgs(),v=>v=="-inezRouteSmoke");
            bool exposureStrainSmoke=System.Array.Exists(System.Environment.GetCommandLineArgs(),v=>v=="-exposureStrainSmoke");
            bool frostGripSmoke=System.Array.Exists(System.Environment.GetCommandLineArgs(),v=>v=="-frostGripSmoke");
            bool frostFootstepsSmoke=System.Array.Exists(System.Environment.GetCommandLineArgs(),v=>v=="-frostFootstepsSmoke");
            bool coldRoomsSmoke=System.Array.Exists(System.Environment.GetCommandLineArgs(),v=>v=="-coldRoomsSmoke");
            bool winterFrostSmoke=System.Array.Exists(System.Environment.GetCommandLineArgs(),v=>v=="-winterFrostSmoke");
            bool napSmoke=System.Array.Exists(System.Environment.GetCommandLineArgs(),v=>v=="-napSmoke");
            bool sleepQualitySmoke=System.Array.Exists(System.Environment.GetCommandLineArgs(),v=>v=="-sleepQualitySmoke");
            bool eliBackupShiftSmoke=System.Array.Exists(System.Environment.GetCommandLineArgs(),v=>v=="-eliBackupShiftSmoke");
            bool infectedFrostGripSmoke=System.Array.Exists(System.Environment.GetCommandLineArgs(),v=>v=="-infectedFrostGripSmoke");
            bool residentFrostGripSmoke=System.Array.Exists(System.Environment.GetCommandLineArgs(),v=>v=="-residentFrostGripSmoke");
            bool seasonalPondSmoke=System.Array.Exists(System.Environment.GetCommandLineArgs(),v=>v=="-seasonalPondSmoke");
            bool fitnessPracticeSmoke=System.Array.Exists(System.Environment.GetCommandLineArgs(),v=>v=="-fitnessPracticeSmoke");
            bool fatiguePoseSmoke=System.Array.Exists(System.Environment.GetCommandLineArgs(),v=>v=="-fatiguePoseSmoke");
            bool gardeningPracticeSmoke=System.Array.Exists(System.Environment.GetCommandLineArgs(),v=>v=="-gardeningPracticeSmoke");
            bool mechanicsPracticeSmoke=System.Array.Exists(System.Environment.GetCommandLineArgs(),v=>v=="-mechanicsPracticeSmoke");
            bool gutterRunoffSmoke=System.Array.Exists(System.Environment.GetCommandLineArgs(),v=>v=="-gutterRunoffSmoke");
            bool residentialDrainageSmoke=System.Array.Exists(System.Environment.GetCommandLineArgs(),v=>v=="-residentialDrainageSmoke");
            bool bathWaterSmoke=System.Array.Exists(System.Environment.GetCommandLineArgs(),v=>v=="-bathWaterSmoke");
            bool winterArrivalSmoke=System.Array.Exists(System.Environment.GetCommandLineArgs(),v=>v=="-winterArrivalSmoke");
            bool seasonalArrivalSmoke=System.Array.Exists(System.Environment.GetCommandLineArgs(),v=>v=="-seasonalArrivalSmoke");
            bool mixedArrivalSmoke=System.Array.Exists(System.Environment.GetCommandLineArgs(),v=>v=="-mixedArrivalSmoke");
            bool infectedCaptionSmoke=System.Array.Exists(System.Environment.GetCommandLineArgs(),v=>v=="-infectedCaptionSmoke");
            bool moodConversationSmoke=System.Array.Exists(System.Environment.GetCommandLineArgs(),v=>v=="-moodConversationSmoke");
            bool seededScavengingSmoke=System.Array.Exists(System.Environment.GetCommandLineArgs(),v=>v=="-seededScavengingSmoke");
            bool scavengedHomesSmoke=System.Array.Exists(System.Environment.GetCommandLineArgs(),v=>v=="-scavengedHomesSmoke");
            bool playerDressingSmoke=System.Array.Exists(System.Environment.GetCommandLineArgs(),v=>v=="-playerDressingSmoke");
            bool woundRegionsSmoke=System.Array.Exists(System.Environment.GetCommandLineArgs(),v=>v=="-woundRegionsSmoke");
            bool residentialRoofSmoke=System.Array.Exists(System.Environment.GetCommandLineArgs(),v=>v=="-residentialRoofSmoke");
            bool ambientPopulationSmoke=System.Array.Exists(System.Environment.GetCommandLineArgs(),v=>v=="-ambientPopulationSmoke");
            bool roamingCodeSmoke=System.Array.Exists(System.Environment.GetCommandLineArgs(),v=>v=="-roamingCodeSmoke");
            bool morganSurfaceSmoke=System.Array.Exists(System.Environment.GetCommandLineArgs(),v=>v=="-morganSurfaceSmoke");
            bool maraLivingWardSmoke=System.Array.Exists(System.Environment.GetCommandLineArgs(),v=>v=="-maraLivingWardSmoke");
            bool footstepSurfaceSmoke=System.Array.Exists(System.Environment.GetCommandLineArgs(),v=>v=="-footstepSurfaceSmoke");
            bool staggeredFeederSmoke=System.Array.Exists(System.Environment.GetCommandLineArgs(),v=>v=="-staggeredFeederSmoke");
            bool appleFreshnessSmoke=System.Array.Exists(System.Environment.GetCommandLineArgs(),v=>v=="-appleFreshnessSmoke");
            bool orchardHenReportSmoke=System.Array.Exists(System.Environment.GetCommandLineArgs(),v=>v=="-orchardHenReportSmoke");
            bool infectedTemperamentSmoke=System.Array.Exists(System.Environment.GetCommandLineArgs(),v=>v=="-infectedTemperamentSmoke");
            bool palisadeBracingSmoke=System.Array.Exists(System.Environment.GetCommandLineArgs(),v=>v=="-palisadeBracingSmoke");
            bool seasonalGardenSmoke=System.Array.Exists(System.Environment.GetCommandLineArgs(),v=>v=="-seasonalGardenSmoke");
            bool fortInteriorDressingSmoke=System.Array.Exists(System.Environment.GetCommandLineArgs(),v=>v=="-fortInteriorDressingSmoke");
            bool playerMoodSmoke=System.Array.Exists(System.Environment.GetCommandLineArgs(),v=>v=="-playerMoodSmoke");
            bool orchardHenSmoke=System.Array.Exists(System.Environment.GetCommandLineArgs(),v=>v=="-orchardHenSmoke");
            bool residentialMainsSmoke=System.Array.Exists(System.Environment.GetCommandLineArgs(),v=>v=="-residentialMainsSmoke");
            bool venisonFreshnessSmoke=System.Array.Exists(System.Environment.GetCommandLineArgs(),v=>v=="-venisonFreshnessSmoke");
            bool craftingLedgerSmoke=System.Array.Exists(System.Environment.GetCommandLineArgs(),v=>v=="-craftingLedgerSmoke");
            bool challengeStartsSmoke=System.Array.Exists(System.Environment.GetCommandLineArgs(),v=>v=="-challengeStartsSmoke");
            bool countySeasonSmoke=System.Array.Exists(System.Environment.GetCommandLineArgs(),v=>v=="-countySeasonSmoke");
            bool shelterRefrigerationSmoke=System.Array.Exists(System.Environment.GetCommandLineArgs(),v=>v=="-shelterRefrigerationSmoke");
            bool playerThreatStressSmoke=System.Array.Exists(System.Environment.GetCommandLineArgs(),v=>v=="-playerThreatStressSmoke");
            bool rawFishFreshnessSmoke=System.Array.Exists(System.Environment.GetCommandLineArgs(),v=>v=="-rawFishFreshnessSmoke");
            bool infectedVocalSmoke=System.Array.Exists(System.Environment.GetCommandLineArgs(),v=>v=="-infectedVocalSmoke");
            bool fortAshfallSmoke=System.Array.Exists(System.Environment.GetCommandLineArgs(),v=>v=="-fortAshfallSmoke");
            bool infectedModelDiversitySmoke=System.Array.Exists(System.Environment.GetCommandLineArgs(),v=>v=="-infectedModelDiversitySmoke");
            bool marcusWatchSmoke=System.Array.Exists(System.Environment.GetCommandLineArgs(),v=>v=="-marcusWatchSmoke");
            bool basinFlowSmoke=System.Array.Exists(System.Environment.GetCommandLineArgs(),v=>v=="-basinFlowSmoke");
            bool callerRelaySmoke=System.Array.Exists(System.Environment.GetCommandLineArgs(),v=>v=="-callerRelaySmoke");
            bool fittedWheelSmoke=System.Array.Exists(System.Environment.GetCommandLineArgs(),v=>v=="-fittedWheelSmoke");
            bool windshieldWiperSmoke=System.Array.Exists(System.Environment.GetCommandLineArgs(),v=>v=="-windshieldWiperSmoke");
            bool vehicleRainSmoke=System.Array.Exists(System.Environment.GetCommandLineArgs(),v=>v=="-vehicleRainSmoke");
            bool openBobSmoke=System.Array.Exists(System.Environment.GetCommandLineArgs(),v=>v=="-openBobSmoke");
            bool healthyBlinkSmoke=System.Array.Exists(System.Environment.GetCommandLineArgs(),v=>v=="-healthyBlinkSmoke");
            bool irisAuditSmoke=System.Array.Exists(System.Environment.GetCommandLineArgs(),v=>v=="-irisAuditSmoke");
            bool gardenDetailSmoke=System.Array.Exists(System.Environment.GetCommandLineArgs(),v=>v=="-gardenDetailSmoke");
            bool followerBreakSmoke=System.Array.Exists(System.Environment.GetCommandLineArgs(),v=>v=="-followerBreakSmoke");
            bool surveyedRouteSmoke=System.Array.Exists(System.Environment.GetCommandLineArgs(),v=>v=="-surveyedRouteSmoke");
            bool vehicleRouteSmoke=System.Array.Exists(System.Environment.GetCommandLineArgs(),v=>v=="-vehicleRouteSmoke");
            bool generatorServiceSmoke=System.Array.Exists(System.Environment.GetCommandLineArgs(),v=>v=="-generatorServiceSmoke");
            bool adultFaceSmoke=System.Array.Exists(System.Environment.GetCommandLineArgs(),v=>v=="-adultFaceSmoke");
            bool linhGardenSmoke=System.Array.Exists(System.Environment.GetCommandLineArgs(),v=>v=="-linhGardenSmoke");
            bool civilianCoverSmoke=System.Array.Exists(System.Environment.GetCommandLineArgs(),v=>v=="-civilianCoverSmoke");
            bool neighborAppearanceSmoke=System.Array.Exists(System.Environment.GetCommandLineArgs(),v=>v=="-neighborAppearanceSmoke");
            bool strapRouteSmoke=System.Array.Exists(System.Environment.GetCommandLineArgs(),v=>v=="-strapRouteSmoke");
            bool listenerOrientSmoke=System.Array.Exists(System.Environment.GetCommandLineArgs(),v=>v=="-listenerOrientSmoke");
            bool expertMendingSmoke=System.Array.Exists(System.Environment.GetCommandLineArgs(),v=>v=="-expertMendingSmoke");
            bool residentialFloorWearSmoke=System.Array.Exists(System.Environment.GetCommandLineArgs(),v=>v=="-residentialFloorWearSmoke");
            bool regentVigilSmoke=System.Array.Exists(System.Environment.GetCommandLineArgs(),v=>v=="-regentVigilSmoke");
            bool fittedAdultSmoke=System.Array.Exists(System.Environment.GetCommandLineArgs(),v=>v=="-fittedAdultSmoke");
            bool bloodTraceSmoke=System.Array.Exists(System.Environment.GetCommandLineArgs(),v=>v=="-bloodTraceSmoke");
            bool prisonReviewSmoke=System.Array.Exists(System.Environment.GetCommandLineArgs(),v=>v=="-prisonReviewSmoke");
            bool weatherwiseTalentSmoke=System.Array.Exists(System.Environment.GetCommandLineArgs(),v=>v=="-weatherwiseTalentSmoke");
            bool openFringeSmoke=System.Array.Exists(System.Environment.GetCommandLineArgs(),v=>v=="-openFringeSmoke");
            bool vehicleBodyDetailSmoke=System.Array.Exists(System.Environment.GetCommandLineArgs(),v=>v=="-vehicleBodyDetailSmoke");
            bool pondSurveySmoke=System.Array.Exists(System.Environment.GetCommandLineArgs(),v=>v=="-pondSurveySmoke");
            bool residentMealBreakSmoke=System.Array.Exists(System.Environment.GetCommandLineArgs(),v=>v=="-residentMealBreakSmoke");
            bool trainingNotesSmoke=System.Array.Exists(System.Environment.GetCommandLineArgs(),v=>v=="-trainingNotesSmoke");
            bool roleWardrobeSmoke=System.Array.Exists(System.Environment.GetCommandLineArgs(),v=>v=="-roleWardrobeSmoke");
            bool responseEngineSmoke=System.Array.Exists(System.Environment.GetCommandLineArgs(),v=>v=="-responseEngineSmoke");
            bool residentWaterBreakSmoke=System.Array.Exists(System.Environment.GetCommandLineArgs(),v=>v=="-residentWaterBreakSmoke");
            bool nutritionTalentSmoke=System.Array.Exists(System.Environment.GetCommandLineArgs(),v=>v=="-nutritionTalentSmoke");
            bool craftedAccessoriesSmoke=System.Array.Exists(System.Environment.GetCommandLineArgs(),v=>v=="-craftedAccessoriesSmoke");
            bool characterPhysiqueSmoke=System.Array.Exists(System.Environment.GetCommandLineArgs(),v=>v=="-characterPhysiqueSmoke");
            bool readingCornerSmoke=System.Array.Exists(System.Environment.GetCommandLineArgs(),v=>v=="-readingCornerSmoke");
            bool residentSocialSmoke=System.Array.Exists(System.Environment.GetCommandLineArgs(),v=>v=="-residentSocialSmoke");
            bool blazeAftermathSmoke=System.Array.Exists(System.Environment.GetCommandLineArgs(),v=>v=="-blazeAftermathSmoke");
            bool practiceGuideSmoke=System.Array.Exists(System.Environment.GetCommandLineArgs(),v=>v=="-practiceGuideSmoke");
            bool characterHairSmoke=System.Array.Exists(System.Environment.GetCommandLineArgs(),v=>v=="-characterHairSmoke");
            bool personalBondsSmoke=System.Array.Exists(System.Environment.GetCommandLineArgs(),v=>v=="-personalBondsSmoke");
            bool residentRainRestSmoke=System.Array.Exists(System.Environment.GetCommandLineArgs(),v=>v=="-residentRainRestSmoke");
            bool interiorLampSmoke=System.Array.Exists(System.Environment.GetCommandLineArgs(),v=>v=="-interiorLampSmoke");
            bool weatherOutlookSmoke=System.Array.Exists(System.Environment.GetCommandLineArgs(),v=>v=="-weatherOutlookSmoke");
            bool recoveryEpilogueSmoke=System.Array.Exists(System.Environment.GetCommandLineArgs(),v=>v=="-recoveryEpilogueSmoke");
            bool characterPreviewSmoke=System.Array.Exists(System.Environment.GetCommandLineArgs(),v=>v=="-characterPreviewSmoke");
            bool collectorDetailSmoke=System.Array.Exists(System.Environment.GetCommandLineArgs(),v=>v=="-collectorDetailSmoke");
            bool campConstructionSmoke=System.Array.Exists(System.Environment.GetCommandLineArgs(),v=>v=="-campConstructionSmoke");
            bool residentHeatSmoke=System.Array.Exists(System.Environment.GetCommandLineArgs(),v=>v=="-residentHeatSmoke");
            bool garmentConditionSmoke=System.Array.Exists(System.Environment.GetCommandLineArgs(),v=>v=="-garmentConditionSmoke");
            bool playerWetLookSmoke=System.Array.Exists(System.Environment.GetCommandLineArgs(),v=>v=="-playerWetLookSmoke");
            bool muddyBootLookSmoke=System.Array.Exists(System.Environment.GetCommandLineArgs(),v=>v=="-muddyBootLookSmoke");
            bool curtainSightSmoke=System.Array.Exists(System.Environment.GetCommandLineArgs(),v=>v=="-curtainSightSmoke");
            bool pointLedgerSmoke=System.Array.Exists(System.Environment.GetCommandLineArgs(),v=>v=="-pointLedgerSmoke");
            bool flightReliefSmoke=System.Array.Exists(System.Environment.GetCommandLineArgs(),v=>v=="-flightReliefSmoke");
            bool radioLureSmoke=System.Array.Exists(System.Environment.GetCommandLineArgs(),v=>v=="-radioLureSmoke");
            bool streetWeatherSmoke=System.Array.Exists(System.Environment.GetCommandLineArgs(),v=>v=="-streetWeatherSmoke");
            bool regionalFacilityArchitectureSmoke=System.Array.Exists(System.Environment.GetCommandLineArgs(),v=>v=="-regionalFacilityArchitectureSmoke");
            bool ridgeWaterServiceSmoke=System.Array.Exists(System.Environment.GetCommandLineArgs(),v=>v=="-ridgeWaterServiceSmoke");
            bool objectiveInboxSmoke=System.Array.Exists(System.Environment.GetCommandLineArgs(),v=>v=="-objectiveInboxSmoke");
            bool objectiveFilterSmoke=System.Array.Exists(System.Environment.GetCommandLineArgs(),v=>v=="-objectiveFilterSmoke");
            bool medicalAppealSmoke=System.Array.Exists(System.Environment.GetCommandLineArgs(),v=>v=="-medicalAppealSmoke");
            bool mapIndexSmoke=System.Array.Exists(System.Environment.GetCommandLineArgs(),v=>v=="-mapIndexSmoke");
            bool mapNoteCategorySmoke=System.Array.Exists(System.Environment.GetCommandLineArgs(),v=>v=="-mapNoteCategorySmoke");
            bool stairTrafficSmoke=System.Array.Exists(System.Environment.GetCommandLineArgs(),v=>v=="-stairTrafficSmoke");
            bool streamingPerformanceSmoke=System.Array.Exists(System.Environment.GetCommandLineArgs(),v=>v=="-streamingPerformanceSmoke");
            bool specializationsSmoke=System.Array.Exists(System.Environment.GetCommandLineArgs(),v=>v=="-specializationsSmoke");
            bool autoReliefSmoke=System.Array.Exists(System.Environment.GetCommandLineArgs(),v=>v=="-autoReliefSmoke");
            bool infectedPostureSmoke=System.Array.Exists(System.Environment.GetCommandLineArgs(),v=>v=="-infectedPostureSmoke");
            bool mudTracksSmoke=System.Array.Exists(System.Environment.GetCommandLineArgs(),v=>v=="-mudTracksSmoke");
            bool frostPrintSmoke=System.Array.Exists(System.Environment.GetCommandLineArgs(),v=>v=="-frostPrintSmoke");
            bool infectedTrackSmoke=System.Array.Exists(System.Environment.GetCommandLineArgs(),v=>v=="-infectedTrackSmoke");
            bool seasonalForageSmoke=System.Array.Exists(System.Environment.GetCommandLineArgs(),v=>v=="-seasonalForageSmoke");
            bool birchGroundLitterSmoke=System.Array.Exists(System.Environment.GetCommandLineArgs(),v=>v=="-birchGroundLitterSmoke");
            bool seasonalBirchSmoke=System.Array.Exists(System.Environment.GetCommandLineArgs(),v=>v=="-seasonalBirchSmoke");
            bool naturalForestSmoke=System.Array.Exists(System.Environment.GetCommandLineArgs(),v=>v=="-naturalForestSmoke");
            bool woodlandWeatherSmoke=System.Array.Exists(System.Environment.GetCommandLineArgs(),v=>v=="-woodlandWeatherSmoke");
            bool companionAlertSmoke=System.Array.Exists(System.Environment.GetCommandLineArgs(),v=>v=="-companionAlertSmoke");
            bool mealFreshnessSmoke=System.Array.Exists(System.Environment.GetCommandLineArgs(),v=>v=="-mealFreshnessSmoke");
            bool vehicleConditionSmoke=System.Array.Exists(System.Environment.GetCommandLineArgs(),v=>v=="-vehicleConditionSmoke");
            bool infectedFocusSmoke=System.Array.Exists(System.Environment.GetCommandLineArgs(),v=>v=="-infectedFocusSmoke");
            bool raidRecoverySmoke=System.Array.Exists(System.Environment.GetCommandLineArgs(),v=>v=="-raidRecoverySmoke");
            bool infectedCrowdSmoke=System.Array.Exists(System.Environment.GetCommandLineArgs(),v=>v=="-infectedCrowdSmoke");
            bool infectedAppearanceSmoke=System.Array.Exists(System.Environment.GetCommandLineArgs(),v=>v=="-infectedAppearanceSmoke");
            bool journalLayoutSmoke=System.Array.Exists(System.Environment.GetCommandLineArgs(),v=>v=="-journalLayoutSmoke");
            bool communityAidSmoke=System.Array.Exists(System.Environment.GetCommandLineArgs(),v=>v=="-communityAidSmoke");
            bool infectedAcousticsSmoke=System.Array.Exists(System.Environment.GetCommandLineArgs(),v=>v=="-infectedAcousticsSmoke");
            bool facadeConditionSmoke=System.Array.Exists(System.Environment.GetCommandLineArgs(),v=>v=="-facadeConditionSmoke");
            bool fixtureWearSmoke=System.Array.Exists(System.Environment.GetCommandLineArgs(),v=>v=="-fixtureWearSmoke");
            bool sceneryClearanceSmoke=System.Array.Exists(System.Environment.GetCommandLineArgs(),v=>v=="-sceneryClearanceSmoke");
            bool originAccessoriesSmoke=System.Array.Exists(System.Environment.GetCommandLineArgs(),v=>v=="-originAccessoriesSmoke");
            bool companionFormationSmoke=System.Array.Exists(System.Environment.GetCommandLineArgs(),v=>v=="-companionFormationSmoke");
            bool pumpBlackoutSmoke=System.Array.Exists(System.Environment.GetCommandLineArgs(),v=>v=="-pumpBlackoutSmoke");
            bool characterOriginsSmoke=System.Array.Exists(System.Environment.GetCommandLineArgs(),v=>v=="-characterOriginsSmoke");
            bool skillPointsSmoke=System.Array.Exists(System.Environment.GetCommandLineArgs(),v=>v=="-skillPointsSmoke");
            bool courierDistressSmoke=System.Array.Exists(System.Environment.GetCommandLineArgs(),v=>v=="-courierDistressSmoke");
            bool landmarkTracesSmoke=System.Array.Exists(System.Environment.GetCommandLineArgs(),v=>v=="-landmarkTracesSmoke");
            bool streetTracesSmoke=System.Array.Exists(System.Environment.GetCommandLineArgs(),v=>v=="-streetTracesSmoke");
            bool vietnameseSmoke=System.Array.Exists(System.Environment.GetCommandLineArgs(),v=>v=="-vietnameseSmoke");
            bool fieldArsenalSmoke=System.Array.Exists(System.Environment.GetCommandLineArgs(),v=>v=="-fieldArsenalSmoke");
            bool storyCampaignSmoke=System.Array.Exists(System.Environment.GetCommandLineArgs(),v=>v=="-storyCampaignSmoke");
            bool apocalypseDetailSmoke=System.Array.Exists(System.Environment.GetCommandLineArgs(),v=>v=="-apocalypseDetailSmoke");
            bool ambienceSmoke=System.Array.Exists(System.Environment.GetCommandLineArgs(),v=>v=="-ambienceSmoke");
            bool regionalRecoverySmoke=System.Array.Exists(System.Environment.GetCommandLineArgs(),v=>v=="-regionalRecoverySmoke");
            bool districtReserveSmoke=System.Array.Exists(System.Environment.GetCommandLineArgs(),v=>v=="-districtReserveSmoke");
            bool physicalRaidSmoke=System.Array.Exists(System.Environment.GetCommandLineArgs(),v=>v=="-physicalRaidSmoke");
            bool guardReconSmoke=System.Array.Exists(System.Environment.GetCommandLineArgs(),v=>v=="-guardReconSmoke");
            bool settlementCourierSmoke=System.Array.Exists(System.Environment.GetCommandLineArgs(),v=>v=="-settlementCourierSmoke");
            bool forestWildlifeSmoke=System.Array.Exists(System.Environment.GetCommandLineArgs(),v=>v=="-forestWildlifeSmoke");
            bool passageSiegeSmoke=System.Array.Exists(System.Environment.GetCommandLineArgs(),v=>v=="-passageSiegeSmoke");
            bool pondHydrologySmoke=System.Array.Exists(System.Environment.GetCommandLineArgs(),v=>v=="-pondHydrologySmoke");
            bool mercyClinicSmoke=System.Array.Exists(System.Environment.GetCommandLineArgs(),v=>v=="-mercyClinicSmoke");
            bool residentTraumaSmoke=System.Array.Exists(System.Environment.GetCommandLineArgs(),v=>v=="-residentTraumaSmoke");
            bool passengersSmoke=System.Array.Exists(System.Environment.GetCommandLineArgs(),v=>v=="-passengersSmoke");
            bool merchantTrustSmoke=System.Array.Exists(System.Environment.GetCommandLineArgs(),v=>v=="-merchantTrustSmoke");
            bool waterGridSmoke=System.Array.Exists(System.Environment.GetCommandLineArgs(),v=>v=="-waterGridSmoke");
            bool hikerSmoke=System.Array.Exists(System.Environment.GetCommandLineArgs(),v=>v=="-hikerSmoke");
            bool regionalSmoke=System.Array.Exists(System.Environment.GetCommandLineArgs(),v=>v=="-regionalSmoke");
            bool stairAgentsSmoke=System.Array.Exists(System.Environment.GetCommandLineArgs(),v=>v=="-stairAgentsSmoke");
            bool stairSmoke=System.Array.Exists(System.Environment.GetCommandLineArgs(),v=>v=="-stairSmoke");
            bool companionNeedsSmoke=System.Array.Exists(System.Environment.GetCommandLineArgs(),v=>v=="-companionNeedsSmoke");
            bool mireSmoke=System.Array.Exists(System.Environment.GetCommandLineArgs(),v=>v=="-mireSmoke");
            bool shadeSmoke=System.Array.Exists(System.Environment.GetCommandLineArgs(),v=>v=="-shadeSmoke");
            bool mistSmoke=System.Array.Exists(System.Environment.GetCommandLineArgs(),v=>v=="-mistSmoke");
            bool orchardFruitSmoke=System.Array.Exists(System.Environment.GetCommandLineArgs(),v=>v=="-orchardFruitSmoke");
            bool nightWatchSmoke=System.Array.Exists(System.Environment.GetCommandLineArgs(),v=>v=="-nightWatchSmoke");
            bool processionSmoke=System.Array.Exists(System.Environment.GetCommandLineArgs(),v=>v=="-processionSmoke");
            bool guideSmoke=System.Array.Exists(System.Environment.GetCommandLineArgs(),v=>v=="-guideSmoke");
            bool gazeSmoke=System.Array.Exists(System.Environment.GetCommandLineArgs(),v=>v=="-gazeSmoke");
            bool merchantBehaviorSmoke=System.Array.Exists(System.Environment.GetCommandLineArgs(),v=>v=="-merchantBehaviorSmoke");
            bool fieldCampSmoke=System.Array.Exists(System.Environment.GetCommandLineArgs(),v=>v=="-fieldCampSmoke");
            bool barterSmoke=System.Array.Exists(System.Environment.GetCommandLineArgs(),v=>v=="-barterSmoke");
            bool fishingSmoke=System.Array.Exists(System.Environment.GetCommandLineArgs(),v=>v=="-fishingSmoke");
            bool railYard=System.Array.Exists(System.Environment.GetCommandLineArgs(),v=>v=="-railYardSmoke");
            bool residentGrowth=System.Array.Exists(System.Environment.GetCommandLineArgs(),s=>s=="-residentGrowthSmoke");
            bool skills=System.Array.Exists(System.Environment.GetCommandLineArgs(),s=>s=="-skillsSmoke");
            bool foxglove=System.Array.Exists(System.Environment.GetCommandLineArgs(),s=>s=="-foxgloveSmoke");
            bool urbanInfected=System.Array.Exists(System.Environment.GetCommandLineArgs(),s=>s=="-urbanInfectedSmoke");
            bool forestGoods=System.Array.Exists(System.Environment.GetCommandLineArgs(),s=>s=="-forestGoodsSmoke");
            bool alarms=System.Array.Exists(System.Environment.GetCommandLineArgs(),s=>s=="-alarmsSmoke");
            bool wounds=System.Array.Exists(System.Environment.GetCommandLineArgs(),s=>s=="-woundsSmoke");
            bool crows=System.Array.Exists(System.Environment.GetCommandLineArgs(),s=>s=="-crowsSmoke");
            bool crewSalvage=System.Array.Exists(System.Environment.GetCommandLineArgs(),s=>s=="-crewSalvageSmoke");
            bool weather=System.Array.Exists(System.Environment.GetCommandLineArgs(),s=>s=="-weatherSmoke");
            bool companion=System.Array.Exists(System.Environment.GetCommandLineArgs(),s=>s=="-companionSmoke");
            bool roadside=System.Array.Exists(System.Environment.GetCommandLineArgs(),s=>s=="-roadsideSmoke");
            bool distraction=System.Array.Exists(System.Environment.GetCommandLineArgs(),s=>s=="-distractionSmoke");
            bool fieldBehavior=System.Array.Exists(System.Environment.GetCommandLineArgs(),s=>s=="-fieldBehaviorSmoke");
            bool reedwater=System.Array.Exists(System.Environment.GetCommandLineArgs(),s=>s=="-reedwaterSmoke");
            bool expansion=System.Array.Exists(System.Environment.GetCommandLineArgs(),s=>s=="-expansionSmoke");
            bool campus=System.Array.Exists(System.Environment.GetCommandLineArgs(),s=>s=="-campusSmoke");
            bool police=System.Array.Exists(System.Environment.GetCommandLineArgs(),s=>s=="-policeSmoke");
            bool station=System.Array.Exists(System.Environment.GetCommandLineArgs(),s=>s=="-fireStationSmoke");
            bool reel=System.Array.Exists(System.Environment.GetCommandLineArgs(),s=>s=="-wheelReplay");
            bool roadTest=reel || System.Array.Exists(System.Environment.GetCommandLineArgs(),s=>s=="-motorSmoke");
            if(!schoolPersonalSmoke && !vergeGrowthSmoke && !fatiguePoseSmoke && !coldChainReportSmoke && !gasStationFrontSmoke && !roamingCodeSmoke && !gardenDroughtSmoke && !willowPlaygroundSmoke && !residentFrostGripSmoke && !mixedArrivalSmoke && !morganLunchSmoke && !maraFollowSmoke && !playerDressingSmoke && !irisExitSmoke && !calderMillSmoke && !eliWeatherSmoke && !fittedWheelSmoke && !noaWinterSmoke && !residentShelterPoseSmoke && !birchGroundLitterSmoke && !blackridgeServiceSmoke && !civilianSeamSmoke && !collectorDetailSmoke && !windshieldWiperSmoke && !residentColdRestSmoke && !alderPaperMapSmoke && !infectedFrostGripSmoke && !seasonalPondSmoke && !mechanicsPracticeSmoke && !gardeningPracticeSmoke && !fitnessPracticeSmoke && !gutterRunoffSmoke && !infectedPostureSmoke && !infectedTrackSmoke && !frostPrintSmoke && !mudTracksSmoke && !seasonalForageSmoke && !seasonalBirchSmoke && !seasonalArrivalSmoke && !winterArrivalSmoke && !infectedCaptionSmoke && !moodConversationSmoke && !seededScavengingSmoke && !exposureStrainSmoke && !inezRouteSmoke && !policeInteriorDetailSmoke && !shorelineStationSmoke && !frostGripSmoke && !naturalForestSmoke && !frostFootstepsSmoke && !calderStationSmoke && !mercyCubicleSmoke && !foodPreservationSmoke && !coldRoomsSmoke && !woodlandDayAudioSmoke && !morganLiningSmoke && !noaWaystationSmoke && !stackTransferSmoke && !inventorySortSmoke && !winterFrostSmoke && !infectedFabricPatternSmoke && !irisDeliverySmoke && !residentHydrationHabitSmoke && !sleepQualitySmoke && !napSmoke && !originFabricDetailSmoke && !morganRefugeSmoke && !cookingPracticeSmoke && !scavengedHomesSmoke && !bathWaterSmoke && !residentialDrainageSmoke && !eliBackupShiftSmoke && !woundRegionsSmoke && !residentialRoofSmoke && !ambientPopulationSmoke && !morganSurfaceSmoke && !maraLivingWardSmoke && !footstepSurfaceSmoke && !staggeredFeederSmoke && !appleFreshnessSmoke && !orchardHenReportSmoke && !infectedTemperamentSmoke && !palisadeBracingSmoke && !seasonalGardenSmoke && !fortInteriorDressingSmoke && !playerMoodSmoke && !orchardHenSmoke && !residentialMainsSmoke && !venisonFreshnessSmoke && !craftingLedgerSmoke && !challengeStartsSmoke && !countySeasonSmoke && !shelterRefrigerationSmoke && !playerThreatStressSmoke && !rawFishFreshnessSmoke && !infectedVocalSmoke && !fortAshfallSmoke && !infectedModelDiversitySmoke && !marcusWatchSmoke && !basinFlowSmoke && !callerRelaySmoke && !vehicleRainSmoke && !openBobSmoke && !healthyBlinkSmoke && !irisAuditSmoke && !gardenDetailSmoke && !followerBreakSmoke && !vehicleRouteSmoke && !surveyedRouteSmoke && !generatorServiceSmoke && !adultFaceSmoke && !linhGardenSmoke && !civilianCoverSmoke && !neighborAppearanceSmoke && !strapRouteSmoke && !listenerOrientSmoke && !expertMendingSmoke && !residentialFloorWearSmoke && !regentVigilSmoke && !fittedAdultSmoke && !bloodTraceSmoke && !prisonReviewSmoke && !weatherwiseTalentSmoke && !openFringeSmoke && !vehicleBodyDetailSmoke && !pondSurveySmoke && !residentMealBreakSmoke && !trainingNotesSmoke && !roleWardrobeSmoke && !responseEngineSmoke && !residentWaterBreakSmoke && !nutritionTalentSmoke && !craftedAccessoriesSmoke && !characterPhysiqueSmoke && !readingCornerSmoke && !residentSocialSmoke && !blazeAftermathSmoke && !practiceGuideSmoke && !characterHairSmoke && !personalBondsSmoke && !residentRainRestSmoke && !interiorLampSmoke && !weatherOutlookSmoke && !recoveryEpilogueSmoke && !characterPreviewSmoke && !campConstructionSmoke && !residentHeatSmoke && !garmentConditionSmoke && !muddyBootLookSmoke && !playerWetLookSmoke && !curtainSightSmoke && !pointLedgerSmoke && !flightReliefSmoke && !radioLureSmoke && !streetWeatherSmoke && !regionalFacilityArchitectureSmoke && !ridgeWaterServiceSmoke && !objectiveFilterSmoke && !objectiveInboxSmoke && !medicalAppealSmoke && !mapNoteCategorySmoke && !mapIndexSmoke && !stairTrafficSmoke && !streamingPerformanceSmoke && !specializationsSmoke && !autoReliefSmoke && !woodlandWeatherSmoke && !companionAlertSmoke && !mealFreshnessSmoke && !vehicleConditionSmoke && !infectedFocusSmoke && !raidRecoverySmoke && !infectedCrowdSmoke && !infectedAppearanceSmoke && !journalLayoutSmoke && !communityAidSmoke && !infectedAcousticsSmoke && !facadeConditionSmoke && !fixtureWearSmoke && !sceneryClearanceSmoke && !originAccessoriesSmoke && !companionFormationSmoke && !pumpBlackoutSmoke && !characterOriginsSmoke && !skillPointsSmoke && !courierDistressSmoke && !landmarkTracesSmoke && !streetTracesSmoke && !vietnameseSmoke && !fieldArsenalSmoke && !storyCampaignSmoke && !apocalypseDetailSmoke && !ambienceSmoke && !regionalRecoverySmoke && !districtReserveSmoke && !physicalRaidSmoke && !guardReconSmoke && !settlementCourierSmoke && !forestWildlifeSmoke && !passageSiegeSmoke && !pondHydrologySmoke && !mercyClinicSmoke && !residentTraumaSmoke && !passengersSmoke && !merchantTrustSmoke && !waterGridSmoke && !hikerSmoke && !regionalSmoke && !stairAgentsSmoke && !stairSmoke && !companionNeedsSmoke && !mireSmoke && !shadeSmoke && !mistSmoke && !orchardFruitSmoke && !nightWatchSmoke && !processionSmoke && !guideSmoke && !gazeSmoke && !merchantBehaviorSmoke && !fieldCampSmoke && !barterSmoke && !fishingSmoke && !railYard && !residentGrowth && !skills && !foxglove && !urbanInfected && !forestGoods && !alarms && !wounds && !crows && !crewSalvage && !weather && !companion && !roadside && !distraction && !fieldBehavior && !reedwater && !expansion && !station && !police && !campus && !roadTest && !System.Array.Exists(System.Environment.GetCommandLineArgs(),s=>s=="-fieldSmoke"))yield break;
            Application.runInBackground=true;
            // The disposable smoke keyboard must remain enabled even when the owner uses another Mac app.
            // Ordinary gameplay retains the configured input focus behavior.
            InputSystem.settings.backgroundBehavior=InputSettings.BackgroundBehavior.IgnoreFocus;
            smoke=true;
            string output=Path.Combine(Application.temporaryCachePath,"FieldSmoke");
            Directory.CreateDirectory(output);
            Debug.Log("Field captures "+output);
            var kb=InputSystem.AddDevice<Keyboard>();smokeKeyboard=kb;
            InputSystem.QueueStateEvent(kb,new KeyboardState());yield return null;yield return null;
            IEnumerator KeyTap(Key key)
            {
                // Give a newly entered scene one neutral frame and explicitly
                // select the disposable virtual keyboard before a press.
                kb.MakeCurrent();InputSystem.QueueStateEvent(kb,new KeyboardState());yield return null;
                kb.MakeCurrent();InputSystem.QueueStateEvent(kb,new KeyboardState(key));yield return null;
                InputSystem.QueueStateEvent(kb,new KeyboardState());yield return null;
            }
            IEnumerator KeyUntil(Key key,System.Func<bool> observed)
            {
                // An isolated virtual keyboard can miss a press on a scene/UI transition.
                // Retry only if its actual state change has not happened (never toggle twice).
                for(int i=0;i<3&&!observed();i++)
                {
                    if(i>0)Debug.Log("Field input retry "+key+" attempt "+(i+1)+" focused="+Application.isFocused+" keyboardEnabled="+kb.enabled+" mode="+mode+" health="+game.health);
                    yield return KeyTap(key);yield return null;
                }
            }
            // Gameplay simulation caps a single step at 50ms. Observe the real
            // completed state instead of assuming wall-clock delay equals
            // simulated time on a loaded Mac. Never advance the model here.
            IEnumerator WaitObserved(System.Func<bool> done,float budget,string label)
            {
                float deadline=Time.realtimeSinceStartup+budget;
                while(!done()&&Time.realtimeSinceStartup<deadline)yield return null;
                if(!done())Debug.LogWarning("Field observed-state deadline expired: "+label);
            }
            IEnumerator Capture(string name,float delay=.36f)
            {
                yield return new WaitForSecondsRealtime(delay);
                yield return new WaitForEndOfFrame();
                var frame=ScreenCapture.CaptureScreenshotAsTexture();
                File.WriteAllBytes(Path.Combine(output,name+".png"),frame.EncodeToPNG());Destroy(frame);
                Debug.Log("Field check "+name+" "+mode+" "+game.Drawn+" magazine "+game.rounds);
            }
            if(cookingPracticeSmoke)
            {
                void Require(bool ok,string why){if(ok)return;Debug.LogError("Cooking practice smoke failed: "+why);inRun=false;RequestOrderlyExit(1);throw new System.InvalidOperationException(why);}
                var g=CookingPracticeChecks.OakOven(out var oven);bool old=prefs.vi;prefs.vi=false;Enter(g);zoom=4.3f;
                bool Approach()
                {
                    for(float radius=.75f;radius<1.9f;radius+=.15f)for(int k=0;k<32;k++)
                    {
                        float a=k*Mathf.PI/16,x=oven.X+radius*Mathf.Cos(a),z=oven.Z+radius*Mathf.Sin(a);
                        if(!oven.house.Contains(x,z))continue;
                        g.X=g.CameraX=x;g.Z=g.CameraZ=z;g.Plant();g.Refresh(true);g.Travel(0);
                        if(g.obstacles.Exists(b=>b.Overlaps(x,z))||!g.Revealed(oven.house,oven.X,oven.Z))continue;
                        Present();if(choices.Contains(oven))return true;
                    }
                    return false;
                }
                Require(Approach(),"actual nearby powered oven/context");
                for(int i=0;i<choices.Count*3+3&&(!context||focus!=oven);i++)yield return KeyTap(Key.Q);
                Require(context&&focus==oven&&System.Linq.Enumerable.Contains(oven.Actions(g),"Cook"),"actual visible Cook action");
                yield return Capture("CookingOvenEN",.12f);
                int xp=g.SkillXP(PlayerSkill.Cooking);
                for(int i=0;i<5;i++)
                {
                    Require(g.bag.Add(Item.Food),"finite test bean input");
                    int meals=g.bag.Count(Item.Ration),food=g.bag.Count(Item.Food),duration=g.CookingMinutes(10);
                    float before=g.MealNow;ActOn(oven,"Cook");
                    Require(g.bag.Count(Item.Food)==food-1&&g.bag.Count(Item.Ration)==meals+1&&Mathf.Abs(g.MealNow-before-duration)<.02f&&g.SkillXP(PlayerSkill.Cooking)==xp+i+1,"actual visible action handler pays one bean and produces one meal");
                    g.bag.Take(Item.Ration);
                }
                Require(g.SkillRank(PlayerSkill.Cooking)==1&&g.CookingMinutes(10)==9&&g.SkillDaily(PlayerSkill.Cooking)==5,"real earned rank and daily cap");
                context=false;yield return KeyUntil(Key.H,()=>mode==ScreenMode.Record);skillsOpen=true;yield return null;specializationsOpen=false;pointLedgerOpen=false;practiceGuideOpen=true;practiceGuideSkill=PlayerSkill.Cooking;
                yield return Capture("CookingPracticeEN",.12f);prefs.vi=true;
                Require(Tr("Cooking")!="Cooking"&&Tr(SkillPracticeGuide.RankEffect(PlayerSkill.Cooking))!=SkillPracticeGuide.RankEffect(PlayerSkill.Cooking),"Vietnamese guide labels");
                yield return Capture("CookingPracticeVI",.12f);
                string path=Path.Combine(output,"cooking-practice-smoke.json");
                try{Require(SaveSlots.Write(path,g),"disposable save");var copy=SaveSlots.Read(path);Require(copy!=null&&copy.SkillXP(PlayerSkill.Cooking)==5&&copy.SkillDaily(PlayerSkill.Cooking)==5&&copy.CookingMinutes(10)==9&&copy.skillExperience.Length==3,"persist actual rank and legacy arrays");}
                finally{if(File.Exists(path))File.Delete(path);}
                prefs.vi=old;Debug.Log("Cooking practice smoke PASS: visible oven action, paid timed meals, rank and cap, bilingual guide, disposable save");inRun=false;RequestOrderlyExit();yield break;
            }
            if(morganRefugeSmoke)
            {
                void Require(bool ok,string why){if(ok)return;Debug.LogError("Morgan refuge smoke failed: "+why);inRun=false;RequestOrderlyExit(1);throw new System.InvalidOperationException(why);}
                Show(ScreenMode.New);scareMode=false;selectedPopulation=AmbientPopulation.Standard;selectedStartChallenge=StartChallenge.Standard;
                selectedOrigin=SurvivorOrigin.Morgan;nameField=SurvivorBackground.Name(selectedOrigin);Begin();var g=game;g.enemies.Clear();g.silence=999;
                Require(g.Origin==SurvivorOrigin.Morgan&&g.callsign=="Morgan","actual chosen Morgan and callsign");
                void At(float x,float z,int level=0){g.X=g.CameraX=x;g.Z=g.CameraZ=z;g.level=level;g.climb=0;g.Refresh(true);g.Travel(0);g.Plant();g.enemies.Clear();}
                void Use(Fitting o,string action){At(o.X,o.Z-.65f,o.house.Level);g.Act(o,action);g.Progress();}
                var school=g.ByKey(Parcel.School);var note=school.items.Find(o=>o.label==Parcel.ClassFile);
                var gate=school.above.items.Find(o=>o.label=="Class 2B barricade");var desk=school.above.items.Find(o=>o.label=="Student desk");
                Use(note,"Inspect");Require(g.PersonalStoryStage==1&&g.classKey&&!g.MorganRefugeDiscovered,"real first principal file, no early second");
                Use(gate,"Release");Require(g.PersonalStoryStage==2&&!gate.state.locked,"actual classroom gate");
                if(!desk.state.open)Use(desk,"Open");Use(desk,"Search");for(int i=0;i<100&&!desk.state.searched;i++){g.Step(0,0,false,false,false,.05f);g.Progress();}
                Require(desk.state.searched&&g.PersonalStoryStage==3&&!g.FilePersonalStory(),"actual finite classroom search and no remote first report");
                At(0,0);int before=g.MissionSkillPoints;Require(g.FilePersonalStory()&&g.PersonalStoryCompleted&&g.MissionSkillPoints==before+3&&!g.MorganRefugeDiscovered,"first report actual home, one reward");
                g.Claim();g.Claim();Require(g.camp.claimed,"actual starting claim");g.camp.nextRaid=99;
                At(-2,-6);g.Salvage();At(5,-4);g.Salvage();Require(g.bag.Count(Item.Wood)==6&&g.bag.Count(Item.Parts)==5,"actual finite timber and road crew salvage");
                Use(note,"Inspect");Require(g.MorganRefugeActive&&g.morganRefugeStatus==Expedition.MorganRefugeOpen,"second chapter after actual reinspection");
                Show(ScreenMode.Journal);yield return null;Require(personalPage&&maraSecondPage,"actual automatic second chapter selection on Show");
                bool old=prefs.vi;prefs.vi=false;yield return Capture("MorganClassroomRefugeEN",.12f);prefs.vi=true;Require(Tr("A classroom refuge")!="A classroom refuge","actual Vietnamese title");yield return Capture("MorganClassroomRefugeVI",.12f);prefs.vi=old;
                Require(g.TrackMorganRefuge()&&g.Destination(out float tx,out float tz)&&tx==school.Find(Fixture.Door).X&&tz==school.Find(Fixture.Door).Z,"actual tracked school entrance");
                Require(System.Linq.Enumerable.Any(ObjectiveInbox.Build(g),r=>r.Kind==ObjectiveInboxKind.MorganRefuge&&r.Tracked),"actual personal inbox");
                Show(ScreenMode.Map);CenterMap(school.x,school.z);yield return Capture("MorganRefugeMap",.12f);Show(ScreenMode.Play);
                At(school.x,school.z);Require(g.Establish().Contains("claimed")&&g.Current.id==Parcel.School,"actual secured school claim");g.Current.nextRaid=99;
                Installation bunk=null;
                foreach(int side in new[]{-1,1})for(float dx=9;dx<=11.5f&&bunk==null;dx+=.5f)for(float dz=-5;dz<=5&&bunk==null;dz+=1)
                {
                    var candidate=new Installation{kind=Facility.Bunk,bay=0,placed=true,worldX=school.x+side*dx,worldZ=school.z+dz};
                    if(g.CheckSite(candidate)=="")bunk=candidate;
                }
                Require(bunk!=null,"actual legal outdoor site and reachable route");
                int wood=g.bag.Count(Item.Wood),scrap=g.bag.Count(Item.Parts);
                Require(g.PlaceSite(bunk).StartsWith("Materials committed")&&g.bag.Count(Item.Wood)==wood-3&&g.bag.Count(Item.Parts)==scrap-1&&g.MorganRefugeBunk==bunk&&!g.MorganRefugeReady,"actual paid but unfinished bunk");
                Require(g.Destination(out tx,out tz)&&tx==bunk.X&&tz==bunk.Z,"actual bunk marker");
                for(int i=0;i<8&&bunk.work>0;i++)g.Construct(bunk,"Work");Require(bunk.Ready&&g.MorganRefugeReady&&g.Current.Capacity>=3,"actual completed capacity");
                At(bunk.X+1.4f,bunk.Z);Present();yield return Capture("MorganActualWillowBunk",.12f);
                Use(note,"Inspect");Require(g.MorganCanFilePrepared&&!g.MorganCanFileOccupied,"actual safe principal report, no fabricated occupant");Show(ScreenMode.Journal);yield return null;Require(personalPage&&maraSecondPage,"ready personal chapter selected");
                prefs.vi=false;yield return Capture("MorganPreparedRefugeReadyEN",.12f);prefs.vi=true;yield return Capture("MorganPreparedRefugeReadyVI",.12f);prefs.vi=old;
                string path=Path.Combine(output,"morgan-classroom-refuge-smoke-save.json");try
                {
                    Require(SaveSlots.Write(path,g),"actual disposable ready save");var copy=SaveSlots.Read(path);
                    Require(copy!=null&&copy.callsign=="Morgan"&&copy.MorganRefugeReady&&copy.MorganCanFilePrepared&&copy.tracking==Expedition.MorganRefugeTracking,"actual paid capacity and tracker persisted");
                    Enter(copy);g=game;Show(ScreenMode.Journal);yield return null;Require(personalPage&&maraSecondPage,"restored chapter automatically selected");
                    int points=g.MissionSkillPoints,xp=g.SkillXP(PlayerSkill.Workshop);Require(g.FileMorganRefuge(false)=="Refuge prepared report filed"&&g.MissionSkillPoints==points&&g.SkillXP(PlayerSkill.Workshop)==xp&&g.tracking==0,"actual prepared historical report no reward");
                    yield return Capture("MorganPreparedRefugeHistorical",.12f);
                    copy=SaveSlots.Read(path);Require(copy!=null&&copy.MorganRefugeReady,"reload tested ready state for alternate choice");Enter(copy);g=game;
                    school=g.ByKey(Parcel.School);note=school.items.Find(o=>o.label==Parcel.ClassFile);var refuge=g.MorganRefugeBase;var maya=g.ReadingMaya;
                    At(maya.x,maya.z-.35f,maya.level);g.selectedCamp=refuge.id;g.Recruit(maya,"Talk");int water=g.bag.Count(Item.Water);
                    Require(g.Recruit(maya,"Help")=="Ready to travel"&&g.bag.Count(Item.Water)==water-1,"actual paid Maya rescue");g.Recruit(maya,"Follow");
                    Require(maya.escort&&maya.homeId==refuge.id,"real escort to actual Willow settlement");
                    maya.level=0;maya.x=refuge.GateX;maya.z=refuge.GateZ;At(refuge.GateX,refuge.GateZ);
                    for(int i=0;i<100&&!maya.joined;i++)g.Step(0,0,false,false,false,.05f);
                    Require(maya.joined&&!maya.escort&&maya.homeId==refuge.id,"actual Step registers final escort arrival");
                    Use(note,"Inspect");Require(g.MorganCanFileOccupied&&g.MorganRefugeOccupant==maya,"actual local settled living resident");
                    Show(ScreenMode.Journal);yield return null;Require(personalPage&&maraSecondPage,"occupied report real visible personal page");
                    points=g.MissionSkillPoints;xp=g.SkillXP(PlayerSkill.Workshop);Require(g.FileMorganRefuge(true)=="Refuge occupied report filed"&&g.morganRefugeResident==maya.id&&g.MissionSkillPoints==points&&g.SkillXP(PlayerSkill.Workshop)==xp&&g.tracking==0,"actual occupied historical branch with no extra reward");
                    prefs.vi=false;yield return Capture("MorganOccupiedRefugeHistoricalEN",.12f);prefs.vi=true;yield return Capture("MorganOccupiedRefugeHistoricalVI",.12f);prefs.vi=old;
                    Require(SaveSlots.Write(path,g),"actual historical save");copy=SaveSlots.Read(path);
                    Require(copy!=null&&copy.callsign=="Morgan"&&copy.PersonalStoryCompleted&&copy.morganRefugeStatus==Expedition.MorganRefugeOccupied&&copy.morganRefugeResident==maya.id&&copy.FileMorganRefuge(true)=="Willow refuge report already filed","actual resident report survives, no repeat");
                }finally{prefs.vi=old;if(File.Exists(path))File.Delete(path);}
                Debug.Log("Morgan refuge smoke PASS: actual original roll call, real claim/salvage and paid reachable bunk, EN/VI automatic Journal/map, real Maya escort, both historical reports and disposable saves");inRun=false;RequestOrderlyExit();yield break;
            }
            if(originFabricDetailSmoke)
            {
                void Require(bool ok,string why){if(ok)return;Debug.LogError("Origin fabric detail smoke failed: "+why);inRun=false;RequestOrderlyExit(1);throw new System.InvalidOperationException(why);}
                SkinnedMeshRenderer Part(string name)
                {
                    var actual=GameObject.Find("Survivor");
                    if(actual)foreach(var r in actual.GetComponentsInChildren<SkinnedMeshRenderer>(true))if(r.name==name)return r;
                    return null;
                }
                void Verify(SurvivorOrigin origin)
                {
                    var garment=Part(OriginOutfitAppearance.MeshName(OriginOutfitAppearance.Base(origin)));
                    Require(garment&&garment.gameObject.activeSelf&&garment.sharedMesh&&survivor.ActiveUpperGarment==OriginOutfitAppearance.Base(origin),"actual fitted garment "+origin);
                    var mat=garment.sharedMaterial;string name=mat.name;
                    Require(OriginFabricDetailAppearance.Supported(name)&&mat.IsKeywordEnabled("_NORMALMAP")&&mat.GetTexture("_BaseMap")&&mat.GetTexture("_BumpMap")==Resources.Load<Texture2D>("Art/Maps/"+OriginFabricDetailAppearance.NormalMap(name)),"actual original albedo plus derived detail normal "+origin);
                    var block=new MaterialPropertyBlock();garment.GetPropertyBlock(block,0);
                    Require(Mathf.Abs(block.GetFloat("_BumpScale")-.93f)<.001f,"actual indexed detail strength "+origin);
                    var body=Part("Body");Require(body&&survivor.ActiveFace.Equals(OriginFaceGeometry.Profile(origin))&&survivor.VisibleHairCount==1,"actual identity mesh and hair "+origin);
                    int skin=System.Array.FindIndex(body.sharedMaterials,m=>m.name=="Skin");Require(skin>=0,"actual skin slot");
                    body.GetPropertyBlock(block,skin);Require(Mathf.Abs(block.GetFloat("_Smoothness")-OriginFabricDetailAppearance.SkinGloss(origin))<.001f&&Mathf.Abs(block.GetFloat("_BumpScale")-OriginHeadAppearance.NormalStrength("Skin",origin))<.001f,"actual matte skin and preserved original source normal "+origin);
                    var hair=Part(OriginHeadAppearance.MeshName(survivor.ActiveHair));Require(hair&&hair.gameObject.activeSelf,"actual healthy hairstyle "+origin);
                    hair.GetPropertyBlock(block,0);Require(Mathf.Abs(block.GetFloat("_Smoothness")-OriginFabricDetailAppearance.HairGloss(origin))<.001f,"actual matte hair "+origin);
                }
                IEnumerator SaveActualPortrait(string name)
                {
                    // The existing true portrait camera, same skinned actor
                    // and isolated stage lights, framed at chest/face.
                    yield return Portrait(false);
                    Require(portrait&&portrait.IsCreated()&&portraitCamera&&!portraitCamera.enabled&&System.Array.TrueForAll(portraitStudioLights,l=>l&&!l.enabled),"actual cleaned-up portrait render");
                    var old=RenderTexture.active;RenderTexture.active=portrait;
                    var frame=new Texture2D(portrait.width,portrait.height,TextureFormat.RGBA32,false);
                    frame.ReadPixels(new Rect(0,0,portrait.width,portrait.height),0,0);frame.Apply();
                    RenderTexture.active=old;File.WriteAllBytes(Path.Combine(output,name+".png"),frame.EncodeToPNG());Destroy(frame);
                }
                Show(ScreenMode.Character);
                foreach(var origin in new[]{SurvivorOrigin.ClinicAide,SurvivorOrigin.Projectionist,SurvivorOrigin.ForestSurveyor})
                {
                    OpenCharacterPreview(origin);for(int i=0;i<60&&!characterPreviewReady;i++)yield return null;
                    Require(characterPreviewReady,"actual wardrobe preview ready "+origin);Verify(origin);
                    yield return Capture("RefinedOutfit_"+origin,.10f);
                    yield return SaveActualPortrait("RefinedFabricChest_"+origin);
                    ToggleCharacterPreviewDetail();for(int i=0;i<60&&!characterPreviewReady;i++)yield return null;
                    Require(characterPreviewReady&&characterPreviewClose,"actual face preview ready "+origin);
                    Verify(origin);yield return Capture("RefinedFace_"+origin,.10f);
                    CloseCharacterPreview();
                }
                // Actual gameplay renderer, not only menu. Wetness preserves
                // the existing material/normal and the exact dry role palette.
                var noaRun=new Expedition{scares=false,silence=999,minutes=740};noaRun.enemies.Clear();
                Require(noaRun.ChooseOrigin(SurvivorOrigin.ForestSurveyor),"actual Noa run");Enter(noaRun);zoom=4.5f;Present();
                Verify(SurvivorOrigin.ForestSurveyor);
                var hoodie=Part("Cloth_hoodie");var original=hoodie.sharedMaterial;var dry=new MaterialPropertyBlock();hoodie.GetPropertyBlock(dry,0);
                noaRun.wetness=82;Present();var wet=new MaterialPropertyBlock();hoodie.GetPropertyBlock(wet,0);
                Require(survivor.PlayerWetLook==FabricWetLook.Soaked&&hoodie.sharedMaterial==original&&Mathf.Abs(wet.GetFloat("_BumpScale")-dry.GetFloat("_BumpScale"))<.001f&&wet.GetColor("_BaseColor").r<dry.GetColor("_BaseColor").r,"actual rain state keeps normal and darkens the genuine hoodie");
                Show(ScreenMode.Record);yield return Capture("RefinedNoaActualWetRecord",.12f);
                noaRun.wetness=0;Present();hoodie.GetPropertyBlock(wet,0);Require(survivor.PlayerWetLook==FabricWetLook.Dry&&wet.GetColor("_BaseColor")==dry.GetColor("_BaseColor"),"actual drying restores exact detailed fabric");
                Debug.Log("Origin fabric detail smoke PASS: actual Mara/Inez shirts and Noa hoodie derived source normals, independent full and chest renders, matte actual skin/hair, original geometry and actual wet/dry");
                inRun=false;RequestOrderlyExit();yield break;
            }
            if(residentHydrationHabitSmoke)
            {
                void Require(bool ok,string why){if(ok)return;Debug.LogError("Resident hydration habit smoke failed: "+why);inRun=false;RequestOrderlyExit(1);throw new System.InvalidOperationException(why);}
                var g=ResidentHydrationHabitChecks.Worksite(out var early,out var late);bool old=prefs.vi;prefs.vi=false;Enter(g);
                g.Step(0,0,false,false,false,.05f);
                Require(early.waterBreakState==1&&late.waterBreakState==0&&g.camp.water==2,"same thirst, different actual local travel plans");
                for(int i=0;i<260&&early.waterBreakState!=2;i++){float x=early.x,z=early.z;g.Step(0,0,false,false,false,.05f);Require(early.Gap(x,z)<.40f&&!g.obstacles.Exists(b=>b.Overlaps(early.x,early.z)),"real collision-respecting path");}
                Require(early.waterBreakState==2&&early.activity=="Drinking water"&&g.camp.water==1&&late.waterBreakState==0,"early Emily consumes one real litre, Daniel continues work");Present();yield return Capture("EarlyHydrationWorksite",.12f);
                yield return KeyUntil(Key.N,()=>mode==ScreenMode.Camp);Require(mode==ScreenMode.Camp,"actual camp key");section=3;SelectMember(early.id);yield return Capture("EarlyHydrationHabitEN",.12f);
                prefs.vi=true;Require(Tr(early.HydrationHabitLabel)!=early.HydrationHabitLabel&&Tr(late.HydrationHabitLabel)!=late.HydrationHabitLabel,"localized roster habits");yield return Capture("EarlyHydrationHabitVI",.12f);
                SelectMember(late.id);yield return Capture("LaterHydrationHabitVI",.12f);Show(ScreenMode.Play);
                late.thirst=55;g.camp.carry=4.99f;g.Step(0,0,false,false,false,.05f);Require(late.waterBreakState==1&&g.camp.water==1,"later threshold actually queues");
                for(int i=0;i<360&&late.waterBreakState!=2;i++)g.Step(0,0,false,false,false,.05f);
                Require(late.waterBreakState==2&&g.camp.water==0&&late.thirst<12,"late Daniel consumes last real litre");Present();yield return Capture("LaterHydrationWorksite",.12f);
                prefs.vi=old;Debug.Log("Resident hydration habit smoke PASS: individual physical breaks, finite water, English/Vietnamese roster");inRun=false;RequestOrderlyExit();yield break;
            }
            if(irisDeliverySmoke)
            {
                void Require(bool ok,string why){if(ok)return;Debug.LogError("Iris delivery smoke failed: "+why);inRun=false;RequestOrderlyExit(1);throw new System.InvalidOperationException(why);}
                Show(ScreenMode.New);scareMode=false;selectedPopulation=AmbientPopulation.Standard;selectedStartChallenge=StartChallenge.Standard;
                selectedOrigin=SurvivorOrigin.Morgan;nameField=SurvivorBackground.Name(selectedOrigin);Begin();var g=game;
                g.enemies.Clear();g.silence=999;
                void At(int l,float x,float z){g.level=l;g.climb=0;g.X=g.CameraX=x;g.Z=g.CameraZ=z;g.Plant();g.Refresh(true);g.Travel(0);g.enemies.Clear();g.Progress();}
                void Use(Fitting f,string action){At(f.house.Level,f.X,f.Z-.7f);g.Act(f,action);g.Progress();}
                At(0,0,0);g.Claim();g.Claim();Require(g.camp.claimed,"actual home claimed");g.camp.nextRaid=99;
                var mallSite=g.ByKey(Parcel.Mall);var upper=mallSite.above;var security=upper.items.Find(o=>o.label==Parcel.Shutter);
                Use(upper.Find(Fixture.Panel),"Switch on");Use(upper.Find(Fixture.InnerDoor),"Open");Use(security,"Inspect");Require(g.shutterOverride&&!g.IrisDispatchDiscovered,"actual original power reset");
                var gate=mallSite.items.Find(o=>o.label=="Outfitters shutter");Use(gate,"Release");Require(!gate.state.locked,"original shutter released");
                At(0,mallSite.x,mallSite.z);g.Establish();var source=g.Current;source.nextRaid=99;Require(source.id==Parcel.Mall&&source.claimed,"actual claimed mall");
                var p=g.AuditIris;At(p.level,p.x,p.z-.8f);Require(g.TalkNear()==p,"actual Iris encounter");
                g.Recruit(p,"Talk");int food=g.bag.Count(Item.Food);Require(g.Recruit(p,"Help")=="Ready to travel"&&g.bag.Count(Item.Food)==food-1,"real paid rescue");
                g.Recruit(p,"Follow");Require(p.escort&&p.homeId==source.id,"actual Iris escort");
                p.level=0;p.x=source.GateX;p.z=source.GateZ;At(0,source.GateX,source.GateZ);for(int i=0;i<120&&!p.joined;i++)g.Step(0,0,false,false,false,1f/30);At(0,p.x+.7f,p.z);
                Require(p.joined&&g.IrisAuditActive&&!g.IrisDispatchDiscovered,"actual arrived resident and first audit");
                var cache=g.IrisAuditCache;if(!cache.state.open)Use(cache,"Open");if(!cache.state.searched){Use(cache,"Search");g.Travel(4);}Use(cache,"Inspect");
                Require(g.irisAuditObserved&&cache.state.stock==4,"actual original cache audited");Use(cache,"Take");Require(cache.state.stock==3&&g.bag.Count(Item.Parts)==1,"finite original scrap");
                Use(cache,"Close");Use(security,"Inspect");Require(g.IrisAuditCanFile(true)&&g.FileIrisAudit(true)=="Mall audit filed"&&!g.IrisDispatchDiscovered,"original reserve report, no premature second");
                var juice=mallSite.items.Find(o=>o.label=="Juice bar");Use(juice,"Open");Use(juice,"Search");g.Travel(4);Use(juice,"Take");Require(juice.state.stock==3,"actual finite mall water");
                At(0,p.x+.7f,p.z);Require(g.IrisDispatchActive&&g.irisDispatchStatus==Expedition.IrisDispatchOpen,"actual local second chapter reveal");
                Show(ScreenMode.Journal);yield return null;Require(chroniclePage&&!personalPage&&chronicleChoice==18&&irisDispatchPage,"actual second Iris page automatically selected");
                bool old=prefs.vi;prefs.vi=false;yield return Capture("IrisDeliveryLedgerEN",.12f);prefs.vi=true;Require(Tr("Iris's delivery ledger")!="Iris's delivery ledger","actual Vietnamese title");yield return Capture("IrisDeliveryLedgerVI",.12f);prefs.vi=old;
                Require(g.TrackIrisDispatch()&&g.Destination(out float tx,out float tz)&&tx==p.x&&tz==p.z,"actual Iris map marker");
                Require(System.Linq.Enumerable.Any(ObjectiveInbox.Build(g),row=>row.Kind==ObjectiveInboxKind.IrisDispatch&&row.Tracked),"actual separate inbox entry");
                Show(ScreenMode.Map);CenterMap(source.X,source.Z);yield return Capture("IrisDeliveryLedgerMap",.12f);Show(ScreenMode.Play);
                At(0,source.X,source.Z);Require(g.Depot,"actual mall locker");
                foreach(var item in new[]{Item.Parts,Item.Water})
                {
                    int slot=System.Array.FindIndex(g.bag.ids,i=>i==(int)item);
                    Require(slot>=0&&g.bag.counts[slot]>0&&g.bag.TransferOne(source.stores,slot)&&source.stores.Count(item)==1,"real original finite cargo deposited "+item);
                }
                string path=Path.Combine(output,"iris-delivery-smoke-save.json");
                try
                {
                    Require(SaveSlots.Write(path,g),"disposable paid-stock open chapter save");
                    IEnumerator Deliver(bool relief)
                    {
                        var item=relief?Item.Water:Item.Parts;p=g.AuditIris;source=g.Base(p.homeId);g.selectedCamp=source.id;
                        At(0,source.GateX+.65f,source.GateZ);int to=g.locker.Count(item);
                        Require(g.DispatchCourier(p,0,item,1)=="Courier dispatched"&&source.stores.Count(item)==0&&g.locker.Count(item)==to&&p.courier.HasCargo,"actual finite courier route debit");
                        Show(ScreenMode.Map);CenterMap(source.X,source.Z);yield return Capture(relief?"IrisReliefActualRoute":"IrisRebuildingActualRoute",.12f);Show(ScreenMode.Play);
                        At(0,100,100);for(int i=0;i<50&&g.irisDispatchStatus==Expedition.IrisDispatchOpen;i++)g.Advance(5);
                        Require(g.irisDispatchStatus==Expedition.IrisDispatchDelivered&&g.irisDeliveryDestination==0&&g.irisDeliveryOrigin==source.id&&g.irisDeliveryItem==(int)item&&g.irisDeliveryAmount==1&&g.locker.Count(item)==to+1,"actual receiver inventory accepted real cargo");
                        Require(!g.IrisDispatchReady&&g.FileIrisDispatch(relief)=="Meet Iris safely after the matching real delivery","no remote filing");
                        for(int i=0;i<60&&p.courier.Active;i++)g.Advance(5);Require(!p.courier.Active&&p.hp>0,"actual return complete");
                        At(0,p.x+.7f,p.z);Present();yield return Capture(relief?"IrisReliefReturned":"IrisRebuildingReturned",.12f);
                        Require(g.IrisDispatchCanFile(relief)&&!g.IrisDispatchCanFile(!relief),"actual matching local report");
                        Show(ScreenMode.Journal);yield return null;Require(chroniclePage&&!personalPage&&chronicleChoice==18&&irisDispatchPage,"actual local delivery page selected");
                        int points=g.MissionSkillPoints,loads=p.loads;float morale=p.morale;
                        Require(g.FileIrisDispatch(relief)==(relief?"Relief delivery filed":"Rebuilding delivery filed")&&g.tracking==0&&!g.IrisDispatchActive&&g.MissionSkillPoints==points&&p.loads==loads&&p.morale==morale,"historical matching report no extra reward");
                        prefs.vi=false;yield return Capture(relief?"IrisReliefHistoricalEN":"IrisRebuildingHistoricalEN",.12f);
                        prefs.vi=true;yield return Capture(relief?"IrisReliefHistoricalVI":"IrisRebuildingHistoricalVI",.12f);prefs.vi=old;
                    }
                    yield return Deliver(false);
                    var copy=SaveSlots.Read(path);Require(copy!=null&&copy.IrisDispatchActive&&copy.irisDispatchStatus==Expedition.IrisDispatchOpen&&copy.tracking==Expedition.IrisDispatchTracking&&copy.Base(Parcel.Mall).stores.Count(Item.Water)==1,"actual saved open ledger with finite origin supplies");
                    Enter(copy);g=game;Show(ScreenMode.Journal);yield return null;Require(chroniclePage&&!personalPage&&chronicleChoice==18&&irisDispatchPage,"restored tracked subchapter auto-selected");Show(ScreenMode.Play);
                    yield return Deliver(true);
                    Require(SaveSlots.Write(path,g),"actual historical relief save");copy=SaveSlots.Read(path);
                    Require(copy!=null&&copy.irisDispatchStatus==Expedition.IrisDispatchRelief&&copy.irisDeliveryItem==(int)Item.Water&&copy.irisDeliveryAmount==1&&copy.irisAuditStatus==Expedition.IrisAuditReserved&&copy.FileIrisDispatch(true)=="Iris delivery report already filed","historical receipt and first audit persist, no repeat");
                }finally{prefs.vi=old;if(File.Exists(path))File.Delete(path);}
                Debug.Log("Iris delivery ledger smoke PASS: actual original reserve audit and rescued Iris, automatic second Chronicle EN/VI, actual finite courier routes/return, both real historical reports and disposable save");inRun=false;RequestOrderlyExit();yield break;
            }
            if(civilianSeamSmoke)
            {
                void Require(bool ok,string why){if(ok)return;Debug.LogError("Civilian seam smoke failed: "+why);inRun=false;RequestOrderlyExit(1);throw new System.InvalidOperationException(why);}
                var g=new Expedition{X=-180,Z=-110,CameraX=-180,CameraZ=-107.2f,minutes=820,scares=false,silence=999};g.Refresh(true);g.Travel(0);g.Plant();g.enemies.Clear();
                foreach(CivilianWear style in System.Enum.GetValues(typeof(CivilianWear)))
                {
                    int id=InfectedAppearance.WearIdFor(1,"Walker",style);bool placed=false;
                    for(int i=0;i<48&&!placed;i++)
                    {
                        float x=g.X+(i%4-1.5f)*1.5f,z=g.Z+1.8f+(i/4)*1.5f;
                        if(g.Range(x,z)<1.25f||g.obstacles.Exists(q=>q.Overlaps(x,z))||!g.Clear(g.X,g.Z,x,z)||g.enemies.Exists(q=>Expedition.Distance(x,z,q.x,q.z)<1.1f))continue;
                        g.enemies.Add(new Infected(id,x,z){stagger=120,intent=Intent.Investigate,tx=g.X,tz=g.Z});placed=true;
                    }
                    Require(id>0&&placed,"actual free road spot for original civilian "+style);
                }
                Enter(g);zoom=3.95f;g.CameraX=g.X;g.CameraZ=g.Z+2.8f;Present();g.noticeTime=0;
                foreach(var e in g.enemies)
                {
                    var actor=walkers[g.enemies.IndexOf(e)];
                    Require(actor!=null&&actor.VisualModel=="Walker"&&actor.InfectedTrimCount==1&&e.hp==65,"same model/health/count");
                    var go=GameObject.Find("Infected "+e.id);Require(go,"actual infected render root");
                    var trim=System.Array.Find(go.GetComponentsInChildren<MeshFilter>(true),r=>r.name.StartsWith("Infected wear / "));
                    Require(trim&&trim.sharedMesh==art.CivilianSeam(InfectedAppearance.Wear(e.id))&&trim.GetComponent<Collider>()==null,"actual cached woven trim");
                }
                yield return Capture("SameWalkerEightWovenRepairs",.18f);
                g.enemies.Clear();
                foreach(CivilianHeadwear style in System.Enum.GetValues(typeof(CivilianHeadwear)))
                {
                    int id=InfectedAppearance.HeadwearIdFor(1,"Walker",style);bool placed=false;
                    for(int i=0;i<48&&!placed;i++)
                    {
                        float x=g.X+(i%4-1.5f)*1.25f,z=g.Z+1.6f+(i/4)*1.3f;
                        if(g.Range(x,z)<1.2f||g.obstacles.Exists(q=>q.Overlaps(x,z))||!g.Clear(g.X,g.Z,x,z)||g.enemies.Exists(q=>Expedition.Distance(x,z,q.x,q.z)<1.0f))continue;
                        g.enemies.Add(new Infected(id,x,z){stagger=120,intent=Intent.Investigate,tx=g.X,tz=g.Z});placed=true;
                    }
                    Require(id>0&&placed,"actual road approach for fitted civilian headwear "+style);
                }
                Enter(g);zoom=2.85f;g.CameraX=g.X;g.CameraZ=g.Z+1.65f;Present();g.noticeTime=g.eventTime=0;
                foreach(var e in g.enemies)
                {
                    var actor=walkers[g.enemies.IndexOf(e)];var style=InfectedAppearance.Headwear(InfectedAttire.Civilian,e.id,1);
                    Require(actor!=null&&actor.VisualModel=="Walker"&&actor.HeadwearStyle==style&&actor.HasCivilianHeadwear==(style!=CivilianHeadwear.None)&&e.hp==65,"same actual model, independent fitted civilian headwear");
                    if(style==CivilianHeadwear.None)continue;
                    var go=GameObject.Find("Infected "+e.id);var mesh=System.Array.Find(go.GetComponentsInChildren<MeshFilter>(true),m=>m.name.StartsWith("Civilian headwear / "));
                    Require(mesh&&mesh.transform.parent.name=="head"&&mesh.GetComponent<Collider>()==null&&mesh.GetComponent<Renderer>().bounds.size.x>.16f,"real fitted headwear has actual bounded visible render geometry");
                }
                yield return Capture("SameWalkerFittedHeadwear",.18f);
                g.enemies.Clear();
                foreach(CivilianEyewear style in System.Enum.GetValues(typeof(CivilianEyewear)))
                {
                    int id=InfectedAppearance.EyewearIdFor(1,"Walker",style);bool placed=false;
                    for(int i=0;i<48&&!placed;i++)
                    {
                        float x=g.X+(i%4-1.5f)*1.25f,z=g.Z+1.6f+(i/4)*1.3f;
                        if(g.Range(x,z)<1.2f||g.obstacles.Exists(q=>q.Overlaps(x,z))||!g.Clear(g.X,g.Z,x,z)||g.enemies.Exists(q=>Expedition.Distance(x,z,q.x,q.z)<1.0f))continue;
                        g.enemies.Add(new Infected(id,x,z){stagger=120,intent=Intent.Investigate,tx=g.X,tz=g.Z});placed=true;
                    }
                    Require(id>0&&placed,"real clear road for fitted eyewear "+style);
                }
                Enter(g);zoom=2.85f;g.CameraX=g.X;g.CameraZ=g.Z+1.65f;Present();g.noticeTime=g.eventTime=0;
                foreach(var e in g.enemies)
                {
                    var actor=walkers[g.enemies.IndexOf(e)];var style=InfectedAppearance.Eyewear(InfectedAttire.Civilian,e.id,1);
                    Require(actor!=null&&actor.VisualModel=="Walker"&&actor.EyewearStyle==style&&e.hp==65,"actual same-model fitted eyewear");
                    var go=GameObject.Find("Infected "+e.id);
                    var mesh=System.Array.Find(go.GetComponentsInChildren<MeshFilter>(true),m=>m.name.StartsWith("Civilian eyewear / "));
                    Require(style==CivilianEyewear.None?mesh==null:mesh&&mesh.transform.parent.name=="head"&&mesh.GetComponent<Collider>()==null&&mesh.sharedMesh.vertexCount<=224,"bounded physical frame geometry");
                }
                yield return Capture("SameWalkerFittedEyewear",.18f);


                Debug.Log("Civilian seam smoke PASS: all eight real sewn shapes on same actual Walker body, original stats and one trim");inRun=false;RequestOrderlyExit();yield break;
            }
            if(infectedFabricPatternSmoke)
            {
                void Require(bool ok,string why){if(ok)return;Debug.LogError("Infected fabric smoke failed: "+why);inRun=false;RequestOrderlyExit(1);throw new System.InvalidOperationException(why);}
                var g=new Expedition{X=-180,Z=-110,CameraX=-180,CameraZ=-107.2f,minutes=820,scares=false,silence=999};g.Refresh(true);g.Travel(0);g.Plant();g.enemies.Clear();
                void Place(int kind,string model,string material)
                {
                    g.enemies.Clear();
                    foreach(InfectedFabricPattern fabric in System.Enum.GetValues(typeof(InfectedFabricPattern)))
                    for(int n=0;n<2;n++)
                    {
                        int id=InfectedFabricAppearance.IdFor(kind,model,material,fabric,n);bool placed=false;
                        Require(id>0,"actual same-model fabric id");
                        for(int i=0;i<48&&!placed;i++)
                        {
                            float x=g.X+(i%4-1.5f)*1.5f,z=g.Z+1.8f+(i/4)*1.5f;
                            if(g.Range(x,z)<1.25f||g.obstacles.Exists(q=>q.Overlaps(x,z))||!g.Clear(g.X,g.Z,x,z)||g.enemies.Exists(q=>Expedition.Distance(x,z,q.x,q.z)<1.1f))continue;
                            g.enemies.Add(new Infected(id,x,z,kind==2){brute=kind==3,crawler=kind==4,stagger=120,intent=Intent.Investigate,tx=g.X,tz=g.Z});placed=true;
                        }
                        Require(placed,"actual road placement");
                    }
                }
                void Check(int kind,string model,string material)
                {
                    var found=new System.Collections.Generic.HashSet<InfectedFabricPattern>();
                    foreach(var e in g.enemies)
                    {
                        var actor=walkers[g.enemies.IndexOf(e)];Require(actor!=null&&actor.Type==kind&&actor.VisualModel==model&&e.hp==(kind==2?45:65),"actual unchanged model, kind and health");
                        var pattern=InfectedFabricAppearance.Pattern(actor.Attire,e.id,material);found.Add(pattern);
                        Require(actor.FabricMatches(art,material,pattern),"actual indexed garment texture");
                    }
                    Require(found.Count==3,"all three patterns share actual same model");
                }
                Place(1,"Walker","Cloth_shirt");Enter(g);zoom=4.25f;g.CameraX=g.X;g.CameraZ=g.Z+2.8f;Present();g.noticeTime=0;yield return Capture("SameModelWalkerFabrics",.16f);Check(1,"Walker","Cloth_shirt");
                Place(2,"Runner","Cloth_hoodie");Enter(g);zoom=4.25f;g.CameraX=g.X;g.CameraZ=g.Z+2.8f;Present();g.noticeTime=0;yield return Capture("SameModelRunnerFabrics",.16f);Check(2,"Runner","Cloth_hoodie");
                Place(3,"Brute","Cloth_tshirt");Enter(g);zoom=4.25f;g.CameraX=g.X;g.CameraZ=g.Z+2.8f;Present();g.noticeTime=0;yield return Capture("SameModelBruteFabrics",.16f);Check(3,"Brute","Cloth_tshirt");
                Debug.Log("Infected fabric smoke PASS: actual same-model source UV cloth plain/striped/checked texture variations, original kind and health");inRun=false;RequestOrderlyExit();yield break;
            }
            if(stackTransferSmoke)
            {
                void Require(bool ok,string why){if(ok)return;Debug.LogError("Stack transfer smoke failed: "+why);inRun=false;RequestOrderlyExit(1);throw new System.InvalidOperationException(why);}
                var g=InventorySortChecks.StackHome();Enter(g);Show(ScreenMode.Pack);selected=g.bag.OldestMealSlot();bool old=prefs.vi;prefs.vi=true;
                yield return Capture("PackStoreStackVI",.12f);int selection=selected;float now=g.MealNow;
                Require(g.MoveLockerItems(false,selection,true)==4&&g.bag.Count(Item.Ration)==0&&g.locker.Count(Item.Ration)==4,"actual full stack locker movement");
                storage=true;selected=g.locker.OldestMealSlot();yield return Capture("LockerTakeStackVI",.12f);
                Require(g.MoveLockerItems(true,selected,true)==4&&g.bag.MealDeadline(g.bag.OldestMealSlot())==now-10&&g.bag.LatestPerishableDeadline(g.bag.OldestMealSlot())==now+50,"actual full stack roundtrip and all original dates");
                var v=InventorySortChecks.AtCar(g);v.trunk=new Pack{limit=v.Spec.storage};InspectCar(v);cargo=true;cargoWhole=true;yield return Capture("VehicleMoveStackVI",.12f);
                Require(g.MoveCargoStack(v,false,g.bag.OldestMealSlot())==4&&v.trunk.Count(Item.Ration)==4,"actual unlocked trunk whole stack");
                prefs.vi=old;yield return Capture("VehicleStackStoredEN",.12f);InventorySortChecks.StackTransfers();
                Debug.Log("Stack transfer smoke PASS: actual bilingual pack, locker and cargo stack controls, finite capacity, exact per-item deadlines, safe access");inRun=false;RequestOrderlyExit();yield break;
            }
            if(inventorySortSmoke)
            {
                void Require(bool ok,string why){if(ok)return;Debug.LogError("Inventory sort smoke failed: "+why);inRun=false;RequestOrderlyExit(1);throw new System.InvalidOperationException(why);}
                var g=InventorySortChecks.Home();bool old=prefs.vi;prefs.vi=false;Enter(g);
                yield return KeyUntil(Key.Tab,()=>mode==ScreenMode.Pack);Require(mode==ScreenMode.Pack&&g.Depot,"actual pack keyboard and nearby locker");
                string bag=InventorySortChecks.Multiset(g.bag),locker=InventorySortChecks.Multiset(g.locker);
                int load=g.bag.Load;float time=g.MealNow;
                selected=0;dropConfirm=0;split=true;yield return Capture("InventoryUnsortedEN",.12f);
                // Actual on-screen sort-button handler: a sort must disarm
                // any old slot selection, split and drop confirmation.
                SortVisibleInventory(PackSortMode.Category);
                Require(selected==-1&&drag==-1&&dropConfirm==-1&&!split&&g.notice=="Inventory sorted"&&InventorySortChecks.Multiset(g.bag)==bag&&g.bag.Load==load&&Mathf.Abs(g.MealNow-time)<.02f,"visible category sort retains items, zero time and cancels stale action");
                yield return Capture("InventoryCategoryEN",.12f);
                SortVisibleInventory(PackSortMode.OldestFood);Require(g.bag.OldestMealSlot()==0&&g.bag.MealDeadline(0)==0&&InventorySortChecks.Multiset(g.bag)==bag,"actual oldest-first sort preserves stale legacy food");
                prefs.vi=true;Require(Tr("Oldest food first")!="Oldest food first"&&Tr(g.notice)!=g.notice,"actual Vietnamese sort action and result");
                selected=0;yield return Capture("InventoryOldestFoodVI",.12f);
                storage=true;SortVisibleInventory(PackSortMode.Category);Require(InventorySortChecks.Multiset(g.locker)==locker&&InventorySortChecks.Multiset(g.bag)==bag,"actual available locker sort independent");
                yield return Capture("LockerCategoryVI",.12f);
                Show(ScreenMode.Play);var v=InventorySortChecks.AtCar(g);v.trunk=InventorySortChecks.Mixed(g.MealNow,v.Spec.storage);
                string contents=InventorySortChecks.Multiset(v.trunk);
                Require(g.NearCar()==v&&!v.locked,"actual car side and cargo access");
                InspectCar(v);cargo=true;yield return Capture("VehicleCargoUnsortedVI",.12f);
                SortVisibleVehicleInventory(true,PackSortMode.OldestFood);
                Require(motorNote=="Inventory sorted"&&InventorySortChecks.Multiset(v.trunk)==contents&&InventorySortChecks.Multiset(g.bag)==bag,"visible vehicle cargo sort without transfer");
                yield return Capture("VehicleCargoSortedVI",.12f);
                string path=Path.Combine(output,"inventory-sort-smoke-save.json");
                try
                {
                    Require(SaveSlots.Write(path,g),"actual disposable save");var copy=SaveSlots.Read(path);
                    Require(copy!=null&&InventorySortChecks.Sequence(copy.bag)==InventorySortChecks.Sequence(g.bag)&&InventorySortChecks.Sequence(copy.locker)==InventorySortChecks.Sequence(g.locker)&&InventorySortChecks.Sequence(copy.fleet[0].trunk)==InventorySortChecks.Sequence(v.trunk),"pack, locker and cargo exact sorted slot order persists");
                }
                finally{if(File.Exists(path))File.Delete(path);}
                prefs.vi=old;Debug.Log("Inventory sort smoke PASS: actual keyboard and visible sort handlers, pack/locker/cargo, finite slot identities, English/Vietnamese, disposable save");inRun=false;RequestOrderlyExit();yield break;
            }
            if(noaWaystationSmoke)
            {
                void Require(bool ok,string why){if(ok)return;Debug.LogError("Noa waystation smoke failed: "+why);inRun=false;RequestOrderlyExit(1);throw new System.InvalidOperationException(why);}
                Show(ScreenMode.New);scareMode=false;selectedPopulation=AmbientPopulation.Standard;selectedStartChallenge=StartChallenge.Standard;
                selectedOrigin=SurvivorOrigin.ForestSurveyor;nameField=SurvivorBackground.Name(selectedOrigin);Begin();var g=game;
                g.enemies.Clear();g.silence=999;g.minutes=700;g.clockResidual=0;
                Require(g.Origin==SurvivorOrigin.ForestSurveyor&&g.callsign=="Noa Vale","actual selected Noa origin and callsign");
                void At(float x,float z,int l=0){g.level=l;g.climb=0;g.X=g.CameraX=x;g.Z=g.CameraZ=z;g.Refresh(true);g.Travel(0);g.Plant();g.enemies.Clear();g.Progress();}
                void Use(Fitting o,string action){At(o.X,o.Z-.65f,o.house.Level);g.Act(o,action);g.Progress();}
                void Ring(){At(Foxglove.RingX,Foxglove.RingZ+1.2f);}
                void Gather(int i)
                {
                    var node=ForestGoods.All[i];bool reached=false;
                    for(int n=0;n<12&&!reached;n++)
                    {
                        float angle=n*.523599f;At(node.x+.65f*Mathf.Cos(angle),node.z+.65f*Mathf.Sin(angle));
                        reached=!g.obstacles.Exists(b=>b.Overlaps(g.X,g.Z))&&g.Clear(g.X,g.Z,node.x,node.z)&&g.inside==null&&!g.ShoreWading&&g.ForestPrompt.Contains(node.Herb?"Gather forest herbs":"Recover trail boards");
                    }
                    Require(reached,"actual reachable forest node "+i);g.Step(0,0,false,false,true,.016f);Require(g.ForestBusy,"actual timed gathering");for(int n=0;n<100&&g.ForestBusy;n++){g.Step(0,0,false,false,false,.05f);g.Progress();}
                    Require(!g.ForestBusy&&!g.ForestNodeReady(i),"actual finite node depletion");
                }
                var ranger=g.ByKey(Reedwater.Cabin).Find(Fixture.Note);var crew=g.ByKey(Foxglove.Hut).Find(Fixture.Note);
                Use(ranger,"Inspect");Require(g.PersonalStoryStage==1&&!g.NoaWaystationDiscovered,"real first ranger notebook only");
                At(Reedwater.PierStart+.72f,Reedwater.Z);Require(g.PersonalStoryStage==2,"actual original boardwalk survey");
                Gather(0);Require(g.PersonalStoryStage==3&&g.bag.Count(Item.Herbs)==2,"actual original finite herbs");
                At(0,0);int before=g.MissionSkillPoints;Require(g.FilePersonalStory()&&g.PersonalStoryCompleted&&g.MissionSkillPoints==before+3&&!g.NoaWaystationDiscovered,"first report actual home and one reward");
                At(0,-6);Require(g.DrawWater().Contains("Jug")&&g.camp.jug==4,"actual raw water source");
                Use(ranger,"Inspect");Require(g.NoaWaystationActive&&g.noaWaystationStatus==Expedition.NoaWaystationOpen,"genuine second ranger inspection");
                Show(ScreenMode.Journal);yield return null;Require(personalPage&&maraSecondPage,"actual automatic Noa second chapter selection");
                bool old=prefs.vi;prefs.vi=false;yield return Capture("NoaTrailWaystationEN",.12f);prefs.vi=true;Require(Tr("The trail waystation")!="The trail waystation","actual Vietnamese title");yield return Capture("NoaTrailWaystationVI",.12f);prefs.vi=old;
                Require(g.TrackNoaWaystation()&&g.Destination(out float tx,out float tz)&&tx==crew.X&&tz==crew.Z,"actual Foxglove crew log target");
                Require(System.Linq.Enumerable.Any(ObjectiveInbox.Build(g),row=>row.Kind==ObjectiveInboxKind.NoaWaystation&&row.Tracked),"actual personal inbox");
                Show(ScreenMode.Map);CenterMap(Foxglove.X,Foxglove.Z);yield return Capture("NoaWaystationMap",.12f);Show(ScreenMode.Play);
                Use(crew,"Inspect");Require(g.noaWaystationLogAt>0&&g.foxgloveBriefed,"actual Foxglove crew log");
                Gather(3);Require(g.bag.Count(Item.Wood)==2,"actual finite trail boards");
                Ring();Present();yield return KeyUntil(Key.E,()=>mode==ScreenMode.FieldFire);Require(mode==ScreenMode.FieldFire,"actual E campfire controls");
                fireResponse=g.TendFieldFire("Add fuel");Require(fireResponse=="Campfire lit"&&g.bag.Count(Item.Wood)==1&&g.noaWaystationFuelAt>0&&g.FieldFireLit,"actual paid plank");
                yield return Capture("NoaWaystationPaidFire",.12f);Show(ScreenMode.Play);
                string path=Path.Combine(output,"noa-waystation-smoke-save.json");
                try
                {
                    Require(SaveSlots.Write(path,g),"actual prepared disposable save");
                    Ring();int water=g.bag.Count(Item.Water),jug=g.camp.jug;float time=g.MealNow,fuel=g.fieldFireFuel;
                    Show(ScreenMode.Pack);work=true;craftQuery="travel water";yield return Capture("NoaWaystationActualWaterRecipe",.12f);time=g.MealNow;fuel=g.fieldFireFuel;
                    Require(g.ExecuteCraft(CraftRecipeId.TravelWater)=="Travel water boiled"&&g.camp.jug==jug-1&&g.bag.Count(Item.Water)==water+1&&Mathf.Abs(g.MealNow-time-10)<.01f&&g.fieldFireFuel<fuel&&g.NoaWaterEvidence&&!g.NoaRestEvidence,"actual finite water recipe evidence");
                    Show(ScreenMode.Play);Use(crew,"Inspect");Require(!g.NoaWaystationReady,"lit fire does not qualify for departure");Ring();Require(g.TendFieldFire("Extinguish")=="Campfire out","actual fire extinguished");
                    Use(crew,"Inspect");Require(g.NoaCanFileWater&&!g.NoaCanFileRest,"actual matching local water report");Show(ScreenMode.Journal);yield return null;Require(personalPage&&maraSecondPage,"water-ready chapter selected");
                    int points=g.MissionSkillPoints,xp=g.SkillXP(PlayerSkill.Trailcraft);Require(g.FileNoaWaystation(true)=="Water waystation report filed"&&g.MissionSkillPoints==points&&g.SkillXP(PlayerSkill.Trailcraft)==xp&&g.tracking==0,"actual historical water choice no extra reward");
                    prefs.vi=false;yield return Capture("NoaWaterWaystationHistoricalEN",.12f);prefs.vi=true;yield return Capture("NoaWaterWaystationHistoricalVI",.12f);prefs.vi=old;
                    var copy=SaveSlots.Read(path);Require(copy!=null&&copy.callsign=="Noa Vale"&&copy.NoaWaystationActive&&copy.noaWaystationFuelAt>0&&copy.FieldFireLit&&!copy.NoaWaterEvidence&&copy.tracking==Expedition.NoaWaystationTracking,"actual prepared proof and fire state save");
                    Enter(copy);g=game;crew=g.ByKey(Foxglove.Hut).Find(Fixture.Note);Show(ScreenMode.Journal);yield return null;Require(personalPage&&maraSecondPage,"restored active chapter auto-selected");Show(ScreenMode.Play);
                    At(Foxglove.TentX,Foxglove.TentZ);Present();Require(g.ForestPrompt.Contains("Rest in tent"),"actual tired tent rest prompt");
                    float oldFatigue=g.fatigue,start=g.MealNow;yield return KeyUntil(Key.E,()=>g.ForestRestWork);Require(g.ForestRestWork,"actual E starts timed tent rest");
                    yield return Capture("NoaActualTentRest",.15f);float noaTentDeadline=Time.realtimeSinceStartup+15;
                    while(g.ForestBusy&&Time.realtimeSinceStartup<noaTentDeadline)yield return null;
                    Require(!g.ForestBusy&&g.NoaRestEvidence&&!g.NoaWaterEvidence&&g.noaWaystationRestGain>0&&g.fatigue<oldFatigue&&g.MealNow>start+55,"actual timed rest and genuine fatigue reduction");
                    if(g.FieldFireLit){Ring();Require(g.TendFieldFire("Extinguish")=="Campfire out","actual rest branch fire out");}
                    Use(crew,"Inspect");Require(g.NoaCanFileRest&&!g.NoaCanFileWater,"actual matching local rest report");
                    Show(ScreenMode.Journal);yield return null;Require(personalPage&&maraSecondPage,"rest-ready chapter selected");
                    points=g.MissionSkillPoints;xp=g.SkillXP(PlayerSkill.Trailcraft);Require(g.FileNoaWaystation(false)=="Rest waystation report filed"&&g.MissionSkillPoints==points&&g.SkillXP(PlayerSkill.Trailcraft)==xp&&g.tracking==0,"actual historical rest choice no extra reward");
                    prefs.vi=false;yield return Capture("NoaRestWaystationHistoricalEN",.12f);prefs.vi=true;yield return Capture("NoaRestWaystationHistoricalVI",.12f);prefs.vi=old;
                    Require(SaveSlots.Write(path,g),"actual historical disposable save");copy=SaveSlots.Read(path);
                    Require(copy!=null&&copy.callsign=="Noa Vale"&&copy.PersonalStoryCompleted&&copy.noaWaystationStatus==Expedition.NoaWaystationRest&&copy.NoaRestEvidence&&copy.FileNoaWaystation(false)=="Trail waystation report already filed","actual historical report persists no repeat");
                }finally{prefs.vi=old;if(File.Exists(path))File.Delete(path);}
                Debug.Log("Noa trail waystation smoke PASS: actual first notebook and correct callsign, automatic second Journal/map, real plank/campfire water recipe, timed safe tent rest, EN/VI and both disposable historical reports");inRun=false;RequestOrderlyExit();yield break;
            }
            if(morganLiningSmoke)
            {
                void Require(bool ok,string why){if(ok)return;Debug.LogError("Morgan lining smoke failed: "+why);inRun=false;RequestOrderlyExit(1);throw new System.InvalidOperationException(why);}
                Require(MorganMaterialAppearance.JacketLining,"actual localized source-derived lining texture");
                Show(ScreenMode.Character);OpenCharacterPreview(SurvivorOrigin.Morgan);for(int i=0;i<60&&!characterPreviewReady;i++)yield return null;
                Require(characterPreviewReady&&survivor.VisibleUpperGarments==1&&survivor.ActiveUpperGarment==OriginUpperGarment.Jacket,"actual original single fitted travel jacket");
                yield return Capture("MorganLiningFullOutfit",.12f);
                ToggleCharacterPreviewDetail();for(int i=0;i<60&&!characterPreviewReady;i++)yield return null;
                Require(characterPreviewReady&&portraitStudioLights[1].transform.localPosition.y==PortraitLightBalance.MorganFillY&&!portraitStudioLights[1].enabled,"actual scoped lower neck fill, studio restored");
                yield return Capture("MorganLiningCloseFront",.12f);
                TurnCharacterFace();for(int i=0;i<60&&!characterPreviewReady;i++)yield return null;yield return Capture("MorganLiningCloseLeft",.12f);
                TurnCharacterFace();for(int i=0;i<60&&!characterPreviewReady;i++)yield return null;yield return Capture("MorganLiningCloseRight",.12f);
                CloseCharacterPreview();OpenCharacterPreview(SurvivorOrigin.ClinicAide);for(int i=0;i<60&&!characterPreviewReady;i++)yield return null;
                ToggleCharacterPreviewDetail();for(int i=0;i<60&&!characterPreviewReady;i++)yield return null;
                Require(characterPreviewReady&&portraitStudioLights[1].transform.localPosition.y==PortraitLightBalance.CloseFillY,"other actual survivor retains original fill");
                CloseCharacterPreview();var g=new Expedition{scares=false,silence=999,minutes=740};g.enemies.Clear();Require(g.ChooseOrigin(SurvivorOrigin.Morgan),"actual Morgan origin");Enter(g);zoom=4.5f;Show(ScreenMode.Record);yield return Capture("MorganLiningActualRecord",.12f);
                Debug.Log("Morgan lining smoke PASS: genuine source UV finish, original one-garment silhouette, scoped neck fill and other role restoration");inRun=false;RequestOrderlyExit();yield break;
            }
            if(woodlandDayAudioSmoke)
            {
                void Require(bool ok,string why){if(ok)return;Debug.LogError("Woodland day audio smoke failed: "+why);inRun=false;RequestOrderlyExit(1);throw new System.InvalidOperationException(why);}
                var g=WoodlandAmbienceChecks.Forest();Enter(g);sounds.Volume=sounds.Ambient=1;zoom=6.8f;
                var voices=Object.FindObjectsByType<AudioSource>(FindObjectsSortMode.None);
                var matching=System.Array.FindAll(voices,v=>v.loop&&v.clip&&v.clip.name=="woodlandDay");
                Require(matching.Length==1&&matching[0].clip.length>=7.99f,"one actual bounded woodland loop");
                var voice=matching[0];var data=new float[voice.clip.samples];Require(voice.clip.GetData(data,0),"actual waveform");
                float peak=0;int nonzero=0;foreach(float f in data){peak=Mathf.Max(peak,Mathf.Abs(f));if(Mathf.Abs(f)>.01f)nonzero++;}
                Require(peak>.18f&&peak<.7f&&nonzero>1000&&nonzero<data.Length/3,"actual spaced original whistle waveforms and quiet gaps");
                yield return new WaitForSecondsRealtime(.25f);sounds.Tick(false);
                float summer=sounds.Ambience.DayLife;
                Require(summer>.04f&&voice.volume>0&&sounds.Ambience.NightLife==0,"actual playing woodland day ambience");yield return Capture("WoodlandDayBirdAmbience",.12f);
                g.day=CountySeasonChecks.FrostDay();g.minutes=740;sounds.Tick(false);Require(sounds.Ambience.DayLife<summer*.2f,"actual winter quiet");
                yield return Capture("WoodlandWinterQuiet",.12f);
                g.day=1;g.minutes=450;sounds.Tick(false);Require(sounds.Ambience.DayLife==0&&sounds.Ambience.Rain>0,"actual rain silence");
                g.minutes=1200;sounds.Tick(false);Require(sounds.Ambience.DayLife==0&&sounds.Ambience.NightLife>0,"actual insect night transition");
                sounds.Tick(true);Require(voice.volume==0&&sounds.Ambience.NightLife==0,"actual pause mutes all");
                WoodlandAmbienceChecks.Run();Debug.Log("Woodland day audio smoke PASS: actual original bounded PCM loop, local seasonal day/night/rain ambience and pause");inRun=false;RequestOrderlyExit();yield break;
            }
            if(foodPreservationSmoke)
            {
                void Require(bool ok,string why){if(ok)return;Debug.LogError("Food preservation smoke failed: "+why);inRun=false;RequestOrderlyExit(1);throw new System.InvalidOperationException(why);}
                var g=FoodPreservationChecks.Fire();bool old=prefs.vi;prefs.vi=false;Enter(g);zoom=4.3f;
                Require(g.AtFieldFire&&g.CanUseFieldFire&&g.FieldFireLit,"actual Foxglove field fire with paid fuel");Present();yield return Capture("PreservationActualFire",.12f);
                Require(g.bag.AddFish(g.MealNow+120)&&g.bag.Add(Item.Cloth),"finite raw and wrapping fixture");
                yield return KeyUntil(Key.Tab,()=>mode==ScreenMode.Pack);Require(mode==ScreenMode.Pack,"actual pack keyboard");work=true;craftQuery="preserved fish";craftSelected=craftPage=0;
                Require(CraftingLedger.Search(craftQuery,Tr).Count==1&&g.PreviewCraft(CraftRecipeId.PreserveFish).Ready,"actual English available recipe");
                yield return Capture("PreservationFishReadyEN",.12f);
                prefs.vi=true;craftQuery="suat ca bao quan";craftSelected=craftPage=0;
                Require(CraftingLedger.Search(craftQuery,Tr).Count==1&&CraftingLedger.Search(craftQuery,Tr)[0].Id==CraftRecipeId.PreserveFish,"actual accent-independent Vietnamese search");
                yield return Capture("PreservationFishReadyVI",.12f);
                float before=g.MealNow,fuel=g.fieldFireFuel;int xp=g.SkillXP(PlayerSkill.Cooking);
                // Real transaction behind the visible Craft recipe button.
                Require(g.ExecuteCraft(CraftRecipeId.PreserveFish)=="Preserved meal ready"&&g.bag.Count(Item.Fish)==0&&g.bag.Count(Item.Cloth)==0&&g.bag.Count(Item.Ration)==1&&Mathf.Abs(g.MealNow-before-30)<.02f&&g.fieldFireFuel<fuel&&g.SkillXP(PlayerSkill.Cooking)==xp,"actual finite paid timed preservation");
                selected=g.bag.OldestMealSlot();float expiry=g.bag.MealDeadline(selected);Require(Mathf.Abs(expiry-g.MealNow-Pack.PreservedMealLifetime)<.02f,"actual 36-game-hour individual expiry");
                yield return Capture("PreservationMealRemainingVI",.12f);
                Require(!g.PreviewCraft(CraftRecipeId.PreserveFish).Ready,"consumed input prevents duplicate");yield return Capture("PreservationUnavailableVI",.12f);
                Show(ScreenMode.Play);Require(g.bag.Add(Item.Wood)&&g.TendFieldFire("Add fuel")=="Campfire lit"&&g.bag.AddVenison(g.MealNow+120)&&g.bag.Add(Item.Cloth),"actual second paid fuel and finite venison fixture");
                yield return KeyUntil(Key.Tab,()=>mode==ScreenMode.Pack);work=true;craftQuery="suat thit nai bao quan";craftSelected=craftPage=0;
                Require(CraftingLedger.Search(craftQuery,Tr).Count==1&&g.PreviewCraft(CraftRecipeId.PreserveVenison).Ready,"actual second recipe");
                yield return Capture("PreservationVenisonReadyVI",.12f);
                before=g.MealNow;Require(g.ExecuteCraft(CraftRecipeId.PreserveVenison)=="Preserved meal ready"&&g.bag.Count(Item.Venison)==0&&g.bag.Count(Item.Ration)==2&&Mathf.Abs(g.MealNow-before-35)<.02f,"actual distinct second serving");
                selected=g.bag.OldestMealSlot();yield return Capture("PreservedIndividualRationsVI",.12f);
                string path=Path.Combine(output,"food-preservation-smoke-save.json");
                try
                {
                    Require(SaveSlots.Write(path,g),"actual disposable save");var copy=SaveSlots.Read(path);
                    Require(copy!=null,"actual two-ration save loads");
                    Debug.Log("Preservation save detail: now="+g.MealNow.ToString("R")+" reloadedNow="+copy.MealNow.ToString("R")+" first="+expiry.ToString("R")+" actual="+InventorySortChecks.Sequence(g.bag)+" reloaded="+InventorySortChecks.Sequence(copy.bag));
                    Require(copy.bag.Count(Item.Ration)==2&&copy.bag.MealDeadline(copy.bag.OldestMealSlot())==expiry&&InventorySortChecks.Sequence(copy.bag)==InventorySortChecks.Sequence(g.bag),"actual individual longer expiry survives reload");
                }
                finally{if(File.Exists(path))File.Delete(path);}
                var orchard=FoodPreservationChecks.OrchardMeal();Enter(orchard);Show(ScreenMode.Pack);work=true;
                prefs.vi=false;craftQuery="dried orchard meal";yield return Capture("PreservedOrchardRecipeEN",.12f);prefs.vi=true;craftQuery="suat tao say bao quan";yield return Capture("PreservedOrchardRecipeVI",.12f);
                Require(CraftingLedger.Search(craftQuery,Tr).Count==1&&CraftingLedger.Search(craftQuery,Tr)[0].Id==CraftRecipeId.PreserveApple,"actual searchable bilingual orchard recipe");
                Require(orchard.ExecuteCraft(CraftRecipeId.PreserveApple)=="Preserved meal ready"&&orchard.bag.Count(Item.Apple)==1&&orchard.bag.Count(Item.Ration)==1,"actual four fresh apple preservation transaction");
                FoodPreservationChecks.OrchardPreserve();
                var forestMeal=FoodPreservationChecks.MixedForestMeal();Enter(forestMeal);Show(ScreenMode.Pack);work=true;
                prefs.vi=false;craftQuery="preserved mixed forest fruit meal";yield return Capture("PreservedForestFruitEN",.12f);
                prefs.vi=true;craftQuery="suat qua rung hon hop bao quan";yield return Capture("PreservedForestFruitVI",.12f);
                Require(CraftingLedger.Search(craftQuery,Tr).Count==1&&CraftingLedger.Search(craftQuery,Tr)[0].Id==CraftRecipeId.PreserveMixedFruit&&
                    forestMeal.ExecuteCraft(CraftRecipeId.PreserveMixedFruit)=="Preserved meal ready"&&forestMeal.bag.Count(Item.Ration)==1&&
                    forestMeal.bag.Count(Item.Berries)==1&&forestMeal.bag.Count(Item.Apple)==0,"actual bilingual mixed forest fruit preservation");
                FoodPreservationChecks.MixedForestPreserve();
                prefs.vi=old;Debug.Log("Food preservation smoke PASS: actual Foxglove fire, bilingual searchable recipes, finite timed fish and venison rations, exact freshness and disposable save");inRun=false;RequestOrderlyExit();yield break;
            }
            if(blackridgeServiceSmoke)
            {
                void Require(bool ok,string why){if(ok)return;Debug.LogError("Blackridge service smoke failed: "+why);inRun=false;RequestOrderlyExit(1);throw new System.InvalidOperationException(why);}
                var g=new Expedition{scares=false,silence=999,minutes=815};g.enemies.Clear();bool old=economy;economy=false;
                var floor=g.ByKey(Parcel.Prison).above;var toilets=floor.items.FindAll(o=>o.kind==Fixture.Toilet);
                int count=floor.items.Count;Require(toilets.Count==2,"actual two existing cell toilets");
                foreach(var toilet in toilets)
                {
                    g.level=floor.Level;g.X=g.CameraX=toilet.X;g.Z=g.CameraZ=toilet.Z-1.15f;g.Refresh(true);g.Travel(0);g.Plant();g.enemies.Clear();Enter(g);g.noticeTime=0;zoom=4.3f;Present();yield return null;yield return null;
                    Require(chunks.TryGetValue(Parcel.Prison,out var c)&&c.parcel==floor&&c.decay!=null,"actual streamed detention floor");
                    Require(c.walls.Count==floor.walls.Count&&c.walls.TrueForAll(t=>t.name=="BlackridgeExteriorWall.0"||t.name=="BlackridgeInteriorWall.0")&&
                        c.tiles.GetComponent<Renderer>().sharedMaterial.name=="BlackridgeCellFloor","actual original concrete and painted wall meshes on unchanged parcel and stair opening");
                    Require(c.props.FindAll(p=>BlackridgeAppearance.RestBed(p.o)).Count==2&&c.props.FindAll(p=>BlackridgeAppearance.RestBed(p.o)).TrueForAll(p=>p.model.name=="BlackridgeRestBed.0"),"two actual original ordinary rest beds at existing fixtures");
                    Require(c.clinicalLamps.Count==3&&c.clinicalLamps.TrueForAll(l=>l.root.name=="PublicUtilityLamp.0"),"three ordinary actual circuit-linked lamps");
                    var root=c.decay.roots.Find(t=>t&&t.name=="Blackridge fixed cell service "+toilet.id);
                    var other=c.decay.roots.Find(t=>t&&t.name.StartsWith("Blackridge fixed cell service ")&&t!=root);
                    Require(root&&root.gameObject.activeInHierarchy&&root.parent==c.walls[BlackridgeServiceAppearance.RearWall(floor)]&&other&&!other.gameObject.activeInHierarchy,"actual cell-side visibility and rear wall attachment");
                    Require(floor.items.Count==count&&floor.items.FindAll(o=>o.kind==Fixture.InnerDoor).TrueForAll(o=>o.state.locked),"actual locks and inventory unchanged");
                    yield return Capture(toilet.X<floor.x?"BlackridgeWestCellService":"BlackridgeEastCellService",.16f);
                }
                var intake=floor.below;var desk=intake.items.Find(BlackridgeAppearance.IntakeDesk);
                g.level=0;g.X=g.CameraX=desk.X;g.Z=g.CameraZ=desk.Z+1.16f;g.Refresh(true);g.Travel(0);g.Plant();g.enemies.Clear();Present();yield return null;
                Require(chunks.TryGetValue(Parcel.Prison,out var entry)&&entry.parcel==intake&&entry.tiles.GetComponent<Renderer>().sharedMaterial.name=="BlackridgeIntakeFloor"&&
                    entry.props.Exists(p=>p.o==desk&&p.model.name=="BlackridgeIntakeDesk.0"&&p.moving&&p.moving.name=="DrawerBlackridgeIntake.0"),"original intake desk and moving drawer at actual fixture");
                Require(entry.props.Exists(p=>BlackridgeAppearance.InfirmaryBed(p.o)&&p.model.name=="MedicalStaffCot.0")&&entry.props.Exists(p=>BlackridgeAppearance.InfirmaryCabinet(p.o)&&p.model.name=="MedicalCabinet.0"&&p.o.state.stock==2),"actual ordinary infirmary fittings and unchanged finite contents");
                yield return Capture("BlackridgeActualIntake",.16f);
                g.level=0;g.X=g.CameraX=0;g.Z=g.CameraZ=0;g.Refresh(true);g.Travel(0);g.Plant();Present();yield return null;Require(!chunks.ContainsKey(Parcel.Prison),"actual stream-out");
                economy=old;Debug.Log("Blackridge service smoke PASS: two actual porcelain locations, separate cell reveal, bounded wall details and stream retirement");inRun=false;RequestOrderlyExit();yield break;
            }
            if(mercyCubicleSmoke)
            {
                void Require(bool ok,string why){if(ok)return;Debug.LogError("Mercy cubicle smoke failed: "+why);inRun=false;RequestOrderlyExit(1);throw new System.InvalidOperationException(why);}
                var g=new Expedition{scares=false,silence=999,minutes=800};g.enemies.Clear();bool oldEconomy=economy;economy=false;
                var mercy=g.ByKey(Parcel.Mercy);
                g.X=g.CameraX=mercy.x;g.Z=g.CameraZ=mercy.z-mercy.d-2.15f;
                g.level=0;g.Refresh(true);g.Travel(0);g.Plant();g.enemies.Clear();Enter(g);g.noticeTime=0;zoom=8;Present();yield return null;
                Require(chunks.TryGetValue(Parcel.Mercy,out var exterior)&&exterior.facade.Exists(t=>t&&t.name=="MERCY HOSPITAL")&&
                    exterior.facade.Exists(t=>t&&t.name.StartsWith("MedicalExteriorWindow.")),"actual recognizable hospital exterior and upper clinical glazing");
                yield return Capture("MercyPilotExterior",.18f);

                Require(exterior.roof&&exterior.roof.name.StartsWith("MedicalRoof.")&&
                    exterior.facade.FindAll(t=>t&&t.name.StartsWith("MedicalParapet.")).Count==4&&
                    exterior.facade.FindAll(t=>t&&t.name.StartsWith("MedicalRoofPlant.")).Count==2&&
                    exterior.facade.Exists(t=>t&&t.name.StartsWith("MercyEntryCanopy.")),"actual full institutional roof, coping, plant and supported canopy replace domestic tile and barrel props");
                Require(!exterior.facade.Exists(t=>t&&(t.name.StartsWith("Shipping.")||t.name.StartsWith("Barrel_01."))),"no generic shipping box/barrel on actual hospital roof");
                g.CameraX=mercy.x;g.CameraZ=mercy.z;zoom=12.5f;Present();
                yield return Capture("MercyPilotRoofOverview",.18f);
                foreach(int id in new[]{Parcel.Mercy,Parcel.WardFloor})
                {
                    var h=g.ByKey(id);var layout=HospitalCubicleAppearance.Layout(h,false);
                    Require(layout.Count==(id==Parcel.Mercy?1:2),"actual authored ground ward/ICU bed count");var plan=layout[0];int count=h.items.Count;
                    g.level=h.Level;g.X=g.CameraX=plan.X+1.44f;g.Z=g.CameraZ=plan.Z;g.Refresh(true);g.Travel(0);g.Plant();g.enemies.Clear();Enter(g);g.noticeTime=0;zoom=4.6f;Present();yield return null;yield return null;
                    Require(chunks.TryGetValue(Parcel.Mercy,out var c)&&c.parcel.id==id&&c.decay!=null,"actual detailed streamed Mercy floor "+id);
                    var cubicles=c.decay.roots.FindAll(t=>t&&t.name.StartsWith("Ward cubicle • "));
                    int visible=0;foreach(var root in cubicles)
                    {
                        if(root.gameObject.activeInHierarchy)visible++;
                        var mesh=root.GetComponent<MeshFilter>().sharedMesh;Require(mesh&&mesh.subMeshCount==2&&mesh.vertexCount<=320&&root.GetComponent<Collider>()==null&&c.indoor.Contains(root),"actual bounded two-material bed curtain mesh");
                    }
                    Require(cubicles.Count==layout.Count&&visible>0&&h.items.Count==count,"actual visible retracted fabric and no interaction changes");
                    int bedCount=0;string model=id==Parcel.Mercy?"MedicalBed.0":"MedicalBedICU.0";
                    foreach(var prop in c.props)
                    {
                        if(prop.o.kind!=Fixture.Bed)continue;bedCount++;
                        Require(prop.model&&prop.model.name==model&&prop.o.Bounds.w==2.1f&&prop.o.Bounds.d==.93f&&prop.o.Solid&&System.Linq.Enumerable.Contains(prop.o.Actions(g),"Sleep"),"actual correctly selected fitted clinical bed, original interaction/footprint");
                        var render=prop.model.GetComponentsInChildren<MeshRenderer>(true);
                        Require(render.Length>0&&prop.model.GetComponentsInChildren<Collider>(true).Length==0,"actual imported renders with no new physics collision");
                        var bounds=render[0].bounds;
                        var materialNames=new System.Collections.Generic.HashSet<string>();
                        foreach(var rr in render){bounds.Encapsulate(rr.bounds);foreach(var mat in rr.sharedMaterials)materialNames.Add(mat.name);}
                        Require(bounds.size.x>2&&bounds.size.x<=2.1f&&bounds.size.z>.83f&&bounds.size.z<=.93f&&materialNames.Contains("MedicalSteel")&&materialNames.Contains("MedicalLinen")&&materialNames.Count==6,"actual visible new bed dimensions and six materials");
                    }
                    Require(bedCount==layout.Count,"actual bed fixtures preserved on this floor");
                    var headwalls=c.models.FindAll(t=>t&&t.name.StartsWith("MedicalHeadwall."));
                    var monitors=c.models.FindAll(t=>t&&t.name.StartsWith("MedicalPatientMonitor."));
                    Require(headwalls.Count==bedCount&&monitors.Count==bedCount&&c.clinicalDisplays.Count==bedCount,"actual bedside clinical assets and distinct display material slots");
                    foreach(var t in headwalls)Require(t.position.x<h.x-h.w+.35f&&t.GetComponentsInChildren<Collider>(true).Length==0&&t.position.y>h.Elevation+1.1f,"wall-mounted real service rail above collision height");
                    UpdateClinicalDisplays(c);Require(c.clinicalPower==h.Power,"actual original circuit controls standby");
                    Require(c.clinicalLamps.Count==(id==Parcel.WardFloor?3:2),"actual distinct high wall-mounted fixtures and theatre light");
                    foreach(var lamp in c.clinicalLamps)Require(lamp.root.position.y>h.Elevation+2.1f&&lamp.root.GetComponentsInChildren<Collider>(true).Length==0,"actual mounted linear luminaire with no collision");

                    var panel=h.Find(Fixture.Panel);bool wasOn=panel.state.on;
                    // Synthetic test toggles actual original circuit and restores it.
                    if(h.MainsAvailable)
                    {
                        panel.state.on=false;UpdateClinicalDisplays(c);Require(c.clinicalPower==false,"actual grid outage clears display");
                        UpdateClinicalLighting(c,true);Require(c.clinicalLamps.TrueForAll(l=>!l.light.enabled&&l.last==0),"real blackout extinguishes all clinical lights");

                        var block=new MaterialPropertyBlock();
                        foreach(var binding in c.clinicalDisplays){binding.renderer.GetPropertyBlock(block,binding.index);Require(block.GetColor("_EmissionColor")==Color.black,"original circuit outage darkens actual emission");}
                        panel.state.on=true;UpdateClinicalDisplays(c);Require(c.clinicalPower==true,"actual breaker restores standby");
                        UpdateClinicalLighting(c,true);
                        Require(c.clinicalLamps.FindAll(l=>l.light.enabled).Count==1&&c.clinicalLamps.Exists(l=>l.light.enabled&&l.light.intensity>0),"actual powered revealed room and single bounded active light");

                        foreach(var binding in c.clinicalDisplays){binding.renderer.GetPropertyBlock(block,binding.index);Require(block.GetColor("_EmissionColor").g>.1f,"powered monitor shows actual standby glow");}
                    }
                    panel.state.on=wasOn;UpdateClinicalDisplays(c);UpdateClinicalLighting(c,true);

                    Require(c.walls.Count==h.walls.Count,"same real collision-wall count");
                    for(int wi=0;wi<c.walls.Count;wi++)
                    {
                        var wall=h.walls[wi];bool boundary=Mathf.Abs(wall.x-h.x)>h.w-.05f||Mathf.Abs(wall.z-h.z)>h.d-.05f;
                        Require(c.walls[wi].name.StartsWith(boundary?"MedicalExteriorWall.":"MedicalInteriorWall.")&&c.walls[wi].GetComponentsInChildren<Collider>(true).Length==0,"actual clinical wall module, original physical route retained");
                    }
                    Require(c.props.Exists(p=>p.o.kind==(id==Parcel.Mercy?Fixture.Door:Fixture.InnerDoor)&&p.model.name.StartsWith("MedicalDoor.")),"actual clinical vision-panel door on original access");
                    var medicine=c.props.Find(p=>p.o.kind==Fixture.Medicine);
                    string expectedCabinet=id==Parcel.WardFloor?"MercyWardCabinet":"MedicalCabinet";
                    Require(medicine!=null&&medicine.model.name==expectedCabinet+".0"&&medicine.moving&&medicine.moving.name==expectedCabinet+"Door.0"&&medicine.o.Container&&medicine.o==h.Find(Fixture.Medicine),"real medicine fixture and independently hinged clinical storage");
                    if(id==Parcel.WardFloor)Require(medicine.wardStatus&&medicine.wardLabelLeft&&medicine.wardLabelRight&&MedicalCampusAppearance.SecuredWardMedicine(medicine.o),"exact secured pharmacy state binding and identity");
                    Require(id!=Parcel.WardFloor||medicine.o.state.locked,"actual original pharmacy access restriction unchanged");
                    Require(Quaternion.Angle(medicine.model.rotation,Quaternion.Euler(0,MedicalCampusAppearance.DisplayYaw(medicine.o),0))<.2f,"actual clinical cabinet faces accessible aisle");
                    Require(c.props.FindAll(p=>MedicalCampusAppearance.BedsideCabinet(p.o)).TrueForAll(p=>p.model.name=="MedicalBedsideCabinet.0"&&p.moving.name=="DrawerMedicalReception.0"),"actual clinical bedside drawers and independent moving storage");
                    var desk=c.props.Find(p=>p.o.kind==Fixture.Desk);var sink=c.props.Find(p=>p.o.kind==Fixture.Sink);
                    Require(desk!=null&&desk.model.name=="MedicalReceptionDesk.0"&&desk.moving.name=="DrawerMedicalReception.0"&&desk.o.Container,"original interactive staff desk and real sliding drawer");
                    Require(sink!=null&&sink.model.name=="MedicalWashBasin.0"&&sink.o==h.Find(Fixture.Sink),"actual clinical basin and original water fixture");
                    if(id==Parcel.Mercy)Require(c.props.FindAll(p=>p.o.kind==Fixture.Chair).TrueForAll(p=>p.model.name=="MedicalWaitingChair.0"),"actual existing waiting chairs now clinical vinyl seats");




                    yield return Capture(id==Parcel.Mercy?"MercyEmergencyCubicle":"MercyICUCubicles",.18f);
                    if(id==Parcel.Mercy)
                    {
                        var supplies=h.Find(Fixture.Cupboard);var cabinet=c.props.Find(p=>p.o==supplies);
                        Require(supplies.id==4917&&supplies.state.stock==2&&supplies.loot==Item.Bandage&&supplies.Solid&&
                            cabinet!=null&&cabinet.model.name=="MedicalCabinet.0"&&cabinet.moving&&cabinet.moving.name=="MedicalCabinetDoor.0"&&
                            Quaternion.Angle(cabinet.model.rotation,Quaternion.Euler(0,90,0))<.2f&&
                            cabinet.model.GetComponentsInChildren<Collider>(true).Length==0&&cabinet.moving.GetComponentsInChildren<Collider>(true).Length==0,
                            "actual clinical cabinet and hinge only on original stocked fitting");
                        g.X=g.CameraX=supplies.X+1.1f;g.Z=g.CameraZ=supplies.Z;g.Refresh(true);g.Travel(0);g.Plant();Present();yield return null;
                        Require(h.Contains(g.X,g.Z)&&!supplies.Bounds.Overlaps(g.X,g.Z)&&g.Range(supplies.X,supplies.Z)<2,"actual room-side cabinet stance");
                        c=chunks[Parcel.Mercy];cabinet=c.props.Find(p=>p.o==supplies);
                        var hingeClosed=cabinet.moving.rotation;
                        yield return Capture("MercyAdmissionsCabinetClosed",.18f);
                        int stock=supplies.state.stock;
                        g.Act(supplies,"Open");Require(supplies.state.open,"actual ordinary cabinet open");
                        Animate(cabinet,1);Present();yield return null;
                        Require(Quaternion.Angle(hingeClosed,cabinet.moving.rotation)>80&&supplies.state.stock==stock&&supplies.Solid,"actual independent door opens while physical footprint and stock remain");
                        yield return Capture("MercyAdmissionsCabinetOpened",.18f);
                        g.Act(supplies,"Close");Animate(cabinet,1);Present();yield return null;
                        Require(!supplies.state.open&&supplies.state.stock==stock&&Quaternion.Angle(hingeClosed,cabinet.moving.rotation)<.2f,"actual cabinet closes on original hinge");
                        yield return Capture("MercyAdmissionsCabinetReclosed",.18f);
                    }
                }
                var surgery=g.ByKey(Parcel.WardFloor);var table=surgery.Find(Fixture.Table);var medicalCase=surgery.Find(Fixture.Case);
                Require(MedicalCampusAppearance.TheatreTable(table)&&MedicalCampusAppearance.TheatreCase(medicalCase)&&table.Bounds.w==2&&table.Bounds.d==.70f&&table.Solid&&medicalCase.state.stock==2,"actual full-sized surgery table and finite supply case on original IDs");
                g.level=surgery.Level;g.X=g.CameraX=table.X+1.5f;g.Z=g.CameraZ=table.Z;g.Refresh(true);g.Travel(0);g.Plant();g.enemies.Clear();Enter(g);zoom=5.15f;Present();yield return null;
                Require(chunks.TryGetValue(Parcel.Mercy,out var theatre)&&theatre.parcel==surgery&&
                    theatre.props.Exists(p=>p.o==table&&p.model.name=="MedicalOperatingTable.0")&&theatre.props.Exists(p=>p.o==medicalCase&&p.model.name=="medical_box.0")&&
                    theatre.models.Exists(t=>t&&t.name.StartsWith("MedicalOperatingLight.")),"actual dedicated operating theatre with original interactions and elevated surgical fixture");
                yield return Capture("MercyActualOperatingTheatre",.16f);
                foreach(int site in new[]{50,51,52,53,54,MedicalCampusAppearance.OxygenLab})
                {
                    var h=g.ByKey(site);int count=h.items.Count;
                    g.level=0;g.X=g.CameraX=h.x;g.Z=g.CameraZ=h.z-h.d-2.15f;g.Refresh(true);g.Travel(0);g.Plant();g.enemies.Clear();Enter(g);zoom=8;g.noticeTime=0;Present();yield return null;
                    Require(chunks.TryGetValue(site,out var clinicalChunk)&&clinicalChunk.parcel==h&&clinicalChunk.facade.Exists(t=>t&&t.name==MedicalCampusAppearance.ExteriorName(site)),"actual medical pavilion exterior role "+site);
                    yield return Capture("MercyCampus"+site+"Exterior",.12f);
                    if(!MedicalCampusAppearance.Clinical(site))continue;
                    var bed=h.Find(Fixture.Bed);var med=h.Find(Fixture.Medicine);
                    Require(bed!=null&&med!=null,"actual original site fixtures");
                    bool patient=MedicalCampusAppearance.PatientBay(site);
                    g.X=g.CameraX=patient?bed.X+1.44f:med.X-1.35f;g.Z=g.CameraZ=patient?bed.Z:med.Z;
                    g.Refresh(true);g.Travel(0);g.Plant();g.enemies.Clear();Enter(g);zoom=4.8f;g.noticeTime=0;Present();yield return null;
                    Require(chunks.TryGetValue(site,out clinicalChunk)&&clinicalChunk.parcel==h&&h.items.Count==count&&clinicalChunk.indoor.Exists(t=>t&&t.name==MedicalCampusAppearance.RearLabel(site)),"actual distinct real interior role and no new inventory");
                    var actualBed=clinicalChunk.props.Find(p=>p.o==bed);
                    Require(actualBed!=null&&actualBed.model.name.StartsWith(patient?"MedicalBed.":"MedicalStaffCot.")&&clinicalChunk.clinicalDisplays.Count==(patient||site==MedicalCampusAppearance.OxygenLab?1:0),"actual treatment bay vs staff cot separation");
                    Require(clinicalChunk.props.Exists(p=>p.o==med&&p.model.name=="MedicalCabinet.0"&&p.moving.name=="MedicalCabinetDoor.0"&&Quaternion.Angle(p.model.rotation,Quaternion.Euler(0,180,0))<.2f),"actual medicine stock cabinet faces room instead of wall");
                    Require(clinicalChunk.props.FindAll(p=>MedicalCampusAppearance.BedsideCabinet(p.o)).TrueForAll(p=>p.model.name=="MedicalBedsideCabinet.0"&&p.moving.name=="DrawerMedicalReception.0"),"actual clinical cabinet and real drawers");
                    if(site is MedicalCampusAppearance.Dispensary or MedicalCampusAppearance.Pharmacy)
                    {
                        Require(clinicalChunk.tiles.GetComponent<Renderer>().sharedMaterial.name=="MedicalDispensingFloor"&&clinicalChunk.tiles.GetComponent<Renderer>().sharedMaterial.GetTexture("_BaseMap").name=="medical_vinyl_sheet","actual distinct dispensary flooring");
                        var shelf=h.Find(Fixture.Bookcase);var rack=clinicalChunk.props.Find(p=>p.o==shelf);
                        Require(MedicalCampusAppearance.DispensingRack(shelf)&&shelf.Container&&rack!=null&&rack.model.name=="MedicalDispensingRack.0"&&shelf.Title=="Dispensing records rack","actual dedicated dispensing records rack and original searchable fixture");
                        var stock=shelf.state.stock;var bounds=shelf.Bounds;var previous=shelf.state.searched;
                        shelf.state.searched=true;Present();yield return null;
                        Require(shelf.state.stock==stock&&shelf.Bounds.w==bounds.w&&shelf.Bounds.d==bounds.d&&Quaternion.Angle(rack.model.rotation,Quaternion.Euler(0,shelf.yaw,0))<.1f,"searched shelf preserves stock, footprint and real rack orientation");
                        shelf.state.searched=previous;
                        g.X=g.CameraX=shelf.X-1.35f;g.Z=g.CameraZ=shelf.Z;g.Refresh(true);g.Travel(0);g.Plant();g.enemies.Clear();Enter(g);zoom=4.8f;g.noticeTime=0;Present();yield return null;
                        yield return Capture("MercyDispensing"+site+"Rack",.12f);
                    }
                    if(site==MedicalCampusAppearance.OxygenLab)
                    {
                        var bench=h.items.Find(MedicalCampusAppearance.LabBench);var benchProp=clinicalChunk.props.Find(p=>p.o==bench);
                        Require(bench!=null&&bench.Container&&bench.Solid&&bench.state.stock==3&&benchProp!=null&&benchProp.model.name=="MedicalLabBench.0"&&benchProp.moving.name=="DrawerMedicalReception.0","actual diagnostic bench on original lab fixture");
                        g.X=g.CameraX=bench.X;g.Z=g.CameraZ=bench.Z-1.35f;g.Refresh(true);g.Travel(0);g.Plant();g.enemies.Clear();Enter(g);zoom=4.8f;g.noticeTime=0;Present();yield return null;
                        Require(chunks.TryGetValue(site,out clinicalChunk)&&clinicalChunk.clinicalDisplays.Count==1,"actual one lab display binding");
                        var breaker=h.Find(Fixture.Panel);bool on=breaker.state.on;breaker.state.on=false;UpdateClinicalDisplays(clinicalChunk);
                        Require(clinicalChunk.clinicalPower==false,"actual lab circuit switch powers down display");
                        breaker.state.on=true;UpdateClinicalDisplays(clinicalChunk);
                        Require(clinicalChunk.clinicalPower==h.Power,"actual restored lab display follows real power");
                        breaker.state.on=on;UpdateClinicalDisplays(clinicalChunk);
                        yield return Capture("MercyOxygenLabBench",.14f);
                    }
                    yield return Capture("MercyCampus"+site+"Interior",.12f);
                }
                g.level=0;g.X=g.CameraX=0;g.Z=g.CameraZ=0;g.Refresh(true);g.Travel(0);g.Plant();Present();yield return null;
                Require(!chunks.ContainsKey(Parcel.Mercy),"actual retired Mercy detail");
                economy=oldEconomy;Debug.Log("Mercy cubicle smoke PASS: actual original bed footprints, revealed ground/ICU textile and bounded streamed retirement");inRun=false;RequestOrderlyExit();yield break;
            }
            if(calderStationSmoke)
            {
                void Require(bool ok,string why){if(ok)return;Debug.LogError("Calder station smoke failed: "+why);inRun=false;RequestOrderlyExit(1);throw new System.InvalidOperationException(why);}
                Show(ScreenMode.New);scareMode=false;selectedPopulation=AmbientPopulation.Standard;selectedStartChallenge=StartChallenge.Standard;
                selectedOrigin=SurvivorOrigin.FireResponder;nameField=SurvivorBackground.Name(selectedOrigin);Begin();var g=game;
                g.enemies.Clear();g.silence=999;g.minutes=700;g.clockResidual=0;
                Require(g.Origin==SurvivorOrigin.FireResponder&&g.callsign=="Calder Reed","actual selected Calder origin and callsign");
                void At(float x,float z,int l=0){g.level=l;g.climb=0;g.X=g.CameraX=x;g.Z=g.CameraZ=z;g.Refresh(true);g.Travel(0);g.Plant();g.enemies.Clear();g.Progress();}
                void Use(Fitting o,string action)
                {
                    for(int n=0;n<16;n++)
                    {
                        float a=n*Mathf.PI/8;At(o.X+1.15f*Mathf.Cos(a),o.Z+1.15f*Mathf.Sin(a),o.house.Level);
                        if(!o.house.Contains(g.X,g.Z)||g.obstacles.Exists(b=>b.Overlaps(g.X,g.Z))||!o.house.Sight(g.X,g.Z,o.X,o.Z))continue;
                        g.Act(o,action);g.Progress();return;
                    }
                    Require(false,"actual accessible fixture "+o.label+" "+o.kind);
                }
                void Take(Fitting o)
                {
                    if(!o.state.open)Use(o,"Open");Use(o,"Search");
                    for(int n=0;n<200&&g.searching!=null;n++)g.Step(0,0,false,false,false,.05f);
                    Require(o.state.searched,"real timed search");int stock=o.state.stock;Use(o,"Take");Require(o.state.stock==stock-1,"real finite stock");
                }
                var h=g.ByKey(Parcel.FireStation);var log=h.Find(Fixture.Note);var ledger=h.above.items.Find(o=>o.label=="Training ledger");
                var bay=h.items.Find(o=>o.label=="Apparatus bay shutter");var window=h.Find(Fixture.Window);
                Use(log,"Inspect");Require(g.fireCrewCall&&g.PersonalStoryStage==1,"real crew dispatch");
                Use(h.Find(Fixture.Panel),"Switch on");Use(h.items.Find(o=>o.label=="Station water manifold"),"Charge water main");
                Require(g.fireWaterOnline&&g.PersonalStoryStage==2,"real restored water main");
                Use(h.above.items.Find(o=>o.label=="Tower dormitory"),"Release");Take(h.above.items.Find(o=>o.label=="Rescue tools"));
                Require(g.PersonalStoryStage==3,"real finite rescue hammer");At(0,0);int initial=g.MissionSkillPoints;
                Require(g.FilePersonalStory()&&g.PersonalStoryCompleted&&g.MissionSkillPoints==initial+3&&!g.CalderStationDiscovered,"actual first home report and original reward");
                Use(log,"Inspect");Require(g.CalderStationActive,"genuine second dispatch");
                Show(ScreenMode.Journal);yield return null;Require(personalPage&&maraSecondPage,"automatic new Calder personal page");
                bool old=prefs.vi;prefs.vi=false;yield return Capture("CalderStationReadinessEN",.12f);prefs.vi=true;Require(Tr("The station after the fire")!="The station after the fire","actual Vietnamese title");yield return Capture("CalderStationReadinessVI",.12f);prefs.vi=old;
                Require(g.TrackCalderStation()&&g.Destination(out float tx,out float tz)&&tx==h.Find(Fixture.Stairs).X&&tz==h.Find(Fixture.Stairs).Z,"actual stair destination");
                Require(System.Linq.Enumerable.Any(ObjectiveInbox.Build(g),row=>row.Kind==ObjectiveInboxKind.CalderStation&&row.Tracked),"actual tracked personal inbox");
                Show(ScreenMode.Map);CenterMap(h.x,h.z);yield return Capture("CalderStationMap",.12f);Show(ScreenMode.Play);
                Use(ledger,"Inspect");Require(g.calderStationLedgerAt>0,"actual upper training ledger");
                yield return Capture("CalderStationLedger",.12f);
                Take(g.ByKey(81).items.Find(o=>o.kind==Fixture.Cupboard&&o.loot==Item.Wood&&o.state.stock>0));int wood=g.bag.Count(Item.Wood);
                Use(window,"Board");Require(window.state.boarded&&g.CalderBoardEvidence&&g.bag.Count(Item.Wood)==wood-1,"actual plank spent on original rear window");
                yield return Capture("CalderStationPaidWindow",.12f);
                Use(bay,"Open");Require(bay.state.open&&!g.CalderBayEvidence,"real opening alone no test");Use(bay,"Close");
                Require(!bay.state.open&&g.CalderBayEvidence&&g.CalderStationReady,"real tested closed shutter");
                yield return Capture("CalderStationClosedBay",.12f);
                string path=Path.Combine(output,"calder-station-smoke-save.json");
                try
                {
                    Require(SaveSlots.Write(path,g),"actual prepared disposable save");
                    Use(log,"Inspect");Require(g.CalderCanFileShelter&&!g.CalderCanFileAccess,"correct closed choice");
                    Show(ScreenMode.Journal);yield return null;Require(personalPage&&maraSecondPage,"prepared personal chapter");
                    int pts=g.MissionSkillPoints;Require(g.FileCalderStation(false)=="Secured station report filed"&&g.MissionSkillPoints==pts&&g.tracking==0,"actual historical closed report no extra reward");
                    prefs.vi=false;yield return Capture("CalderStationShelterHistoricalEN",.12f);prefs.vi=true;yield return Capture("CalderStationShelterHistoricalVI",.12f);prefs.vi=old;
                    var copy=SaveSlots.Read(path);
                    Require(copy!=null&&copy.callsign=="Calder Reed"&&copy.CalderStationActive&&copy.CalderBoardEvidence&&copy.CalderBayEvidence&&copy.tracking==Expedition.CalderStationTracking,"actual prepared save restore");
                    Enter(copy);g=game;h=g.ByKey(Parcel.FireStation);log=h.Find(Fixture.Note);bay=h.items.Find(o=>o.label=="Apparatus bay shutter");Show(ScreenMode.Journal);yield return null;Require(personalPage&&maraSecondPage,"restored personal chapter automatically selected");Show(ScreenMode.Play);
                    Use(bay,"Open");Require(bay.state.open&&g.CalderBayEvidence,"actual opened tested bay");yield return Capture("CalderStationOpenedBay",.12f);
                    Use(log,"Inspect");Require(g.CalderCanFileAccess&&!g.CalderCanFileShelter,"correct accessible choice");Show(ScreenMode.Journal);yield return null;
                    pts=g.MissionSkillPoints;Require(g.FileCalderStation(true)=="Accessible station report filed"&&g.MissionSkillPoints==pts&&g.tracking==0,"actual historical open report no extra reward");
                    prefs.vi=false;yield return Capture("CalderStationAccessHistoricalEN",.12f);prefs.vi=true;yield return Capture("CalderStationAccessHistoricalVI",.12f);prefs.vi=old;
                    Require(SaveSlots.Write(path,g),"actual final disposable save");copy=SaveSlots.Read(path);
                    Require(copy!=null&&copy.callsign=="Calder Reed"&&copy.PersonalStoryCompleted&&copy.calderStationStatus==Expedition.CalderStationAccess&&copy.FileCalderStation(true)=="Station readiness report already filed","historical save and no repeat");
                }finally{prefs.vi=old;if(File.Exists(path))File.Delete(path);}
                Debug.Log("Calder station readiness smoke PASS: first actual dispatch, training ledger, finite window timber, real bay shutter positions, bilingual map and both historical saved choices");inRun=false;RequestOrderlyExit();yield break;
            }
            if(shorelineStationSmoke)
            {
                void Require(bool ok,string why){if(ok)return;Debug.LogError("Shoreline station smoke failed: "+why);inRun=false;RequestOrderlyExit(1);throw new System.InvalidOperationException(why);}
                var g=ShorelineStationChecks.Starter();bool old=prefs.vi;prefs.vi=false;g.bag.Add(Item.Wood);g.bag.Add(Item.Parts);Enter(g);zoom=4.3f;
                Require(GameObject.Find("Shoreline station marker")!=null&&g.ForestPrompt=="E   Prepare station (plank + scrap)"&&!shorelineBuiltView.activeSelf,"actual authored unprepared marker on reachable boardwalk");
                yield return Capture("ShorelineStationUnpreparedEN",.12f);
                yield return KeyUntil(Key.E,()=>g.ShorelineStationWork);Require(g.ShorelineStationWork,"actual E starts timed preparation");
                yield return WaitObserved(()=>!g.ShorelineStationWork,15,"shoreline preparation");
                Present();Require(g.shorelineStationBuilt&&g.bag.Count(Item.Wood)==0&&g.bag.Count(Item.Parts)==0&&shorelineBuiltView.activeInHierarchy,"actual paid setup and visible fictional service box");
                g.bag.Add(Item.Herbs);yield return KeyUntil(Key.E,()=>g.ShorelineStationWork);Require(g.ShorelineStationWork,"actual E starts paid set");
                yield return WaitObserved(()=>!g.ShorelineStationWork,15,"shoreline paid set/retrieval");Present();
                Require(g.shorelineStationState==ShorelineStation.Waiting&&g.bag.Count(Item.Herbs)==0&&g.FishRemaining==2&&shorelineFlag.sharedMaterial==shorelineFlagColors[1],"actual paid waiting indicator, no early catch");
                prefs.vi=true;Require(Tr(g.ForestPrompt.Substring(4))!=g.ForestPrompt.Substring(4),"actual Vietnamese timed countdown");yield return Capture("ShorelineStationWaitingVI",.12f);
                // The manual fishing spot remains a separate real boardwalk
                // interaction and consumes the same finite daily pool.
                ShorelineStationChecks.At(g,ForestGoods.FishX,ForestGoods.FishZ);Present();yield return null;
                yield return KeyUntil(Key.E,()=>g.ForestFishingWork);Require(g.ForestFishingWork,"actual E manual cast still available");
                yield return WaitObserved(()=>!g.ForestFishingWork,20,"shoreline manual catch");
                Require(g.bag.Count(Item.Fish)==1&&g.FishRemaining==1,"one actual manual catch");
                g.Advance(Mathf.Max(.05f,g.shorelineStationDue-g.MealNow+.05f));Require(g.shorelineStationState==ShorelineStation.Caught&&g.FishRemaining==0&&g.bag.Count(Item.Fish)==1,"actual due catch consumes last shared fish");
                ShorelineStationChecks.AtStation(g);Present();Require(shorelineFlag.sharedMaterial==shorelineFlagColors[2]&&g.ForestPrompt=="E   Retrieve station fish","visible caught indicator and actual contextual retrieve action");
                yield return Capture("ShorelineStationCaughtVI",.12f);float expiry=g.ShorelineCatchDeadline;
                string path=Path.Combine(output,"shoreline-station-smoke-save.json");
                try
                {
                    Require(SaveSlots.Write(path,g),"actual caught save");var copy=SaveSlots.Read(path);
                    Require(copy!=null&&copy.shorelineStationState==ShorelineStation.Caught&&copy.FishRemaining==0&&copy.ShorelineCatchDeadline==expiry,"actual finite caught state and deadline reloaded");
                }
                finally{if(File.Exists(path))File.Delete(path);}
                yield return KeyUntil(Key.E,()=>g.ShorelineStationWork);Require(g.ShorelineStationWork,"actual E starts retrieval");
                yield return WaitObserved(()=>!g.ShorelineStationWork,15,"shoreline paid set/retrieval");Present();
                int slot=System.Array.FindIndex(g.bag.ids,id=>id==(int)Item.Fish);
                Require(g.shorelineStationState==ShorelineStation.Idle&&g.bag.Count(Item.Fish)==2&&g.bag.LatestPerishableDeadline(slot)==expiry&&g.FishRemaining==0&&shorelineFlag.sharedMaterial==shorelineFlagColors[0],"actual one retrieved serving, exact deadline and idle flag");
                yield return Capture("ShorelineStationRetrievedVI",.12f);
                prefs.vi=old;Debug.Log("Shoreline station smoke PASS: real visible marker and state, actual E preparation, set, manual fishing and retrieval, shared finite pool and bilingual saved deadline");inRun=false;RequestOrderlyExit();yield break;
            }
            if(policeInteriorDetailSmoke)
            {
                void Require(bool ok,string why){if(ok)return;Debug.LogError("Police interior smoke failed: "+why);inRun=false;RequestOrderlyExit(1);throw new System.InvalidOperationException(why);}
                var g=new Expedition{scares=false,silence=999,minutes=815};g.enemies.Clear();bool oldEconomy=economy;economy=false;
                var ground=g.ByKey(Parcel.Police);var upper=ground.above;
                void At(Parcel h,float x,float z)
                {
                    g.level=h.Level;g.X=g.CameraX=x;g.Z=g.CameraZ=z;g.Refresh(true);g.Travel(0);g.Plant();g.enemies.Clear();
                }
                At(ground,ground.x,ground.z-ground.d-2.2f);Enter(g);g.noticeTime=0;zoom=7.5f;Present();yield return null;yield return null;
                Require(chunks.TryGetValue(Parcel.Police,out var civicExterior)&&civicExterior.roof.name.StartsWith("MedicalRoof.")&&civicExterior.facade.Exists(t=>t.name.StartsWith("PoliceCanopy."))&&civicExterior.facade.Exists(t=>t.name.StartsWith("PoliceExteriorWindow."))&&civicExterior.facade.Exists(t=>t.name.StartsWith("PoliceParapet.")),"actual civic canopy and institutional roof at original station");
                Require(civicExterior.props.Exists(p=>p.o.kind==Fixture.Door&&p.model.name=="PolicePublicDoor.0"),"actual public hinged glazed entrance");
                yield return Capture("PoliceCivicExterior",.15f);
                var desk=ground.Find(Fixture.Desk);At(ground,desk.X+1.55f,desk.Z+.7f);Enter(g);g.noticeTime=0;zoom=4.8f;Present();yield return null;yield return null;
                Require(chunks.TryGetValue(Parcel.Police,out var c)&&c.parcel==ground&&c.tiles&&c.tiles.gameObject.activeSelf&&c.tiles.GetComponent<MeshRenderer>().sharedMaterial.name=="PoliceReceptionFloor","actual reception floor");
                var civicFloor=c.tiles.GetComponent<MeshRenderer>().sharedMaterial;
                Require(civicFloor.GetTexture("_BaseMap").name=="civic_terrazzo"&&civicFloor.GetTexture("_BumpMap").name=="civic_terrazzo_N",
                    "actual custom matching civic terrazzo albedo and tangent-space normal");
                Require(c.walls.Count==ground.walls.Count&&c.walls.TrueForAll(w=>w.name.StartsWith("PoliceExteriorWall.")||w.name.StartsWith("PoliceInteriorWall.")),"actual civic wall modules retain exact authored wall count");
                var reception=c.props.Find(p=>p.o==desk);
                Require(PoliceInteriorAppearance.PublicReception(desk)&&desk.Container&&desk.Solid&&desk.Bounds.w==.72f&&desk.Bounds.d==1.60f&&reception!=null&&reception.model.name=="PoliceReceptionDesk.0"&&reception.moving.name=="DrawerPoliceReception.0","actual public reception counter with physical footprint and independent searchable drawer");
                Require(c.props.Exists(p=>p.o.kind==Fixture.Chair&&p.model.name=="PolicePublicChair.0")&&
                    c.props.Exists(p=>p.o.kind==Fixture.Table&&p.model.name=="PoliceWritingTable.0"),
                    "actual matching civic seat and writing table on existing physical fixtures");
                yield return Capture("PoliceWeatheredReception",.18f);
                int itemCount=upper.items.Count;var plans=PoliceInteriorAppearance.Layout(upper);Require(plans.Count==2,"actual holding/evidence placements");
                foreach(var plan in plans)
                {
                    At(upper,plan.X,plan.Z-1.9f);Enter(g);g.noticeTime=0;zoom=4.55f;Present();yield return null;yield return null;
                    Require(chunks.TryGetValue(Parcel.Police,out c)&&c.parcel==upper&&c.tiles&&c.tileOpening&&c.tiles.GetComponent<MeshRenderer>().sharedMaterial.name=="PoliceDetentionFloor","actual upper concrete with real stair opening");
                    string title=plan.Kind==PoliceWallDetailKind.BookingScale?"Detention • worn booking chart":"Detention • empty evidence catalog";
                    var wall=c.decay.roots.Find(t=>t&&t.name==title);
                    Require(wall&&wall.parent==c.walls[plan.Wall]&&wall.gameObject.activeInHierarchy&&wall.GetComponent<Collider>()==null&&c.indoor.Contains(wall),"actual visible wall detail "+title);
                    var opposite=c.decay.roots.Find(t=>t&&t.name.StartsWith("Detention • ")&&t!=wall);
                    Require(opposite&&!opposite.gameObject.activeInHierarchy,"unrevealed opposite real room");
                    Require(upper.items.Count==itemCount&&upper.items.FindAll(f=>f.kind==Fixture.InnerDoor).TrueForAll(f=>f.state.locked&&!f.state.open),"real locked gates unchanged");
                    Require(c.props.Exists(p=>p.o.kind==Fixture.Bed&&p.model.name=="PoliceRestCot.0"),"actual ordinary institutional rest furniture preserving bed interaction");
                    yield return Capture(plan.Kind==PoliceWallDetailKind.BookingScale?"PoliceHoldingBookingChart":"PoliceEvidenceCatalog",.18f);
                }
                At(g.shelter,0,0);Present();yield return null;Require(!chunks.ContainsKey(Parcel.Police),"actual retired police surfaces");
                economy=oldEconomy;Debug.Log("Police interior smoke PASS: actual distinct source floors, physical stair opening, room-scoped wall details and unchanged gate access");inRun=false;RequestOrderlyExit();yield break;
            }
            if(residentShelterPoseSmoke)
            {
                void Require(bool ok,string why){if(ok)return;Debug.LogError("Resident shelter pose failed: "+why);inRun=false;RequestOrderlyExit(1);throw new System.InvalidOperationException(why);}
                foreach(bool cold in new[]{true,false})
                {
                    var g=cold?ResidentRainRestChecks.ExposedColdBunk():ResidentRainRestChecks.ExposedBunk();
                    var p=g.camp.people[0];p.armed=false;
                    for(int i=0;i<460;i++)g.Step(0,0,false,false,false,.05f);
                    var expected=cold?ResidentShelterPose.ColdHuddle:ResidentShelterPose.RainRest;
                    Require(g.shelter.Contains(p.x,p.z)&&ResidentShelterPoseAppearance.Look(g,p,false)==expected,"actual resident physically arrived under roof");
                    g.CameraX=p.x;g.CameraZ=p.z;Enter(g);zoom=3.8f;Present();g.noticeTime=0;
                    for(int i=0;i<60&&(neighbors[p.id]==null||neighbors[p.id].ShelterPoseWeight<.80f);i++)yield return null;
                    Require(neighbors[p.id]!=null&&neighbors[p.id].AppliedShelterPose==expected&&neighbors[p.id].ShelterPoseWeight>=.80f,"actual healthy original rig weather pose");
                    yield return Capture(cold?"ResidentArrivedColdHuddle":"ResidentArrivedRainRest",.10f);
                    g.minutes=cold?ResidentRainRestChecks.DryWarmInterval(g):740;g.Step(0,0,false,false,false,.05f);Present();
                    Require(neighbors[p.id].AppliedShelterPose==ResidentShelterPose.Standing,"actual dry return immediately removes overlay");
                }
                Debug.Log("Resident shelter pose smoke PASS: actual arrived cold and rain resident upper-body presentation, no action/gait changes");inRun=false;RequestOrderlyExit();yield break;
            }
            if(residentColdRestSmoke)
            {
                void Require(bool ok,string why){if(ok)return;Debug.LogError("Resident cold rest smoke failed: "+why);inRun=false;RequestOrderlyExit(1);throw new System.InvalidOperationException(why);}
                var g=ResidentRainRestChecks.ExposedColdBunk();var p=g.camp.people[0];Enter(g);zoom=6.2f;
                yield return Capture("ColdRestOutdoorStart",.12f);
                for(int i=0;i<450;i++){float x=p.x,z=p.z;g.Step(0,0,false,false,false,.05f);Require(p.Gap(x,z)<.25f&&!g.obstacles.Exists(b=>b.Overlaps(p.x,p.z)),"actual safe physical roof route");}
                Require(g.ColdRestWeather&&!g.Raining&&g.shelter.Contains(p.x,p.z)&&p.activity=="Sheltering from cold","actual dry cold off-duty shelter");
                Present();bool old=prefs.vi;prefs.vi=true;yield return Capture("ColdRestShelterVI",.12f);prefs.vi=old;
                g.minutes=ResidentRainRestChecks.DryWarmInterval(g);for(int i=0;i<450;i++)g.Step(0,0,false,false,false,.05f);
                Require(!g.ColdRestWeather&&!g.Raining&&!g.shelter.Contains(p.x,p.z)&&p.Gap(g.camp.sites[0].X,g.camp.sites[0].Z)<1.51f,"actual dry daytime bunk return");
                Present();yield return Capture("ColdRestDaytimeBunk",.12f);
                ResidentRainRestChecks.ColdRestChecks();Debug.Log("Resident cold rest smoke PASS: actual physical winter shelter, dry daytime return, real duties and closed door priority");inRun=false;RequestOrderlyExit();yield break;
            }
            if(schoolPersonalSmoke)
            {
                void Require(bool ok,string why){if(ok)return;Debug.LogError("School personal detail smoke failed: "+why);inRun=false;RequestOrderlyExit(1);throw new System.InvalidOperationException(why);}
                var g=new Expedition{scares=false,silence=999,minutes=740};g.enemies.Clear();var school=g.ByKey(Parcel.School);
                var stock=new System.Collections.Generic.Dictionary<int,int>();
                foreach(var h in new[]{school,school.above})foreach(var o in h.items)stock[o.id]=o.state.stock;
                Enter(g);bool old=economy;economy=false;zoom=3.65f;
                void At(Fitting item)
                {
                    g.level=item.house.Level;g.climb=0;bool approached=false;
                    for(int i=0;i<24;i++)
                    {
                        float a=i*Mathf.PI/12;g.X=g.CameraX=item.X+1.2f*Mathf.Cos(a);g.Z=g.CameraZ=item.Z+1.2f*Mathf.Sin(a);
                        g.Refresh(true);g.Travel(0);g.Plant();
                        if(g.inside==item.house&&item.house.Sight(g.X,g.Z,item.X,item.Z)&&g.Clear(g.X,g.Z,g.X,g.Z,movement:true,padding:.22f)){approached=true;break;}
                    }
                    Require(approached,"actual free indoor viewpoint to real school furniture");g.revision++;g.noticeTime=g.eventTime=0;Present();
                }
                foreach(var h in new[]{school,school.above})
                {
                    var item=h.items.Find(o=>SchoolPersonalDressing.Plan(o).Length>0);
                    Require(item!=null,"actual authored eligible table or student desk");At(item);yield return null;
                    // Streaming intentionally keys both floors by the ground parcel ID.
                    Require(chunks.TryGetValue(school.id,out var schoolChunk)&&schoolChunk.parcel==h,"actual streamed original school floor");
                    var dressed=schoolChunk.props.FindAll(p=>p.schoolDressing!=null);
                    Require(dressed.Count==(h.id==school.id?3:6),"actual distinct original cafeteria or classroom fixtures detailed");
                    foreach(var p in dressed)
                    {
                        Require(p.schoolDressing.parent==p.model&&p.schoolDressing.GetComponentsInChildren<Collider>(true).Length==0&&p.schoolDressing.childCount==SchoolPersonalDressing.Plan(p.o).Length,"actual fitted render-only school belongings");
                        Require(p.o.state.stock==stock[p.o.id],"original finite loot unchanged");
                    }
                    if(h.id!=school.id)
                    {
                        Require(dressed.TrueForAll(p=>SchoolAppearance.StudentDesk(p.o)&&p.model.name=="SchoolStudentDesk.0"&&p.moving.name=="DrawerSchoolDesk.0"),
                            "actual six student desks with original independent tray and fitted belongings");
                        var chairs=schoolChunk.props.FindAll(p=>SchoolAppearance.StudentChair(p.o));
                        Require(chairs.Count==6&&chairs.TrueForAll(p=>p.model.name=="SchoolClassroomChair.0"&&Quaternion.Angle(p.model.rotation,Quaternion.identity)<.15f),
                            "actual six classroom chairs face their authored desks");
                        var desk=dressed[0];At(desk.o);Present();float initial=(desk.moving.position-desk.model.position).magnitude;
                        g.Act(desk.o,"Open");yield return new WaitForSecondsRealtime(.4f);Present();
                        Require(desk.o.state.open&&desk.o.state.stock==stock[desk.o.id]&&(desk.moving.position-desk.model.position).magnitude>initial+.025f,
                            "actual opened independent student tray retains original stock");
                        yield return Capture("WillowActualStudentDrawerOpen",.13f);
                        g.Act(desk.o,"Close");
                    }
                    else
                        Require(schoolChunk.props.FindAll(p=>SchoolAppearance.Library(p.o)).Count==3&&schoolChunk.props.FindAll(p=>SchoolAppearance.Library(p.o)).TrueForAll(p=>p.model.name=="SchoolLibraryShelf.0"&&p.o.state.stock==stock[p.o.id]),"actual three original finite library shelves");
                    yield return Capture(h.id==school.id?"WillowAbandonedLunchTables":"WillowAbandonedStudentDesks",.12f);
                }
                economy=old;
                Debug.Log("School personal detail smoke PASS: original ground lunch tables and six actual student desks, fitted original render-only belongings and unchanged stock");inRun=false;RequestOrderlyExit();yield break;
            }
            if(vergeGrowthSmoke)
            {
                void Require(bool ok,string why){if(ok)return;Debug.LogError("Verge growth smoke failed: "+why);inRun=false;RequestOrderlyExit(1);throw new System.InvalidOperationException(why);}
                var g=new Expedition{scares=false,silence=999,minutes=755,hungerPerHour=0,thirstPerHour=0,fatiguePerHour=0};g.enemies.Clear();
                Require(VergeGrowthAppearance.CaptureSite(g,out var curb)&&curb.Vertical,"actual sidewalk location on an authored town road");
                bool old=economy;var angle=view.transform.rotation;economy=false;
                g.X=curb.X-curb.Side*.85f;g.Z=curb.Z-.50f;g.CameraX=curb.X;g.CameraZ=curb.Z;
                g.Refresh(true);g.Travel(0);g.Plant();Enter(g);zoom=2.25f;view.transform.rotation=Quaternion.Euler(38,-45,0);
                void FrameCurb()
                {
                    g.noticeTime=g.eventTime=0;g.CameraX=curb.X;g.CameraZ=curb.Z;Present();
                    var vp=view.WorldToViewportPoint(new Vector3(curb.X,curb.CurbTop+.12f,curb.Z));
                    Require(vp.z>0&&vp.x>.20f&&vp.x<.80f&&vp.y>.20f&&vp.y<.80f,"actual selected growth patch in visible camera");
                }
                FrameCurb();yield return null;
                Require(!g.Indoors&&(!vergeRenderer||!vergeRenderer.gameObject.activeSelf),"actual early curb clear");
                yield return Capture("GreywoodCurbDayOne",.08f);
                g.Advance(4*1440);FrameCurb();yield return null;
                Require(g.day==5&&vergeRenderer&&vergeRenderer.gameObject.activeSelf&&vergePlan.Exists(p=>p.Id==curb.Id),"actual fifth-day growth on the same rooted curb");
                var actual=vergeMesh;int young=actual.vertexCount;
                yield return Capture("GreywoodCurbDayFive",.08f);
                g.Advance(25*1440);FrameCurb();yield return null;
                Require(g.day==30&&vergeMesh==actual&&vergeMesh.vertexCount>young*2&&vergePlan.Exists(p=>p.Id==curb.Id),"actual elapsed survival month grows the same outdoor patch");
                yield return Capture("GreywoodCurbDayThirty",.08f);
                int full=vergeMesh.vertexCount;economy=true;Present();
                Require(vergeMesh==actual&&vergeMesh.vertexCount<full&&vergePlan.Count<=VergeGrowthAppearance.EconomyCap,"bounded same mesh economy");
                economy=old;view.transform.rotation=angle;
                Debug.Log("Verge growth smoke PASS: actual same authored town curb across survival days one, five, thirty and lower draw density");inRun=false;RequestOrderlyExit();yield break;
            }
            if(gasStationFrontSmoke)
            {
                void Require(bool ok,string why){if(ok)return;Debug.LogError("Gas station frontage smoke failed: "+why);inRun=false;RequestOrderlyExit(1);throw new System.InvalidOperationException(why);}
                var g=new Expedition{scares=false,silence=999,day=2,minutes=760};g.enemies.Clear();
                var lot=g.ByKey(GasStopAppearance.ParcelId);
                Require(GasStopAppearance.TryFront(lot,out var door,out _,out _),"actual frontage and existing door");
                var stock=lot.Find(Fixture.Fuel);int count=lot.items.Count,units=stock.state.stock;
                bool old=economy;var angle=view.transform.rotation;economy=false;Enter(g);
                void At(float x,float z)
                {
                    g.X=g.CameraX=x;g.Z=g.CameraZ=z;g.Refresh(true);g.Travel(0);g.Plant();Present();
                }
                At(door.X,door.Z-3.4f);g.noticeTime=g.eventTime=0;view.transform.rotation=Quaternion.Euler(33,-37,0);zoom=5.35f;Present();yield return null;
                var outside=chunks[lot.id].grounds;
                Require(outside&&outside.gameObject.activeInHierarchy&&!g.Indoors&&!g.obstacles.Exists(b=>b.Overlaps(g.X,g.Z)),"actual visible front from a free outdoor point");
                float sx=g.X,sz=g.Z;for(int i=0;i<8;i++){g.Step(0,1,false,false,false,.035f);Present();yield return null;}
                Require(Expedition.Distance(sx,sz,g.X,g.Z)>.12f&&!g.Indoors&&lot.items.Count==count&&stock.state.stock==units,"real outdoor walk with the indoor fuel still unchanged");
                yield return Capture("MarketRowGasStationApproach",.08f);
                At(door.X+1.2f,door.Z-2.7f);view.transform.rotation=Quaternion.Euler(27,-25,0);zoom=3.85f;Present();yield return null;
                var fascia=outside.Find("Canopy and stripped fuel cabinets");
                var mesh=fascia.GetComponent<MeshFilter>().sharedMesh;
                Require(outside.GetComponentsInChildren<Collider>(true).Length==0,"attached visuals add no blocker");
                yield return Capture("MarketRowGasStationDeadGauges",.08f);
                economy=true;Present();Require(fascia.GetComponent<MeshFilter>().sharedMesh==mesh,"same compact geometry in economy");
                At(lot.x,lot.z);Require(!outside.gameObject.activeInHierarchy,"actual inside cutaway hides outdoor facade");
                At(8,10);yield return null;Require(!outside&&mesh,"actual station retirement preserves reusable geometry");
                economy=old;view.transform.rotation=angle;
                Debug.Log("Gas station frontage smoke PASS: actual Market Row location, physically clear original roadside access, unchanged finite indoor fuel, exterior cutaway and streaming");inRun=false;RequestOrderlyExit();yield break;
            }
            if(willowPlaygroundSmoke)
            {
                void Require(bool ok,string why){if(ok)return;Debug.LogError("Willow playground smoke failed: "+why);inRun=false;RequestOrderlyExit(1);throw new System.InvalidOperationException(why);}
                var g=new Expedition{scares=false,silence=999,day=2,minutes=730};g.enemies.Clear();var school=g.ByKey(Parcel.School);
                Require(WillowPlaygroundAppearance.TrySwing(school,out var physical),"original school swing block");
                bool old=economy;var angle=view.transform.rotation;economy=false;
                void Approach(float x,float z)
                {
                    g.X=g.CameraX=x;g.Z=g.CameraZ=z;g.Refresh(true);g.Travel(0);g.Plant();Present();
                }
                Enter(g);Approach(school.x-.8f,school.z+school.d+4.6f);zoom=5.65f;
                view.transform.rotation=Quaternion.Euler(38,-45,0);Present();yield return null;
                var yard=chunks[school.id].grounds;
                var swing=yard.Find("Original standing swing pair");
                Require(!g.Indoors&&!g.obstacles.Exists(b=>b.Overlaps(g.X,g.Z))&&swing&&yard.Find("Willow original yard slab"),"actual open courtyard camera and original fit");
                Require(g.obstacles.Exists(b=>b.x==physical.x&&b.z==physical.z&&b.w==physical.w&&b.d==physical.d),"actual swing collision footprint unchanged");
                float footX=g.X,footZ=g.Z;
                for(int i=0;i<8;i++){g.Step(0,1,false,false,false,.035f);Present();yield return null;}
                Require(Expedition.Distance(footX,footZ,g.X,g.Z)>.12f&&!g.Indoors,"real movement on the open outdoor route");
                var shared=swing.GetComponent<MeshFilter>().sharedMesh;
                yield return Capture("WillowWeatheredPlayground",.08f);
                // Approach from the open chute, not through the original
                // swing footprint; outdoors keeps the real slab and shadows.
                Approach(school.x-1.55f,school.z+school.d+4.1f);zoom=3.55f;
                view.transform.rotation=Quaternion.Euler(31,-54,0);Present();yield return null;
                yield return Capture("WillowConnectedSwingClose",.08f);
                economy=true;Present();Require(swing.GetComponent<MeshFilter>().sharedMesh==shared,"same bounded swing survives economy");
                yield return Capture("WillowPlaygroundEconomy",.08f);
                Approach(8,10);yield return null;
                Require(!swing&&!chunks.ContainsKey(school.id)&&shared,"retire yard GameObjects while keeping reusable shared finish geometry");
                economy=old;view.transform.rotation=angle;
                Debug.Log("Willow playground smoke PASS: original outdoor route and collision, weathered yard, joined fitted swings, economy and stream retirement");inRun=false;RequestOrderlyExit();yield break;
            }
            if(coldChainReportSmoke)
            {
                void Require(bool ok,string why){if(ok)return;Debug.LogError("Cold-chain report smoke failed: "+why);inRun=false;RequestOrderlyExit(1);throw new System.InvalidOperationException(why);}
                var g=ColdChainReportChecks.NearCut();Enter(g);bool old=prefs.vi;prefs.vi=false;
                var chainFridge=g.shelter.Find(Fixture.Fridge);
                ColdChainReportChecks.FirstCut(g);Require(g.ColdChainUrgent&&g.TrackColdChain(),"actual powered cold storage followed by scheduled interruption");
                Show(ScreenMode.Journal);yield return null;
                Require(chroniclePage&&!personalPage&&chronicleChoice==g.ColdChainRow&&System.Linq.Enumerable.Any(ObjectiveInbox.Build(g),r=>r.Kind==ObjectiveInboxKind.ColdChain&&r.Urgent&&r.Tracked),"actual Chronicle and relevant urgent inbox");
                yield return Capture("ColdChainEN",.12f);
                prefs.vi=true;yield return Capture("ColdChainVI",.12f);
                Show(ScreenMode.Map);CenterMap(chainFridge.X,chainFridge.Z);yield return Capture("ColdChainRealRefrigeratorMap",.12f);
                Show(ScreenMode.Play);Present();yield return null;
                Require(choices.Contains(chainFridge),"physical refrigerator in interaction list");
                choice=choices.IndexOf(chainFridge);context=true;yield return Capture("ColdChainActualFridgeVI",.12f);context=false;
                Require(ColdChainReportChecks.Take(g)&&g.bag.Count(Item.Ration)==1&&!g.ColdChainCanFile,"physically take ordinary meal but no early report");
                string path=Path.Combine(output,"cold-chain-smoke-save.json");
                try
                {
                    int points=g.MissionSkillPoints;
                    Require(SaveSlots.Write(path,g),"real partial write");
                    var copy=SaveSlots.Read(path);
                    Require(copy!=null&&copy.ColdChainUrgent&&copy.coldChainTook&&copy.tracking==Expedition.ColdChainTracking,"actual restored transfer and deadline");
                    g=copy;Enter(g);g.Consume(Item.Ration);
                    Require(g.ColdChainCanFile&&g.bag.Count(Item.Ration)==0&&g.coldStorage.Count(Item.Ration)==0,"actual ordinary fresh consumption");
                    Show(ScreenMode.Journal);yield return null;
                    Require(chroniclePage&&chronicleChoice==g.ColdChainRow,"actual Chronicles after partial reload");
                    Require(g.FileColdChain()=="Meal used before spoilage"&&g.MissionSkillPoints==points,"no awarded food or XP");
                    yield return Capture("ColdChainFiledVI",.12f);
                    Require(SaveSlots.Write(path,g),"real terminal write");copy=SaveSlots.Read(path);
                    Require(copy!=null&&copy.coldChainFiled&&copy.FileColdChain()=="Cold-chain record already filed","actual no-repeat terminal reload");
                }
                finally{prefs.vi=old;if(File.Exists(path))File.Delete(path);}
                Debug.Log("Cold-chain report smoke PASS: actual cooked meal, scheduled outage, physical fridge, paid-food use, bilingual notebook, save and historical result");
                inRun=false;RequestOrderlyExit();yield break;
            }
            if(gardenDroughtSmoke)
            {
                void Require(bool ok,string why){if(ok)return;Debug.LogError("Garden drought smoke failed: "+why);inRun=false;RequestOrderlyExit(1);throw new System.InvalidOperationException(why);}
                var g=GardenDroughtChecks.Prepare();GardenDroughtChecks.NaturallyAlert(g);
                var dryingBed=g.camp.At(0);Require(g.GardenDroughtUrgent&&g.TrackGardenDrought(),"actual threatened physical crop");
                Enter(g);bool old=prefs.vi;prefs.vi=false;
                Show(ScreenMode.Journal);yield return null;
                Require(chroniclePage&&!personalPage&&chronicleChoice==g.GardenDroughtRow,"actual active Chronicle selected");
                Require(System.Linq.Enumerable.Any(ObjectiveInbox.Build(g),r=>r.Kind==ObjectiveInboxKind.GardenDrought&&r.Tracked&&r.Urgent),"actual urgent calls inbox");
                yield return Capture("GardenDroughtChronicleEN",.12f);
                prefs.vi=true;yield return Capture("GardenDroughtChronicleVI",.12f);
                Show(ScreenMode.Map);CenterMap(dryingBed.X,dryingBed.Z);yield return Capture("GardenDroughtActualPlotMap",.12f);
                Show(ScreenMode.Camp);section=2;bay=dryingBed.bay;yield return Capture("GardenDroughtWaterActionVI",.12f);
                int raw=g.camp.raw,points=g.MissionSkillPoints;
                Require(g.Tend(dryingBed,2,"Water")=="Watered • 1 L"&&g.gardenDroughtIrrigated&&g.camp.raw==raw-1&&!g.GardenDroughtCanFile,"ordinary paid irrigation doesn't instantly resolve");
                string path=Path.Combine(output,"garden-drought-smoke-save.json");
                try
                {
                    Require(SaveSlots.Write(path,g),"real mid-event save");
                    var copy=SaveSlots.Read(path);
                    Require(copy!=null&&copy.gardenDroughtIrrigated&&copy.tracking==Expedition.GardenDroughtTracking&&!copy.GardenDroughtCanFile,"actual saved paid action and active tracking");
                    g=copy;Enter(g);
                    dryingBed=g.camp.At(0);float prev=dryingBed.growth;
                    for(int i=0;i<50&&!g.GardenDroughtCanFile;i++)g.Advance(5);
                    Require(dryingBed.growth>prev&&g.GardenDroughtCanFile,"real growth resumed on the same bed");
                    Show(ScreenMode.Journal);yield return null;
                    Require(chroniclePage&&chronicleChoice==g.GardenDroughtRow,"actual report page after restore");
                    yield return Capture("GardenDroughtCanFileVI",.12f);
                    Require(g.FileGardenDrought()=="Irrigation recorded"&&g.camp.raw==raw-1&&g.MissionSkillPoints==points,"historical local report with no item or skill award");
                    yield return Capture("GardenDroughtFiledVI",.12f);
                    Require(SaveSlots.Write(path,g),"real terminal save");
                    copy=SaveSlots.Read(path);
                    Require(copy!=null&&copy.gardenDroughtFiled&&copy.FileGardenDrought()=="Drought report already filed","actual one-time durable report");
                }
                finally{prefs.vi=old;if(File.Exists(path))File.Delete(path);}
                Debug.Log("Garden drought smoke PASS: actual rain and low moisture, map/inbox, paid local irrigation with real regrowth, bilingual Chronicle and disposable saves");
                inRun=false;RequestOrderlyExit();yield break;
            }
            if(morganLunchSmoke)
            {
                void Require(bool ok,string why){if(ok)return;Debug.LogError("Morgan lunch smoke failed: "+why);inRun=false;RequestOrderlyExit(1);throw new System.InvalidOperationException(why);}
                Show(ScreenMode.New);scareMode=false;selectedPopulation=AmbientPopulation.Standard;selectedStartChallenge=StartChallenge.Standard;
                selectedOrigin=SurvivorOrigin.Morgan;nameField=SurvivorBackground.Name(selectedOrigin);Begin();var g=game;g.enemies.Clear();g.silence=999;
                Require(g.Origin==SurvivorOrigin.Morgan&&g.callsign=="Morgan","actual chosen Morgan and callsign");
                void At(float x,float z,int level=0){g.X=g.CameraX=x;g.Z=g.CameraZ=z;g.level=level;g.climb=0;g.Refresh(true);g.Travel(0);g.Plant();g.enemies.Clear();}
                void Use(Fitting o,string action){At(o.X,o.Z-.65f,o.house.Level);g.Act(o,action);g.Progress();}
                var school=g.ByKey(Parcel.School);var note=school.items.Find(o=>o.label==Parcel.ClassFile);
                var gate=school.above.items.Find(o=>o.label=="Class 2B barricade");var desk=school.above.items.Find(o=>o.label=="Student desk");
                Use(note,"Inspect");Require(g.PersonalStoryStage==1&&g.classKey&&!g.MorganRefugeDiscovered,"real first principal file, no early second");
                Use(gate,"Release");Require(g.PersonalStoryStage==2&&!gate.state.locked,"actual classroom gate");
                if(!desk.state.open)Use(desk,"Open");Use(desk,"Search");for(int i=0;i<100&&!desk.state.searched;i++){g.Step(0,0,false,false,false,.05f);g.Progress();}
                Require(desk.state.searched&&g.PersonalStoryStage==3&&!g.FilePersonalStory(),"actual finite classroom search and no remote first report");
                At(0,0);int before=g.MissionSkillPoints;Require(g.FilePersonalStory()&&g.PersonalStoryCompleted&&g.MissionSkillPoints==before+3&&!g.MorganRefugeDiscovered,"first report actual home, one reward");
                g.Claim();g.Claim();Require(g.camp.claimed,"actual starting claim");g.camp.nextRaid=99;
                At(-2,-6);g.Salvage();At(5,-4);g.Salvage();Require(g.bag.Count(Item.Wood)==6&&g.bag.Count(Item.Parts)==5,"actual finite timber and road crew salvage");
                Use(note,"Inspect");Require(g.MorganRefugeActive&&g.morganRefugeStatus==Expedition.MorganRefugeOpen,"second chapter after actual reinspection");
                Show(ScreenMode.Journal);yield return null;Require(personalPage&&maraSecondPage,"actual automatic second chapter selection on Show");
                bool old=prefs.vi;prefs.vi=false;yield return Capture("MorganClassroomRefugeEN",.12f);prefs.vi=true;Require(Tr("A classroom refuge")!="A classroom refuge","actual Vietnamese title");yield return Capture("MorganClassroomRefugeVI",.12f);prefs.vi=old;
                Require(g.TrackMorganRefuge()&&g.Destination(out float tx,out float tz)&&tx==school.Find(Fixture.Door).X&&tz==school.Find(Fixture.Door).Z,"actual tracked school entrance");
                Require(System.Linq.Enumerable.Any(ObjectiveInbox.Build(g),r=>r.Kind==ObjectiveInboxKind.MorganRefuge&&r.Tracked),"actual personal inbox");
                Show(ScreenMode.Map);CenterMap(school.x,school.z);yield return Capture("MorganRefugeMap",.12f);Show(ScreenMode.Play);
                At(school.x,school.z);Require(g.Establish().Contains("claimed")&&g.Current.id==Parcel.School,"actual secured school claim");g.Current.nextRaid=99;
                Installation bunk=null;
                foreach(int side in new[]{-1,1})for(float dx=9;dx<=11.5f&&bunk==null;dx+=.5f)for(float dz=-5;dz<=5&&bunk==null;dz+=1)
                {
                    var candidate=new Installation{kind=Facility.Bunk,bay=0,placed=true,worldX=school.x+side*dx,worldZ=school.z+dz};
                    if(g.CheckSite(candidate)=="")bunk=candidate;
                }
                Require(bunk!=null,"actual legal outdoor site and reachable route");
                int wood=g.bag.Count(Item.Wood),scrap=g.bag.Count(Item.Parts);
                Require(g.PlaceSite(bunk).StartsWith("Materials committed")&&g.bag.Count(Item.Wood)==wood-3&&g.bag.Count(Item.Parts)==scrap-1&&g.MorganRefugeBunk==bunk&&!g.MorganRefugeReady,"actual paid but unfinished bunk");
                Require(g.Destination(out tx,out tz)&&tx==bunk.X&&tz==bunk.Z,"actual bunk marker");
                for(int i=0;i<8&&bunk.work>0;i++)g.Construct(bunk,"Work");Require(bunk.Ready&&g.MorganRefugeReady&&g.Current.Capacity>=3,"actual completed capacity");
                Use(note,"Inspect");Require(g.FileMorganRefuge(false)=="Refuge prepared report filed"&&!g.MorganLunchDiscovered,"genuine second shelter report");
                Use(note,"Inspect");Require(g.MorganLunchActive&&g.TrackMorganLunch(),"actual third principal-file revisit");
                Show(ScreenMode.Journal);yield return null;Require(chroniclePage&&!personalPage&&chronicleChoice==g.MorganLunchRow,"actual third school Chronicle");
                prefs.vi=false;yield return Capture("MorganWillowLunchEN",.12f);prefs.vi=true;Require(Tr("Lunch at Willow")!="Lunch at Willow","actual Vietnamese title");
                yield return Capture("MorganWillowLunchVI",.12f);prefs.vi=old;Show(ScreenMode.Play);
                var refuge=g.MorganRefugeBase;var maya=g.ReadingMaya;
                At(maya.x,maya.z-.35f,maya.level);g.selectedCamp=refuge.id;g.Recruit(maya,"Talk");
                Require(g.Recruit(maya,"Help")=="Ready to travel","actual paid Maya rescue");g.Recruit(maya,"Follow");
                Require(maya.escort&&maya.homeId==refuge.id,"actual Willow escort");maya.level=0;maya.x=refuge.GateX;maya.z=refuge.GateZ;At(refuge.GateX,refuge.GateZ);
                for(int i=0;i<100&&!maya.joined;i++)g.Step(0,0,false,false,false,.05f);Require(maya.joined&&!maya.escort,"actual settled Maya arrival");
                // A bounded QA pantry fixture, never a mission reward. Both build and batch must still debit real stores.
                Require(refuge.stores.Add(Item.Wood,5)&&refuge.stores.Add(Item.Parts,4)&&refuge.stores.Add(Item.Food,1),"finite setup pantry");
                Installation Build(Facility kind,int bay)
                {
                    At(school.x,school.z);g.selectedCamp=refuge.id;
                    for(float dx=-11.5f;dx<=11.5f;dx+=.5f)for(float dz=-11;dz<=11;dz++)
                    {
                        var s=new Installation{kind=kind,bay=bay,placed=true,worldX=school.x+dx,worldZ=school.z+dz};
                        if(g.CheckSite(s)!="")continue;
                        Require(g.PlaceSite(s).StartsWith("Materials committed"),"physically paid Willow construction");
                        for(int i=0;i<14&&!s.Ready;i++)g.Construct(s,"Work");Require(s.Ready,"actual usable Willow structure");return s;
                    }
                    throw new System.InvalidOperationException("No lawful Willow site");
                }
                var hearth=Build(Facility.Hearth,1);var store=Build(Facility.Store,2);
                Require(System.Linq.Enumerable.Any(ObjectiveInbox.Build(g),r=>r.Kind==ObjectiveInboxKind.MorganLunch&&r.Tracked),"actual tracked meal inbox");
                Show(ScreenMode.Map);CenterMap(hearth.X,hearth.Z);yield return Capture("MorganWillowHearthMap",.12f);Show(ScreenMode.Play);
                void Dry(){for(int i=0;i<120&&(g.Night||g.Dusk||g.Raining);i++)g.Advance(30);Require(!g.Night&&!g.Dusk&&!g.Raining,"actual dry daytime");}
                maya.hunger=10;maya.thirst=5;Dry();
                bool place=false;for(int n=0;n<12&&!place;n++){float a=n*Mathf.PI/6;At(hearth.X+2*Mathf.Cos(a),hearth.Z+2*Mathf.Sin(a));place=g.AtCamp&&!g.obstacles.Exists(b=>b.Overlaps(g.X,g.Z));}
                Require(place,"actual hearth approach");
                if(g.bag.Count(Item.Water)==0)Require(g.bag.Add(Item.Water),"finite clean water fixture");
                Require(g.WaterAction("Deposit")=="Stored 1 L","actual water deposited");int pantry=refuge.stores.Count(Item.Food),timber=g.Stock(Item.Wood),tank=refuge.water;
                Require(g.Process(hearth,true)=="Batch started"&&g.morganLunchQueuedAt>0&&refuge.stores.Count(Item.Food)==pantry-1&&g.Stock(Item.Wood)==timber-1&&refuge.water==tank-1,"actual three finite cooking inputs");
                g.Advance(16);Require(g.morganLunchCookedAt>0&&refuge.stores.Count(Item.Ration)==2&&g.morganLunchDinedAt==0,"genuine exact servings no premature credit");
                yield return Capture("MorganActualWillowHearth",.12f);
                string path=Path.Combine(output,"morgan-willow-lunch-smoke-save.json");
                try
                {
                    Require(SaveSlots.Write(path,g),"actual cooked batch save");var copy=SaveSlots.Read(path);
                    Require(copy!=null&&copy.morganLunchCookedAt>0&&copy.MorganRefugeBase.stores.HasMealDeadline(copy.morganLunchExpiry),"exact finite batch persisted");
                    Enter(copy);g=game;school=g.ByKey(Parcel.School);note=school.items.Find(o=>o.label==Parcel.ClassFile);refuge=g.MorganRefugeBase;maya=g.ReadingMaya;store=refuge.At(2);
                    Show(ScreenMode.Journal);yield return null;Require(chroniclePage&&chronicleChoice==g.MorganLunchRow,"real third restored Chronicle");Show(ScreenMode.Play);
                    Dry();At(school.x,school.z);g.selectedCamp=refuge.id;Require(g.Assign(maya,Duty.Builder)=="Maya • Builder","actual assigned resident");
                    maya.hunger=60;maya.thirst=5;maya.hp=100;maya.x=store.X;maya.z=store.Z+3.25f;
                    float px=maya.x,pz=maya.z;At(store.X+2.4f,store.Z+.8f);
                    for(int i=0;i<450&&g.morganLunchDinedAt<=0;i++)g.Step(0,0,false,false,false,.05f);
                    Require(g.morganLunchDiner==maya.id&&maya.Gap(px,pz)>1&&refuge.stores.Count(Item.Ration)==1&&maya.hunger<30,"real physical local worker ate exact single serving");
                    g.noticeTime=g.eventTime=0;yield return Capture("MorganWitnessedActualWillowMeal",.12f);
                    Use(note,"Inspect");Require(g.MorganLunchCanFile,"safe local principal-file report");int points=g.MissionSkillPoints;
                    Show(ScreenMode.Journal);yield return null;Require(g.FileMorganLunch()=="Willow lunch recorded"&&g.MissionSkillPoints==points&&refuge.stores.Count(Item.Ration)==1,"historical filing no extra serving or bonus");
                    yield return Capture("MorganWillowLunchHistorical",.12f);Require(SaveSlots.Write(path,g),"actual historical save");copy=SaveSlots.Read(path);
                    Require(copy!=null&&copy.MorganLunchDinerName=="Maya"&&copy.FileMorganLunch()=="Willow lunch already recorded","actual durable record");
                    MorganReadingChecks.Observe(g);Require(g.MorganReadingActive,"actual fourth shared-book memory");
                    Show(ScreenMode.Journal);yield return null;Require(chroniclePage&&chronicleChoice==g.MorganReadingRow,"actual fourth Chronicle opened by shared reading");
                    prefs.vi=false;yield return Capture("MorganFourthLibraryEN",.12f);prefs.vi=true;yield return Capture("MorganFourthLibraryVI",.12f);prefs.vi=old;
                    Require(SaveSlots.Write(path,g),"actual fourth active save");copy=SaveSlots.Read(path);
                    Require(copy!=null&&copy.MorganReadingActive&&copy.tracking==Expedition.MorganReadingTracking,"actual fourth shared book history saved");
                    Use(note,"Inspect");Require(g.MorganReadingCanFile&&g.FileMorganReading()=="Library memory filed","actual fourth local historical report");
                    yield return Capture("MorganFourthLibraryFiled",.12f);Require(SaveSlots.Write(path,g),"actual fourth filed save");copy=SaveSlots.Read(path);
                    Require(copy!=null&&copy.MorganReadingDiscovered&&!copy.MorganReadingActive&&copy.FileMorganReading()=="Library memory already filed","actual historical fourth without repeat");
                    MorganReadingChecks.ObserveGarden(g);Require(g.MorganGardenActive,"actual fifth timely school harvest memory");
                    Show(ScreenMode.Journal);yield return null;Require(chroniclePage&&chronicleChoice==g.MorganGardenRow,"actual fifth school garden Chronicle");
                    prefs.vi=false;yield return Capture("MorganFifthGardenEN",.12f);prefs.vi=true;yield return Capture("MorganFifthGardenVI",.12f);prefs.vi=old;
                    Require(SaveSlots.Write(path,g),"actual fifth active save");copy=SaveSlots.Read(path);
                    Require(copy!=null&&copy.MorganGardenActive&&copy.morganGardenYield==g.morganGardenYield&&copy.tracking==Expedition.MorganGardenTracking,"actual fifth harvest saved");
                    Use(note,"Inspect");Require(g.MorganGardenCanFile&&g.FileMorganGarden()=="School garden filed","actual fifth local historical report");
                    yield return Capture("MorganFifthGardenFiled",.12f);Require(SaveSlots.Write(path,g),"actual fifth final save");copy=SaveSlots.Read(path);
                    Require(copy!=null&&copy.MorganGardenDiscovered&&!copy.MorganGardenActive,"durable fifth school harvest");

                }finally{prefs.vi=old;if(File.Exists(path))File.Delete(path);}
                Debug.Log("Morgan Willow lunch smoke PASS: real first and second report, paid Willow batch and normal physical Maya meal, bilingual Chronicle/map and saves");inRun=false;RequestOrderlyExit();yield break;
            }
            if(maraFollowSmoke)
            {
                void Require(bool ok,string why){if(ok)return;Debug.LogError("Mara follow-up smoke failed: "+why);inRun=false;RequestOrderlyExit(1);throw new System.InvalidOperationException(why);}
                var g=new Expedition{scares=false,silence=999,minutes=700,hunger=0,thirst=0};g.enemies.Clear();
                void At(float x,float z,int level=0){g.X=g.CameraX=x;g.Z=g.CameraZ=z;g.level=level;g.Refresh(true);g.Travel(0);g.Plant();g.enemies.Clear();}
                void Use(Fitting o,string action){float x=o.X,z=o.Z+(SecurityAlarms.Is(o)?.72f:-.65f);if(!o.house.Contains(x,z)){x=o.X+(o.X>o.house.x?-.65f:.65f);z=o.Z;}At(x,z,o.house.Level);g.Act(o,action);g.Progress();}
                Require(g.ChooseOrigin(SurvivorOrigin.ClinicAide),"actual Mara origin");g.callsign=SurvivorBackground.Name(SurvivorOrigin.ClinicAide);var h=g.ByKey(Parcel.Mercy);var ward=h.above;var meds=ward.Find(Fixture.Medicine);
                Use(h.Find(Fixture.Note),"Inspect");Require(g.maraWardStatus==0,"second chapter locked before first arc");
                Use(ward.Find(Fixture.Panel),"Switch on");Use(meds,"Release");if(!meds.state.open)Use(meds,"Open");Use(meds,"Search");
                for(int i=0;i<100&&!meds.state.searched;i++)g.Step(0,0,false,false,false,.05f);
                Require(meds.state.searched,"actual searched pharmacy");Use(meds,"Take");Require(g.PersonalStoryStage==3,"actual finite first story evidence");
                At(0,0);Require(g.FilePersonalStory()&&g.PersonalStoryCompleted,"actual filed first Mara story");g.Claim();g.Claim();g.camp.nextRaid=99;
                Use(h.Find(Fixture.Note),"Inspect");Require(g.maraWardStatus==Expedition.MaraWardOpen&&g.MaraWardActive,"actual second chapter triggered by re-inspection");
                Enter(g);Show(ScreenMode.Journal);yield return null;Require(personalPage&&maraSecondPage,"actual new personal chapter selected on journal entry");
                bool old=prefs.vi;prefs.vi=true;yield return Capture("MaraSecondChapterVI",.12f);prefs.vi=old;
                Require(g.TrackMaraWard(),"explicit real mission tracking");Show(ScreenMode.Map);CenterMap(h.x,h.z);yield return Capture("MaraSecondChapterMap",.12f);Show(ScreenMode.Play);
                Use(g.AlarmAt(ward.id),"Isolate alarm");At(h.x,h.z);g.Establish();var source=g.Current;Require(source.id==Parcel.Mercy,"real claimed Mercy");source.nextRaid=99;
                g.bag=new Pack{limit=90};g.bag.Add(Item.Parts,9);g.bag.Add(Item.Wood,8);g.bag.Add(Item.Cloth,4);g.bag.Add(Item.Herbs,2);g.bag.Add(Item.Fuel);g.bag.Add(Item.Water,3);g.bag.Add(Item.Bandage,2);
                var medStation=new Installation{kind=Facility.Infirmary,bay=0,placed=true,worldX=34,worldZ=35};var generator=new Installation{kind=Facility.Generator,bay=1,placed=true,worldX=34,worldZ=49};
                foreach(var site in new[]{medStation,generator}){Require(g.CheckSite(site)==""&&g.PlaceSite(site).StartsWith("Materials committed"),"real financed and reachable medical construction");while(!site.Ready)g.Construct(site,"Work");}
                Require(g.InstallMercyClinic(medStation)=="Medical workbench installed"&&g.WaterAction("Fuel")=="Generator fueled","actual restored and fueled station");g.WaterAction("Deposit");g.WaterAction("Deposit");
                var patient=g.camp.people[2];At(patient.x,patient.z-.5f,patient.level);g.selectedCamp=source.id;g.Recruit(patient,"Talk");Require(g.Recruit(patient,"Help")=="Ready to travel","actual accepted Mercy rescue");g.Recruit(patient,"Follow");Require(patient.escort,"actual Emily escort");
                patient.level=0;patient.x=source.GateX;patient.z=source.GateZ;At(patient.x,patient.z);for(int i=0;i<100&&!patient.joined;i++)g.Step(0,0,false,false,false,.05f);
                Require(patient.joined&&patient.homeId==source.id,"actual local Emily arrival");patient.hunger=patient.thirst=5;patient.x=35.5f;patient.z=35;At(source.X,source.Z);g.selectedCamp=source.id;
                Require(g.Assign(patient,Duty.Medic,medStation.bay)=="Emily • Medic"&&g.MercyClinicBlocker=="","actual skilled healthy medic and restored station");
                int cloth=g.Stock(Item.Cloth),herbs=g.Stock(Item.Herbs),water=source.water;
                Require(g.QueueMercyClinic(medStation).StartsWith("Medical supply batch queued")&&g.Stock(Item.Cloth)==cloth-2&&g.Stock(Item.Herbs)==herbs-1&&source.water==water-1,"actual new batch costs finite materials");
                g.Advance(60);Require(g.maraWardStatus==Expedition.MaraWardBatch&&source.stores.Count(Item.Bandage)==2&&source.stores.Count(Item.Antiseptic)==1,"actual production advances second chapter");
                At(medStation.X+1.4f,medStation.Z);g.selectedCamp=source.id;Require(g.MaraWardCanFileStocked,"physically near actual workbench with stock");
                int pts=g.SkillPointsEarned;Require(g.FileMaraWard(false)=="Ward supplies recorded"&&g.maraWardStatus==Expedition.MaraWardStocked&&g.SkillPointsEarned==pts&&source.stores.Count(Item.Bandage)==2,"historical report no duplicate reward or supplies");
                var admissions=h.Find(Fixture.Note);At(admissions.X+.65f,admissions.Z);
                Require(!g.MaraFollowDiscovered,"actual second report alone does not start third");
                g.Act(admissions,"Inspect");Require(g.MaraFollowActive&&g.TrackMaraFollow(),"actual third physical admissions visit");
                Show(ScreenMode.Journal);yield return null;Require(chroniclePage&&!personalPage&&chronicleChoice==g.MaraFollowRow,"actual third Chronicle selected");
                prefs.vi=false;yield return Capture("MaraFollowupRoundEN",.12f);prefs.vi=true;Require(Tr("The follow-up round")!="The follow-up round","actual Vietnamese title");
                yield return Capture("MaraFollowupRoundVI",.12f);prefs.vi=old;Show(ScreenMode.Play);
                Require(System.Linq.Enumerable.Any(ObjectiveInbox.Build(g),r=>r.Kind==ObjectiveInboxKind.MaraFollow&&r.Tracked),"actual tracked inbox");
                // QA places the real, recruited Emily at the home approach after ordering her
                // to follow. The normal move-in/medical duty/treatment remain unmodified.
                At(source.X,source.Z);g.selectedCamp=source.id;
                int bandageSlot=System.Array.FindIndex(source.stores.ids,i=>i==(int)Item.Bandage);
                Require(bandageSlot>=0&&source.stores.TransferOne(g.bag,bandageSlot),"actual paid Mercy bandage transferred to pack");
                Require(g.WaterAction("Bottle")=="Packed water","actual Mercy water bottled");
                var medic=patient;medic.hunger=medic.thirst=5;Require(g.Command(medic,Order.Follow)=="Emily • Follow","actual Emily joins group");
                At(0,0);g.selectedCamp=0;medic.x=2;medic.z=0;
                Require(g.Relocate(medic).StartsWith("Emily settled"),"actual accepted Emily at home");
                var injured=g.camp.people[0];At(injured.x,injured.z-.65f,injured.level);g.selectedCamp=0;
                g.Recruit(injured,"Talk");Require(g.Recruit(injured,"Help")=="Ready to travel","actual paid Linh rescue");g.Recruit(injured,"Follow");Require(injured.escort,"actual escort order");
                injured.x=g.camp.GateX;injured.z=g.camp.GateZ;injured.level=0;At(injured.x,injured.z);
                for(int i=0;i<120&&!injured.joined;i++)g.Step(0,0,false,false,false,.05f);Require(injured.joined&&injured.homeId==0,"actual Linh settles at home");
                At(0,0);g.selectedCamp=0;g.bag.Add(Item.Wood,3);g.bag.Add(Item.Parts,3);
                var local=new Installation{kind=Facility.Infirmary,bay=0,placed=true,worldX=-6,worldZ=-7};
                Require(g.PlaceSite(local).StartsWith("Materials committed"),"actual reachable home infirmary build");while(!local.Ready)g.Construct(local,"Work");
                Require(g.WaterAction("Deposit")=="Stored 1 L","actual clean water paid into home tank");
                int slotBandage=System.Array.FindIndex(g.bag.ids,i=>i==(int)Item.Bandage);
                Require(slotBandage>=0&&g.bag.TransferOne(g.locker,slotBandage),"actual bandage deposited at home");
                medic.x=-7.4f;medic.z=-7;medic.hunger=medic.thirst=5;Require(g.Assign(medic,Duty.Medic,0)=="Emily • Medic","actual assigned healthy medic");
                At(-6,-9);Require(g.RegisterMaraFollow()=="Local infirmary registered","physical staffed bed registered");
                Show(ScreenMode.Map);CenterMap(local.X,local.Z);yield return Capture("MaraActualLocalAidMap",.12f);Show(ScreenMode.Play);
                // Controlled encounter fixture, not a scripted mission injury:
                // the real existing infected model physically hits Linh.
                At(8,20);injured.x=8;injured.z=24;injured.team=true;injured.order=Order.Stay;g.obstacles.Clear();
                g.enemies.Add(new Infected(999,8,24.6f){brute=true});g.Think(.05f,false);
                Require(injured.hp<100&&injured.bleedRate>0,"actual ordinary infected hit");
                injured.team=false;injured.x=-3.3f;injured.z=-7;injured.hunger=injured.thirst=5;At(-6,-9);g.selectedCamp=0;
                int waterBefore=g.camp.water,bandageBefore=g.locker.Count(Item.Bandage);
                for(int i=0;i<450&&g.maraFollowTreatedAt<=0;i++)g.Step(0,0,false,false,false,.05f);
                Require(g.maraFollowTreatedAt>0&&g.maraFollowPatient==injured.id&&g.maraFollowMedic==medic.id&&injured.bleedRate==0&&g.camp.water==waterBefore-1&&g.locker.Count(Item.Bandage)==bandageBefore-1,"actual local paid treatment and stable resident");
                g.noticeTime=g.eventTime=0;yield return Capture("MaraActualLocalMedicTreatment",.12f);
                string path=Path.Combine(output,"mara-follow-round-smoke-save.json");
                try
                {
                    Require(SaveSlots.Write(path,g),"actual mid-followup save");var copy=SaveSlots.Read(path);
                    Require(copy!=null&&copy.maraFollowTreatedAt>0&&copy.maraFollowCheckedAt==0,"actual treatment evidence preserved");
                    Enter(copy);g=game;injured=g.camp.people[0];h=g.ByKey(Parcel.Mercy);admissions=h.Find(Fixture.Note);
                    Show(ScreenMode.Journal);yield return null;Require(chroniclePage&&chronicleChoice==g.MaraFollowRow,"restored third Chronicle");Show(ScreenMode.Play);
                    At(injured.x+.7f,injured.z);Require(!g.MaraFollowCanCheck,"no premature follow-up");
                    At(70,70);g.Advance(26);Require(!g.MaraFollowCanCheck,"remote cannot verify");
                    At(injured.x+.7f,injured.z);Require(g.CheckMaraPatient()=="Patient follow-up recorded","actual local stable follow-up");
                    yield return Capture("MaraPhysicallyChecksPatient",.12f);
                    At(admissions.X+.65f,admissions.Z);Require(g.MaraFollowCanFile,"actual safe Mercy admissions report");
                    Show(ScreenMode.Journal);yield return null;int points=g.MissionSkillPoints;
                    Require(g.FileMaraFollow()=="Follow-up round filed"&&g.MissionSkillPoints==points,"historical result, no reward");
                    yield return Capture("MaraFollowupHistorical",.12f);Require(SaveSlots.Write(path,g),"actual final save");copy=SaveSlots.Read(path);
                    Require(copy!=null&&copy.FileMaraFollow()=="Follow-up round already filed","actual terminal history restore");
                    MaraFieldChecks.Observe(g);Require(g.MaraFieldActive&&g.maraFieldBleedingStopped,"actual fourth story from local paid field treatment");
                    Show(ScreenMode.Play);zoom=3.45f;Present();yield return Capture("MaraFourthFieldTreatedCompanion",.12f);
                    Show(ScreenMode.Journal);yield return null;Require(chroniclePage&&chronicleChoice==g.MaraFieldRow,"actual fourth Chronicle revealed by care");
                    prefs.vi=false;yield return Capture("MaraFourthFieldAidEN",.12f);prefs.vi=true;yield return Capture("MaraFourthFieldAidVI",.12f);prefs.vi=old;
                    Require(SaveSlots.Write(path,g),"actual fourth active save");copy=SaveSlots.Read(path);
                    Require(copy!=null&&copy.MaraFieldActive&&copy.maraFieldBleedingStopped&&copy.tracking==Expedition.MaraFieldTracking,"actual field aid receipt persisted");
                    At(admissions.X+.65f,admissions.Z);Require(g.MaraFieldCanFile&&g.FileMaraField()=="Field aid report filed","actual fourth local Mercy filing");
                    yield return Capture("MaraFourthFieldAidFiled",.12f);Require(SaveSlots.Write(path,g),"actual fourth filed save");copy=SaveSlots.Read(path);
                    Require(copy!=null&&copy.MaraFieldDiscovered&&!copy.MaraFieldActive&&copy.FileMaraField()=="Field aid report already filed","actual durable fourth report");
                    MaraFieldChecks.ObserveSupply(g);Require(g.MaraSupplyActive,"actual fifth Mercy medical delivery");
                    Show(ScreenMode.Journal);yield return null;Require(chroniclePage&&chronicleChoice==g.MaraSupplyRow,"actual fifth medical shipment Chronicle");
                    prefs.vi=false;yield return Capture("MaraFifthSupplyEN",.12f);prefs.vi=true;yield return Capture("MaraFifthSupplyVI",.12f);prefs.vi=old;
                    Require(SaveSlots.Write(path,g),"actual fifth active save");copy=SaveSlots.Read(path);
                    Require(copy!=null&&copy.MaraSupplyActive&&copy.maraSupplyAmount==1&&copy.tracking==Expedition.MaraSupplyTracking,"actual fifth local shipment saved");
                    At(admissions.X+.65f,admissions.Z);Require(g.MaraSupplyCanFile&&g.FileMaraSupply()=="Medical delivery filed","actual fifth Mercy filing");
                    yield return Capture("MaraFifthSupplyFiled",.12f);Require(SaveSlots.Write(path,g),"actual fifth final save");copy=SaveSlots.Read(path);
                    Require(copy!=null&&copy.MaraSupplyDiscovered&&!copy.MaraSupplyActive,"durable fifth medical shipment");

                }finally{prefs.vi=old;if(File.Exists(path))File.Delete(path);}
                Debug.Log("Mara follow-up smoke PASS: actual Living Ward report then third, real staffed local infirmary, resident injury and paid physical treatment, safe delayed followup, bilingual history and saves");inRun=false;RequestOrderlyExit();yield break;
            }
            if(irisExitSmoke)
            {
                void Require(bool ok,string why){if(ok)return;Debug.LogError("Iris exit smoke failed: "+why);inRun=false;RequestOrderlyExit(1);throw new System.InvalidOperationException(why);}
                Show(ScreenMode.New);scareMode=false;selectedPopulation=AmbientPopulation.Standard;selectedStartChallenge=StartChallenge.Standard;
                selectedOrigin=SurvivorOrigin.Morgan;nameField=SurvivorBackground.Name(selectedOrigin);Begin();var g=game;
                g.enemies.Clear();g.silence=999;
                void At(int l,float x,float z){g.level=l;g.climb=0;g.X=g.CameraX=x;g.Z=g.CameraZ=z;g.Plant();g.Refresh(true);g.Travel(0);g.enemies.Clear();g.Progress();}
                void Use(Fitting f,string action){At(f.house.Level,f.X,f.Z-.7f);g.Act(f,action);g.Progress();}
                At(0,0,0);g.Claim();g.Claim();Require(g.camp.claimed,"actual home claimed");g.camp.nextRaid=99;
                var mallSite=g.ByKey(Parcel.Mall);var upper=mallSite.above;var security=upper.items.Find(o=>o.label==Parcel.Shutter);
                Use(upper.Find(Fixture.Panel),"Switch on");Use(upper.Find(Fixture.InnerDoor),"Open");Use(security,"Inspect");Require(g.shutterOverride&&!g.IrisDispatchDiscovered,"actual original power reset");
                var gate=mallSite.items.Find(o=>o.label=="Outfitters shutter");Use(gate,"Release");Require(!gate.state.locked,"original shutter released");
                At(0,mallSite.x,mallSite.z);g.Establish();var source=g.Current;source.nextRaid=99;Require(source.id==Parcel.Mall&&source.claimed,"actual claimed mall");
                var p=g.AuditIris;At(p.level,p.x,p.z-.8f);Require(g.TalkNear()==p,"actual Iris encounter");
                g.Recruit(p,"Talk");int food=g.bag.Count(Item.Food);Require(g.Recruit(p,"Help")=="Ready to travel"&&g.bag.Count(Item.Food)==food-1,"real paid rescue");
                g.Recruit(p,"Follow");Require(p.escort&&p.homeId==source.id,"actual Iris escort");
                p.level=0;p.x=source.GateX;p.z=source.GateZ;At(0,source.GateX,source.GateZ);for(int i=0;i<120&&!p.joined;i++)g.Step(0,0,false,false,false,1f/30);At(0,p.x+.7f,p.z);
                Require(p.joined&&g.IrisAuditActive&&!g.IrisDispatchDiscovered,"actual arrived resident and first audit");
                var cache=g.IrisAuditCache;if(!cache.state.open)Use(cache,"Open");if(!cache.state.searched){Use(cache,"Search");g.Travel(4);}Use(cache,"Inspect");
                Require(g.irisAuditObserved&&cache.state.stock==4,"actual original cache audited");Use(cache,"Take");Require(cache.state.stock==3&&g.bag.Count(Item.Parts)==1,"finite original scrap");
                Use(cache,"Close");Use(security,"Inspect");Require(g.IrisAuditCanFile(true)&&g.FileIrisAudit(true)=="Mall audit filed"&&!g.IrisDispatchDiscovered,"original reserve report, no premature second");
                var juice=mallSite.items.Find(o=>o.label=="Juice bar");Use(juice,"Open");Use(juice,"Search");g.Travel(4);Use(juice,"Take");Require(juice.state.stock==3,"actual finite mall water");
                At(0,p.x+.7f,p.z);Require(g.IrisDispatchActive&&g.irisDispatchStatus==Expedition.IrisDispatchOpen,"actual local second chapter reveal");
                At(0,source.X,source.Z);int cell=System.Array.FindIndex(g.bag.ids,i=>i==(int)Item.Water);
                Require(g.Depot&&cell>=0&&g.bag.TransferOne(source.stores,cell),"actual original finite water in origin locker");
                g.selectedCamp=source.id;At(0,source.GateX+.65f,source.GateZ);int before=g.locker.Count(Item.Water);
                Require(g.DispatchCourier(p,0,Item.Water,1)=="Courier dispatched","actual paid courier");
                At(0,100,100);for(int i=0;i<50&&g.irisDispatchStatus==Expedition.IrisDispatchOpen;i++)g.Advance(5);
                Require(g.irisDispatchStatus==Expedition.IrisDispatchDelivered&&g.locker.Count(Item.Water)==before+1,"actual second destination accepted water");
                for(int i=0;i<60&&p.courier.Active;i++)g.Advance(5);Require(!p.courier.Active&&p.hp>0,"actual Iris return");
                At(0,p.x+.7f,p.z);Require(g.FileIrisDispatch(true)=="Relief delivery filed"&&!g.IrisExitDiscovered,"actual second report");
                At(0,p.x+.7f,p.z);Require(g.IrisExitActive&&g.TrackIrisExit(),"actual returned Iris meeting triggers third");
                Show(ScreenMode.Journal);yield return null;Require(chroniclePage&&!personalPage&&chronicleChoice==g.IrisExitRow,"automatic Iris third Chronicle");
                bool old=prefs.vi;prefs.vi=false;yield return Capture("IrisFrontDoorsEN",.12f);prefs.vi=true;Require(Tr("Back through the front doors")!="Back through the front doors","actual Vietnamese title");
                yield return Capture("IrisFrontDoorsVI",.12f);prefs.vi=old;
                Require(System.Linq.Enumerable.Any(ObjectiveInbox.Build(g),r=>r.Kind==ObjectiveInboxKind.IrisExit&&r.Tracked),"actual tracked inbox");
                Show(ScreenMode.Map);CenterMap(source.X,source.Z);yield return Capture("IrisFrontDoorsMap",.12f);Show(ScreenMode.Play);
                var front=mallSite.Find(Fixture.Door);
                if(!front.state.open)Use(front,"Open");if(!gate.state.open)Use(gate,"Open");
                g.selectedCamp=source.id;At(0,front.X,front.Z-4);Require(g.Command(p,Order.Follow)=="Iris • Follow","actual follower order, no invented actor");
                void Idle(int n=100){for(int i=0;i<n;i++)g.Step(0,0,false,false,false,.05f);}
                void Walk(float x,float z)
                {
                    for(int n=0;n<350&&Expedition.Distance(g.X,g.Z,x,z)>.15f;n++)
                    {
                        float dx=x-g.X,dz=z-g.Z,len=Mathf.Sqrt(dx*dx+dz*dz),speed=Mathf.Min(1,len*4);
                        dx=dx/len*speed;dz=dz/len*speed;g.Step((dx+dz)*.707107f,(dz-dx)*.707107f,false,false,false,.05f);
                    }
                    Require(Expedition.Distance(g.X,g.Z,x,z)<.23f,"actual reachable walker waypoint");
                }
                Idle();Walk(front.X,front.Z+2.7f);Walk(gate.X,gate.Z-2.5f);Walk(gate.X,gate.Z+2.8f);Idle();
                Require(g.IrisExitStep==1,"Iris physically followed into Outfitters");yield return Capture("IrisActualOldShop",.12f);
                Require(g.Command(p,Order.Stay)=="Iris • Stay","respect actual order");Idle(8);Require(g.IrisExitStep==0,"actual changed order resets");
                Require(g.Command(p,Order.Follow)=="Iris • Follow","actual retry");Idle(20);Require(g.IrisExitStep==1,"actual group checkpoint reverified");
                Walk(gate.X,gate.Z-2.8f);Idle();Require(g.IrisExitStep==2,"Iris physically walked across shutter");yield return Capture("IrisActualOutfittersShutter",.12f);
                Walk(front.X,front.Z+2.5f);Walk(front.X,front.Z-3.9f);Idle();Require(g.IrisExitStep==3&&g.IrisExitCanFile,"Iris physically crossed public door and reached apron");
                yield return Capture("IrisActualFrontApron",.12f);
                string path=Path.Combine(output,"iris-front-doors-smoke-save.json");
                try
                {
                    Require(SaveSlots.Write(path,g),"actual completed walk save");var copy=SaveSlots.Read(path);
                    Require(copy!=null&&copy.IrisExitStep==3&&copy.IrisExitCanFile&&copy.tracking==Expedition.IrisExitTracking,"physical evidence and companion restore");
                    Enter(copy);g=game;Show(ScreenMode.Journal);yield return null;Require(chroniclePage&&chronicleChoice==g.IrisExitRow,"restored third Chronicle");
                    int pts=g.MissionSkillPoints,loads=g.AuditIris.loads;
                    Require(g.FileIrisExit()=="Iris’s exit route filed"&&g.MissionSkillPoints==pts&&g.AuditIris.loads==loads,"genuine historical report no free rewards");
                    yield return Capture("IrisFrontDoorsHistorical",.12f);Require(SaveSlots.Write(path,g),"actual historical save");copy=SaveSlots.Read(path);
                    Require(copy!=null&&copy.FileIrisExit()=="Iris’s exit route already filed","durable terminal history");
                    IrisHandoverChecks.Observe(g);Require(g.IrisHandoverActive,"actual fourth local handover, remote excluded");
                    Show(ScreenMode.Journal);yield return null;Require(chroniclePage&&chronicleChoice==g.IrisHandoverRow,"actual fourth Chronicle opened by witnessed delivery");
                    prefs.vi=false;yield return Capture("IrisFourthHandoverEN",.12f);prefs.vi=true;yield return Capture("IrisFourthHandoverVI",.12f);prefs.vi=old;
                    Require(SaveSlots.Write(path,g),"actual fourth active save");copy=SaveSlots.Read(path);
                    Require(copy!=null&&copy.IrisHandoverActive&&copy.irisHandoverAmount==1&&copy.tracking==Expedition.IrisHandoverTracking,"actual local fourth receipt saved");
                    IrisHandoverChecks.AtIris(g);Require(g.IrisHandoverCanFile&&g.FileIrisHandover()=="Road handover filed","actual fourth local Iris filing");
                    yield return Capture("IrisFourthHandoverFiled",.12f);Require(SaveSlots.Write(path,g),"actual fourth filed save");copy=SaveSlots.Read(path);
                    Require(copy!=null&&copy.IrisHandoverDiscovered&&!copy.IrisHandoverActive&&copy.FileIrisHandover()=="Road handover already filed","actual durable fourth report");
                    IrisHandoverChecks.ObserveReturn(g);Require(g.IrisReturnActive,"actual fifth personal completed round trip");
                    Show(ScreenMode.Journal);yield return null;Require(chroniclePage&&chronicleChoice==g.IrisReturnRow,"actual fifth round trip Chronicle");
                    prefs.vi=false;yield return Capture("IrisFifthReturnEN",.12f);prefs.vi=true;yield return Capture("IrisFifthReturnVI",.12f);prefs.vi=old;
                    Require(SaveSlots.Write(path,g),"actual fifth active save");copy=SaveSlots.Read(path);
                    Require(copy!=null&&copy.IrisReturnActive&&copy.irisReturnDestination==g.irisReturnDestination&&copy.tracking==Expedition.IrisReturnTracking,"actual fifth return receipt saved");
                    Require(g.IrisReturnCanFile&&g.FileIrisReturn()=="Round trip filed","actual fifth personal local report");
                    yield return Capture("IrisFifthReturnFiled",.12f);Require(SaveSlots.Write(path,g),"actual fifth final save");copy=SaveSlots.Read(path);
                    Require(copy!=null&&copy.IrisReturnDiscovered&&!copy.IrisReturnActive,"durable fifth personal round trip");

                }finally{prefs.vi=old;if(File.Exists(path))File.Delete(path);}
                Debug.Log("Iris exit smoke PASS: original rescue/audit, actual delivered cargo and returned Iris, genuine follow footsteps through both original doors, safe report and durable bilingual history");inRun=false;RequestOrderlyExit();yield break;
            }
            if(calderMillSmoke)
            {
                void Require(bool ok,string why){if(ok)return;Debug.LogError("Calder mill smoke failed: "+why);inRun=false;RequestOrderlyExit(1);throw new System.InvalidOperationException(why);}
                Show(ScreenMode.New);scareMode=false;selectedPopulation=AmbientPopulation.Standard;selectedStartChallenge=StartChallenge.Standard;
                selectedOrigin=SurvivorOrigin.FireResponder;nameField=SurvivorBackground.Name(selectedOrigin);Begin();var g=game;
                g.enemies.Clear();g.silence=999;g.minutes=700;g.clockResidual=0;
                Require(g.callsign=="Calder Reed","actual selected Calder");
                void At(float x,float z,int l=0){g.level=l;g.climb=0;g.X=g.CameraX=x;g.Z=g.CameraZ=z;g.Refresh(true);g.Travel(0);g.Plant();g.enemies.Clear();g.Progress();}
                void Near(Fitting o,float distance=1.15f)
                {
                    for(int n=0;n<16;n++){float a=n*Mathf.PI/8;At(o.X+distance*Mathf.Cos(a),o.Z+distance*Mathf.Sin(a),o.house.Level);
                        if(o.house.Contains(g.X,g.Z)&&!g.obstacles.Exists(b=>b.Overlaps(g.X,g.Z))&&o.house.Sight(g.X,g.Z,o.X,o.Z))return;}
                    Require(false,"real reachable fixture "+o.kind);
                }
                void Use(Fitting o,string action){Near(o);g.Act(o,action);g.Progress();}
                void Take(Fitting o)
                {
                    if(!o.state.open)Use(o,"Open");Use(o,"Search");for(int i=0;i<200&&g.searching!=null;i++)g.Step(0,0,false,false,false,.05f);
                    Require(o.state.searched,"real timed stock search");int stock=o.state.stock;Use(o,"Take");Require(o.state.stock==stock-1,"actual finite item");
                }
                var h=g.ByKey(Parcel.FireStation);var fireLog=h.Find(Fixture.Note);var mill=g.ByKey(81);
                Use(fireLog,"Inspect");Use(h.Find(Fixture.Panel),"Switch on");Use(h.items.Find(o=>o.label=="Station water manifold"),"Charge water main");
                Use(h.above.items.Find(o=>o.label=="Tower dormitory"),"Release");Take(h.above.items.Find(o=>o.label=="Rescue tools"));
                Require(g.PersonalStoryStage==3,"genuine first rescue tools");At(0,0);Require(g.FilePersonalStory(),"genuine first home report");
                Use(fireLog,"Inspect");Use(h.above.items.Find(o=>o.label=="Training ledger"),"Inspect");
                Take(mill.items.Find(o=>o.kind==Fixture.Cupboard&&o.loot==Item.Wood&&o.state.stock>0));
                Use(h.Find(Fixture.Window),"Board");var shutter=h.items.Find(o=>o.label=="Apparatus bay shutter");Use(shutter,"Open");Use(shutter,"Close");
                Use(fireLog,"Inspect");Require(g.FileCalderStation(false)=="Secured station report filed"&&!g.CalderMillDiscovered,"genuine second report");
                Use(fireLog,"Inspect");Require(g.CalderMillActive,"actual third dispatch");
                Show(ScreenMode.Journal);yield return null;Require(chroniclePage&&!personalPage&&chronicleChoice==g.CalderMillRow,"auto Calder third Chronicle");
                bool old=prefs.vi;prefs.vi=false;yield return Capture("CalderColdMillEN",.12f);prefs.vi=true;Require(Tr("The cold mill")!="The cold mill","actual Vietnamese title");
                yield return Capture("CalderColdMillVI",.12f);prefs.vi=old;Show(ScreenMode.Play);
                Require(g.TrackCalderMill()&&g.Destination(out float tx,out float tz)&&!mill.Contains(tx,tz),"actual safe exterior target while burning");
                Require(System.Linq.Enumerable.Any(ObjectiveInbox.Build(g),r=>r.Kind==ObjectiveInboxKind.CalderMill&&r.Tracked),"actual tracked inbox");
                Show(ScreenMode.Map);CenterMap(mill.x,mill.z);yield return Capture("CalderColdMillMap",.12f);Show(ScreenMode.Play);
                At(mill.x,mill.z-mill.d-1.7f);Require(!g.CalderMillCold,"actual original flames");g.noticeTime=g.eventTime=0;yield return Capture("CalderActualHotMill",.12f);
                At(0,0);g.Advance(450);Require(g.CalderMillCold,"actual original burnout");
                var note=mill.Find(Fixture.Note);var bay=mill.Find(Fixture.Box);Require(bay.state.condition==0&&bay.state.stock==0,"actual original storage stock burned by spread");
                Use(note,"Inspect");Require(g.calderMillNoteAt>0,"real cold log");Near(bay,1.25f);
                Show(ScreenMode.Journal);yield return null;Require(g.InspectCalderMillBay()=="Storage bay shows real fire spread","actual physical charred storage bay");
                yield return Capture("CalderActualSpreadEvidence",.12f);Show(ScreenMode.Play);
                string path=Path.Combine(output,"calder-cold-mill-smoke-save.json");
                try
                {
                    Require(SaveSlots.Write(path,g),"actual evidence save");var copy=SaveSlots.Read(path);
                    Require(copy!=null&&copy.calderMillEvidence==2&&copy.calderMillDressingAt==0,"actual mid-evidence persisted");
                    Enter(copy);g=game;mill=g.ByKey(81);note=mill.Find(Fixture.Note);var bench=mill.Find(Fixture.Workbench);
                    Take(mill.items.Find(o=>o.kind==Fixture.Drawer&&o.loot==Item.Cloth));Near(bench,1.25f);
                    int cloth=g.bag.Count(Item.Cloth),bandages=g.bag.Count(Item.Bandage);
                    Show(ScreenMode.Pack);work=true;craftQuery="field dressing";yield return Capture("CalderActualColdMillDressingRecipe",.12f);
                    float time=g.MealNow;Require(g.ExecuteCraft(CraftRecipeId.Dressing)=="Field dressing prepared"&&g.calderMillDressingAt==time+8&&g.bag.Count(Item.Cloth)==cloth-1&&g.bag.Count(Item.Bandage)==bandages+1,"genuine cloth debit, time and bandage at actual mill");
                    Show(ScreenMode.Play);Use(note,"Inspect");Require(g.CalderMillCanFile,"local report at cold log");
                    Show(ScreenMode.Journal);yield return null;Require(chroniclePage&&chronicleChoice==g.CalderMillRow,"restored third Chronicle");
                    int pts=g.MissionSkillPoints;Require(g.FileCalderMill()=="Spread aftermath filed"&&g.MissionSkillPoints==pts,"historical report no bonus");
                    yield return Capture("CalderColdMillHistorical",.12f);Require(SaveSlots.Write(path,g),"actual final save");copy=SaveSlots.Read(path);
                    Require(copy!=null&&copy.calderMillEvidence==2&&copy.FileCalderMill()=="Cold mill report already filed","durable one-time history");
                    CalderWeatherChecks.Observe(g);Require(g.CalderWeatherActive,"actual fourth story from local paid weather maintenance");
                    Show(ScreenMode.Journal);yield return null;Require(chroniclePage&&chronicleChoice==g.CalderWeatherRow,"actual fourth Chronicle from real repair");
                    prefs.vi=false;yield return Capture("CalderFourthMaintenanceEN",.12f);prefs.vi=true;yield return Capture("CalderFourthMaintenanceVI",.12f);prefs.vi=old;
                    Require(SaveSlots.Write(path,g),"actual fourth active save");copy=SaveSlots.Read(path);
                    Require(copy!=null&&copy.CalderWeatherActive&&copy.calderWeatherRepairedDamage>0&&copy.tracking==Expedition.CalderWeatherTracking,"actual paid maintenance history saved");
                    Use(note,"Inspect");Require(g.CalderWeatherCanFile&&g.FileCalderWeather()=="Storm maintenance filed","actual fourth local report");yield return Capture("CalderFourthMaintenanceFiled",.12f);
                    Require(SaveSlots.Write(path,g),"actual fourth filed save");copy=SaveSlots.Read(path);
                    Require(copy!=null&&copy.CalderWeatherDiscovered&&!copy.CalderWeatherActive&&copy.FileCalderWeather()=="Storm maintenance already filed","actual historical fourth independent save");
                    CalderRoadChecks.Observe(g);Require(g.CalderRoadActive,"fifth story from genuine nearby tank repair");
                    Show(ScreenMode.Journal);yield return null;Require(chroniclePage&&chronicleChoice==g.CalderRoadRow,"actual fifth Chronicle from physical road work");
                    prefs.vi=false;yield return Capture("CalderFifthRoadEN",.12f);prefs.vi=true;yield return Capture("CalderFifthRoadVI",.12f);prefs.vi=old;
                    Require(SaveSlots.Write(path,g),"actual fifth active save");copy=SaveSlots.Read(path);
                    Require(copy!=null&&copy.CalderRoadActive&&copy.calderRoadBefore<45&&copy.calderRoadAfter>=45&&copy.tracking==Expedition.CalderRoadTracking,"actual fifth receipt survives save");
                    Use(note,"Inspect");Require(g.CalderRoadCanFile&&g.FileCalderRoad()=="Road maintenance filed","actual fifth local report");yield return Capture("CalderFifthRoadFiled",.12f);
                    Require(SaveSlots.Write(path,g),"actual fifth final save");copy=SaveSlots.Read(path);Require(copy!=null&&copy.CalderRoadDiscovered&&!copy.CalderRoadActive,"durable fifth local report");

                }finally{prefs.vi=old;if(File.Exists(path))File.Delete(path);}
                Debug.Log("Calder cold mill smoke PASS: first and second authentic reports, original fire and spread/burnout, local aftermath, real cloth/workbench, bilingual journal and saved history");inRun=false;RequestOrderlyExit();yield break;
            }
            if(eliWeatherSmoke)
            {
                void Require(bool ok,string why){if(ok)return;Debug.LogError("Eli weather smoke failed: "+why);inRun=false;RequestOrderlyExit(1);throw new System.InvalidOperationException(why);}
                Show(ScreenMode.New);scareMode=false;selectedPopulation=AmbientPopulation.Standard;selectedStartChallenge=StartChallenge.Standard;
                selectedOrigin=SurvivorOrigin.RailTechnician;nameField=SurvivorBackground.Name(selectedOrigin);Begin();var g=game;
                g.enemies.Clear();g.silence=999;g.minutes=700;g.clockResidual=0;Require(g.callsign=="Eli Mercer","actual origin and callsign");
                void At(float x,float z){g.level=0;g.climb=0;g.X=g.CameraX=x;g.Z=g.CameraZ=z;g.Refresh(true);g.Travel(0);g.Plant();g.enemies.Clear();g.Progress();}
                void Use(Fitting o,string action){At(o.X,o.Z-.65f);g.Act(o,action);g.Progress();}
                void Search(Fitting o)
                {
                    if(!o.state.open)Use(o,"Open");Use(o,"Search");
                    for(int n=0;n<180&&g.searching!=null;n++)g.Step(0,0,false,false,false,.05f);
                    Require(o.state.searched,"actual finite cache search");int stock=o.state.stock;
                    Use(o,"Take");Require(o.state.stock==stock-1,"actual finite take");
                }
                var yard=g.ByKey(RailYard.Id);var manifest=yard.Find(Fixture.Note);var panel=yard.Find(Fixture.Panel);var gen=yard.Find(Fixture.Generator);
                var fuel=yard.items.Find(o=>o.id==RailYard.Cache);
                Use(manifest,"Inspect");Use(panel,"Switch on");Use(g.RailSignal,"Test freight signal");Use(fuel,"Release");Search(fuel);
                Require(g.PersonalStoryStage==3,"genuine original freight mission");At(0,0);Require(g.FilePersonalStory(),"actual first report");
                Use(manifest,"Inspect");if(gen.state.broken)Use(gen,"Repair");Use(gen,"Refuel");Use(panel,"Switch off");Use(gen,"Switch on");Use(g.RailSignal,Expedition.EliTrialAction);
                Require(g.FileEliShift(true)=="Backup shift recorded"&&!g.EliWeatherDiscovered,"genuine second report");
                Use(manifest,"Inspect");Require(g.EliWeatherActive,"third actual manifest");
                Show(ScreenMode.Journal);yield return null;Require(chroniclePage&&!personalPage&&chronicleChoice==g.EliWeatherRow,"actual automatic third page");
                bool old=prefs.vi;prefs.vi=false;yield return Capture("EliWeatherHandoverEN",.12f);prefs.vi=true;
                Require(Tr("The weather handover")!="The weather handover","actual Vietnamese title");yield return Capture("EliWeatherHandoverVI",.12f);prefs.vi=old;Show(ScreenMode.Play);
                var battery=g.ByKey(80).items.Find(o=>o.loot==Item.Cell&&o.state.stock>0);int cells=g.bag.Count(Item.Cell);Search(battery);
                Require(g.bag.Count(Item.Cell)==cells+1,"actual finite shelter cell");
                var h=g.ByKey(Parcel.ObservationPost);var log=h.Find(Fixture.Note);var receiver=h.Find(Fixture.Radio);
                Use(log,"Inspect");Require(g.eliWeatherLogAt>0&&g.TrainingSkillPoints==0,"original observation note not separate training reward");
                Use(h.Find(Fixture.Panel),"Switch on");Use(receiver,"Switch on");
                for(int i=0;i<25&&WeatherCalendar.Outlook(g.day,g.minutes,g.CalendarOffset).Count<2;i++)g.Advance(30);
                Use(receiver,Expedition.EliWeatherListen);Require(g.notice=="Weather change recorded"&&g.bag.Count(Item.Cell)==cells&&g.eliWeatherBoundary>g.MealNow,"actual powered local forecast and battery debit");
                g.eventTime=0;yield return Capture("EliActualObservationReceiver",.12f);
                float mx=0,mz=0;Require(g.TrackEliWeather()&&g.Destination(out mx,out mz)&&mx==g.EliWeatherSampleX&&mz==g.EliWeatherSampleZ,"actual exposed marker");
                Require(System.Linq.Enumerable.Any(ObjectiveInbox.Build(g),r=>r.Kind==ObjectiveInboxKind.EliWeather&&r.Tracked),"actual tracked inbox");
                Show(ScreenMode.Map);CenterMap(mx,mz);yield return Capture("EliObservationPostMap",.12f);Show(ScreenMode.Play);
                At(mx,mz);Require(g.inside==null&&!g.RainCover&&g.SampleEliWeather()=="First weather reading recorded","actual outside first state");
                yield return Capture("EliWeatherFirstObservation",.12f);
                string path=Path.Combine(output,"eli-weather-smoke-save.json");
                try
                {
                    Require(SaveSlots.Write(path,g),"actual mid-window save");var copy=SaveSlots.Read(path);
                    Require(copy!=null&&copy.eliWeatherBeforeAt>0&&!copy.EliWeatherVerified&&copy.bag.Count(Item.Cell)==cells,"actual before evidence preserved, no duplication");
                    Enter(copy);g=game;h=g.ByKey(Parcel.ObservationPost);log=h.Find(Fixture.Note);
                    Show(ScreenMode.Journal);yield return null;Require(chroniclePage&&chronicleChoice==g.EliWeatherRow,"restored Chronicle selection");Show(ScreenMode.Play);
                    At(mx,mz);g.Advance(g.eliWeatherBoundary-g.MealNow+1);
                    Require(g.Raining==g.eliWeatherRainAfter&&g.SampleEliWeather()=="Weather change verified","actual exterior matching state after real clock advance");
                    yield return Capture("EliWeatherSecondObservation",.12f);
                    Use(log,"Inspect");int pts=g.MissionSkillPoints,xp=g.SkillXP(PlayerSkill.Workshop);
                    Require(g.EliWeatherCanFile,"actual local safe filing");Show(ScreenMode.Journal);yield return null;
                    Require(g.FileEliWeather()=="Weather handover filed"&&g.MissionSkillPoints==pts&&g.SkillXP(PlayerSkill.Workshop)==xp,"historical only no new reward");
                    yield return Capture("EliWeatherHistoricalReport",.12f);
                    Require(SaveSlots.Write(path,g),"actual completed save");copy=SaveSlots.Read(path);
                    Require(copy!=null&&copy.EliWeatherVerified&&copy.FileEliWeather()=="Weather handover already filed","actual durable one-time report");
                    EliGridChecks.Observe(g);Require(g.EliGridActive&&g.EliGridReady,"actual distinct regional feeder records");
                    Show(ScreenMode.Journal);yield return null;Require(chroniclePage&&chronicleChoice==g.EliGridRow,"actual fourth Chronicle opened by local panel readings");
                    prefs.vi=false;yield return Capture("EliFourthFeederEN",.12f);prefs.vi=true;yield return Capture("EliFourthFeederVI",.12f);prefs.vi=old;
                    Require(SaveSlots.Write(path,g),"actual fourth active save");copy=SaveSlots.Read(path);
                    Require(copy!=null&&copy.EliGridActive&&copy.EliGridReady&&copy.tracking==Expedition.EliGridTracking,"actual active fourth receipt persists");
                    Use(log,"Inspect");Require(g.EliGridCanFile&&g.FileEliGrid()=="Feeder comparison filed","actual local fourth report");
                    yield return Capture("EliFourthFeederFiled",.12f);Require(SaveSlots.Write(path,g),"actual fourth filed save");copy=SaveSlots.Read(path);
                    Require(copy!=null&&copy.EliGridDiscovered&&!copy.EliGridActive&&copy.FileEliGrid()=="Feeder comparison already filed","actual historical fourth preserved");
                    EliGridChecks.ObserveBackup(g);Require(g.EliBackupActive&&g.EliBackupVerified,"actual fifth paid independent backup test");
                    Show(ScreenMode.Journal);yield return null;Require(chroniclePage&&chronicleChoice==g.EliBackupRow,"actual fifth backup Chronicle");
                    prefs.vi=false;yield return Capture("EliFifthBackupEN",.12f);prefs.vi=true;yield return Capture("EliFifthBackupVI",.12f);prefs.vi=old;
                    Require(SaveSlots.Write(path,g),"actual fifth active save");copy=SaveSlots.Read(path);
                    Require(copy!=null&&copy.EliBackupActive&&copy.EliBackupVerified&&copy.tracking==Expedition.EliBackupTracking,"actual fifth backup receipt saved");
                    Use(log,"Inspect");Require(g.EliBackupCanFile&&g.FileEliBackup()=="Backup test filed","actual fifth local historical report");
                    yield return Capture("EliFifthBackupFiled",.12f);Require(SaveSlots.Write(path,g),"actual fifth final save");copy=SaveSlots.Read(path);
                    Require(copy!=null&&copy.EliBackupDiscovered&&!copy.EliBackupActive,"durable fifth independent backup");

                }finally{prefs.vi=old;if(File.Exists(path))File.Delete(path);}
                Debug.Log("Eli weather smoke PASS: true second backup, original observation post, real finite battery and weather boundary, bilingual map and two exterior readings with mid/final saves");inRun=false;RequestOrderlyExit();yield break;
            }
            if(noaWinterSmoke)
            {
                void Require(bool ok,string why){if(ok)return;Debug.LogError("Noa winter smoke failed: "+why);inRun=false;RequestOrderlyExit(1);throw new System.InvalidOperationException(why);}
                Show(ScreenMode.New);scareMode=false;selectedPopulation=AmbientPopulation.Standard;selectedStartChallenge=StartChallenge.WinterArrival;
                selectedOrigin=SurvivorOrigin.ForestSurveyor;nameField=SurvivorBackground.Name(selectedOrigin);Begin();var g=game;
                g.enemies.Clear();g.silence=999;g.minutes=700;g.clockResidual=0;
                Require(g.callsign=="Noa Vale"&&g.CalendarDate.Season==CountySeason.Winter,"actual selected Noa winter arrival");
                void At(float x,float z){g.level=0;g.climb=0;g.X=g.CameraX=x;g.Z=g.CameraZ=z;g.Refresh(true);g.Travel(0);g.Plant();g.enemies.Clear();g.Progress();}
                void Use(Fitting o,string action){At(o.X,o.Z-.65f);g.Act(o,action);g.Progress();}
                void Gather(int i)
                {
                    var v=ForestGoods.All[i];bool found=false;
                    for(int n=0;n<12&&!found;n++){float a=n*.523599f;At(v.x+.65f*Mathf.Cos(a),v.z+.65f*Mathf.Sin(a));found=!g.obstacles.Exists(b=>b.Overlaps(g.X,g.Z))&&g.Clear(g.X,g.Z,v.x,v.z)&&g.inside==null&&!g.ShoreWading&&g.ForestPrompt.Contains(v.Herb?"Gather":"Recover trail boards");}
                    Require(found,"real finite forest fixture");g.Step(0,0,false,false,true,.05f);Require(g.ForestBusy,"real timed forest work");
                    for(int n=0;n<120&&g.ForestBusy;n++)g.Step(0,0,false,false,false,.05f);Require(!g.ForestNodeReady(i),"genuine forest fixture depleted");
                }
                void Walk(float x,float z)
                {
                    for(int n=0;n<300&&Expedition.Distance(g.X,g.Z,x,z)>.12f;n++)
                    {
                        float dx=x-g.X,dz=z-g.Z,len=Mathf.Sqrt(dx*dx+dz*dz),speed=Mathf.Min(1,len*4);
                        dx=dx/len*speed;dz=dz/len*speed;g.Step((dx+dz)*.707107f,(dz-dx)*.707107f,false,false,false,.05f);
                    }
                    Require(Expedition.Distance(g.X,g.Z,x,z)<.18f,"actual traversable trail bend");
                }
                var ranger=g.ByKey(Reedwater.Cabin).Find(Fixture.Note);var crew=g.ByKey(Foxglove.Hut).Find(Fixture.Note);
                Use(ranger,"Inspect");At(Reedwater.PierStart+.72f,Reedwater.Z);Gather(0);Require(g.PersonalStoryStage==3,"genuine first origin requirements");
                At(0,0);Require(g.FilePersonalStory(),"actual first home report");At(0,-6);Require(g.DrawWater().Contains("Jug"),"raw water needed for real second");
                Use(ranger,"Inspect");Use(crew,"Inspect");Gather(3);
                At(Foxglove.RingX,Foxglove.RingZ+1.2f);Require(g.TendFieldFire("Add fuel")=="Campfire lit"&&g.ExecuteCraft(CraftRecipeId.TravelWater)=="Travel water boiled","real paid campfire and actual water");
                Require(g.TendFieldFire("Extinguish")=="Campfire out","real fire out");Use(crew,"Inspect");
                Require(g.FileNoaWaystation(true)=="Water waystation report filed"&&!g.NoaWinterDiscovered,"genuine second report without third auto-start");
                Use(crew,"Inspect");Require(g.NoaWinterActive,"actual third local log");
                Show(ScreenMode.Journal);yield return null;Require(chroniclePage&&!personalPage&&chronicleChoice==g.NoaWinterRow,"automatic third chapter Chronicle");
                bool old=prefs.vi;prefs.vi=false;yield return Capture("NoaBeforeTheThawEN",.12f);prefs.vi=true;Require(Tr("Before the thaw")!="Before the thaw","actual Vietnamese title");yield return Capture("NoaBeforeTheThawVI",.12f);prefs.vi=old;Show(ScreenMode.Play);
                var cloth=g.ByKey(Foxglove.Hut).items.Find(o=>o.kind==Fixture.Case&&o.loot==Item.Cloth);
                Use(cloth,"Open");Use(cloth,"Search");for(int n=0;n<180&&g.searching!=null;n++)g.Step(0,0,false,false,false,.05f);
                Require(cloth.state.searched&&cloth.state.stock==1,"real finite cloth case");
                int count=g.bag.Count(Item.Cloth);Use(cloth,"Take");Require(cloth.state.stock==0&&g.bag.Count(Item.Cloth)==count+1,"actual finite cloth");
                Use(ranger,Expedition.NoaWinterPrepareAction);Require(g.noaWinterPreparedAt>0&&g.bag.Count(Item.Cloth)==count,"actual flag payment");
                var first=Expedition.NoaWinterPosts[0];Require(g.TrackNoaWinter()&&g.Destination(out float x0,out float z0)&&x0==first.x&&z0==first.z,"actual eastern trail map waypoint");
                Require(System.Linq.Enumerable.Any(ObjectiveInbox.Build(g),r=>r.Kind==ObjectiveInboxKind.NoaWinter&&r.Tracked),"actual tracked winter inbox");
                Show(ScreenMode.Map);CenterMap(first.x,first.z);yield return Capture("NoaWinterEasternTrailMap",.12f);Show(ScreenMode.Play);
                for(int d=g.day+1,last=g.day+14;d<last;d++){g.day=d;g.minutes=355;if(g.NoaWinterFrost)break;}
                Require(g.NoaWinterFrost&&!g.Raining,"real winter frost");
                string path=Path.Combine(output,"noa-winter-smoke-save.json");
                try
                {
                    At(first.x+1.25f,first.z);Walk(first.x,first.z);Require(g.NoaWinterChecks==1,"real frost start");
                    Require(SaveSlots.Write(path,g),"actual mid-survey save");var copy=SaveSlots.Read(path);
                    Require(copy!=null&&copy.NoaWinterActive&&copy.NoaWinterChecks==0&&copy.noaWinterPreparedAt>0&&copy.bag.Count(Item.Cloth)==count,"real restore restarts only physical route");
                    Enter(copy);g=game;ranger=g.ByKey(Reedwater.Cabin).Find(Fixture.Note);At(first.x+1.25f,first.z);Walk(first.x,first.z);Require(g.NoaWinterChecks==1,"real resumed winter start");
                    for(int i=1;i<Expedition.NoaWinterPosts.Length;i++)
                    {var post=Expedition.NoaWinterPosts[i];Walk(post.x,post.z);Require(g.NoaWinterChecks==i+1,"real sequential frost bend "+i);if(i==2)yield return Capture("NoaActualFrostTrailWalk",.12f);}
                    Require(g.NoaWinterSurveyed&&!g.NoaWinterCanFile,"actual route, safe report still required");
                    yield return Capture("NoaPhysicalWinterFlags",.12f);Require(GameObject.Find("Noa’s surveyed winter trail flags")!=null,"actual paid cloth flags render along route");
                    Use(ranger,"Inspect");Require(g.NoaWinterCanFile,"safe physical ranger filing");int pts=g.MissionSkillPoints,xp=g.SkillXP(PlayerSkill.Trailcraft);
                    Show(ScreenMode.Journal);yield return null;Require(chroniclePage&&chronicleChoice==g.NoaWinterRow,"actual restored Chronicle page");
                    Require(g.FileNoaWinter()=="Winter survey filed"&&g.MissionSkillPoints==pts&&g.SkillXP(PlayerSkill.Trailcraft)==xp,"no fabricated reward");
                    yield return Capture("NoaWinterSurveyHistorical",.12f);Require(SaveSlots.Write(path,g),"actual finished save");copy=SaveSlots.Read(path);
                    Require(copy!=null&&copy.noaWinterStatus==Expedition.NoaWinterFiled&&copy.FileNoaWinter()=="Winter survey already filed","actual historical terminal restore");
                    NoaWildChecks.Observe(g);Require(g.NoaWildActive&&g.NoaWildObservations==2,"actual fourth story from distinct physical trail evidence");
                    Show(ScreenMode.Play);zoom=3.25f;Present();yield return Capture("NoaFourthWildlifeEvidence",.12f);
                    Show(ScreenMode.Journal);yield return null;Require(chroniclePage&&chronicleChoice==g.NoaWildRow,"actual automatically discovered fourth Chronicle");
                    prefs.vi=false;yield return Capture("NoaFourthWildlifeEN",.12f);prefs.vi=true;yield return Capture("NoaFourthWildlifeVI",.12f);prefs.vi=old;
                    Require(SaveSlots.Write(path,g),"actual fourth active save");copy=SaveSlots.Read(path);
                    Require(copy!=null&&copy.NoaWildActive&&copy.NoaWildObservations==2&&copy.tracking==Expedition.NoaWildTracking,"actual active fourth story save");
                    Use(ranger,"Inspect");Require(g.NoaWildCanFile&&g.FileNoaWild()=="Wildlife record filed","actual local fourth historical record");
                    yield return Capture("NoaFourthWildlifeFiled",.12f);Require(SaveSlots.Write(path,g),"actual fourth filed save");copy=SaveSlots.Read(path);
                    Require(copy!=null&&copy.NoaWildDiscovered&&!copy.NoaWildActive&&copy.FileNoaWild()=="Wildlife record already filed","actual historical fourth retained without repeat");
                    NoaWildChecks.ObserveInfected(g);Require(g.NoaTraceActive,"actual fifth local infected impression");
                    Show(ScreenMode.Journal);yield return null;Require(chroniclePage&&chronicleChoice==g.NoaTraceRow,"actual fifth trace Chronicle");
                    prefs.vi=false;yield return Capture("NoaFifthInfectedTraceEN",.12f);prefs.vi=true;yield return Capture("NoaFifthInfectedTraceVI",.12f);prefs.vi=old;
                    Require(SaveSlots.Write(path,g),"actual fifth active save");copy=SaveSlots.Read(path);
                    Require(copy!=null&&copy.NoaTraceActive&&copy.tracking==Expedition.NoaTraceTracking&&copy.noaTraceAt==g.noaTraceAt,"actual saved fifth trace");
                    Use(ranger,"Inspect");Require(g.NoaTraceCanFile&&g.FileNoaTrace()=="Infected trace filed","actual fifth historical local report");
                    yield return Capture("NoaFifthTraceFiled",.12f);Require(SaveSlots.Write(path,g),"actual fifth final save");copy=SaveSlots.Read(path);
                    Require(copy!=null&&copy.NoaTraceDiscovered&&!copy.NoaTraceActive,"durable fifth trace report");

                }finally{prefs.vi=old;if(File.Exists(path))File.Delete(path);}
                Debug.Log("Noa winter trail smoke PASS: genuine second report then third, finite world cloth, frost and continuous eastern approaches, EN/VI map/Chronicle, mid-route and final saves");inRun=false;RequestOrderlyExit();yield break;
            }
            if(alderPaperMapSmoke)
            {
                void Require(bool ok,string why){if(ok)return;Debug.LogError("Alder paper map smoke failed: "+why);inRun=false;RequestOrderlyExit(1);throw new System.InvalidOperationException(why);}
                Show(ScreenMode.New);scareMode=false;selectedPopulation=AmbientPopulation.Standard;selectedStartChallenge=StartChallenge.Standard;
                selectedOrigin=SurvivorOrigin.Morgan;nameField=SurvivorBackground.Name(selectedOrigin);Begin();var g=game;
                g.enemies.Clear();g.silence=999;g.minutes=700;g.clockResidual=0;
                void At(float x,float z){g.level=0;g.climb=0;g.X=g.CameraX=x;g.Z=g.CameraZ=z;g.Refresh(true);g.Travel(0);g.Plant();g.enemies.Clear();g.Progress();}
                void Use(Fitting o)
                {
                    for(int n=0;n<16;n++)
                    {
                        float a=n*Mathf.PI/8;At(o.X+1.05f*Mathf.Cos(a),o.Z+1.05f*Mathf.Sin(a));
                        if(!o.house.Contains(g.X,g.Z)||g.obstacles.Exists(b=>b.Overlaps(g.X,g.Z))||!o.house.Sight(g.X,g.Z,o.X,o.Z))continue;
                        g.Act(o,"Inspect");return;
                    }
                    Require(false,"actual reachable paper");
                }
                void Cache(){At(AlderbreakPaperMap.CacheX+.67f,AlderbreakPaperMap.CacheZ+.05f);}
                void ToFork()
                {
                    At(AlderbreakPaperMap.ForkX+2.5f,AlderbreakPaperMap.ForkZ+.6f);
                    float x=AlderbreakPaperMap.ForkX,z=AlderbreakPaperMap.ForkZ;
                    for(int n=0;n<100&&g.alderMapStatus==Expedition.AlderMapRead;n++)
                    {
                        float dx=x-g.X,dz=z-g.Z,len=Mathf.Sqrt(dx*dx+dz*dz);if(len<.05f)break;
                        dx/=len;dz/=len;g.Step((dx+dz)*.707107f,(dz-dx)*.707107f,false,false,false,.05f);
                    }
                    Require(g.alderMapStatus==Expedition.AlderMapFork,"real walking along actual dry trail fork");
                }
                var cabin=g.ByKey(Reedwater.Cabin);var paper=cabin.items.Find(o=>o.id==AlderbreakPaperMap.Paper);var original=cabin.Find(Fixture.Note);
                Require(paper!=null&&original.id!=AlderbreakPaperMap.Paper,"actual separate paper fixture");
                Cache();Require(!g.AlderMapDiscovered&&!g.ForestPrompt.Contains("medicine tin"),"cache unavailable before physical clue");
                Use(original);Require(!g.AlderMapDiscovered,"ordinary ranger note unchanged");Use(paper);
                int bandages=g.bag.Count(Item.Bandage);
                Require(g.alderMapStatus==Expedition.AlderMapRead,"physical local annotated paper discovery");
                Present();yield return Capture("AlderActualCabinPaper",.18f);
                Require(GameObject.Find("Hand-annotated Alderbreak paper map")!=null,"real annotated paper prop visible indoors");
                Show(ScreenMode.Journal);yield return null;Require(chroniclePage&&!personalPage&&chronicleChoice==g.AlderMapChronicleIndex,"automatic discovered Chronicle page");
                bool old=prefs.vi;prefs.vi=false;yield return Capture("AlderCopiedPencilMapEN",.12f);prefs.vi=true;Require(Tr("Alderbreak pencil map")!="Alderbreak pencil map","actual Vietnamese map");yield return Capture("AlderCopiedPencilMapVI",.12f);prefs.vi=old;
                Require(g.TrackAlderMap()&&g.Destination(out float tx,out float tz)&&tx==AlderbreakPaperMap.ForkX&&tz==AlderbreakPaperMap.ForkZ,"rough real fork map waypoint not cache coordinate");
                Require(System.Linq.Enumerable.Any(ObjectiveInbox.Build(g),row=>row.Kind==ObjectiveInboxKind.AlderMap&&row.Tracked),"actual tracked world inbox");
                Show(ScreenMode.Map);CenterMap(AlderbreakPaperMap.ForkX,AlderbreakPaperMap.ForkZ);yield return Capture("AlderRoughForkCountyMap",.12f);Show(ScreenMode.Play);
                string path=Path.Combine(output,"alder-paper-map-smoke-save.json");
                try
                {
                    Require(SaveSlots.Write(path,g),"actual mid-clue save");
                    var copy=SaveSlots.Read(path);Require(copy!=null&&copy.alderMapStatus==Expedition.AlderMapRead&&copy.tracking==Expedition.AlderMapTracking&&copy.bag.Count(Item.Bandage)==bandages,"actual saved discovery no contents");
                    Enter(copy);g=game;cabin=g.ByKey(Reedwater.Cabin);paper=cabin.items.Find(o=>o.id==AlderbreakPaperMap.Paper);
                    Show(ScreenMode.Journal);yield return null;Require(chroniclePage&&!personalPage&&chronicleChoice==g.AlderMapChronicleIndex,"saved clue automatic Chronicle");Show(ScreenMode.Play);
                    At(AlderbreakPaperMap.ForkX,AlderbreakPaperMap.ForkZ);Require(g.alderMapStatus==Expedition.AlderMapRead,"standing/refresh not physical travel");
                    ToFork();yield return Capture("AlderActualTrailFork",.12f);
                    Cache();g.minutes=1200;g.flashlight=false;Require(g.ForestPrompt=="Wait for daylight or use a charged flashlight","actual nighttime search guidance");
                    g.Step(0,0,false,false,true,.05f);Require(!g.ForestBusy,"night no light cannot search");ToggleLight();Require(g.flashlight,"actual portable light");
                    Present();yield return Capture("AlderMedicineTinAtNight",.12f);
                    Require(GameObject.Find("Finite trail first aid tin")!=null,"authored actual tin visible");
                    int pts=g.MissionSkillPoints,xp=g.SkillXP(PlayerSkill.Trailcraft);yield return KeyUntil(Key.E,()=>g.AlderCacheWorking);
                    Require(g.AlderCacheWorking,"actual E timed recovery");yield return Capture("AlderActualTimedTinSearch",.12f);
                    float alderDeadline=Time.realtimeSinceStartup+15;while(g.ForestBusy&&Time.realtimeSinceStartup<alderDeadline)yield return null;
                    Require(!g.ForestBusy&&g.AlderMapCollected&&g.bag.Count(Item.Bandage)==bandages+2&&g.MissionSkillPoints==pts&&g.SkillXP(PlayerSkill.Trailcraft)==xp&&g.tracking==0,"actual finite contents no bonus");
                    yield return Capture("AlderTinRecovered",.12f);Require(GameObject.Find("Finite trail first aid tin")==null,"depleted tin art no longer present");
                    Show(ScreenMode.Journal);yield return null;Require(chroniclePage&&chronicleChoice==g.AlderMapChronicleIndex,"historical copied map page");
                    prefs.vi=false;yield return Capture("AlderMapHistoricalEN",.12f);prefs.vi=true;yield return Capture("AlderMapHistoricalVI",.12f);prefs.vi=old;
                    Require(SaveSlots.Write(path,g),"actual final save");copy=SaveSlots.Read(path);
                    Require(copy!=null&&copy.AlderMapCollected&&copy.bag.Count(Item.Bandage)==bandages+2&&!copy.TrackAlderMap(),"actual depleted cache saved, no duplicate");
                }finally{prefs.vi=old;if(File.Exists(path))File.Delete(path);}
                Debug.Log("Alderbreak paper map smoke PASS: actual separate hand-annotated cabin paper, bilingual sketch and rough waypoint, real foot navigation, nighttime flashlight and finite actual tin, mid-clue/final save");inRun=false;RequestOrderlyExit();yield break;
            }
            if(inezRouteSmoke)
            {
                void Require(bool ok,string why){if(ok)return;Debug.LogError("Inez route smoke failed: "+why);inRun=false;RequestOrderlyExit(1);throw new System.InvalidOperationException(why);}
                Show(ScreenMode.New);scareMode=false;selectedPopulation=AmbientPopulation.Standard;selectedStartChallenge=StartChallenge.Standard;
                selectedOrigin=SurvivorOrigin.Projectionist;nameField=SurvivorBackground.Name(selectedOrigin);Begin();var g=game;
                g.enemies.Clear();g.silence=999;g.minutes=700;g.clockResidual=0;
                Require(g.Origin==SurvivorOrigin.Projectionist&&g.callsign=="Inez Shaw","actual Inez callsign");
                void At(float x,float z,int l=0){g.level=l;g.climb=0;g.X=g.CameraX=x;g.Z=g.CameraZ=z;g.Refresh(true);g.Travel(0);g.Plant();g.enemies.Clear();g.Progress();}
                void Use(Fitting o,string action){At(o.X,o.Z-.65f,o.house.Level);g.Act(o,action);g.Progress();}
                void Take(Fitting o)
                {
                    if(!o.state.open)Use(o,"Open");Use(o,"Search");
                    for(int n=0;n<200&&g.searching!=null;n++)g.Step(0,0,false,false,false,.05f);
                    Require(o.state.searched,"real timed search");int stock=o.state.stock;Use(o,"Take");Require(o.state.stock==stock-1,"finite original stock");
                }
                void WalkTo(float x,float z)
                {
                    for(int n=0;n<280&&Expedition.Distance(g.X,g.Z,x,z)>.13f;n++)
                    {
                        float dx=x-g.X,dz=z-g.Z,length=Mathf.Sqrt(dx*dx+dz*dz),speed=Mathf.Min(1,length*4);
                        dx=dx/length*speed;dz=dz/length*speed;g.Step((dx+dz)*.707107f,(dz-dx)*.707107f,false,false,false,.05f);
                    }
                    Require(Expedition.Distance(g.X,g.Z,x,z)<=.22f,"actual traversable waypoint "+x+","+z);
                }
                var h=g.ByKey(Parcel.Cinema);var booth=h.above;var reg=h.items.Find(o=>o.label=="Showtime register");
                var stage=h.items.Find(o=>o.label=="Stage supplies");var gate=h.items.Find(o=>o.label=="Auditorium shutter");
                var desk=booth.items.Find(o=>o.label=="Projection desk");
                Use(reg,"Inspect");Require(g.cinemaLedger&&g.PersonalStoryStage==1,"actual original register");
                Use(booth.Find(Fixture.Panel),"Switch on");Use(booth.items.Find(o=>o.label=="Projection control"),"Inspect");Require(g.cinemaProjection&&g.PersonalStoryStage==2,"actual projector");
                Use(gate,"Release");Take(stage);Require(g.PersonalStoryStage==3&&g.bag.Count(Item.Torch)==1,"finite actual stage torch");
                At(0,0);int initial=g.MissionSkillPoints;Require(g.FilePersonalStory()&&g.PersonalStoryCompleted&&g.MissionSkillPoints==initial+3&&!g.InezRouteDiscovered,"actual first home report");
                Use(reg,"Inspect");Require(g.InezRouteActive,"real second register");Show(ScreenMode.Journal);yield return null;Require(personalPage&&maraSecondPage,"automatic second personal page");
                bool old=prefs.vi;prefs.vi=false;yield return Capture("InezDarkRouteEN",.12f);prefs.vi=true;Require(Tr("The way out in darkness")!="The way out in darkness","actual Vietnamese title");yield return Capture("InezDarkRouteVI",.12f);prefs.vi=old;
                Require(g.TrackInezRoute()&&g.Destination(out float tx,out float tz)&&tx==h.Find(Fixture.Stairs).X&&tz==h.Find(Fixture.Stairs).Z,"actual stairs objective");
                Require(System.Linq.Enumerable.Any(ObjectiveInbox.Build(g),row=>row.Kind==ObjectiveInboxKind.InezRoute&&row.Tracked),"actual tracked personal inbox");
                Show(ScreenMode.Map);CenterMap(h.x,h.z);yield return Capture("InezDarkRouteMap",.12f);Show(ScreenMode.Play);
                Use(desk,"Inspect");Require(g.inezRouteDeskAt>0,"real projection desk");
                int slot=System.Array.FindIndex(g.bag.ids,i=>i==(int)Item.Cell&&g.bag.Count(Item.Cell)>0),cells=g.bag.Count(Item.Cell);
                Require(slot>=0,"real battery in pack");Show(ScreenMode.Pack);UseItem(slot);Require(g.bag.Count(Item.Cell)==cells-1&&g.inezRouteBatteryAt>0,"actual Pack uses one cell");
                slot=System.Array.FindIndex(g.bag.ids,i=>i==(int)Item.Torch);Require(slot>=0,"real stage torch");
                UseItem(slot);Require(g.gear[8]==(int)Item.Torch+1,"actual Pack equips torch");yield return Capture("InezPortableLightEquipped",.12f);Show(ScreenMode.Play);
                Use(h.Find(Fixture.Panel),"Switch off");Require(!h.Power&&booth.Power,"actual ground breaker off but upper independent");
                if(!gate.state.open)Use(gate,"Open");if(!g.flashlight)ToggleLight();Require(g.flashlight,"actual flashlight toggle");
                void StageStart(){At(stage.X+1,stage.Z-.1f);g.Act(stage,"Inspect");Require(g.InezRouteWalking,"real stage inspection begins route");}
                StageStart();yield return Capture("InezDarkStageStart",.12f);
                ToggleLight();Require(!g.InezRouteWalking&&!g.InezRouteEvidence,"actual light-off cancels walk");ToggleLight();
                string path=Path.Combine(output,"inez-route-smoke-save.json");
                try
                {
                    StageStart();Require(SaveSlots.Write(path,g),"disposable mid-route save");
                    var copy=SaveSlots.Read(path);Require(copy!=null&&copy.callsign=="Inez Shaw"&&copy.InezRouteActive&&!copy.InezRouteWalking&&copy.inezRouteBatteryAt>0&&!copy.InezRouteEvidence,"load restarts traversal, not payment");
                    Enter(copy);g=game;h=g.ByKey(Parcel.Cinema);booth=h.above;reg=h.items.Find(o=>o.label=="Showtime register");stage=h.items.Find(o=>o.label=="Stage supplies");gate=h.items.Find(o=>o.label=="Auditorium shutter");
                    Show(ScreenMode.Journal);yield return null;Require(personalPage&&maraSecondPage,"restored personal chapter automatic");Show(ScreenMode.Play);
                    if(!g.flashlight)ToggleLight();cells=g.bag.Count(Item.Cell);float before=g.battery;
                    StageStart();WalkTo(h.x,h.z+h.d-1.08f);yield return Capture("InezDarkAisleLight",.12f);
                    WalkTo(h.x,h.Divider-1.25f);yield return Capture("InezActualShutterCrossing",.12f);
                    WalkTo(reg.X,reg.Z+.9f);Require(g.InezRouteEvidence&&g.inezRouteMeters>=8&&g.InezCanFile&&!g.InezRouteWalking&&g.bag.Count(Item.Cell)==cells&&g.battery<before,"actual continuous walk, real shutter, no retry payment and beam drain");
                    Show(ScreenMode.Journal);yield return null;Require(personalPage&&maraSecondPage,"actual completed route selected");
                    int pts=g.MissionSkillPoints;Require(g.FileInezRoute()=="Dark route report filed"&&g.MissionSkillPoints==pts&&g.tracking==0,"actual historical filing no reward");
                    prefs.vi=false;yield return Capture("InezDarkRouteHistoricalEN",.12f);prefs.vi=true;yield return Capture("InezDarkRouteHistoricalVI",.12f);prefs.vi=old;
                    Require(SaveSlots.Write(path,g),"actual final save");copy=SaveSlots.Read(path);
                    Require(copy!=null&&copy.callsign=="Inez Shaw"&&copy.inezRouteStatus==Expedition.InezRouteFiled&&copy.InezRouteEvidence&&copy.FileInezRoute()=="Dark route report already filed","actual historical save no repeat");
                }finally{prefs.vi=old;if(File.Exists(path))File.Delete(path);}
                Debug.Log("Inez dark route smoke PASS: original actual torch, paid Pack battery, ground breaker, real walking through shutter, bilingual journal and durable report");inRun=false;RequestOrderlyExit();yield break;
            }
            if(exposureStrainSmoke)
            {
                void Require(bool ok,string why){if(ok)return;Debug.LogError("Exposure strain smoke failed: "+why);inRun=false;RequestOrderlyExit(1);throw new System.InvalidOperationException(why);}
                var g=ExposureStrainChecks.Outside();g.Advance(120);Require(g.exposureStrain>10&&g.health==100,"actual persistent accumulated winter exposure");
                g.exposureStrain=70;g.exposureCoughAt=0;Enter(g);sounds.Volume=sounds.Effects=1;zoom=5.7f;string cue=null;float sx=0,sz=0;var oldSound=g.Sound;g.Sound=(key,x,z)=>{oldSound?.Invoke(key,x,z);if(key=="coldCough"){cue=key;sx=x;sz=z;}};
                g.Step(0,0,false,false,false,.05f);
                Require(cue=="coldCough"&&Expedition.Distance(sx,sz,g.X,g.Z)<.001f&&g.exposureCoughAt>=g.MealNow+89,"actual cold exposure positional cough and cooldown");
                var actual=System.Array.FindAll(Object.FindObjectsByType<AudioSource>(FindObjectsSortMode.None),v=>!v.loop&&v.clip&&v.clip.name=="coldCough");
                Require(actual.Length>0&&actual[0].spatialBlend>0,"actual reused positional cough source");
                Present();yield return Capture("ActualColdExposureHUD",.12f);Show(ScreenMode.Record);bool old=prefs.vi;prefs.vi=true;yield return Capture("ExposureRecordVI",.12f);prefs.vi=old;
                string path=Path.Combine(output,"exposure-strain-smoke-save.json");try{Require(SaveSlots.Write(path,g),"disposable save");var copy=SaveSlots.Read(path);Require(copy!=null&&Mathf.Abs(copy.exposureStrain-g.exposureStrain)<.001f&&Mathf.Abs(copy.exposureCoughAt-g.exposureCoughAt)<.01f,"actual saved persistent exposure and cooldown");}finally{if(File.Exists(path))File.Delete(path);}
                ExposureStrainChecks.Run();Debug.Log("Exposure strain smoke PASS: actual accumulated wet winter exposure, physical cough and cooldown, original bounded stamina, bilingual and save");inRun=false;RequestOrderlyExit();yield break;
            }
            if(frostGripSmoke)
            {
                void Require(bool ok,string why){if(ok)return;Debug.LogError("Frost grip smoke failed: "+why);inRun=false;RequestOrderlyExit(1);throw new System.InvalidOperationException(why);}
                var g=FrostGripChecks.Car(true);var warm=FrostGripChecks.Car(false);Enter(g);zoom=5.8f;
                Require(g.Car!=null&&g.VehicleFrostLabel=="Frosted ground • reduced grip","actual boarded car on actual frosted grass");
                bool old=prefs.vi;prefs.vi=true;Require(Tr(g.VehicleFrostLabel)=="Đất đóng sương • giảm độ bám","actual Vietnamese driving warning");yield return Capture("ActualFrostDrivingVI",.12f);prefs.vi=old;
                g.Car.speed=6;float w=FrostGripChecks.Brake(g),a=FrostGripChecks.Brake(warm);
                Require(w>a+.12f&&w<6,"actual finite physical braking difference on frosted grass");Present();yield return Capture("FrostBrakingActual",.12f);
                g.minutes=390;Present();Require(g.VehicleFrostLabel==null&&g.VehicleFrostGrip(g.Car)==1,"actual lighter frost restores original handling");
                FrostGripChecks.Run();Debug.Log("Frost grip smoke PASS: actual boarded vehicle and physical braking, real heavy frost warning, paved/light return");inRun=false;RequestOrderlyExit();yield break;
            }
            if(frostFootstepsSmoke)
            {
                void Require(bool ok,string why){if(ok)return;Debug.LogError("Frost footsteps smoke failed: "+why);inRun=false;RequestOrderlyExit(1);throw new System.InvalidOperationException(why);}
                var g=FootstepSurfaceChecks.Frost();Enter(g);zoom=5.2f;sounds.Volume=sounds.Effects=1;
                string cue=null;float sx=0,sz=0;var old=g.Sound;g.Sound=(key,x,z)=>{old?.Invoke(key,x,z);if(key=="stepFrost"){cue=key;sx=x;sz=z;}};
                g.Step(1,1,false,false,false,.05f);
                Require(cue=="stepFrost"&&Expedition.Distance(sx,sz,g.X,g.Z)<.001f,"real postmovement winter crunch");
                var actual=System.Array.FindAll(Object.FindObjectsByType<AudioSource>(FindObjectsSortMode.None),v=>!v.loop&&v.clip&&v.clip.name=="stepFrost");
                Require(actual.Length>=1&&actual[0].spatialBlend>0&&Expedition.Distance(actual[0].transform.position.x,actual[0].transform.position.z,sx,sz)<.001f,"actual original positional audio source");
                Present();yield return Capture("ActualFrostFootsteps",.12f);
                g.minutes=390;Present();Require(g.CurrentFootGround==FootGround.Grass,"actual light frost fades to ordinary footstep surface");
                FootstepSurfaceChecks.FrostChecks();Debug.Log("Frost footsteps smoke PASS: actual frosted grass moves, distinct positional crunch, bounded acoustics, ordinary dry return");inRun=false;RequestOrderlyExit();yield break;
            }
            if(coldRoomsSmoke)
            {
                void Require(bool ok,string why){if(ok)return;Debug.LogError("Cold rooms smoke failed: "+why);inRun=false;RequestOrderlyExit(1);throw new System.InvalidOperationException(why);}
                var g=ColdRoomChecks.Home(137,1070);Enter(g);zoom=4.8f;
                Require(g.ShelterMainsAvailable&&g.ColdRoomStatus=="","actual live sealed winter room");
                Show(ScreenMode.Record);yield return Capture("WinterPoweredRoom",.12f);
                float before=g.chill;g.Advance(20);Require(!g.ShelterMainsAvailable&&g.ColdRoomStatus=="Unheated room"&&g.chill<before,"actual outage slows recovery without additional harm");
                bool old=prefs.vi;prefs.vi=true;Require(Tr(g.ColdRoomStatus)=="Phòng mất sưởi","actual Vietnamese cold room status");yield return Capture("WinterUnheatedRoomVI",.12f);prefs.vi=old;
                Show(ScreenMode.Play);var h=g.ByKey(43);g.X=g.CameraX=h.x;g.Z=g.CameraZ=h.z;g.Plant();g.Refresh(true);g.Travel(0);g.enemies.Clear();h.Find(Fixture.Panel).state.on=true;g.day=137;g.minutes=770;g.chill=65;
                Require(g.ColdRoomStatus=="","actual other separate winter residential circuit available");g.Advance(20);Require(g.ColdRoomStatus=="Unheated room","actual staggered Willow feeder timed cold room");
                Show(ScreenMode.Record);yield return Capture("WillowUnheatedRoom",.12f);
                h.Find(Fixture.Door).state.open=true;Require(g.ColdRoomStatus=="Drafty room","real open front door thermal consequence");yield return Capture("WillowDraftyRoom",.12f);
                ColdRoomChecks.Run();Debug.Log("Cold rooms smoke PASS: real winter power and separate outage, draft/warmth states, bilingual record, bounded actual time and no extra damage");inRun=false;RequestOrderlyExit();yield break;
            }
            if(infectedPostureSmoke)
            {
                void Require(bool ok,string why){if(ok)return;Debug.LogError("Infected posture smoke failed: "+why);inRun=false;RequestOrderlyExit(1);throw new System.InvalidOperationException(why);}
                var g=new Expedition{X=-180,Z=-110,CameraX=-180,CameraZ=-107.2f,minutes=820,scares=false,silence=999};g.Refresh(true);g.Travel(0);g.Plant();g.enemies.Clear();
                foreach(InfectedPosture profile in System.Enum.GetValues(typeof(InfectedPosture)))
                {
                    int id=System.Linq.Enumerable.First(System.Linq.Enumerable.Range(100,2900),i=>InfectedModelAppearance.Desired(1,i)=="Walker"&&InfectedPostureAppearance.Profile(i)==profile);
                    bool placed=false;
                    for(int i=0;i<48&&!placed;i++)
                    {
                        float x=g.X+(i%4-1.5f)*1.5f,z=g.Z+3.5f+(i/4)*1.5f;
                        if(g.obstacles.Exists(q=>q.Overlaps(x,z))||!g.Clear(g.X,g.Z,x,z)||g.enemies.Exists(q=>Expedition.Distance(x,z,q.x,q.z)<1.3f))continue;
                        var e=new Infected(id,x,z){intent=Intent.Investigate,tx=x,tz=z,memory=99};g.enemies.Add(e);placed=true;
                    }
                    Require(placed,"actual physical same-model walker position");
                }
                Enter(g);zoom=4.5f;g.CameraX=g.X;g.CameraZ=g.Z+3.4f;Present();g.noticeTime=g.eventTime=0;yield return null;
                var profiles=new System.Collections.Generic.HashSet<InfectedPosture>();
                for(int i=0;i<g.enemies.Count;i++)
                {
                    var a=walkers[i];Require(a!=null&&a.Type==1&&a.VisualModel=="Walker"&&a.AppliedPosture.SpinePitch!=0&&g.enemies[i].hp==65,"real same-model ordinary physical pose");profiles.Add(a.VisualPosture);
                }
                Require(profiles.Count==4,"all four same-model actual individual postures");yield return Capture("SameModelInfectedPostures",.1f);
                g.enemies[0].injury=Affliction.Limping;Present();yield return null;
                Require(walkers[0].AppliedPosture.SpinePitch==0,"actual injured gait remains primary");yield return Capture("InfectedPostureInjuryPriority",.08f);
                InfectedIndividualChecks.Postures();Debug.Log("Infected posture smoke PASS: actual same-model upper-body variation, real health/type retained and injury gait priority");inRun=false;RequestOrderlyExit();yield break;
            }
            if(infectedTrackSmoke)
            {
                void Require(bool ok,string why){if(ok)return;Debug.LogError("Infected track smoke failed: "+why);inRun=false;RequestOrderlyExit(1);throw new System.InvalidOperationException(why);}
                var g=FootstepSurfaceChecks.InfectedTrail();Enter(g);zoom=2.7f;
                var mark=g.infectedTracks[0];g.CameraX=(g.X+mark.x)*.5f;g.CameraZ=(g.Z+mark.z)*.5f;Present();g.noticeTime=g.eventTime=0;yield return null;
                Require(infectedPrintViews[0]&&infectedPrintViews[0].gameObject.activeSelf&&infectedPrintViews[1].gameObject.activeSelf&&infectedPrintViews[0].GetComponent<Collider>()==null,"actual multiple render-only walker tracks");
                Require(infectedPrintViews[0].GetComponent<MeshFilter>().sharedMesh==mudSole&&g.mudTracks.Count==0,"actual fitted shoe sole separate from player");
                var pt=view.WorldToViewportPoint(infectedPrintViews[0].position);Require(pt.z>0&&pt.x>.1f&&pt.x<.9f&&pt.y>.1f&&pt.y<.9f,"actual impressed ground in viewport");
                yield return Capture("ActualInfectedTracksInRain",.12f);
                string path=Path.Combine(output,"infected-track-smoke.json");try{Require(SaveSlots.Write(path,g),"actual disposable save");var copy=SaveSlots.Read(path);Require(copy!=null&&copy.infectedTracks.Count==g.infectedTracks.Count,"actual persistent walker trail");}finally{if(File.Exists(path))File.Delete(path);}
                g.enemies.Clear();g.Advance(12);Present();yield return null;
                Require(g.infectedTracks.Count==0&&!infectedPrintViews[0].gameObject.activeSelf,"actual expired render pool");
                yield return Capture("ActualInfectedTracksFaded",.12f);
                FootstepSurfaceChecks.InfectedTrackChecks();Debug.Log("Infected track smoke PASS: actual accepted walker movement, separate local impressions, save, weather and decay");inRun=false;RequestOrderlyExit();yield break;
            }
            if(frostPrintSmoke)
            {
                void Require(bool ok,string why){if(ok)return;Debug.LogError("Frost print smoke failed: "+why);inRun=false;RequestOrderlyExit(1);throw new System.InvalidOperationException(why);}
                var g=FootstepSurfaceChecks.FrostTrail();Enter(g);zoom=2.9f;
                var first=g.mudTracks[0];
                Require(g.mudTracks.Count>=3&&g.CurrentFootGround==FootGround.FrostGrass&&g.Range(first.x,first.z)>1.35f,"actual frost trail behind moving player");
                g.CameraX=(g.X+first.x)*.5f;g.CameraZ=(g.Z+first.z)*.5f;Present();g.noticeTime=g.eventTime=0;yield return null;
                Require(first.frost&&mudPrintViews[0]&&mudPrintViews[0].gameObject.activeSelf&&mudPrintViews[0].GetComponent<Collider>()==null&&mudPrintViews[1].gameObject.activeSelf,"actual multiple physical frost marks visible with no collider");
                var onScreen=view.WorldToViewportPoint(mudPrintViews[0].position);
                Require(onScreen.z>0&&onScreen.x>.13f&&onScreen.x<.87f&&onScreen.y>.13f&&onScreen.y<.87f,"actual trailing print inside camera");
                yield return Capture("ActualFrostBootprint",.12f);
                int savedPrints=g.mudTracks.Count;
                string path=Path.Combine(output,"frost-print-smoke.json");try{Require(SaveSlots.Write(path,g),"actual disposable save");var copy=SaveSlots.Read(path);Require(copy!=null&&copy.mudTracks.Count==savedPrints&&copy.mudTracks[0].frost&&copy.mudBootSteps==0,"actual saved cold marks without mud carry");}finally{if(File.Exists(path))File.Delete(path);}
                g.minutes=329;g.Advance(2);Present();yield return null;Require(g.mudTracks.Count==0&&!mudPrintViews[0].gameObject.activeSelf,"actual warming clears real frost mark");yield return Capture("ActualFrostPrintMelted",.12f);
                FootstepSurfaceChecks.FrostPrintChecks();Debug.Log("Frost print smoke PASS: actual heavy grass footstep, shared bounded physical mark, saved frost state, melt and no muddy carry");inRun=false;RequestOrderlyExit();yield break;
            }
            if(mudTracksSmoke)
            {
                void Require(bool ok,string why){if(ok)return;Debug.LogError("Mud tracks smoke failed: "+why);inRun=false;RequestOrderlyExit(1);throw new System.InvalidOperationException(why);}
                var g=FootstepSurfaceChecks.MudTracks();Enter(g);zoom=2.7f;
                // Walk off the first footprint so the finite trailing print is
                // genuinely visible instead of concealed beneath the actor.
                int initialPrints=g.mudTracks.Count;
                for(int i=0;i<48&&g.mudTracks.Count<initialPrints+1;i++)g.Step(-1,-1,false,false,false,.05f);
                Require(g.mudTracks.Count>=initialPrints+1&&g.CurrentFootGround==FootGround.Interior,"actual further physical indoor footstep deposits a visible trail");
                Present();g.noticeTime=g.eventTime=0;yield return null;
                Require(g.mudTracks.Count>=3&&mudPrintViews[1]&&mudPrintViews[1].gameObject.activeSelf,"actual indoor physical bootprint rendered");
                Require(mudPrintViews[1].GetComponent<MeshFilter>().sharedMesh==mudSole&&mudPrintViews[1].GetComponent<Collider>()==null,"actual shared source-shaped render-only sole");
                Require(this.weather.VisibleDrops>0&&this.weather.CoveredDrops>0&&this.weather.ProjectedDrops>0&&this.weather.RoofsClear(g),"actual outdoor rain retained and both wind-shifted and camera-projected streaks avoid real cutaway roof footprints");
                yield return Capture("MuddyBootprintsIndoor",.12f);
                string path=Path.Combine(output,"mud-tracks-smoke-save.json");try{Require(SaveSlots.Write(path,g),"actual disposable save");var copy=SaveSlots.Read(path);Require(copy!=null&&copy.mudTracks.Count==g.mudTracks.Count&&copy.mudBootSteps==g.mudBootSteps,"actual saved muddy bootprints");}finally{if(File.Exists(path))File.Delete(path);}
                g.Advance(13);Present();yield return null;Require(g.mudTracks.Count==0&&!mudPrintViews[1].gameObject.activeSelf,"actual fading pool clears");
                yield return Capture("MuddyBootprintsFaded",.12f);
                FootstepSurfaceChecks.MudChecks();Debug.Log("Mud tracks smoke PASS: actual footsteps from wet terrain, render-only indoor marks, saved progress and fading");inRun=false;RequestOrderlyExit();yield break;
            }
            if(seasonalForageSmoke)
            {
                void Require(bool ok,string why){if(ok)return;Debug.LogError("Seasonal forage smoke failed: "+why);inRun=false;RequestOrderlyExit(1);throw new System.InvalidOperationException(why);}
                var g=CountySeasonChecks.Outside(1,740);
                g.X=g.CameraX=-120;g.Z=g.CameraZ=68;g.Refresh(true);g.Travel(0);g.Plant();g.enemies.Clear();Enter(g);zoom=4.3f;Present();yield return null;
                Require(ForestGoods.HerbLeaves(g.CalendarDate.Season)==5&&forestLeafPlants[0,4].activeSelf&&forestHerbSprigs[0,8].activeSelf,"actual summer source plant rosettes and flower cluster");
                yield return Capture("ForageSummerRich",.12f);
                g.day=137;Present();yield return null;bool old=prefs.vi;prefs.vi=true;
                Require(forestLeafPlants[0,1].activeSelf&&!forestLeafPlants[0,2].activeSelf&&forestHerbSprigs[0,2].activeSelf&&!forestHerbSprigs[0,3].activeSelf,"actual winter sparse plant geometry");
                yield return Capture("ForageWinterSparseVI",.12f);prefs.vi=old;
                int before=g.bag.Count(Item.Herbs);Require(g.ForestPrompt.Contains("sparse"),"actual reachable sparse herb prompt");
                g.Step(0,0,false,false,true,.016f);for(int i=0;i<85&&g.ForestBusy;i++)g.Step(0,0,false,false,false,.05f);
                Require(!g.ForestBusy&&g.bag.Count(Item.Herbs)==before+1&&g.forestReady[0]==g.day+3,"actual one winter herb and finite recovery");
                Present();yield return Capture("ForageWinterHarvested",.12f);
                g.day+=3;Present();yield return null;Require(g.ForestNodeReady(0)&&forestHarvest[0].activeSelf,"actual renewed herb node");
                yield return Capture("ForageRegrowth",.12f);
                Debug.Log("Seasonal forage smoke PASS: genuine source plants, seasonal sprigs, actual timed one-herb harvest and recovery");inRun=false;RequestOrderlyExit();yield break;
            }
            if(birchGroundLitterSmoke)
            {
                void Require(bool ok,string why){if(ok)return;Debug.LogError("Birch litter smoke failed: "+why);inRun=false;RequestOrderlyExit(1);throw new System.InvalidOperationException(why);}
                bool oldEconomy=economy;economy=false;var g=CountySeasonChecks.Outside(1,740);
                g.X=g.CameraX=-120;g.Z=g.CameraZ=68;g.Refresh(true);g.Travel(0);g.Plant();
                var plan=BirchLitterAppearance.Layout(g.parcels);Require(plan.Count>160,"actual authored leaf plan");
                var center=plan[0];float nearest=float.PositiveInfinity;
                foreach(var q in plan){float d=g.Range(q.X,q.Z);if(d<nearest){nearest=d;center=q;}}
                bool approached=false;
                for(int n=0;n<16&&!approached;n++)
                {
                    float angle=n*Mathf.PI/8;g.X=g.CameraX=center.X+1.6f*Mathf.Cos(angle);g.Z=g.CameraZ=center.Z+1.6f*Mathf.Sin(angle);
                    g.Refresh(true);g.Travel(0);g.Plant();g.enemies.Clear();
                    approached=g.WoodlandName=="Alderbreak Forest"&&!g.RainCover&&!g.obstacles.Exists(o=>o.Overlaps(g.X,g.Z));
                }
                Require(approached,"actual clear Alderbreak forest location near real birch litter");
                Enter(g);zoom=4.7f;g.CameraX=center.X;g.CameraZ=center.Z;Present();g.noticeTime=g.eventTime=0;yield return null;
                Require(birchLitter&&!birchLitter.gameObject.activeSelf,"summer ground original");
                var screen=view.WorldToViewportPoint(new Vector3(center.X,.1f,center.Z));
                Require(screen.z>0&&screen.x>.16f&&screen.x<.84f&&screen.y>.16f&&screen.y<.84f,"actual leaf cluster in camera");

                int fall=1;while(CountySeasons.Date(fall).Season!=CountySeason.Autumn)fall++;
                g.day=fall;Present();yield return null;
                Require(g.CalendarDate.Season==CountySeason.Autumn&&birchLitter.gameObject.activeInHierarchy&&birchLitterFilter.sharedMesh.vertexCount==plan.Count*6,"actual autumn ground leaf mesh");
                yield return Capture("AlderbreakAutumnGroundLeaves",.14f);
                economy=true;Present();Require(birchLitterFilter.sharedMesh.vertexCount<plan.Count*3,"actual economy density");
                economy=false;g.day=CountySeasonChecks.FrostDay();g.minutes=390;Present();yield return null;
                Require(g.CalendarDate.Season==CountySeason.Winter&&birchLitterFilter.sharedMesh.vertexCount<plan.Count*2,"actual sparse residual winter ground leaf mesh");
                yield return Capture("AlderbreakWinterGroundLeaves",.14f);
                g.day=1;Present();Require(!birchLitter.gameObject.activeSelf,"original summer ground restored");
                economy=oldEconomy;Debug.Log("Birch litter smoke PASS: actual calendar, original source cutout leaf ground mesh, visual density and restored original summer");inRun=false;RequestOrderlyExit();yield break;
            }
            if(seasonalBirchSmoke)
            {
                void Require(bool ok,string why){if(ok)return;Debug.LogError("Seasonal birch smoke failed: "+why);inRun=false;RequestOrderlyExit(1);throw new System.InvalidOperationException(why);}
                bool oldEconomy=economy;economy=false;var g=CountySeasonChecks.Outside(1,740);
                g.X=g.CameraX=-120;g.Z=g.CameraZ=68;g.Refresh(true);g.Travel(0);g.Plant();g.enemies.Clear();
                Require(g.WoodlandName=="Alderbreak Forest","actual forest photography position");Enter(g);zoom=6.5f;Present();yield return null;
                Require(woodlandBirchSeasonal.Count>10,"actual authored forest birches present");
                // Exact original forest viewpoint; use existing persistent
                // calendar months, including actual dry frost day in winter.
                int DayInMonth(int month){for(int d=1;d<=365;d++)if(CountySeasons.Date(d).Month==month&&CountySeasons.Date(d).Day==15)return d;return 1;}
                foreach(var pair in new[]{(CountySeason.Summer,1,"BirchSummerFull"),(CountySeason.Autumn,DayInMonth(10),"BirchAutumnGolden"),(CountySeason.Winter,CountySeasonChecks.FrostDay(),"BirchWinterBare"),(CountySeason.Spring,DayInMonth(4),"BirchSpringGrowth"),(CountySeason.Summer,1,"BirchSummerRestored")})
                {
                    g.day=pair.Item2;g.minutes=pair.Item1==CountySeason.Winter?390:740;Present();yield return null;
                    Require(g.CalendarDate.Season==pair.Item1&&appliedBirchSeason==pair.Item1,"actual calendar season "+pair.Item1);
                    int visible=0;
                    foreach(var tree in woodlandBirchSeasonal)
                    {
                        var mesh=tree.filter.sharedMesh;Require(mesh==seasonalBirchMeshes[(int)pair.Item1,tree.variant]&&mesh.GetIndexCount(1)==(uint)(WoodlandSeasonalAppearance.LeafCount(pair.Item1)*12),"actual original branch/leaf mesh "+pair.Item1);
                        var renderer=tree.filter.GetComponent<MeshRenderer>();
                        if(renderer.gameObject.activeInHierarchy&&GeometryUtility.TestPlanesAABB(GeometryUtility.CalculateFrustumPlanes(view),renderer.bounds))visible++;
                    }
                    Require(visible>0,"actual visible birch canopy in captured camera");
                    yield return Capture(pair.Item3,.18f);
                }
                economy=oldEconomy;Debug.Log("Seasonal birch smoke PASS: actual original branch geometry, same calendar-driven source leaf subsets and restored summer");inRun=false;RequestOrderlyExit();yield break;
            }
            if(naturalForestSmoke)
            {
                void Require(bool ok,string why){if(ok)return;Debug.LogError("Natural forest smoke failed: "+why);inRun=false;RequestOrderlyExit(1);throw new System.InvalidOperationException(why);}
                bool oldEconomy=economy;economy=false;var g=CountySeasonChecks.Outside(1,325);
                g.X=g.CameraX=-120;g.Z=g.CameraZ=68;g.Refresh(true);g.Travel(0);g.Plant();g.enemies.Clear();
                Require(g.WoodlandName=="Alderbreak Forest","real Alderbreak forest viewpoint");Enter(g);zoom=6.5f;Present();yield return null;yield return null;
                Require(pineFull&&pineMedium&&pineEconomy&&pineFull.GetIndexCount(0)/3>=5000&&pineFull.GetIndexCount(0)/3<=WoodlandNaturalAppearance.PineFullCap,"actual original imported pine foliage");
                int high=0,total=0;foreach(var pair in woodlandPineLods){total++;if(pair.filter.sharedMesh==pineFull)high++;}
                Require(total==System.Linq.Enumerable.Count(Reedwater.Trees,t=>t.type==0)&&high>0&&high<=WoodlandNaturalAppearance.NearPineCap,"actual bounded nearby full pine geometry total="+total+" high="+high+" position="+g.X+","+g.Z);
                Require(System.Array.TrueForAll(birchCrownMeshes,m=>m&&m.subMeshCount==2&&m.vertexCount>1000),"actual layered birch branch/photographic leaves");
                var leafAtlas=Resources.Load<Texture2D>("Art/Maps/woodland_broadleaf_rgba");
                Require(leafAtlas&&UnityEngine.Experimental.Rendering.GraphicsFormatUtility.HasAlphaChannel(leafAtlas.graphicsFormat),"actual standalone explicit alpha leaf atlas");
                foreach(var m in birchCrownMeshes){var normals=m.normals;Require(System.Linq.Enumerable.Average(m.GetTriangles(1),i=>normals[i].y)>.25f,"actual upper leaf faces receive daylight");}
                yield return Capture("NaturalForestSummerDawn",.18f);
                g.day=CountySeasonChecks.FrostDay();g.minutes=390;Present();yield return null;bool old=prefs.vi;prefs.vi=true;yield return Capture("NaturalForestWinterLightFrostVI",.18f);prefs.vi=old;
                g.minutes=740;Present();yield return Capture("NaturalForestMidday",.18f);
                economy=true;Present();yield return null;
                foreach(var pair in woodlandPineLods)Require(pair.filter.sharedMesh==pineEconomy,"actual economy geometry cap");
                yield return Capture("NaturalForestEconomy",.18f);economy=oldEconomy;
                Debug.Log("Natural forest smoke PASS: actual original pine foliage LOD, source leaves/bark/trail, same weather/frost view and economy budget");inRun=false;RequestOrderlyExit();yield break;
            }
            if(winterFrostSmoke)
            {
                void Require(bool ok,string why){if(ok)return;Debug.LogError("Winter frost smoke failed: "+why);inRun=false;RequestOrderlyExit(1);throw new System.InvalidOperationException(why);}
                var g=CountySeasonChecks.Outside(1,325);g.X=g.CameraX=-120;g.Z=g.CameraZ=68;g.Refresh(true);g.Travel(0);g.Plant();g.enemies.Clear();
                Require(g.WoodlandName=="Alderbreak Forest","actual Alderbreak forest capture rather than industrial roadside");Enter(g);zoom=6.5f;
                var mats=System.Linq.Enumerable.SelectMany(terrainRoot.GetComponentsInChildren<Renderer>(true),r=>r.sharedMaterials);
                var grass=System.Linq.Enumerable.First(mats,m=>m&&m.name=="leafy_grass");
                var dry=grass.GetTexture("_BaseMap");var normal=grass.GetTexture("_BumpMap");var tint=grass.GetColor("_BaseColor");
                Mesh[] LandMeshes()=>System.Linq.Enumerable.ToArray(System.Linq.Enumerable.Select(System.Linq.Enumerable.Where(terrainRoot.GetComponentsInChildren<MeshRenderer>(true),r=>System.Array.Exists(r.sharedMaterials,m=>m==grass)),r=>r.GetComponent<MeshFilter>().sharedMesh));
                var meshes=LandMeshes();Require(meshes.Length==49,"actual 49 original shared Land tiles");
                Require(CountyFrostAppearance.Condition(g)==GroundFrost.None,"actual dry summer no frost");yield return Capture("SummerForestDawn",.12f);
                g.day=CountySeasonChecks.FrostDay();g.minutes=325;Present();yield return null;
                Require(grass.GetTexture("_BaseMap")==Resources.Load<Texture2D>("Art/Maps/leafy_grass_frost_heavy")&&grass.GetTexture("_BumpMap")==normal,"actual original ground with heavy frost map");
                yield return Capture("WinterForestHeavyFrost",.12f);
                g.minutes=390;Present();yield return null;Require(grass.GetTexture("_BaseMap")==Resources.Load<Texture2D>("Art/Maps/leafy_grass_frost_light"),"actual lighter dawn frost texture");
                bool old=prefs.vi;prefs.vi=true;yield return Capture("WinterForestLightFrostVI",.12f);prefs.vi=old;
                g.minutes=740;Present();yield return null;
                Require(grass.GetTexture("_BaseMap")==dry&&grass.GetTexture("_BumpMap")==normal&&grass.GetColor("_BaseColor")==tint,"actual midday restores original texture, normal and color");
                Require(System.Linq.Enumerable.SequenceEqual(meshes,LandMeshes()),"all 49 exact actual land meshes unchanged while unrelated streamed scenery may vary");
                yield return Capture("WinterForestMelted",.12f);
                CountySeasonChecks.FrostChecks();Debug.Log("Winter frost smoke PASS: actual shared grass seasonal textures, dry winter frost/melt timing, original geometry and bilingual outdoor label");inRun=false;RequestOrderlyExit();yield break;
            }
            if(sleepQualitySmoke)
            {
                void Require(bool ok,string why){if(ok)return;Debug.LogError("Sleep quality smoke failed: "+why);inRun=false;RequestOrderlyExit(1);throw new System.InvalidOperationException(why);}
                var g=SleepQualityChecks.Home(true);
                // Exact starter-bed overlap observed in actual V24 audit:
                // within AtBed and the real nearby drawer interaction range.
                g.X=g.CameraX=-1.37f;g.Z=g.CameraZ=1.59f;g.Plant();g.Refresh(true);g.Travel(0);
                Enter(g);Present();yield return null;var drawer=g.shelter.Find(Fixture.Drawer);
                Require(g.AtBed&&g.Prompt=="E   Sleep until dawn"&&choices.Contains(drawer),"legacy E sleep and actual nearby drawer coexist");
                choice=choices.IndexOf(drawer);context=false;yield return null;
                bool promptLanguage=prefs.vi;prefs.vi=false;yield return Capture("SleepPrimaryNearbyObjectEN",.12f);prefs.vi=true;yield return Capture("SleepPrimaryNearbyObjectVI",.12f);prefs.vi=promptLanguage;
                Require(focus==drawer&&!context,"nearby drawer remains selectable, no competing keyboard E");
                yield return KeyTap(Key.E);Present();
                Require(g.lastSleepQuality>=2&&g.fatigue>10&&g.rested&&!drawer.state.searched,"actual E still sleeps with original historical quality, not search");
                yield return KeyUntil(Key.H,()=>mode==ScreenMode.Record);skillsOpen=false;yield return Capture("ColdSleepRecordEN",.12f);bool old=prefs.vi;prefs.vi=true;yield return Capture("ColdSleepRecordVI",.12f);prefs.vi=old;
                string path=Path.Combine(output,"sleep-quality-smoke.json");try{Require(SaveSlots.Write(path,g),"actual disposable save");var copy=SaveSlots.Read(path);Require(copy!=null&&copy.lastSleepQuality==g.lastSleepQuality&&Mathf.Abs(copy.fatigue-g.fatigue)<.001f,"actual saved sleep history");}finally{if(File.Exists(path))File.Delete(path);}
                SleepQualityChecks.Run();Debug.Log("Sleep quality smoke PASS: actual real timed wet/cold sleep, original dawn and safe warm sleep, localized record and persistent status");inRun=false;RequestOrderlyExit();yield break;
            }
            if(napSmoke)
            {
                void Require(bool ok,string why){if(ok)return;Debug.LogError("Nap smoke failed: "+why);inRun=false;RequestOrderlyExit(1);throw new System.InvalidOperationException(why);}
                var g=NapChecks.Shelter();g.camp.claimed=true;Enter(g);Show(ScreenMode.Camp);section=0;
                yield return Capture("StarterNapOption",.12f);bool old=prefs.vi;prefs.vi=true;yield return Capture("StarterNapOptionVI",.12f);prefs.vi=old;
                Require(g.AtBed&&!g.Open&&g.boards==2,"actual reachable secured starter sleeping spot");
                float before=g.MealNow,prior=g.fatigue;response=g.TakeNap();
                Require(response=="One-hour nap complete"&&Mathf.Abs(g.MealNow-before-60)<.01f&&g.fatigue<prior-20&&!g.rested&&g.health==78,"actual finite nap without dawn shortcut or health reward");
                yield return Capture("StarterNapComplete",.12f);
                Show(ScreenMode.Play);var h=g.ByKey(19);var bed=h.Find(Fixture.Bed);h.Find(Fixture.Door).state.boarded=true;h.Find(Fixture.Window).state.boarded=true;
                Require(NapChecks.Stand(g,bed),"actual interior bed in ordinary house");Present();yield return null;Require(choices.Contains(bed),"actual reachable context bed");choice=choices.IndexOf(bed);context=true;prefs.vi=true;yield return Capture("ActualBedNapVI",.12f);prefs.vi=old;
                g.fatigue=65;g.Act(bed,Expedition.NapAction);Require(g.notice=="One-hour nap complete"&&g.fatigue<40,"actual finite-time furniture nap");
                var cotGame=NapChecks.FortCot(out var actualCot);cotGame.bag=new Pack();cotGame.bag.Add(Item.Cloth);
                Enter(cotGame);zoom=4.2f;Present();yield return null;
                var cotProp=chunks[Parcel.MilitaryAidStore].props.Find(p=>p.o==actualCot);
                Require(cotProp!=null&&cotProp.cotPadding==null,"actual original unpadded relief cot");
                yield return Capture("ReliefCotBeforePadding",.12f);
                cotGame.Act(actualCot,Expedition.PadReliefCotAction);Present();yield return null;
                Require(actualCot.state.padded&&cotGame.bag.Count(Item.Cloth)==0&&cotProp.cotPadding&&cotProp.cotPadding.parent==cotProp.model&&
                    cotProp.cotPadding.GetComponentsInChildren<Collider>(true).Length==0&&Expedition.NapBaseRelief(actualCot)==32,"actual visible pad attached, finite cost, no collision");
                yield return Capture("ReliefCotAfterPadding",.12f);
                var babyRest=NapChecks.Shelter();babyRest.difficulty=Expedition.BabyDifficulty;babyRest.MaintainBabyNeeds();babyRest.minutes=240;
                var passiveRestActor=new Infected(60002,-2.6f,2.4f);babyRest.enemies.Add(passiveRestActor);
                Enter(babyRest);Present();yield return null;int babyBoards=babyRest.boards;
                babyRest.Sleep();Present();yield return null;
                Require(babyRest.rested&&babyRest.boards==babyBoards&&babyRest.hunger==0&&babyRest.thirst==0&&
                    babyRest.enemies.Contains(passiveRestActor)&&Mathf.Abs(passiveRestActor.x+2.6f)<.001f&&Mathf.Abs(passiveRestActor.z-2.4f)<.001f,
                    "actual Baby dawn remains safe with stationary infected and no imaginary barricade damage");
                prefs.vi=true;yield return Capture("BabyActualIntactBarricadeDawnVI",.12f);prefs.vi=old;
                NapChecks.Run();Debug.Log("Nap smoke PASS: actual starter UI, original normal dawn behavior preserved, actual ordinary secured bed, Baby stationary rest, bilingual and finite fatigue/metabolism");inRun=false;RequestOrderlyExit();yield break;
            }
            if(eliBackupShiftSmoke)
            {
                void Require(bool ok,string why){if(ok)return;Debug.LogError("Eli backup shift smoke failed: "+why);inRun=false;RequestOrderlyExit(1);throw new System.InvalidOperationException(why);}
                Show(ScreenMode.New);scareMode=false;selectedPopulation=AmbientPopulation.Standard;selectedStartChallenge=StartChallenge.Standard;
                selectedOrigin=SurvivorOrigin.RailTechnician;nameField=SurvivorBackground.Name(selectedOrigin);Begin();var g=game;
                g.enemies.Clear();g.silence=999;
                Require(g.Origin==SurvivorOrigin.RailTechnician&&g.callsign=="Eli Mercer","real selected origin and correct callsign");
                void At(float x,float z,int level=0){g.X=g.CameraX=x;g.Z=g.CameraZ=z;g.level=level;g.climb=0;g.Refresh(true);g.Travel(0);g.Plant();g.enemies.Clear();}
                void Use(Fitting o,string action){At(o.X,o.Z-.65f,o.house.Level);g.Act(o,action);g.Progress();}
                var yard=g.ByKey(RailYard.Id);var freight=yard.items.Find(o=>o.id==RailYard.Cache);var panel=yard.Find(Fixture.Panel);var gen=yard.Find(Fixture.Generator);
                Use(yard.Find(Fixture.Note),"Inspect");Require(g.PersonalStoryStage==1&&!g.EliShiftDiscovered,"real manifest first chapter only");
                Use(panel,"Switch on");Use(g.RailSignal,"Test freight signal");Require(g.PersonalStoryStage==2&&g.SignalLive&&g.bag.Count(Item.Parts)==1,"actual finite scrap signal repair");
                Use(freight,"Release");Use(freight,"Search");for(int i=0;i<100&&!freight.state.searched;i++){g.Step(0,0,false,false,false,.05f);g.Progress();}
                Require(freight.state.searched,"actual timed sealed freight reserve search");Use(freight,"Take");
                Require(g.PersonalStoryStage==3&&g.bag.Count(Item.Fuel)==1&&freight.state.stock==1&&!g.FilePersonalStory(),"actual finite freight recovery and remote report refused");
                At(0,0);int firstPoints=g.MissionSkillPoints;Require(g.FilePersonalStory()&&g.PersonalStoryCompleted&&g.MissionSkillPoints==firstPoints+3&&!g.EliShiftDiscovered,"actual first report paid exactly once");
                int points=g.MissionSkillPoints,xp=g.SkillXP(PlayerSkill.Workshop);
                Use(yard.Find(Fixture.Note),"Inspect");Require(g.EliShiftActive&&g.eliShiftStatus==Expedition.EliShiftOpen,"actual second chapter triggered by reinspection");
                Show(ScreenMode.Journal);yield return null;Require(personalPage&&maraSecondPage,"new Eli second chapter automatically selected on Show Journal");
                bool old=prefs.vi;prefs.vi=false;yield return Capture("EliSecondChapterEN",.12f);
                prefs.vi=true;Require(Tr("The backup shift")!="The backup shift"&&Tr(Expedition.EliTrialAction)!=Expedition.EliTrialAction,"real Vietnamese labels");yield return Capture("EliSecondChapterVI",.12f);prefs.vi=old;
                Require(g.TrackEliShift()&&g.Destination(out float dx,out float dz)&&dx==gen.X&&dz==gen.Z,"actual tracked target generator");
                Require(System.Linq.Enumerable.Any(ObjectiveInbox.Build(g),row=>row.Kind==ObjectiveInboxKind.EliShift&&row.Tracked),"actual objective inbox entry");
                Show(ScreenMode.Map);CenterMap(yard.x,yard.z);yield return Capture("EliSecondChapterMap",.12f);Show(ScreenMode.Play);
                Use(gen,"Repair");Require(!gen.state.broken&&g.bag.Count(Item.Parts)==0,"real generator repair consumes remaining original scrap");int cycles=gen.state.fuel;
                Use(gen,"Refuel");Require(g.bag.Count(Item.Fuel)==0&&gen.state.fuel==cycles+3&&g.eliShiftFuelAt>0,"paid actual fuel from original finite reserve");
                Use(g.RailSignal,Expedition.EliTrialAction);Require(g.notice=="Turn off the rail workshop breaker"&&g.eliShiftStatus==Expedition.EliShiftOpen,"reject mains-powered trial");
                Use(panel,"Switch off");Use(g.RailSignal,Expedition.EliTrialAction);Require(g.notice=="Start the fueled backup generator"&&!g.SignalLive,"reject stopped generator");
                Use(gen,"Switch on");Require(g.SignalLive&&!panel.state.on&&gen.state.on,"actual backup generator exclusively powers original signal");
                float before=g.MealNow;Use(g.RailSignal,Expedition.EliTrialAction);
                Require(Mathf.Abs(g.MealNow-before-15)<.01f&&g.eliShiftStatus==Expedition.EliShiftTested&&g.EliCanFileBackup&&!g.EliCanFileMains&&g.MissionSkillPoints==points&&g.SkillXP(PlayerSkill.Workshop)==xp,"actual complete 15-minute backup trial with no extra reward");
                Present();yield return Capture("EliActualBackupSignal",.12f);Show(ScreenMode.Journal);yield return null;
                Require(personalPage&&maraSecondPage&&g.EliShiftLabel=="RETURN","tested second chapter remains selected");
                prefs.vi=false;yield return Capture("EliBackupTrialReadyEN",.12f);prefs.vi=true;yield return Capture("EliBackupTrialReadyVI",.12f);prefs.vi=old;
                string path=Path.Combine(output,"eli-backup-shift-smoke-save.json");
                try
                {
                    Require(SaveSlots.Write(path,g),"actual tested disposable save");var copy=SaveSlots.Read(path);
                    Require(copy!=null&&copy.callsign=="Eli Mercer"&&copy.eliShiftStatus==Expedition.EliShiftTested&&copy.tracking==Expedition.EliShiftTracking&&copy.SignalLive&&copy.EliCanFileBackup,"actual tested state, correct name, tracker and real switch state reload");
                    Enter(copy);g=game;Show(ScreenMode.Journal);yield return null;Require(personalPage&&maraSecondPage,"restored tracked chapter auto-selected");
                    Require(g.FileEliShift(true)=="Backup shift recorded"&&g.SignalLive&&g.tracking==0&&!g.EliShiftActive,"actual filed backup branch");
                    yield return Capture("EliWorkingBackupHistoricalReport",.12f);
                    copy=SaveSlots.Read(path);Require(copy!=null&&copy.eliShiftStatus==Expedition.EliShiftTested,"reload disposable tested state for alternate physical choice");
                    Enter(copy);g=game;yard=g.ByKey(RailYard.Id);panel=yard.Find(Fixture.Panel);gen=yard.Find(Fixture.Generator);
                    Use(panel,"Switch on");Use(gen,"Switch off");At(g.RailSignal.X,g.RailSignal.Z-.65f);
                    Require(g.EliCanFileMains&&!g.EliCanFileBackup&&g.SignalLive&&!gen.state.on,"actual grid conservation switch state");
                    Show(ScreenMode.Journal);yield return null;Require(personalPage&&maraSecondPage,"alternate real report page selected");
                    Require(g.FileEliShift(false)=="Grid shift recorded"&&g.SkillXP(PlayerSkill.Workshop)==xp&&g.MissionSkillPoints==points&&g.tracking==0,"actual alternate historical report, no duplicate reward");
                    prefs.vi=false;yield return Capture("EliGridConservationHistoricalReportEN",.12f);prefs.vi=true;yield return Capture("EliGridConservationHistoricalReportVI",.12f);prefs.vi=old;
                    Require(SaveSlots.Write(path,g),"actual completed disposable save");copy=SaveSlots.Read(path);
                    Require(copy!=null&&copy.callsign=="Eli Mercer"&&copy.PersonalStoryCompleted&&copy.eliShiftStatus==Expedition.EliShiftMains&&!copy.EliShiftActive&&copy.FileEliShift(false)=="Backup shift report already filed","actual historical report and no repeat persist");
                }
                finally{prefs.vi=old;if(File.Exists(path))File.Delete(path);}
                Debug.Log("Eli backup shift smoke PASS: actual original story and correct callsign, automatic second Journal, real paid generator 15-minute trial, both switch-state reports, EN/VI, disposable saves");inRun=false;RequestOrderlyExit();yield break;
            }
            if(residentFrostGripSmoke)
            {
                void Require(bool ok,string why){if(ok)return;Debug.LogError("Resident frost grip smoke failed: "+why);inRun=false;RequestOrderlyExit(1);throw new System.InvalidOperationException(why);}
                var cold=FrostGripChecks.ResidentRoad(true,out var p);var warm=FrostGripChecks.ResidentRoad(false,out var q);
                Enter(cold);zoom=4.25f;float x=p.x,z=p.z;
                // Compare equal explicit simulation time without yielding to Update,
                // which would advance only the displayed cold expedition.
                for(int i=0;i<8;i++){cold.Step(0,0,false,false,false,.05f);warm.Step(0,0,false,false,false,.05f);}
                float coldDistance=p.Gap(x,z),warmDistance=q.Gap(x,z);
                Require(coldDistance>0&&coldDistance<warmDistance&&Mathf.Abs(coldDistance/warmDistance-.91f)<.04f,"actual resident deliberately slower on frost "+coldDistance+"/"+warmDistance);
                Present();
                yield return Capture("CompanionFrostWalk",.12f);
                FrostGripChecks.ResidentGrip();
                Debug.Log("Resident frost grip smoke PASS: real same-route companion cautious motion, frost only, no path or role change");inRun=false;RequestOrderlyExit();yield break;
            }
            if(infectedFrostGripSmoke)
            {
                void Require(bool ok,string why){if(ok)return;Debug.LogError("Infected frost grip smoke failed: "+why);inRun=false;RequestOrderlyExit(1);throw new System.InvalidOperationException(why);}
                var g=FrostGripChecks.InfectedRoad(true,true,out var actor);Enter(g);zoom=5.2f;Present();
                Require(g.InfectedFrostGrip(actor)==.85f&&CountyFrostAppearance.Condition(g)==GroundFrost.Heavy,"actual runner on heavy frosted grass");
                yield return Capture("FrostRunnerActualApproach",.12f);
                FrostGripChecks.InfectedGrip();Debug.Log("Infected frost grip smoke PASS: actual ordinary and runner locomotion comparison on heavy frost, other surfaces unchanged");inRun=false;RequestOrderlyExit();yield break;
            }
            if(seasonalPondSmoke)
            {
                void Require(bool ok,string why){if(ok)return;Debug.LogError("Seasonal pond smoke failed: "+why);inRun=false;RequestOrderlyExit(1);throw new System.InvalidOperationException(why);}
                var g=ShorelineStationChecks.Built();g.day=137;g.minutes=740;g.pondLevel=50;ShorelineStationChecks.Set(g);
                ShorelineStationChecks.At(g,ForestGoods.FishX,ForestGoods.FishZ);Enter(g);zoom=4.7f;
                Require(g.FishRemaining==1&&g.ForestPrompt.Contains("cold water"),"actual winter fishing prompt and quota");
                bool old=prefs.vi;prefs.vi=true;yield return Capture("WinterFishingColdWaterVI",.12f);prefs.vi=old;
                ShorelineStationChecks.Use(g);Require(g.FishRemaining==0&&g.bag.Count(Item.Fish)==1,"actual timed winter catch consumes only stock");
                yield return Capture("WinterFishingScarce",.12f);g.Advance(Mathf.Max(.02f,g.shorelineStationDue-g.MealNow+.03f));
                Require(g.shorelineStationState==ShorelineStation.Empty,"actual winter station cannot duplicate manual catch");
                ShorelineStationChecks.Seasonal();Debug.Log("Seasonal pond smoke PASS: real cold-water cast, single finite shared catch and historical due season");inRun=false;RequestOrderlyExit();yield break;
            }
            if(mechanicsPracticeSmoke)
            {
                void Require(bool ok,string why){if(ok)return;Debug.LogError("Mechanics practice smoke failed: "+why);inRun=false;RequestOrderlyExit(1);throw new System.InvalidOperationException(why);}
                var g=MechanicsPracticeChecks.Trained(out var car);Enter(g);InspectCar(car);yield return Capture("ActualMechanicsRepairedCar",.12f);
                Require(g.SkillXP(PlayerSkill.Mechanics)==2,"actual paid tire and engine practice");Show(ScreenMode.Play);
                yield return KeyUntil(Key.H,()=>mode==ScreenMode.Record);skillsOpen=true;yield return null;practiceGuideOpen=true;practiceGuideSkill=PlayerSkill.Mechanics;yield return null;Require(practiceGuideOpen&&practiceGuideSkill==PlayerSkill.Mechanics,"actual selected mechanics practice guide rendered");yield return Capture("MechanicsPracticeEN",.12f);
                bool old=prefs.vi;prefs.vi=true;yield return Capture("MechanicsPracticeVI",.12f);prefs.vi=old;
                string path=Path.Combine(output,"mechanics-practice-smoke.json");try{Require(SaveSlots.Write(path,g),"actual disposable save");var copy=SaveSlots.Read(path);Require(copy!=null&&copy.SkillXP(PlayerSkill.Mechanics)==2&&copy.fleet[0].parts[(int)CarPart.Tires]==60,"actual separate saved practice and vehicle condition");}finally{if(File.Exists(path))File.Delete(path);}
                MechanicsPracticeChecks.Run();Debug.Log("Mechanics practice smoke PASS: actual paid service, original condition/cost, bilingual guide, bounded skill time and saved XP");inRun=false;RequestOrderlyExit();yield break;
            }
            if(gardeningPracticeSmoke)
            {
                void Require(bool ok,string why){if(ok)return;Debug.LogError("Gardening practice smoke failed: "+why);inRun=false;RequestOrderlyExit(1);throw new System.InvalidOperationException(why);}
                var g=GardeningPracticeChecks.Trained();Enter(g);zoom=4.8f;Present();yield return Capture("GardeningActualHarvest",.12f);
                Require(g.SkillXP(PlayerSkill.Gardening)==2,"actual planting and harvested crop practice");
                yield return KeyUntil(Key.H,()=>mode==ScreenMode.Record);skillsOpen=true;yield return null;practiceGuideOpen=true;practiceGuideSkill=PlayerSkill.Gardening;yield return null;Require(practiceGuideOpen&&practiceGuideSkill==PlayerSkill.Gardening,"actual selected gardening practice guide rendered");yield return Capture("GardeningPracticeEN",.12f);
                bool old=prefs.vi;prefs.vi=true;yield return Capture("GardeningPracticeVI",.12f);prefs.vi=old;
                string path=Path.Combine(output,"gardening-practice-smoke.json");try{Require(SaveSlots.Write(path,g),"actual disposable save");var copy=SaveSlots.Read(path);Require(copy!=null&&copy.SkillXP(PlayerSkill.Gardening)==2&&copy.SkillDaily(PlayerSkill.Gardening)==g.SkillDaily(PlayerSkill.Gardening),"actual independent saved practice");}finally{if(File.Exists(path))File.Delete(path);}
                var compostPlot=g.camp.At(0);Require(compostPlot!=null&&compostPlot.crop<0&&compostPlot.soil<100,"actual harvested empty bed");
                g.locker.AddApple(g.MealNow-1);g.bag.AddApple(g.MealNow-10);g.bag.AddApple(g.MealNow+1000);
                Show(ScreenMode.Camp);section=2;bay=0;yield return Capture("ActualAppleCompostOptionsEN",.12f);prefs.vi=true;yield return Capture("ActualAppleCompostOptionsVI",.12f);prefs.vi=old;
                float prior=compostPlot.soil,time=g.MealNow;int xp=g.SkillXP(PlayerSkill.Gardening);
                Require(g.Tend(compostPlot,0,Expedition.CompostAppleAction)=="Old apples composted • soil restored"&&compostPlot.soil==Mathf.Min(100,prior+18)&&g.locker.Count(Item.Apple)==0&&g.bag.FreshAppleCount(g.MealNow)==1&&g.bag.Count(Item.Apple)==1&&g.MealNow==time+10&&g.SkillXP(PlayerSkill.Gardening)==xp,"actual local two stale apple items, fresh kept, soil and time only");
                yield return Capture("ActualAppleCompostResult",.12f);
                GardeningPracticeChecks.Run();Debug.Log("Gardening practice smoke PASS: real finite crop, soil conservation and paid seed, actual bilingual practice guide, independent saved XP");inRun=false;RequestOrderlyExit();yield break;
            }
            if(fatiguePoseSmoke)
            {
                void Require(bool ok,string why){if(ok)return;Debug.LogError("Fatigue pose smoke failed: "+why);inRun=false;RequestOrderlyExit(1);throw new System.InvalidOperationException(why);}
                var g=FatiguePoseChecks.ActualTired();g.enemies.Clear();Enter(g);zoom=2.3f;g.noticeTime=g.eventTime=0;
                for(int i=0;i<20;i++){Present();yield return null;}
                Require(survivor.PlayerExhaustionWeight>.2f&&g.fatigue>=80,"actual elapsed long-day fatigue and idle pose");
                yield return Capture("ActualTiredPlayerIdle",.12f);
                for(int i=0;i<8;i++){g.Step(1,1,false,false,false,.05f);Present();yield return null;}
                Require(survivor.PlayerExhaustionWeight==0,"actual walking immediately suppresses idle pose");
                yield return Capture("ActualTiredPlayerWalking",.12f);
                FatiguePoseChecks.Run();Debug.Log("Fatigue pose smoke PASS: actual elapsed fatigue, idle fitted posture and ordinary moving priority");inRun=false;RequestOrderlyExit();yield break;
            }
            if(fitnessPracticeSmoke)
            {
                void Require(bool ok,string why){if(ok)return;Debug.LogError("Fitness practice smoke failed: "+why);inRun=false;RequestOrderlyExit(1);throw new System.InvalidOperationException(why);}
                var g=FitnessPracticeChecks.Trained();Enter(g);zoom=4.8f;
                Require(g.SkillXP(PlayerSkill.Fitness)==1&&g.SkillDaily(PlayerSkill.Fitness)==1,"actual sixty-meter sprint training before record");
                yield return KeyUntil(Key.H,()=>mode==ScreenMode.Record);skillsOpen=true;yield return null;practiceGuideOpen=true;practiceGuideSkill=PlayerSkill.Fitness;yield return null;
                Require(practiceGuideOpen&&practiceGuideSkill==PlayerSkill.Fitness,"actual selected new fitness guide rendered");
                yield return Capture("FitnessPracticeEN",.12f);bool old=prefs.vi;prefs.vi=true;yield return Capture("FitnessPracticeVI",.12f);prefs.vi=old;
                string path=Path.Combine(output,"fitness-practice-smoke-save.json");
                try{Require(SaveSlots.Write(path,g),"actual disposable save");var copy=SaveSlots.Read(path);Require(copy!=null&&copy.fitnessExperience==g.fitnessExperience&&Mathf.Abs(copy.FitnessPracticeDistance-g.FitnessPracticeDistance)<.001f,"actual saved fitness progress");}
                finally{if(File.Exists(path))File.Delete(path);}
                FitnessPracticeChecks.Run();Debug.Log("Fitness practice smoke PASS: actual sprint distance, bilingual record, no phantom training, daily cap and saved progress");inRun=false;RequestOrderlyExit();yield break;
            }
            if(gutterRunoffSmoke)
            {
                void Require(bool ok,string why){if(ok)return;Debug.LogError("Gutter runoff smoke failed: "+why);inRun=false;RequestOrderlyExit(1);throw new System.InvalidOperationException(why);}
                var g=new Expedition{scares=false,silence=999,minutes=450};bool old=economy;economy=false;
                void Stand(float x,float z){g.X=g.CameraX=x;g.Z=g.CameraZ=z;g.Plant();g.Refresh(true);g.Travel(0);g.enemies.Clear();}
                var hazel=g.ByKey(130);var bell=g.ByKey(131);
                void Frame(Parcel h){Stand(h.x+h.w+1.8f,h.z-h.d-2.9f);g.CameraX=h.x;g.CameraZ=h.z-h.d*.72f;zoom=6.1f;Present();g.noticeTime=0;}
                GutterFlowSlot Current(Parcel h)
                {
                    Require(chunks.TryGetValue(h.id,out var c)&&c.roofDrain!=null,"actual streamed original gutter "+h.id);
                    var slot=System.Array.Find(gutterFlow,q=>q?.source==c.roofDrain);
                    Require(slot!=null&&slot.outlet.gameObject.activeInHierarchy&&slot.outlet.position==c.roofDrain.outlet,"actual original outlet discharge "+h.id);return slot;
                }
                Frame(hazel);Enter(g);Frame(hazel);yield return null;Frame(hazel);
                var aged=Current(hazel);Require(g.Raining&&aged.source.layout.MissingShoe&&aged.gap.gameObject.activeSelf&&aged.gap.position==aged.source.gap,"real missing shoe and incomplete eave edge overflow");
                yield return Capture("HazelDamagedGutterRunoff",.18f);
                Frame(bell);yield return null;Frame(bell);var good=Current(bell);Require(!good.source.layout.MissingShoe&&!good.gap.gameObject.activeSelf,"intact shoe only, no fake leak");
                yield return Capture("BellIntactGutterRunoff",.18f);
                g.minutes=740;Frame(bell);Require(!g.Raining&&System.Array.TrueForAll(gutterFlow,q=>q.source==null),"immediate dry stop");yield return Capture("BellGutterDryStop",.10f);
                g.minutes=450;Frame(hazel);var pool=gutterFlowRoot;Require(Current(hazel)!=null,"rain reused same pool");
                Stand(hazel.x,hazel.z);Present();yield return null;
                Require(!chunks[hazel.id].roof.gameObject.activeSelf&&!System.Array.Exists(gutterFlow,q=>q.source==chunks[hazel.id].roofDrain),"actual cutaway immediately stops");
                Stand(0,0);Present();Require(!chunks.ContainsKey(hazel.id)&&gutterFlowRoot==pool,"actual stream-out retires owner but reuses pool");
                economy=old;Debug.Log("Gutter runoff smoke PASS: real eave gap and intact outlet, actual rain, dry/cutaway/stream-out cleanup");inRun=false;RequestOrderlyExit();yield break;
            }
            if(residentialDrainageSmoke)
            {
                void Require(bool ok,string why){if(ok)return;Debug.LogError("Residential drainage smoke failed: "+why);inRun=false;RequestOrderlyExit(1);throw new System.InvalidOperationException(why);}
                var g=new Expedition{scares=false,silence=999,minutes=740};g.enemies.Clear();g.camp.nextRaid=99;
                bool oldEconomy=economy,oldQuiet=prefs.quietCamera;economy=false;prefs.quietCamera=false;
                void At(float x,float z){g.X=g.CameraX=x;g.Z=g.CameraZ=z;g.Plant();g.Refresh(true);g.Travel(0);g.enemies.Clear();}
                void Exterior(Parcel h)=>At(h.x+h.w+2,h.z-h.d-3);
                void Frame(Parcel h)
                {
                    // Keep the actual exterior position and normal cutaway;
                    // move only the screenshot camera toward the real roof.
                    g.CameraX=h.x+1.45f;g.CameraZ=h.z-h.d*.35f;zoom=7.1f;Present();g.noticeTime=0;
                }
                ResidentialDrainRig Inspect(Parcel h)
                {
                    Require(chunks.TryGetValue(h.id,out var c)&&c.roofDrain!=null,"actual streamed drainage "+h.id);
                    var rig=c.roofDrain;var roof=c.roof;
                    Require(ResidentialDrainAppearance.Clear(h,rig.layout.Wall,rig.layout.X),"actual clear solid facade "+h.id);
                    Require(rig.root.parent==roof&&roof.gameObject.activeSelf&&rig.root.gameObject.activeInHierarchy,"original visible roof parent "+h.id);
                    var rr=rig.root.GetComponent<MeshRenderer>();var mf=rig.root.GetComponent<MeshFilter>();
                    Require(rr&&mf&&mf.sharedMesh==rig.mesh&&rig.mesh.vertexCount<=312&&rig.mesh.vertexCount>120&&rig.mesh.subMeshCount==2&&rig.root.GetComponentsInChildren<Collider>(true).Length==0,"bounded physical mesh, no collision "+h.id);
                    var real=System.Linq.Enumerable.ToArray(System.Linq.Enumerable.Where(roof.GetComponentsInChildren<MeshRenderer>(true),r=>r!=rr));
                    Require(real.Length>0,"real original roof geometry "+h.id);
                    var bounds=real[0].bounds;for(int i=1;i<real.Length;i++)bounds.Encapsulate(real[i].bounds);
                    Require(DrainWallSurfaceBounds(c,rig.layout.Wall,out var wall),"actual front wall surface excluding independent facade patches");
                    var d=rr.bounds;
                    Require(d.min.x>=bounds.min.x-.01f&&d.max.x<=bounds.max.x+.01f&&d.min.z>=bounds.min.z-.25f&&d.max.z<=wall.min.z+.04f&&d.max.y<=bounds.min.y+.14f&&d.min.y>=h.Elevation+.17f,"actual eave and wall placement geometry "+h.id+" detail min="+d.min.ToString("F3")+" max="+d.max.ToString("F3")+" roof min="+bounds.min.ToString("F3")+" max="+bounds.max.ToString("F3")+" wall min="+wall.min.ToString("F3"));
                    Require(rr.sharedMaterials[0]==art.ResidentialRoofFinish(ResidentialRoofAppearance.Key(h),true)&&rr.sharedMaterials[0].GetTexture("_BaseMap")&&rr.sharedMaterials[0].GetTexture("_BumpMap"),"actual shared textured roof metal "+h.id);
                    var screen=view.WorldToViewportPoint(d.center);Require(screen.z>0&&screen.x>.035f&&screen.x<.965f&&screen.y>.035f&&screen.y<.965f,"actual gutter inside screenshot framing "+h.id);
                    return rig;
                }
                var hazel=g.ByKey(130);var bell=g.ByKey(131);
                Exterior(hazel);Enter(g);Frame(hazel);yield return null;Frame(hazel);
                var aged=Inspect(hazel);var oldRoot=aged.root;var oldMesh=aged.mesh;int full=oldMesh.vertexCount;
                Require(aged.layout.Coverage<1&&aged.layout.MissingShoe,"Hazel actual partial gutter and missing lower shoe");
                var metal=aged.root.GetComponent<MeshRenderer>().sharedMaterials[0];Color dry=metal.GetColor("_BaseColor");
                Require(!g.Raining&&StreetWeatherAppearance.Condition(g)==StreetSurfaceCondition.Dry,"actual dry Hazel weather");
                yield return Capture("HazelWeatheredDrainageDry",.06f);
                g.minutes=450;Frame(hazel);yield return null;Frame(hazel);
                Require(g.Raining&&metal.GetColor("_BaseColor").r<dry.r,"existing rain darkens actual gutter metal");
                yield return Capture("HazelWeatheredDrainageRain",.06f);
                g.minutes=650;Frame(hazel);yield return null;Frame(hazel);
                Require(metal.GetColor("_BaseColor")==dry,"actual dry weather restores same material");
                At(hazel.x,hazel.z);Present();yield return null;
                Require(chunks[hazel.id].roofDrain!=null&&!chunks[hazel.id].roof.gameObject.activeSelf&&!chunks[hazel.id].roofDrain.root.gameObject.activeInHierarchy,"real interior cutaway hides roof and pipe");
                yield return Capture("HazelDrainageCutaway",.08f);
                At(0,0);Present();yield return null;yield return null;
                Require(!chunks.ContainsKey(hazel.id)&&!oldRoot&&!oldMesh,"actual stream cleanup destroys detached drainage mesh");
                Exterior(bell);Frame(bell);yield return null;Frame(bell);
                var intact=Inspect(bell);Require(intact.layout.Coverage==1&&!intact.layout.MissingShoe,"Bell actual complete original gutter and downpipe");
                yield return Capture("BellIntactDrainageDry",.06f);
                At(0,0);Present();yield return null;
                economy=true;Exterior(hazel);Frame(hazel);yield return null;Frame(hazel);
                var reduced=Inspect(hazel);Require(reduced.mesh.vertexCount<full&&reduced.mesh.vertexCount<=240,"actual economy drainage has fewer vertices");
                yield return Capture("HazelDrainageEconomy",.06f);
                economy=oldEconomy;prefs.quietCamera=oldQuiet;
                Debug.Log("Residential drainage smoke PASS: actual Hazel partial and Bell intact textured eaves, real geometry/clear facade, rain/dry, original cutaway, destroyed streamed mesh, economy and actual captures");
                inRun=false;RequestOrderlyExit();yield break;
            }
            if(bathWaterSmoke)
            {
                BathWaterChecks.LimitedTapChecks();
                void Require(bool ok,string why){if(ok)return;Debug.LogError("Bath water smoke failed: "+why);inRun=false;RequestOrderlyExit(1);throw new System.InvalidOperationException(why);}
                var g=BathWaterChecks.OakBath(out var bath);bool old=prefs.vi;
                prefs.vi=false;Enter(g);zoom=4.3f;
                // Search actual unobstructed floor positions and require the
                // streamed game's real visible interaction list, not a free
                // remote Act call or a synthetic fixture.
                bool Approach(Fitting f)
                {
                    for(float radius=.75f;radius<1.9f;radius+=.15f)for(int k=0;k<32;k++)
                    {
                        float a=k*Mathf.PI/16,x=f.X+radius*Mathf.Cos(a),z=f.Z+radius*Mathf.Sin(a);
                        if(!f.house.Contains(x,z))continue;
                        g.X=g.CameraX=x;g.Z=g.CameraZ=z;g.level=f.house.Level;g.Plant();g.Refresh(true);g.Travel(0);
                        if(g.obstacles.Exists(b=>b.Overlaps(x,z))||!g.Revealed(f.house,f.X,f.Z))continue;
                        Present();if(choices.Contains(f))return true;
                    }
                    return false;
                }
                IEnumerator SelectFixture(Fitting f)
                {
                    Require(choices.Contains(f),"actual revealed nearby choice "+f.id);
                    for(int attempt=0;attempt<choices.Count*3+3&&(!context||focus!=f);attempt++)
                        yield return KeyTap(Key.Q);
                    Require(context&&focus==f,"real Q cycles to actual contextual target "+f.id);
                }
                Prop BathProp()
                {
                    foreach(var c in chunks.Values)foreach(var p in c.props)if(p.o==bath)return p;
                    return null;
                }
                bool HasAction(Fitting f,string action)
                {foreach(string name in f.Actions(g))if(name==action)return true;return false;}
                Require(Approach(bath),"actual indoor bath approach");yield return null;
                Require(HasAction(bath,"Recover bathwater")&&g.BathWaterInspect(bath)=="Raw bathwater left • 3 L","actual three-litre available fixture");
                yield return SelectFixture(bath);
                var prop=BathProp();Require(prop!=null&&prop.bathWater&&prop.bathWater.gameObject.activeInHierarchy&&!prop.bathWater.GetComponent<Collider>(),"actual rendered shallow residue without collision");
                Require(prop.model.name.StartsWith("ResidenceBathtub.")&&prop.bathWater.localPosition.y>.14f&&prop.bathWater.localPosition.y<.20f&&
                    prop.model.GetComponentsInChildren<Collider>(true).Length==0,"actual hollow residential bowl with real shallow interior residue");
                var residueMesh=prop.bathWater.GetComponent<MeshFilter>().sharedMesh;
                Require(residueMesh.name=="Contained bath residue disc"&&residueMesh.bounds.size.x<=1.001f&&residueMesh.bounds.size.z<=1.001f,
                    "explicit actual planar residue bound, no unknown primitive extent");
                foreach(var v in residueMesh.vertices)
                {
                    var local=prop.model.InverseTransformPoint(prop.bathWater.TransformPoint(v));
                    // Entire actual surface lies inside the source bowl floor's
                    // .605m/.205m inner half-radii, not through ceramic or on the ground.
                    Require(local.y>.14f&&local.y<.20f&&Mathf.Pow(Mathf.Abs(local.x)/.605f,2)+Mathf.Pow(Mathf.Abs(local.z)/.205f,2)<1.001f,
                        "actual rendered bathwater vertex contained inside imported bowl footprint: "+local);
                }
                float width=prop.bathWater.localScale.x,waterHeight=prop.bathWater.localPosition.y;
                yield return Capture("BathwaterAvailableEN",.12f);
                int bottles=g.bag.Count(Item.Water);float time=g.MealNow;
                yield return KeyUntil(Key.E,()=>g.camp.jug==2);
                Require(g.camp.jug==2&&BathWater.Remaining(bath)==1&&g.bag.Count(Item.Water)==bottles&&
                    g.MealNow-time>=3.99f,"actual E recovers two untreated litres and advances four game minutes");
                Present();yield return null;prop=BathProp();
                Require(prop!=null&&prop.bathWater&&prop.bathWater.gameObject.activeInHierarchy&&prop.bathWater.localScale.x<width&&prop.bathWater.localPosition.y<waterHeight,"actual residue shrinks and lowers with paid water");
                yield return SelectFixture(bath);prefs.vi=true;
                Require(Tr("Recover bathwater")!="Recover bathwater"&&Tr(g.BathWaterInspect(bath))!=g.BathWaterInspect(bath),"actual Vietnamese action and remaining amount");
                Require(Tr(g.notice)=="Đã lấy 2 L nước bồn tắm • chưa xử lý","actual fully localized recovery receipt");
                yield return Capture("BathwaterPartialVI",.12f);
                time=g.MealNow;yield return KeyUntil(Key.E,()=>g.camp.jug==3);
                Require(g.camp.jug==3&&BathWater.Remaining(bath)==0&&!HasAction(bath,"Recover bathwater")&&g.MealNow-time>=3.99f&&g.bag.Count(Item.Water)==bottles,"last finite litre through actual E");
                Present();yield return null;prop=BathProp();
                Require(prop!=null&&(!prop.bathWater||!prop.bathWater.gameObject.activeSelf),"actual dry fixture no residual water surface");
                yield return SelectFixture(bath);yield return KeyUntil(Key.E,()=>g.notice=="Bath is dry");
                Require(g.camp.jug==3&&g.notice=="Bath is dry","actual dry fixture only inspects, cannot duplicate");
                yield return Capture("BathwaterDepletedVI",.12f);
                context=false;var panel=bath.house.Find(Fixture.Panel);var oven=bath.house.Find(Fixture.Oven);
                Require(Approach(panel),"actual breaker approach");yield return null;
                if(!panel.state.on){yield return SelectFixture(panel);Require(HasAction(panel,"Switch on"),"actual breaker action");yield return KeyUntil(Key.E,()=>panel.state.on);}
                Require(panel.state.on&&Approach(oven),"actual powered oven approach");yield return null;
                if(oven.state.open){yield return SelectFixture(oven);Require(HasAction(oven,"Close"),"actual oven action");yield return KeyUntil(Key.E,()=>!oven.state.open);}
                Require(g.PreviewCraft(CraftRecipeId.TravelWater).Ready,"actual nearby powered treatment recipe");
                context=false;yield return KeyUntil(Key.Tab,()=>mode==ScreenMode.Pack);Require(mode==ScreenMode.Pack,"actual pack keyboard opening");work=true;
                prefs.vi=false;craftQuery="raw jug";craftSelected=craftPage=0;
                Require(CraftingLedger.Search(craftQuery,Tr).Count==1&&CraftingLedger.Search(craftQuery,Tr)[0].Id==CraftRecipeId.TravelWater,"actual English raw-water recipe selection");
                yield return Capture("BathwaterTreatmentEN",.12f);
                prefs.vi=true;craftQuery="nuoc tho trong binh";craftSelected=craftPage=0;
                Require(CraftingLedger.Search(craftQuery,Tr).Count==1&&g.PreviewCraft(CraftRecipeId.TravelWater).Ready,"actual Vietnamese treatment preview");
                yield return Capture("BathwaterTreatmentVI",.12f);
                // Same actual ledger transaction behind the visible Craft
                // recipe button, already checked for physical availability.
                time=g.MealNow;Require(g.ExecuteCraft(CraftRecipeId.TravelWater)=="Travel water boiled"&&g.camp.jug==2&&
                    g.bag.Count(Item.Water)==bottles+1&&Mathf.Abs(g.MealNow-time-10)<.01f,"actual finite treatment consumes one raw litre and ten minutes");
                yield return Capture("BathwaterTreatedVI",.12f);
                string path=Path.Combine(output,"bathwater-smoke-save.json");
                try
                {
                    Require(SaveSlots.Write(path,g),"actual disposable bathwater save");var copy=SaveSlots.Read(path);
                    Require(copy!=null&&BathWater.Remaining(copy.ByKey(21).Find(Fixture.Bath))==0&&copy.camp.jug==2&&
                        copy.bag.Count(Item.Water)==bottles+1,"actual depleted fixture, raw jug and treated bottle persisted");
                }
                finally{if(File.Exists(path))File.Delete(path);}
                prefs.vi=old;
                Debug.Log("Bath water smoke PASS: actual Q/E bath interaction, finite raw retrieval and residue, English/Vietnamese context and treatment ledger, disposable save");inRun=false;RequestOrderlyExit();yield break;
            }
            if(mixedArrivalSmoke)
            {
                void Require(bool ok,string why){if(ok)return;Debug.LogError("Mixed arrival smoke failed: "+why);inRun=false;RequestOrderlyExit(1);throw new System.InvalidOperationException(why);}
                Show(ScreenMode.New);scareMode=false;selectedOrigin=SurvivorOrigin.ClinicAide;nameField=SurvivorBackground.Name(selectedOrigin);
                selectedStartChallenge=StartChallenge.ScavengedHomes;selectedClimate=ArrivalClimate.Winter;selectedPopulation=AmbientPopulation.Crowded;scavengedCodeField="123456";
                bool old=prefs.vi;prefs.vi=false;yield return Capture("MixedWinterScavengedMenuEN",.12f);
                prefs.vi=true;yield return Capture("MixedWinterScavengedMenuVI",.12f);prefs.vi=old;
                Begin();var g=game;
                Require(g.StartPreset==StartChallenge.ScavengedHomes&&g.ExplicitClimate==ArrivalClimate.Winter&&g.CalendarDate.Numeric=="01/01"&&g.day==1&&g.PopulationPreset==AmbientPopulation.Crowded&&g.scavengedLayoutCode==123456,"actual combined game creation");
                Require(g.Origin==SurvivorOrigin.ClinicAide&&g.Stage==0,"real original selected character and story unchanged");
                string file=Path.Combine(output,"mixed-arrival-smoke-save.json");
                try{Require(SaveSlots.Write(file,g),"actual disposable save");var copy=SaveSlots.Read(file);Require(copy!=null&&copy.ExplicitClimate==ArrivalClimate.Winter&&copy.StartPreset==StartChallenge.ScavengedHomes&&copy.scavengedLayoutCode==123456&&copy.PopulationPreset==AmbientPopulation.Crowded,"actual independent options survive load");}
                finally{if(File.Exists(file))File.Delete(file);}
                Show(ScreenMode.Menu);Show(ScreenMode.New);selectedStartChallenge=StartChallenge.LeanSupplies;selectedClimate=ArrivalClimate.Spring;selectedPopulation=AmbientPopulation.Standard;
                yield return Capture("MixedLeanSpringMenu",.12f);
                var baseline=new Expedition();baseline.ChooseOrigin(selectedOrigin);baseline.ChooseStartChallenge(StartChallenge.LeanSupplies);
                Begin();g=game;
                Require(g.StartPreset==StartChallenge.LeanSupplies&&g.CalendarDate.Numeric=="01/04"&&g.bag.Count(Item.Food)==baseline.bag.Count(Item.Food)&&g.bag.Count(Item.Bandage)==baseline.bag.Count(Item.Bandage)&&g.rounds==baseline.rounds,"actual lean finite gear costs with separate spring");
                CountySeasonChecks.MixedStarts();
                Debug.Log("Mixed arrival smoke PASS: bilingual actual independent menu, winter scavenged crowded save, lean spring with unchanged stock costs");inRun=false;RequestOrderlyExit();yield break;
            }
            if(seasonalArrivalSmoke)
            {
                void Require(bool ok,string why){if(ok)return;Debug.LogError("Seasonal arrival smoke failed: "+why);inRun=false;RequestOrderlyExit(1);throw new System.InvalidOperationException(why);}
                bool old=prefs.vi;
                foreach(var pair in new[]{(StartChallenge.AutumnArrival,CountySeason.Autumn,"01/09","Autumn"),(StartChallenge.SpringArrival,CountySeason.Spring,"01/04","Spring")})
                {
                    Show(ScreenMode.Menu);Show(ScreenMode.New);selectedStartChallenge=pair.Item1;selectedOrigin=SurvivorOrigin.Morgan;prefs.vi=false;yield return Capture(pair.Item4+"ArrivalMenuEN",.12f);prefs.vi=true;yield return Capture(pair.Item4+"ArrivalMenuVI",.12f);prefs.vi=false;
                    Begin();var g=game;Require(g.day==1&&g.Stage==0&&g.Home&&g.CalendarDate.Numeric==pair.Item3&&g.CalendarDate.Year==1&&g.CalendarDate.Season==pair.Item2,"actual alternate game creation and climate");
                    g.X=g.CameraX=-120;g.Z=g.CameraZ=68;g.Refresh(true);g.Travel(0);g.Plant();g.enemies.Clear();g.minutes=740;Present();yield return Capture(pair.Item4+"ArrivalActualForest",.12f);
                    string path=Path.Combine(output,"seasonal-arrival-smoke.json");try{Require(SaveSlots.Write(path,g),"actual alternate disposable save");var copy=SaveSlots.Read(path);Require(copy!=null&&copy.StartPreset==pair.Item1&&copy.CalendarDate.Numeric==pair.Item3,"actual alternate saved date");}finally{if(File.Exists(path))File.Delete(path);}
                }
                prefs.vi=old;CountySeasonChecks.OtherArrivals();FirstNight.Play(StartChallenge.AutumnArrival);FirstNight.Play(StartChallenge.SpringArrival);Debug.Log("Seasonal arrival smoke PASS: actual autumn and spring game menu, original survival day, real forest, first night and saved climate");inRun=false;RequestOrderlyExit();yield break;
            }
            if(winterArrivalSmoke)
            {
                void Require(bool ok,string why){if(ok)return;Debug.LogError("Winter arrival smoke failed: "+why);inRun=false;RequestOrderlyExit(1);throw new System.InvalidOperationException(why);}
                Show(ScreenMode.New);scareMode=false;selectedStartChallenge=StartChallenge.WinterArrival;selectedPopulation=AmbientPopulation.Standard;
                yield return Capture("WinterArrivalNewGame",.12f);bool old=prefs.vi;prefs.vi=true;yield return Capture("WinterArrivalNewGameVI",.12f);prefs.vi=old;
                Begin();var g=game;Require(g.day==1&&g.Stage==0&&g.Home&&g.CalendarDate.Numeric=="01/01"&&g.CalendarDate.Year==1&&g.CalendarDate.Season==CountySeason.Winter,"actual winter challenge through new game without changing original survival day");
                g.X=g.CameraX=-120;g.Z=g.CameraZ=68;g.Plant();g.Refresh(true);g.Travel(0);g.enemies.Clear();
                int dry=-1;for(int m=10;m<450;m+=150)if(!WeatherCalendar.Raining(1,m,g.CalendarOffset)){dry=m;break;}
                Require(dry>=0,"actual dry day-one winter window");g.minutes=dry;Present();Require(CountyFrostAppearance.Condition(g)!=GroundFrost.None,"actual day-one frost");
                yield return Capture("WinterArrivalActualForest",.12f);
                string path=Path.Combine(output,"winter-arrival-smoke-save.json");
                try{Require(SaveSlots.Write(path,g),"actual disposable save");var copy=SaveSlots.Read(path);Require(copy!=null&&copy.day==1&&copy.CalendarDate.Numeric=="01/01"&&copy.StartPreset==StartChallenge.WinterArrival,"actual save preserves winter climate");}
                finally{if(File.Exists(path))File.Delete(path);}
                CountySeasonChecks.WinterArrival();FirstNight.Play(StartChallenge.WinterArrival);
                Debug.Log("Winter arrival smoke PASS: actual New Game, bilingual preset, day-one climate and save, physical first night and seasonal consequences");inRun=false;RequestOrderlyExit();yield break;
            }
            if(infectedCaptionSmoke)
            {
                void Require(bool ok,string why){if(ok)return;Debug.LogError("Infected caption smoke failed: "+why);inRun=false;RequestOrderlyExit(1);throw new System.InvalidOperationException(why);}
                var g=InfectedVoiceChecks.Road(out var actor);Enter(g);zoom=5.5f;
                prefs.infectedCaptions=true;sounds.InfectedCaptions=true;sounds.Effects=0;sounds.Volume=0;
                float until=Time.unscaledTime+4;
                while(Time.unscaledTime<until&&sounds.InfectedCaption.Length==0)yield return null;
                Require(sounds.InfectedCaption.Length>0,"actual accepted cue caption while effects muted");
                Require(System.Linq.Enumerable.Any(sounds.LastInfectedStarts,cue=>cue.Id==actor.id&&cue.Gain>=InfectedCaptionState.MinimumGain&&InfectedCaptionState.SoundLabel(cue.Cue)==sounds.InfectedCaption),"actual accepted actor cue rather than fabricated message");
                for(int i=0;i<InfectedVocalDirector.MaxLiveVoices;i++)Require(GameObject.Find("Infected individual voice "+i).GetComponent<AudioSource>().volume==0,"actual muted voice");
                yield return Capture("InfectedSoundCaptionEN",.04f);bool old=prefs.vi;prefs.vi=true;
                yield return Capture("InfectedSoundCaptionVI",.04f);prefs.vi=old;
                Show(ScreenMode.Pause);yield return null;yield return null;Require(sounds.InfectedCaption=="","pause clears actual caption");
                InfectedVoiceChecks.Captions();Debug.Log("Infected caption smoke PASS: actual audible-state captions with mute, bilingual HUD, no precise enemy detection and pause clear");inRun=false;RequestOrderlyExit();yield break;
            }
            if(moodConversationSmoke)
            {
                void Require(bool ok,string why){if(ok)return;Debug.LogError("Mood conversation smoke failed: "+why);inRun=false;RequestOrderlyExit(1);throw new System.InvalidOperationException(why);}
                var g=MoodChatChecks.Rescued();var p=g.camp.people[0];Enter(g);
                Show(ScreenMode.Camp);section=4;member=0;
                yield return Capture("MoodConversationBefore",.12f);bool old=prefs.vi;prefs.vi=true;yield return Capture("MoodConversationBeforeVI",.12f);prefs.vi=old;
                float time=g.MealNow;Require(g.MoodChatAvailable(p)&&g.ChatForComfort(p)=="Conversation eased your boredom"&&g.playerBoredom==51&&Mathf.Abs(g.MealNow-time-10)<.01f,"actual safe ten minute conversation");
                response="Conversation eased your boredom";yield return Capture("MoodConversationAfter",.12f);
                string path=Path.Combine(output,"mood-chat-smoke-save.json");
                try{Require(SaveSlots.Write(path,g),"actual disposable save");var copy=SaveSlots.Read(path);Require(copy!=null&&copy.moodChatDay==g.day&&copy.ChatForComfort(copy.camp.people[0])=="Already chatted for comfort today","actual saved limit");}
                finally{if(File.Exists(path))File.Delete(path);}
                MoodChatChecks.Run();Debug.Log("Mood conversation smoke PASS: actual recruited resident, safe availability, bilingual roster, finite comfort and saved daily limit");inRun=false;RequestOrderlyExit();yield break;
            }
            if(seededScavengingSmoke)
            {
                void Require(bool ok,string why){if(ok)return;Debug.LogError("Seeded scavenging smoke failed: "+why);inRun=false;RequestOrderlyExit(1);throw new System.InvalidOperationException(why);}
                Show(ScreenMode.New);scareMode=false;selectedStartChallenge=StartChallenge.ScavengedHomes;selectedPopulation=AmbientPopulation.Standard;scavengedCodeField="123456";
                yield return Capture("SeededScavengingNewGame",.12f);bool old=prefs.vi;prefs.vi=true;yield return Capture("SeededScavengingNewGameVI",.12f);prefs.vi=old;
                Begin();var g=game;Require(g.scavengedLayoutCode==123456&&g.StartPreset==StartChallenge.ScavengedHomes&&g.Stage==0&&g.Home,"actual New Game layout code applied");
                string path=Path.Combine(output,"seeded-scavenging-smoke-save.json");
                try
                {
                    Require(SaveSlots.Write(path,g),"actual disposable save");var copy=SaveSlots.Read(path);
                    Require(copy!=null&&copy.scavengedLayoutCode==123456,"actual saved layout");
                    foreach(var house in g.parcels)foreach(var fixture in house.items)Require(fixture.state.stock==copy.ByKey(house.id).items.Find(f=>f.id==fixture.id).state.stock,"exact saved fixture stock");
                }
                finally{if(File.Exists(path))File.Delete(path);}
                ScavengedHomesChecks.Run();Debug.Log("Seeded scavenging smoke PASS: actual creation, bounded stock variation, bilingual menu, exact saved fixture stocks");inRun=false;RequestOrderlyExit();yield break;
            }
            if(scavengedHomesSmoke)
            {
                void Require(bool ok,string why){if(ok)return;Debug.LogError("Scavenged homes smoke failed: "+why);inRun=false;RequestOrderlyExit(1);throw new System.InvalidOperationException(why);}
                Show(ScreenMode.New);scareMode=false;selectedStartChallenge=StartChallenge.ScavengedHomes;selectedPopulation=AmbientPopulation.Standard;scavengedCodeField="0";
                yield return Capture("ScavengedHomesNewGame",.12f);bool old=prefs.vi;prefs.vi=true;yield return Capture("ScavengedHomesNewGameVI",.12f);prefs.vi=old;
                Begin();var g=game;Require(g.StartPreset==StartChallenge.ScavengedHomes&&g.Stage==0&&g.Home,"actual New Game opt-in and original start");
                g.enemies.Clear();g.camp.nextRaid=99;var fridge=g.ByKey(19).Find(Fixture.Fridge);var normal=new Expedition().ByKey(19).Find(Fixture.Fridge);
                Require(fridge.state.stock==normal.state.stock-1&&!fridge.state.searched,"actual reduced unsearched ordinary fridge");
                bool reached=false;for(float r=.8f;r<1.9f&&!reached;r+=.2f)for(int k=0;k<24&&!reached;k++)
                {
                    float a=k*Mathf.PI/12,x=fridge.X+r*Mathf.Cos(a),z=fridge.Z+r*Mathf.Sin(a);
                    if(!fridge.house.Contains(x,z))continue;
                    g.X=g.CameraX=x;g.Z=g.CameraZ=z;g.Plant();g.Refresh(true);g.Travel(0);
                    if(g.obstacles.Exists(o=>o.Overlaps(x,z)))continue;
                    g.enemies.Clear();Present();reached=choices.Contains(fridge);
                }
                Require(reached,"actual reachable fridge interaction");
                choice=choices.IndexOf(fridge);context=true;yield return null;
                if(!fridge.state.open)g.Act(fridge,"Open");g.Act(fridge,"Search");
                for(int i=0;i<150&&!fridge.state.searched;i++)g.Step(0,0,false,false,false,.05f);
                Require(fridge.state.searched,"actual finite timed search");Present();yield return Capture("ScavengedActualFridgeStock",.12f);
                int food=g.bag.Count(Item.Food),stock=fridge.state.stock;g.Act(fridge,"Take");
                Require(fridge.state.stock<stock&&g.bag.Count(Item.Food)>food,"actual finite available food taken");
                string path=Path.Combine(output,"scavenged-homes-smoke-save.json");try{Require(SaveSlots.Write(path,g),"disposable save");var copy=SaveSlots.Read(path);Require(copy!=null&&copy.StartPreset==StartChallenge.ScavengedHomes&&copy.ByKey(19).Find(Fixture.Fridge).state.stock==fridge.state.stock,"actual reduced and collected stock persisted");}finally{if(File.Exists(path))File.Delete(path);}
                ScavengedHomesChecks.Run();Debug.Log("Scavenged homes smoke PASS: actual new game option, reachable timed search and finite collected stock, save");inRun=false;RequestOrderlyExit();yield break;
            }
            if(playerDressingSmoke)
            {
                void Require(bool ok,string why){if(ok)return;Debug.LogError("Player dressing smoke failed: "+why);inRun=false;RequestOrderlyExit(1);throw new System.InvalidOperationException(why);}
                void Approach(Expedition g)
                {
                    g.X=g.CameraX=-180;g.Z=g.CameraZ=-110;g.grab=g.pushTime=0;g.damageFlash=0;g.Refresh(true);g.Travel(0);g.Plant();g.enemies.Clear();Enter(g);
                    Require(!g.RainCover&&!g.obstacles.Exists(q=>q.Overlaps(g.X,g.Z)),"actual unoccluded farmland dressing viewpoint");
                    zoom=1.95f;view.transform.rotation=Quaternion.Euler(24,-28,0);Present();g.noticeTime=g.eventTime=0;
                }
                var upper=WoundRegionChecks.Hit(false,SurvivorOrigin.ClinicAide);Approach(upper);yield return null;
                Require(survivor.PlayerDressingRegions==0,"actual untreated upper wound");
                if(upper.bag.Count(Item.Bandage)==0)upper.bag.Add(Item.Bandage);
                upper.Consume(Item.Bandage);Present();upper.noticeTime=upper.eventTime=0;yield return null;
                Require(survivor.PlayerDressingRegions==1&&survivor.ActiveUpperGarment==OriginUpperGarment.Shirt,"real paid upper-body treatment on fitted shirt");
                yield return Capture("RegionalDressingUpperShirt",.06f);
                upper.bag.Add(Item.Coat);upper.Equip(System.Array.IndexOf(upper.bag.ids,(int)Item.Coat));Present();upper.noticeTime=upper.eventTime=0;yield return null;
                Require(survivor.PlayerDressingRegions==1&&survivor.ActiveUpperGarment==OriginUpperGarment.Jacket,"same real dressing follows the equipped coat");
                yield return Capture("RegionalDressingUpperCoat",.06f);
                var lower=WoundRegionChecks.Hit(true);Approach(lower);lower.Consume(Item.Bandage);Present();lower.noticeTime=lower.eventTime=0;yield return null;
                Require(survivor.PlayerDressingRegions==2,"actual paid lower-only outfit cuffs");
                for(int i=0;i<7;i++){lower.Step(1,1,false,true,false,.035f);Present();yield return null;}
                lower.noticeTime=lower.eventTime=0;yield return Capture("RegionalDressingLowerMoving",.06f);
                lower.Advance(125);Present();yield return null;
                Require(lower.dressing==0&&survivor.PlayerDressingRegions==0,"real elapsed treatment disappears");
                Approach(new Expedition{woundLoad=45,dressing=80,scares=false,silence=999});yield return null;
                Require(survivor.PlayerDressingRegions==0,"real unknown legacy region never marks a new character");
                Debug.Log("Player dressing smoke PASS: real paid upper/lower treatment, active shirt and coat fit, moving lower cuffs, expiration and unknown legacy");inRun=false;RequestOrderlyExit();yield break;
            }
            if(woundRegionsSmoke)
            {
                void Require(bool ok,string why){if(ok)return;Debug.LogError("Wound regions smoke failed: "+why);inRun=false;RequestOrderlyExit(1);throw new System.InvalidOperationException(why);}
                var low=WoundRegionChecks.Hit(true);var upper=WoundRegionChecks.Hit(false);
                Require(low.legWound>0&&low.upperWound==0&&upper.legWound==0&&upper.upperWound>0,"actual confirmed crawling and upright contacts");
                float a=WoundRegionChecks.Walk(low),b=WoundRegionChecks.Walk(upper);
                Require(a>0&&b>a*1.035f,"actual altered player locomotion");
                Enter(low);zoom=2.65f;Show(ScreenMode.Play);
                kb.MakeCurrent();InputSystem.QueueStateEvent(kb,new KeyboardState(Key.W,Key.A));
                for(int i=0;i<22;i++)yield return null;
                Require(survivor.PlayerLegLimpWeight>.2f,"actual lower-body wound visible in real walking rig");
                yield return Capture("RegionalActualInjuredGait",.12f);
                InputSystem.QueueStateEvent(kb,new KeyboardState());yield return null;Show(ScreenMode.Record);yield return Capture("RegionalLegInjury",.12f);
                bool old=prefs.vi;prefs.vi=true;yield return Capture("RegionalLegInjuryVI",.12f);prefs.vi=old;
                float before=low.legWound,rate=low.LegMobility;int supplies=low.bag.Count(Item.Bandage);low.Consume(Item.Bandage);
                Require(low.bleeding==0&&low.legWound<before&&low.LegMobility>rate&&low.bag.Count(Item.Bandage)==supplies-1,"actual dressing cost, wound and mobility improvement");
                yield return Capture("RegionalLegDressed",.12f);
                string path=Path.Combine(output,"regional-wounds-smoke-save.json");try{Require(SaveSlots.Write(path,low),"disposable save");var copy=SaveSlots.Read(path);Require(copy!=null&&Mathf.Abs(copy.legWound-low.legWound)<.001f,"actual regional wound persisted");}finally{if(File.Exists(path))File.Delete(path);}
                Enter(upper);Show(ScreenMode.Play);kb.MakeCurrent();InputSystem.QueueStateEvent(kb,new KeyboardState(Key.W,Key.A));
                for(int i=0;i<22;i++)yield return null;
                Require(survivor.PlayerLegLimpWeight==0,"actual upright wound does not invent lower injury gait");
                InputSystem.QueueStateEvent(kb,new KeyboardState());yield return null;Show(ScreenMode.Record);yield return Capture("RegionalUpperInjury",.12f);
                WoundRegionChecks.Run();
                Debug.Log("Wound regions smoke PASS: actual crawler and upright hits, walking, bilingual record, paid treatment and saved region");inRun=false;RequestOrderlyExit();yield break;
            }
            if(residentialRoofSmoke)
            {
                void Require(bool ok,string why){if(ok)return;Debug.LogError("Residential roof smoke failed: "+why);inRun=false;RequestOrderlyExit(1);throw new System.InvalidOperationException(why);}
                var g=new Expedition{scares=false,silence=999,minutes=600};g.enemies.Clear();g.camp.nextRaid=99;
                void At(float x,float z){g.X=g.CameraX=x;g.Z=g.CameraZ=z;g.Plant();g.Refresh(true);g.Travel(0);g.enemies.Clear();}
                At(15,48);Enter(g);zoom=12.0f;Present();yield return null;g.noticeTime=0;
                var palette=new System.Collections.Generic.HashSet<Material>();
                foreach(var kv in chunks)
                {
                    var c=kv.Value;if(c.roofFinish==null)continue;
                    foreach(var binding in c.roofFinish)foreach(var m in binding.renderer.sharedMaterials)if(m.name=="ResidenceRoofPanel")palette.Add(m);
                }
                Require(palette.Count>=3,"actual local roofs use several shared real weathered materials");
                yield return Capture("ResidentialWeatheredRoofsDry",.12f);
                var panel=System.Linq.Enumerable.First(palette);Color dry=panel.GetColor("_BaseColor");
                g.minutes=450;Present();yield return null;Require(g.Raining&&panel.GetColor("_BaseColor").r<dry.r,"actual rainy weather darkens shared roof material");
                yield return Capture("ResidentialWeatheredRoofsRain",.12f);
                economy=true;Present();yield return null;Require(panel.GetFloat("_Smoothness")<.6f,"economy subdued sheen");
                yield return Capture("ResidentialWeatheredRoofsEconomy",.12f);economy=false;
                var h=g.ByKey(43);At(h.x,h.z);Present();yield return null;
                Require(chunks[h.id].roof&&!chunks[h.id].roof.gameObject.activeSelf,"actual interior cutaway hides changed roof exactly as before");
                yield return Capture("ResidentialRoofCutaway",.12f);
                Debug.Log("Residential roof smoke PASS: actual existing roofs with multiple textures and shared materials, rain/economy and original cutaway");inRun=false;RequestOrderlyExit();yield break;
            }
            if(roamingCodeSmoke)
            {
                void Require(bool ok,string why){if(ok)return;Debug.LogError("Roaming code smoke failed: "+why);inRun=false;RequestOrderlyExit(1);throw new System.InvalidOperationException(why);}
                Show(ScreenMode.New);scareMode=false;selectedPopulation=AmbientPopulation.Crowded;selectedStartChallenge=StartChallenge.Standard;roamingCodeField="123456";
                bool old=prefs.vi;prefs.vi=false;yield return Capture("RoamingCodeSetupEN",.12f);prefs.vi=true;yield return Capture("RoamingCodeSetupVI",.12f);prefs.vi=old;
                Begin();var g=game;Require(g.RoamingLayoutCode==123456&&g.PopulationPreset==AmbientPopulation.Crowded,"actual selected creation code");
                AmbientPopulationChecks.Discover(g,2);int count=AmbientPopulationChecks.DistrictCount(g,2);
                Require(count==g.ConfiguredReserveCount(2),"actual finite seeded district budget");
                var infected=g.enemies.Find(e=>e.id>=1040&&e.id<1060&&AmbientPopulationRules.OrdinarySlot(2,e.id-1040));
                Require(infected!=null,"real ordinary seeded actor");
                bool approached=false;
                for(int n=0;n<16&&!approached;n++)
                {
                    float angle=n*Mathf.PI/8;g.X=g.CameraX=infected.x+3.2f*Mathf.Cos(angle);g.Z=g.CameraZ=infected.z+3.2f*Mathf.Sin(angle);
                    g.Refresh(true);g.Travel(0);g.Plant();
                    approached=!g.RainCover&&!g.obstacles.Exists(o=>o.Overlaps(g.X,g.Z))&&g.Clear(g.X,g.Z,infected.x,infected.z);
                }
                Require(approached,"actual clear roadside viewpoint to the original seeded actor");
                Present();g.noticeTime=g.eventTime=0;zoom=4.7f;yield return Capture("ActualSeededRoamingActor",.12f);
                string path=Path.Combine(output,"roaming-layout-smoke.json");
                try{Require(SaveSlots.Write(path,g),"actual disposable seed save");var copy=SaveSlots.Read(path);Require(copy!=null&&copy.RoamingLayoutCode==123456&&AmbientPopulationChecks.DistrictCount(copy,2)==count&&copy.DistrictReserveRemaining(2)==0,"actual code and finite materialized actor save");}
                finally{if(File.Exists(path))File.Delete(path);}
                AmbientPopulationChecks.RoamingCodes();
                Debug.Log("Roaming code smoke PASS: actual new game seed, real finite ordinary layout, existing special identities and save retained");inRun=false;RequestOrderlyExit();yield break;
            }
            if(ambientPopulationSmoke)
            {
                void Require(bool ok,string why){if(ok)return;Debug.LogError("Ambient population smoke failed: "+why);inRun=false;RequestOrderlyExit(1);throw new System.InvalidOperationException(why);}
                Show(ScreenMode.New);scareMode=false;selectedPopulation=AmbientPopulation.Crowded;selectedOrigin=SurvivorOrigin.ClinicAide;nameField=SurvivorBackground.Name(selectedOrigin);selectedStartChallenge=StartChallenge.LeanSupplies;
                yield return Capture("NewGameCrowdedPopulation",.12f);bool old=prefs.vi;prefs.vi=true;yield return Capture("NewGameCrowdedPopulationVI",.12f);prefs.vi=old;
                Begin();var g=game;Require(g.PopulationPreset==AmbientPopulation.Crowded&&g.Origin==SurvivorOrigin.ClinicAide&&g.callsign==SurvivorBackground.Name(SurvivorOrigin.ClinicAide)&&g.StartPreset==StartChallenge.LeanSupplies,"actual independent origin, callsign, challenge and population");
                Require(g.ExpandedPopulation&&g.ConfiguredReserveCount(2)==12&&g.ConfiguredExpandedPopulation==210,"actual configured tripled crowded budget");
                AmbientPopulationChecks.Discover(g,2);g.PopulateSupplementalDistrict(2);
                Require(AmbientPopulationChecks.DistrictCount(g,2)==12&&g.SupplementalCount(2)==24&&g.DistrictReserveRemaining(2)==0,"actual triple first-visit crowded reserve and supplemental actors");
                Require(g.enemies.Exists(e=>e.id>=Expedition.SupplementalId(2,0)&&e.id<Expedition.SupplementalId(2,64)&&e.crawler),"actual crawler cohort exists");
                int actors=g.enemies.Count;AmbientPopulationChecks.Discover(g,4);AmbientPopulationChecks.Discover(g,2);
                Require(AmbientPopulationChecks.DistrictCount(g,2)==12&&g.SupplementalCount(2)==24&&g.enemies.Count==actors,"actual revisit never duplicates reserve");
                Present();yield return Capture("CrowdedCountyActualVisit",.12f);
                int populationBeforeView=g.enemies.Count;
                int crowdVisible=AmbientPopulationChecks.CrowdView(g,2);
                Require(crowdVisible>=3&&g.enemies.Count==populationBeforeView,"actual crowded view of already spawned actors");
                zoom=10;Present();yield return Capture("CrowdedCountyRealGroup",.12f);
                Debug.Log("Actual crowded group viewpoint: "+crowdVisible+" existing visible ground-level actors");
                // Validate actual existing supplemental actor material blocks,
                // not just the stable palette calculation or a synthetic actor.
                int VisibleContextRenderers()
                {
                    int count=0;
                    for(int i=0;i<g.enemies.Count&&i<walkers.Count;i++)
                    {
                        var e=g.enemies[i];var actor=walkers[i];
                        if(e.hp<=0||e.level!=0||g.Range(e.x,e.z)>21||!g.VisibleAt(e.x,e.z)||actor==null||actor.Identity!=e.id||
                            InfectedAppearance.CrowdTopTint(e.id)<0||actor.Attire!=InfectedAttire.Civilian)continue;
                        foreach(var material in new[]{"Cloth_shirt","Cloth_hoodie","Cloth_jacket","Cloth_tshirt"})
                            if(actor.GarmentTintMatches(material,InfectedAppearance.CrowdTopTint(e.id))){count++;break;}
                    }
                    return count;
                }
                int actualContext=VisibleContextRenderers();
                if(actualContext==0)
                {
                    // If this genuine group happens to contain only the
                    // everyday slots, use another actual existing actor and
                    // navigate the viewpoint, without moving or adding actors.
                    bool approached=false;
                    foreach(var e in g.enemies.ToArray())
                    {
                        if(e.hp<=0||e.level!=0||County.Zone(e.x,e.z)!=2||InfectedAppearance.CrowdTopTint(e.id)<0||e.variant!=InfectedVariant.Classic||e.armored||e.firefighter)continue;
                        for(int n=0;n<16&&!approached;n++)
                        {
                            float a=n*Mathf.PI/8;g.X=g.CameraX=e.x+4.3f*Mathf.Cos(a);g.Z=g.CameraZ=e.z+4.3f*Mathf.Sin(a);
                            g.Refresh(true);g.Travel(0);g.Plant();
                            approached=!g.RainCover&&!g.obstacles.Exists(o=>o.Overlaps(g.X,g.Z))&&g.VisibleAt(e.x,e.z)&&g.Clear(g.X,g.Z,e.x,e.z);
                        }
                        if(approached)break;
                    }
                    Require(approached,"actual existing contextual source actor has safe roadside viewpoint");
                    zoom=5.2f;Present();yield return null;actualContext=VisibleContextRenderers();
                }
                Require(actualContext>0,"actual existing contextual crowd actor renderer shows stable origin palette");
                Debug.Log("Actual contextual crowd clothing renderers: "+actualContext);
                yield return Capture("CrowdedCountyContextClothing",.12f);
                string path=Path.Combine(output,"ambient-population-smoke-save.json");
                try{Require(SaveSlots.Write(path,g),"actual disposable save");var copy=SaveSlots.Read(path);Require(copy!=null&&copy.ExpandedPopulation&&copy.PopulationPreset==AmbientPopulation.Crowded&&AmbientPopulationChecks.DistrictCount(copy,2)==12&&copy.SupplementalCount(2)==24&&copy.DistrictReserveRemaining(2)==0,"actual population and spent reserve save");}finally{if(File.Exists(path))File.Delete(path);}
                var sparse=AmbientPopulationChecks.Start(AmbientPopulation.Sparse);AmbientPopulationChecks.Discover(sparse,2);Require(AmbientPopulationChecks.DistrictCount(sparse,2)==7,"actual sparse configured district");AmbientPopulationChecks.Run();AmbientPopulationChecks.ExpandedRenewal();
                Debug.Log("Ambient population smoke PASS: new-game tripled actual groups, crawling subset, safe three-day ordinary renewal, Baby passivity and preserved unique encounters/save");inRun=false;RequestOrderlyExit();yield break;
            }
            if(morganSurfaceSmoke)
            {
                void Require(bool ok,string why){if(ok)return;Debug.LogError("Morgan surface smoke failed: "+why);inRun=false;RequestOrderlyExit(1);throw new System.InvalidOperationException(why);}
                Show(ScreenMode.Character);OpenCharacterPreview(SurvivorOrigin.Morgan);for(int i=0;i<60&&!characterPreviewReady;i++)yield return null;
                Require(characterPreviewReady&&survivor.ActiveFace.Equals(OriginFaceGeometry.Profile(SurvivorOrigin.Morgan))&&OriginHeadAppearance.Skin(SurvivorOrigin.Morgan)==MorganMaterialAppearance.SkinTone,"actual Morgan full wardrobe rig and revised skin tone");
                yield return Capture("MorganRefinedFullOutfit",.12f);
                ToggleCharacterPreviewDetail();for(int i=0;i<60&&!characterPreviewReady;i++)yield return null;
                Require(characterPreviewReady&&characterPreviewClose&&portraitCamera&&!portraitCamera.enabled&&System.Array.TrueForAll(portraitStudioLights,l=>l&&!l.enabled),"actual close render and isolated light cleanup");
                yield return Capture("MorganRefinedCloseFront",.12f);
                TurnCharacterFace();for(int i=0;i<60&&!characterPreviewReady;i++)yield return null;Require(characterPreviewReady&&characterPreviewAngle==-32,"actual close left");yield return Capture("MorganRefinedCloseLeft",.12f);
                TurnCharacterFace();for(int i=0;i<60&&!characterPreviewReady;i++)yield return null;Require(characterPreviewReady&&characterPreviewAngle==32,"actual close right");yield return Capture("MorganRefinedCloseRight",.12f);
                CloseCharacterPreview();OpenCharacterPreview(SurvivorOrigin.ClinicAide);for(int i=0;i<60&&!characterPreviewReady;i++)yield return null;Require(characterPreviewReady&&survivor.ActiveFace.Equals(OriginFaceGeometry.Profile(SurvivorOrigin.ClinicAide)),"other actual survivor still independent");
                CloseCharacterPreview();OpenCharacterPreview(SurvivorOrigin.Morgan);for(int i=0;i<60&&!characterPreviewReady;i++)yield return null;Require(characterPreviewReady&&survivor.ActiveFace.Equals(OriginFaceGeometry.Profile(SurvivorOrigin.Morgan)),"actual Morgan restore across roles");
                CloseCharacterPreview();var g=new Expedition{scares=false,silence=999,minutes=740};g.enemies.Clear();Require(g.ChooseOrigin(SurvivorOrigin.Morgan),"actual original Morgan");Enter(g);zoom=4.5f;Show(ScreenMode.Record);yield return Capture("MorganRefinedActualRecord",.15f);
                Debug.Log("Morgan surface smoke PASS: actual revised Morgan full and close render, alternate angles, all original role switching and actual record");inRun=false;RequestOrderlyExit();yield break;
            }
            if(maraLivingWardSmoke)
            {
                void Require(bool ok,string why){if(ok)return;Debug.LogError("Mara living ward smoke failed: "+why);inRun=false;RequestOrderlyExit(1);throw new System.InvalidOperationException(why);}
                var g=new Expedition{scares=false,silence=999,minutes=700,hunger=0,thirst=0};g.enemies.Clear();
                void At(float x,float z,int level=0){g.X=g.CameraX=x;g.Z=g.CameraZ=z;g.level=level;g.Refresh(true);g.Travel(0);g.Plant();g.enemies.Clear();}
                void Use(Fitting o,string action){float x=o.X,z=o.Z+(SecurityAlarms.Is(o)?.72f:-.65f);if(!o.house.Contains(x,z)){x=o.X+(o.X>o.house.x?-.65f:.65f);z=o.Z;}At(x,z,o.house.Level);g.Act(o,action);g.Progress();}
                Require(g.ChooseOrigin(SurvivorOrigin.ClinicAide),"actual Mara origin");g.callsign=SurvivorBackground.Name(SurvivorOrigin.ClinicAide);var h=g.ByKey(Parcel.Mercy);var ward=h.above;var meds=ward.Find(Fixture.Medicine);
                Use(h.Find(Fixture.Note),"Inspect");Require(g.maraWardStatus==0,"second chapter locked before first arc");
                Use(ward.Find(Fixture.Panel),"Switch on");Use(meds,"Release");if(!meds.state.open)Use(meds,"Open");Use(meds,"Search");
                for(int i=0;i<100&&!meds.state.searched;i++)g.Step(0,0,false,false,false,.05f);
                Require(meds.state.searched,"actual searched pharmacy");Use(meds,"Take");Require(g.PersonalStoryStage==3,"actual finite first story evidence");
                At(0,0);Require(g.FilePersonalStory()&&g.PersonalStoryCompleted,"actual filed first Mara story");g.Claim();g.Claim();g.camp.nextRaid=99;
                Use(h.Find(Fixture.Note),"Inspect");Require(g.maraWardStatus==Expedition.MaraWardOpen&&g.MaraWardActive,"actual second chapter triggered by re-inspection");
                Enter(g);Show(ScreenMode.Journal);yield return null;Require(personalPage&&maraSecondPage,"actual new personal chapter selected on journal entry");
                bool old=prefs.vi;prefs.vi=true;yield return Capture("MaraSecondChapterVI",.12f);prefs.vi=old;
                Require(g.TrackMaraWard(),"explicit real mission tracking");Show(ScreenMode.Map);CenterMap(h.x,h.z);yield return Capture("MaraSecondChapterMap",.12f);Show(ScreenMode.Play);
                Use(g.AlarmAt(ward.id),"Isolate alarm");At(h.x,h.z);g.Establish();var source=g.Current;Require(source.id==Parcel.Mercy,"real claimed Mercy");source.nextRaid=99;
                g.bag=new Pack{limit=90};g.bag.Add(Item.Parts,9);g.bag.Add(Item.Wood,8);g.bag.Add(Item.Cloth,4);g.bag.Add(Item.Herbs,2);g.bag.Add(Item.Fuel);g.bag.Add(Item.Water,3);g.bag.Add(Item.Bandage,2);
                var medStation=new Installation{kind=Facility.Infirmary,bay=0,placed=true,worldX=34,worldZ=35};var generator=new Installation{kind=Facility.Generator,bay=1,placed=true,worldX=34,worldZ=49};
                foreach(var site in new[]{medStation,generator}){Require(g.CheckSite(site)==""&&g.PlaceSite(site).StartsWith("Materials committed"),"real financed and reachable medical construction");while(!site.Ready)g.Construct(site,"Work");}
                Require(g.InstallMercyClinic(medStation)=="Medical workbench installed"&&g.WaterAction("Fuel")=="Generator fueled","actual restored and fueled station");g.WaterAction("Deposit");g.WaterAction("Deposit");
                var patient=g.camp.people[2];At(patient.x,patient.z-.5f,patient.level);g.selectedCamp=source.id;g.Recruit(patient,"Talk");Require(g.Recruit(patient,"Help")=="Ready to travel","actual accepted Mercy rescue");g.Recruit(patient,"Follow");Require(patient.escort,"actual Emily escort");
                patient.level=0;patient.x=source.GateX;patient.z=source.GateZ;At(patient.x,patient.z);for(int i=0;i<100&&!patient.joined;i++)g.Step(0,0,false,false,false,.05f);
                Require(patient.joined&&patient.homeId==source.id,"actual local Emily arrival");patient.hunger=patient.thirst=5;patient.x=35.5f;patient.z=35;At(source.X,source.Z);g.selectedCamp=source.id;
                Require(g.Assign(patient,Duty.Medic,medStation.bay)=="Emily • Medic"&&g.MercyClinicBlocker=="","actual skilled healthy medic and restored station");
                int cloth=g.Stock(Item.Cloth),herbs=g.Stock(Item.Herbs),water=source.water;
                Require(g.QueueMercyClinic(medStation).StartsWith("Medical supply batch queued")&&g.Stock(Item.Cloth)==cloth-2&&g.Stock(Item.Herbs)==herbs-1&&source.water==water-1,"actual new batch costs finite materials");
                g.Advance(60);Require(g.maraWardStatus==Expedition.MaraWardBatch&&source.stores.Count(Item.Bandage)==2&&source.stores.Count(Item.Antiseptic)==1,"actual production advances second chapter");
                At(medStation.X+1.4f,medStation.Z);g.selectedCamp=source.id;Require(g.MaraWardCanFileStocked,"physically near actual workbench with stock");
                int pts=g.SkillPointsEarned;Require(g.FileMaraWard(false)=="Ward supplies recorded"&&g.maraWardStatus==Expedition.MaraWardStocked&&g.SkillPointsEarned==pts&&source.stores.Count(Item.Bandage)==2,"historical report no duplicate reward or supplies");
                Show(ScreenMode.Journal);yield return null;personalPage=true;maraSecondPage=true;yield return Capture("MaraWorkingWardHistoricalReport",.12f);
                string path=Path.Combine(output,"mara-living-ward-smoke-save.json");try{Require(SaveSlots.Write(path,g),"disposable save");var copy=SaveSlots.Read(path);Require(copy!=null&&copy.maraWardStatus==Expedition.MaraWardStocked&&copy.PersonalStoryCompleted&&copy.FileMaraWard(false)=="Living ward report already filed","actual historical second chapter persists and no repeat");}finally{if(File.Exists(path))File.Delete(path);}
                Debug.Log("Mara living ward smoke PASS: actual original personal arc, genuine second chapter, paid powered medical output, physical stocked report and save");inRun=false;RequestOrderlyExit();yield break;
            }
            if(footstepSurfaceSmoke)
            {
                void Require(bool ok,string why){if(ok)return;Debug.LogError("Footstep surface smoke failed: "+why);inRun=false;RequestOrderlyExit(1);throw new System.InvalidOperationException(why);}
                var samples=new[]{(8f,10f,600f,"step","DryPavement"),(-90f,49f,600f,"stepGrass","DryGrass"),(8f,10f,450f,"stepWet","WetPavement"),(-90f,49f,450f,"stepMud","WetGrass"),(1f,0f,600f,"stepIndoor","InteriorFloor"),(Reedwater.PierStart+.55f,Reedwater.Z,600f,"stepBoardwalk","ActualBoardwalk"),(Reedwater.X+8.7f,Reedwater.Z+1.64f,600f,"splash","WaterFootstep")};
                foreach(var (x,z,m,expected,tag) in samples)
                {
                    var g=FootstepSurfaceChecks.At(x,z,m);Enter(g);sounds.Volume=sounds.Effects=1;
                    string cue=null;float sx=0,sz=0;var original=g.Sound;
                    g.Sound=(name,a,b)=>{original?.Invoke(name,a,b);if(name.StartsWith("step")||name=="splash"){cue=name;sx=a;sz=b;}};
                    g.Step(1,1,false,false,false,.05f);
                    Require(cue==expected&&Mathf.Abs(sx-g.X)<.001f&&Mathf.Abs(sz-g.Z)<.001f,"actual moved-position surface cue "+tag);
                    bool real=false;foreach(var voice in Object.FindObjectsByType<AudioSource>(FindObjectsSortMode.None))
                        if(voice.clip!=null&&voice.clip.name==expected&&voice.volume>0&&Vector3.Distance(voice.transform.position,new Vector3(sx,1,sz))<.01f)real=true;
                    Require(real,"actual spatial sound source "+expected);Present();
                    if(tag=="DryGrass"||tag=="ActualBoardwalk"||tag=="WetPavement")yield return Capture("Surface"+tag,.08f);
                }
                FootstepSurfaceChecks.Run();
                Debug.Log("Footstep surface smoke PASS: seven actual ground cues and real spatial sources, fair hearing contrast, blocked movement and frame cadence");inRun=false;RequestOrderlyExit();yield break;
            }
            if(staggeredFeederSmoke)
            {
                void Require(bool ok,string why){if(ok)return;Debug.LogError("Staggered feeder smoke failed: "+why);inRun=false;RequestOrderlyExit(1);throw new System.InvalidOperationException(why);}
                var g=new Expedition{day=31,minutes=415,scares=false,silence=999};g.enemies.Clear();g.camp.nextRaid=999;
                var ash=g.ByKey(19);var willow=g.ByKey(43);var oven=ash.Find(Fixture.Oven);var panel=ash.Find(Fixture.Panel);
                void At(Fitting f){g.X=g.CameraX=f.X+1.1f;g.Z=g.CameraZ=f.Z;g.level=f.house.Level;g.Plant();g.Refresh(true);g.Travel(0);}
                At(oven);Enter(g);g.minutes=415;g.bag.AddFish(g.MealNow+300);g.bag.AddVenison(g.MealNow+300);
                int food=g.bag.Count(Item.Food);float now=g.MealNow;
                foreach(string action in new[]{"Cook","Cook fish","Cook game"})g.Act(oven,action);
                Require(g.MealNow==now&&g.bag.Count(Item.Food)==food&&g.bag.Count(Item.Fish)==1&&g.bag.Count(Item.Venison)==1,"no actual recipe consumes food before interrupted feeder");
                g.minutes=410;g.clockResidual=0;g.Act(oven,"Cook");Require(g.minutes==420&&!ash.Power&&panel.state.on&&willow.Power&&g.bag.Count(Item.Ration)==1,"actual ten-minute cook finishes precisely at local outage");
                // The corner breaker is mounted beside the fridge. Stand on an actual
                // unobstructed interior tile with the same visible interaction used by players.
                bool ApproachPanel(Fitting f)
                {
                    for(float radius=.65f;radius<1.9f;radius+=.15f)for(int k=0;k<24;k++)
                    {
                        float a=k*Mathf.PI/12;float x=f.X+radius*Mathf.Cos(a),z=f.Z+radius*Mathf.Sin(a);
                        if(!f.house.Contains(x,z))continue;
                        g.X=g.CameraX=x;g.Z=g.CameraZ=z;g.level=f.house.Level;g.Plant();g.Refresh(true);g.Travel(0);
                        if(g.obstacles.Exists(o=>o.Overlaps(x,z))||!g.Revealed(f.house,f.X,f.Z))continue;
                        Present();if(choices.Contains(f))return true;
                    }
                    return false;
                }
                Require(ApproachPanel(panel),"actual reachable local breaker available");yield return null;choice=choices.IndexOf(panel);context=true;yield return null;
                bool old=prefs.vi;prefs.vi=true;yield return Capture("LocalFeederOutageVI",.12f);prefs.vi=old;context=false;
                Require(g.LocalMainsNextTime(panel)=="09:00","actual local recovery time");
                g.Act(panel,"Switch off");g.Advance(120);Require(ash.MainsAvailable&&!ash.Power&&!panel.state.on,"returned supply cannot flip actual manual breaker");
                g.Act(panel,"Switch on");Require(ash.Power,"actual breaker restores power");
                g.minutes=780;g.clockResidual=0;Require(ash.Power&&!willow.Power&&willow.Find(Fixture.Panel).state.on,"different actual homes stagger independent grids");Require(ApproachPanel(willow.Find(Fixture.Panel)),"actual reachable Willow breaker");choice=choices.IndexOf(willow.Find(Fixture.Panel));context=true;yield return null;yield return Capture("WillowFeederLaterOutage",.12f);context=false;
                string path=Path.Combine(output,"staggered-feeder-smoke-save.json");
                try{Require(SaveSlots.Write(path,g),"actual disposable save");var copy=SaveSlots.Read(path);Require(copy!=null&&copy.ByKey(19).Power&&!copy.ByKey(43).Power,"actual clock derives independent local feeder after save");}finally{if(File.Exists(path))File.Delete(path);}
                Debug.Log("Staggered feeder smoke PASS: actual ordinary residential powers and cooking boundary, bilingual local panel, manual switch and save");inRun=false;RequestOrderlyExit();yield break;
            }
            if(appleFreshnessSmoke)
            {
                void Require(bool ok,string why){if(ok)return;Debug.LogError("Apple freshness smoke failed: "+why);inRun=false;RequestOrderlyExit(1);throw new System.InvalidOperationException(why);}
                var g=new Expedition{scares=false,silence=999,minutes=750};g.enemies.Clear();g.camp.nextRaid=99;
                var fridge=g.shelter.Find(Fixture.Fridge);var panel=g.shelter.Find(Fixture.Panel);
                void At(Fitting f){g.X=g.CameraX=f.X;g.Z=g.CameraZ=f.Z+.65f;g.Plant();g.Refresh(true);g.Travel(0);}
                At(panel);g.Act(panel,"Switch on");At(fridge);Enter(g);
                float stale=g.MealNow-1;Require(g.bag.AddApple(stale),"stale old apple fixture");
                int slot=System.Array.FindIndex(g.bag.ids,id=>id==(int)Item.Apple);g.hunger=60;g.thirst=50;Show(ScreenMode.Pack);selected=slot;UseItem(slot);
                Require(g.bag.Count(Item.Apple)==1&&g.hunger==60&&g.thirst==50&&g.notice=="Apple spoiled • cannot eat","stale fruit refused with no nutrition or inventory mutation");
                Require(g.bag.AddApple(g.MealNow+Expedition.AppleLifetime)&&g.bag.FreshAppleCount(g.MealNow)==1,"mixed actual separate deadlines");
                selected=slot;yield return Capture("AppleMixedFreshness",.12f);bool old=prefs.vi;prefs.vi=true;yield return Capture("AppleMixedFreshnessVI",.12f);prefs.vi=old;
                UseItem(slot);Require(g.bag.Count(Item.Apple)==1&&g.bag.FreshAppleCount(g.MealNow)==0&&g.hunger==42&&g.thirst==43,"only eligible apple consumed with actual nutrition");
                Show(ScreenMode.Play);float fresh=g.MealNow+120;g.bag.AddApple(fresh);g.Act(fridge,"Open");g.Act(fridge,"Store chilled food",slot);g.Act(fridge,"Store chilled food",slot);g.Act(fridge,"Close");
                int cs=System.Array.FindIndex(g.coldStorage.ids,id=>id==(int)Item.Apple);g.Advance(40);
                Require(g.coldStorage.AppleDeadline(cs)==stale&&Mathf.Abs(g.coldStorage.mealDeadlines[cs*4+1]-fresh-20)<.02f&&g.coldStorage.FreshAppleCount(g.MealNow)==1,"actual fridge preserves stale and slows fresh fruit age");
                string path=Path.Combine(output,"apple-freshness-smoke-save.json");
                try{Require(SaveSlots.Write(path,g),"actual disposable save");var copy=SaveSlots.Read(path);Require(copy!=null&&copy.coldStorage.AppleDeadline(cs)==stale&&copy.coldStorage.FreshAppleCount(copy.MealNow)==1,"actual cold fruit age persists");}finally{if(File.Exists(path))File.Delete(path);}
                var hen=OrchardHenChecks.At();hen.henWater=1440;hen.bag.AddApple(hen.MealNow-1);Enter(hen);zoom=4.5f;
                yield return KeyTap(Key.E);Require(!hen.HenActionBusy&&hen.henReportStatus==0&&hen.notice=="Need one fresh apple","spoiled fruit cannot feed hen or fake Rowan mission");
                hen.bag.AddApple(hen.MealNow+Expedition.AppleLifetime);yield return KeyUntil(Key.E,()=>hen.HenActionBusy);Require(hen.HenActionBusy,"actual eligible fruit starts hen care");
                yield return WaitObserved(()=>!hen.HenActionBusy,15,"paid fresh apple care");
                Require(!hen.HenActionBusy&&hen.HenCaredFor&&hen.henReportStatus==Expedition.HenReportCaring&&hen.bag.Count(Item.Apple)==1&&hen.bag.FreshAppleCount(hen.MealNow)==0,"actual paid fresh fruit triggers Rowan, stale remains");
                yield return Capture("FreshAppleRealHenCare",.12f);
                Debug.Log("Apple freshness smoke PASS: actual selective consumption, bilingual mixed fruit, powered fridge, save and genuine hen care");inRun=false;RequestOrderlyExit();yield break;
            }
            if(orchardHenReportSmoke)
            {
                void Require(bool ok,string why){if(ok)return;Debug.LogError("Orchard hen report smoke failed: "+why);inRun=false;RequestOrderlyExit(1);throw new System.InvalidOperationException(why);}
                var g=OrchardHenChecks.At();g.camp.nextRaid=99;g.bag.AddApple(g.MealNow+Expedition.AppleLifetime);g.bag.Add(Item.Water);g.bag.Add(Item.Wood);Enter(g);zoom=5.0f;
                void Use(){g.Step(0,0,false,false,true,.05f);Require(g.HenActionBusy,"real timed action");for(int i=0;i<150&&g.HenActionBusy;i++)g.Step(0,0,false,false,false,.05f);Require(!g.HenActionBusy,"real timed action completed");}
                Use();Require(g.henReportStatus==0,"paid feed alone does not trigger report");
                OrchardHenChecks.Stand(g,OrchardHen.WaterTask);Use();
                Require(g.henReportStatus==Expedition.HenReportCaring&&g.tracking==0&&g.henReportCareAt>0,"actual paid care opens optional event without automatic tracking");
                Show(ScreenMode.Journal);yield return null;yield return null;
                Require(chroniclePage&&chronicleChoice==21,"real Chronicle opens new discovered event");
                bool old=prefs.vi;prefs.vi=true;yield return Capture("OrchardMealTriggerVI",.12f);prefs.vi=old;
                Require(g.TrackHenReport()&&g.tracking==Expedition.HenReportTracking,"explicit actual track");
                Show(ScreenMode.Map);CenterMap(OrchardHen.X,OrchardHen.Z);yield return Capture("OrchardMealActualMap",.12f);
                Show(ScreenMode.Play);g.Advance(1220);Require(g.henReportStatus==Expedition.HenReportEgg&&g.henEggs==1,"new genuine egg advances event");
                OrchardHenChecks.Stand(g,OrchardHen.CookTask);Use();Require(g.henReportStatus==Expedition.HenReportCooked&&g.bag.Count(Item.Ration)==1,"actual egg and plank produce real meal and return-ready report");
                Require(g.FileHenReport()=="Meet Rowan safely at his open stall after cooking","remote report refused");
                for(int i=0;i<40&&!g.TradeHours;i++)g.Advance(25);
                Require(g.TradeHours,"actual dry daytime trading window");
                g.X=g.CameraX=OrchardTrade.X-1.65f;g.Z=g.CameraZ=OrchardTrade.Z;g.Plant();g.Refresh(true);g.Travel(0);g.enemies.Clear();
                for(int i=0;i<400&&!g.CanTrade;i++)g.Step(0,0,false,false,false,.05f);
                Require(g.CanTrade&&g.HenReportReady,"actual reachable safe open Rowan stall: "+g.TradePrompt);
                int points=g.MissionSkillPoints,trust=g.traderTrust,meal=g.bag.Count(Item.Ration);float before=g.MealNow;
                Require(g.FileHenReport()=="Orchard meal report filed"&&g.henReportStatus==Expedition.HenReportFiled&&g.MissionSkillPoints==points&&g.traderTrust==trust&&g.bag.Count(Item.Ration)==meal&&g.MealNow==before,"actual historical record no fabricated rewards or duplicate items");
                Show(ScreenMode.Journal);yield return null;chroniclePage=true;chronicleChoice=21;yield return Capture("OrchardMealHistoricalFiled",.12f);
                string path=Path.Combine(output,"rowan-orchard-report-smoke-save.json");
                try{Require(SaveSlots.Write(path,g),"disposable save");var copy=SaveSlots.Read(path);Require(copy!=null&&copy.henReportStatus==Expedition.HenReportFiled&&copy.FileHenReport()=="Orchard meal report already filed","actual file and timestamp survives, no repeat");}finally{if(File.Exists(path))File.Delete(path);}
                Debug.Log("Orchard hen report smoke PASS: real paid trigger and new egg/cook, actual bilingual Chronicle and explicit map, physical Rowan report and no fake reward");inRun=false;RequestOrderlyExit();yield break;
            }
            if(infectedTemperamentSmoke)
            {
                void Require(bool ok,string why){if(ok)return;Debug.LogError("Infected temperament smoke failed: "+why);inRun=false;RequestOrderlyExit(1);throw new System.InvalidOperationException(why);}
                var persistent=InfectedTemperamentChecks.CueRoad(3,out var patient);persistent.Noise(11,21,3.5f,"step");
                Require(patient.tx==8&&patient.tz==16&&patient.variant==InfectedVariant.Classic,"actual ordinary persistent actor keeps stronger accepted cue");
                persistent.CameraX=patient.x;persistent.CameraZ=patient.z;Enter(persistent);zoom=4.5f;yield return Capture("PersistentInfectedActualCue",.12f);
                var distractible=InfectedTemperamentChecks.CueRoad(6,out var brief);distractible.Noise(11,21,3.5f,"step");
                Require(brief.tx==11&&brief.tz==21&&brief.variant==InfectedVariant.Classic,"same-kind distractible actor follows other actually audible cue");
                distractible.CameraX=brief.x;distractible.CameraZ=brief.z;Enter(distractible);yield return Capture("DistractibleInfectedActualCue",.12f);
                var steady=InfectedTemperamentChecks.CueRoad(1,out var normal);steady.Noise(11,21,3.5f,"step");Require(normal.tz==16,"steady old threshold preserved");
                int longSearch=InfectedTemperamentChecks.LostSight(3),normalSearch=InfectedTemperamentChecks.LostSight(1),shortSearch=InfectedTemperamentChecks.LostSight(6);
                Require(longSearch>normalSearch&&normalSearch>shortSearch&&longSearch<=111&&shortSearch>=89,"actual last seen search time different, bounded and no hidden target");
                InfectedTemperamentChecks.WalkingPaces();
                Debug.Log("Infected temperament smoke PASS: actual same-kind competing sound commitments and bounded real last-sight memory "+longSearch+"/"+normalSearch+"/"+shortSearch);inRun=false;RequestOrderlyExit();yield break;
            }
            if(palisadeBracingSmoke)
            {
                void Require(bool ok,string why){if(ok)return;Debug.LogError("Palisade bracing smoke failed: "+why);inRun=false;RequestOrderlyExit(1);throw new System.InvalidOperationException(why);}
                var g=new Expedition{scares=false,silence=999,minutes=450};g.enemies.Clear();g.Refresh(true);g.Claim();g.Claim();g.camp.nextRaid=99;g.locker.Add(Item.Wood,6);g.locker.Add(Item.Parts,3);
                void At(float x,float z){g.X=g.CameraX=x;g.Z=g.CameraZ=z;g.level=0;g.Refresh(true);g.Plant();}
                At(-2,-6);var fence=new Installation{kind=Facility.Fence,bay=0};Require(g.CheckSite(fence)==""&&g.PlaceSite(fence).StartsWith("Materials committed"),"actual viable financed placement");
                g.Construct(fence,"Work");g.Construct(fence,"Work");Require(fence.Ready&&fence.hp==100,"actual original fence built");
                At(0,0);Require(g.CheckBrace(fence)=="Stand beside the actual palisade","remote improvement refused");
                At(-4.6f,-7);Enter(g);zoom=6.4f;Require(g.CheckBrace(fence)=="","actual reachable side");
                Show(ScreenMode.Camp);section=1;bay=0;yield return Capture("PalisadeBracePreview",.12f);
                bool old=prefs.vi;prefs.vi=true;yield return Capture("PalisadeBracePreviewVI",.12f);prefs.vi=old;
                int wood=g.locker.Count(Item.Wood),parts=g.locker.Count(Item.Parts);float before=g.MealNow;var bounds=fence.Bounds;
                Require(g.Construct(fence,Expedition.BraceAction)=="Cross-bracing installed"&&fence.braced&&fence.hp==140&&fence.MaxHealth==140&&g.locker.Count(Item.Wood)==wood-2&&g.locker.Count(Item.Parts)==parts-1&&Mathf.Abs(g.MealNow-before-20)<.01f,"actual finite structural reinforcement");
                Require(fence.Bounds.w==bounds.w&&fence.Bounds.d==bounds.d,"same physical collision footprint");
                Show(ScreenMode.Play);Present();yield return null;
                Require(yard[0]!=null&&System.Array.FindAll(yard[0].GetComponentsInChildren<Transform>(),t=>t.name=="Installed palisade cross-brace").Length==2,"two actual rendered wood braces");
                yield return Capture("PalisadeActualCrossBracing",.12f);
                string path=Path.Combine(output,"palisade-bracing-smoke-save.json");
                try{Require(SaveSlots.Write(path,g),"actual disposable save");var copy=SaveSlots.Read(path);Require(copy!=null&&copy.camp.At(0).braced&&copy.camp.At(0).MaxHealth==140,"actual brace survives save");}finally{if(File.Exists(path))File.Delete(path);}
                before=g.MealNow;Require(g.Construct(fence,Expedition.BraceAction)=="Already cross-braced"&&g.MealNow==before,"no duplicate improvement");
                Show(ScreenMode.Camp);section=1;bay=0;yield return Capture("ActualPalisadeReclaimOptions",.12f);
                prefs.vi=true;yield return Capture("ActualPalisadeReclaimVI",.12f);prefs.vi=old;
                wood=g.locker.Count(Item.Wood);before=g.MealNow;
                Require(g.Construct(fence,Expedition.ReclaimAction)=="Structure reclaimed • 1 plank"&&g.camp.At(0)==null&&g.locker.Count(Item.Wood)==wood+1&&g.MealNow==before+10,"actual finite reclaimed braced fence, no extra bracing refund");
                Show(ScreenMode.Play);Present();yield return null;
                Require(yard[0]==null&&!g.obstacles.Exists(o=>o.Overlaps(bounds.x,bounds.z)),"actual geometry and collision released");
                yield return Capture("ActualReclaimedPalisadeSpace",.12f);
                At(-2,-6);var garden=new Installation{kind=Facility.Garden,bay=0};
                Require(g.CheckSite(garden)=="","real new garden placement now available");
                var weathered=PalisadeWeatherChecks.Aged(out var worn);weathered.Advance(7*1440);Enter(weathered);zoom=4.25f;
                Require(CampConstructionAppearance.Look(worn)==CampBuildLook.Worn,"actual elapsed rain wear changes physical wood finish");
                yield return Capture("PalisadeActualWeatheredTimber",.12f);
                Require(worn.weatherDamage>0&&worn.hp<worn.MaxHealth,"actual sustained rain caused bounded physical wear");
                Show(ScreenMode.Camp);section=1;bay=worn.bay;yield return null;
                yield return Capture("PalisadeActualWeatherWearEN",.12f);prefs.vi=true;yield return Capture("PalisadeActualWeatherWearVI",.12f);prefs.vi=old;
                PalisadeWeatherChecks.Run();
                Debug.Log("Palisade bracing smoke PASS: actual viable placement, bilingual cost, finite improvement, actual wood beams, unchanged footprint and save");inRun=false;RequestOrderlyExit();yield break;
            }
            if(seasonalGardenSmoke)
            {
                void Require(bool ok,string why){if(ok)return;Debug.LogError("Seasonal garden smoke failed: "+why);inRun=false;RequestOrderlyExit(1);throw new System.InvalidOperationException(why);}
                var g=new Expedition{day=137,minutes=740,scares=false,silence=999};g.enemies.Clear();g.camp.claimed=true;g.camp.nextRaid=int.MaxValue;g.camp.seeds=4;
                var corn=new Installation{kind=Facility.Garden,bay=0,soil=100};var cabbage=new Installation{kind=Facility.Garden,bay=1,soil=100};g.camp.sites.Add(corn);g.camp.sites.Add(cabbage);
                Require(g.Tend(corn,4,"Plant").StartsWith("Planted")&&g.Tend(cabbage,5,"Plant").StartsWith("Planted")&&g.camp.seeds==2,"actual two seedlings cost finite seeds");
                corn.wet=cabbage.wet=100;Enter(g);float a=corn.growth,b=cabbage.growth;g.Advance(60);
                Require((corn.growth-a)*Seed.All[4].hours<(cabbage.growth-b)*Seed.All[5].hours&&corn.growth>0&&cabbage.growth>0,"actual cold-tolerant crop growth differs, both viable");
                Require(CountySeasons.GardenGrowthRate(1,4)==1&&CountySeasons.GardenGrowthRate(137,4)<CountySeasons.GardenGrowthRate(137,5),"original first fortnight rate preserved");
                Show(ScreenMode.Camp);section=2;bay=0;yield return Capture("WinterCornActualForecast",.12f);
                bay=1;bool old=prefs.vi;prefs.vi=true;yield return Capture("WinterCabbageActualForecastVI",.12f);prefs.vi=old;
                string path=Path.Combine(output,"seasonal-garden-smoke-save.json");
                try{Require(SaveSlots.Write(path,g),"actual disposable save");var copy=SaveSlots.Read(path);Require(copy!=null&&Mathf.Abs(copy.camp.At(1).growth-cabbage.growth)<.0001f&&Mathf.Abs(copy.GardenForecastHours(copy.camp.At(1),5)-g.GardenForecastHours(cabbage,5))<.001f,"actual seasonal progress and forecast restore");}finally{if(File.Exists(path))File.Delete(path);}
                var late=CountySeasonChecks.RipeGarden(out var ripe);late.Advance(2880);Enter(late);
                Require(ripe.HarvestLoss==1&&ripe.ProjectedYield(1)==Seed.All[1].yield-1,"actual overlooked ripe crop reduces the harvest");
                Show(ScreenMode.Camp);section=2;bay=ripe.bay;prefs.vi=false;yield return Capture("ActualLateHarvestEN",.12f);prefs.vi=true;yield return Capture("ActualLateHarvestVI",.12f);prefs.vi=old;
                int oldFood=late.locker.Count(Item.Food);Require(late.Tend(ripe,1,"Harvest").StartsWith("Stored")&&late.locker.Count(Item.Food)==oldFood+Seed.All[1].yield-1,"actual usable diminished crop");
                Debug.Log("Seasonal garden smoke PASS: actual finite planting, real winter growth differences, bilingual crop forecast and save");inRun=false;RequestOrderlyExit();yield break;
            }
            if(fortInteriorDressingSmoke)
            {
                void Require(bool ok,string why){if(ok)return;Debug.LogError("Fort interior dressing smoke failed: "+why);inRun=false;RequestOrderlyExit(1);throw new System.InvalidOperationException(why);}
                var g=new Expedition{scares=false,silence=999,minutes=800};g.enemies.Clear();g.camp.nextRaid=99;
                void At(float x,float z){g.X=g.CameraX=x;g.Z=g.CameraZ=z;g.Plant();g.Refresh(true);g.Travel(0);g.enemies.Clear();}
                var barracks=g.ByKey(Parcel.MilitaryBarracks);var aid=g.ByKey(Parcel.MilitaryAidStore);At(barracks.x,barracks.z);Enter(g);zoom=7.4f;Present();yield return null;
                Require(chunks.ContainsKey(barracks.id),"actual streamed detailed barracks");
                var fortChunk=chunks[barracks.id];
                Require(fortChunk.roof.name=="FortPrefabRoof.0"&&fortChunk.walls.Count==barracks.walls.Count&&fortChunk.walls.TrueForAll(t=>t.name=="FortPrefabWall.0")&&
                    fortChunk.props.Exists(p=>p.o.kind==Fixture.Door&&p.model.name=="FortPublicDoor.0")&&fortChunk.props.Exists(p=>p.o.kind==Fixture.Window&&p.model.name=="FortOrdinaryWindow.0")&&
                    fortChunk.tiles&&fortChunk.tiles.GetComponent<Renderer>().sharedMaterial.name=="FortUtilityFloor","actual original prefab geometry and institutional floor on original compound footprint");
                var beds=chunks[barracks.id].props.FindAll(p=>p.o.kind==Fixture.Bed&&p.fortDressing!=null);
                Require(beds.Count==6&&beds.TrueForAll(p=>p.model.name=="FortBarracksBunk.0"),"six actual original relief compound bunks with distinct personal belongings");
                var oldRoots=new System.Collections.Generic.List<Transform>();
                var arrangements=new System.Collections.Generic.HashSet<string>();
                foreach(var p in beds)
                {
                    var names=new System.Collections.Generic.List<string>();foreach(Transform child in p.fortDressing)names.Add(child.name);
                    Require(p.fortDressing.parent==p.model&&p.fortDressing.GetComponentsInChildren<Collider>(true).Length==0&&p.o.state.stock==0,"actual personal detail attached without loot or collision");
                    arrangements.Add(string.Join("/",names));oldRoots.Add(p.fortDressing);
                }
                Require(arrangements.Count==6,"six individual arrangements");g.noticeTime=0;yield return Capture("FortBarracksPersonalBelongings",.12f);
                At(aid.x,aid.z);Present();yield return null;
                Require(chunks.ContainsKey(aid.id),"actual streamed aid store");
                Require(chunks[aid.id].tiles&&chunks[aid.id].tiles.GetComponent<Renderer>().sharedMaterial.name=="FortAidFloor","actual separate cleanable humanitarian aid floor");
                var dressed=chunks[aid.id].props.FindAll(p=>p.fortDressing!=null);
                Require(dressed.Count==3&&dressed.FindAll(p=>p.o.kind==Fixture.Bed&&p.model.name=="FortAidCot.0").Count==2&&dressed.FindAll(p=>p.o.kind==Fixture.Desk&&p.model.name=="FortWorkDesk.0"&&p.moving.name=="DrawerFortDesk.0").Count==1&&aid.Find(Fixture.Medicine).state.stock==4,"actual two cots and one desk, untouched supplies");
                Require(chunks[aid.id].props.Exists(p=>MilitaryCompoundAppearance.AidCabinet(p.o)&&p.model.name=="MedicalCabinet.0"&&p.moving.name=="MedicalCabinetDoor.0"),"actual relief aid cabinet retains original bandage stock");
                foreach(var p in dressed)Require(p.fortDressing.parent==p.model&&p.fortDressing.GetComponentsInChildren<Collider>(true).Length==0,"actual aid props no collision");
                g.noticeTime=0;yield return Capture("FortAidStorePersonalBelongings",.12f);
                At(0,0);Present();yield return null;yield return null;
                Require(oldRoots.TrueForAll(t=>!t)&&!chunks.ContainsKey(barracks.id),"actual stream release cleans old personal details");
                At(barracks.x,barracks.z);Present();yield return null;
                Require(chunks[barracks.id].props.FindAll(p=>p.fortDressing!=null).Count==7,"actual six bunks and desk reload without duplicate or stale roots");
                Debug.Log("Fort interior dressing smoke PASS: six actual individual bunks, four aid furnishings, no loot/colliders and stream cleanup");inRun=false;RequestOrderlyExit();yield break;
            }
            if(playerMoodSmoke)
            {
                void Require(bool ok,string why){if(ok)return;Debug.LogError("Player mood smoke failed: "+why);inRun=false;RequestOrderlyExit(1);throw new System.InvalidOperationException(why);}
                var g=new Expedition{scares=false,silence=999,minutes=750,playerBoredom=78};g.enemies.Clear();g.camp.nextRaid=99;g.bag.Add(Item.Journal);
                Enter(g);Show(ScreenMode.Record);skillsOpen=false;float before=g.MealNow,bored=g.playerBoredom;
                yield return Capture("PlayerMoodBeforeReading",.12f);bool old=prefs.vi;prefs.vi=true;yield return Capture("PlayerMoodBeforeReadingVI",.12f);prefs.vi=old;
                Require(Mathf.Abs(g.MealNow-before)<.001f&&Mathf.Abs(g.playerBoredom-bored)<.001f,"real Survivor UI pauses clock and mood");
                Require(g.ReadForComfort()=="Reading eased your boredom"&&Mathf.Abs(g.MealNow-before-15)<.01f&&Mathf.Abs(g.playerBoredom-bored+35)<.01f&&g.bag.Count(Item.Journal)==1,"actual held book and fifteen minutes relieve bounded mood with no consumed book");
                before=g.MealNow;Require(g.ReadForComfort()=="Already read for comfort today"&&g.MealNow==before,"actual once-per-day no repeated relief");
                yield return Capture("PlayerMoodAfterReading",.12f);
                string path=Path.Combine(output,"player-mood-smoke-save.json");
                try{Require(SaveSlots.Write(path,g),"actual disposable save");var copy=SaveSlots.Read(path);Require(copy!=null&&copy.moodReadDay==g.day&&Mathf.Abs(copy.playerBoredom-g.playerBoredom)<.001f&&copy.ReadForComfort()=="Already read for comfort today","actual save preserves mood and cooldown");}finally{if(File.Exists(path))File.Delete(path);}
                Debug.Log("Player mood smoke PASS: actual bilingual Survivor mood, no paused clock, finite held reading and daily save guard");inRun=false;RequestOrderlyExit();yield break;
            }
            if(orchardHenSmoke)
            {
                void Require(bool ok,string why){if(ok)return;Debug.LogError("Orchard hen smoke failed: "+why);inRun=false;RequestOrderlyExit(1);throw new System.InvalidOperationException(why);}
                var g=OrchardHenChecks.At();g.camp.nextRaid=99;int apples=g.bag.Count(Item.Apple),water=g.bag.Count(Item.Water),wood=g.bag.Count(Item.Wood);
                g.bag.AddApple(g.MealNow+Expedition.AppleLifetime);g.bag.Add(Item.Water);g.bag.Add(Item.Wood);Enter(g);zoom=4.35f;
                Require(GameObject.Find("Living orchard hen")!=null&&g.henEggs==0,"actual living physical hen, no free eggs");
                yield return Capture("OrchardHenBeforeCare",.12f);
                yield return KeyUntil(Key.E,()=>g.HenActionBusy);Require(g.HenActionBusy,"actual E starts feeding");
                yield return WaitObserved(()=>!g.HenActionBusy,15,"orchard hen feeding");
                Require(!g.HenActionBusy&&g.henFeed>1430&&g.bag.Count(Item.Apple)==apples&&GameObject.Find("Visible paid feed")!=null,"actual finite apple and visible feed");
                OrchardHenChecks.Stand(g,OrchardHen.WaterTask);Present();yield return null;
                yield return KeyUntil(Key.E,()=>g.HenActionBusy);Require(g.HenActionBusy,"actual E starts watering");
                yield return WaitObserved(()=>!g.HenActionBusy,15,"orchard hen watering");
                Require(!g.HenActionBusy&&g.HenCaredFor&&g.bag.Count(Item.Water)==water&&GameObject.Find("Visible paid water")!=null,"actual finite water and visible basin");
                yield return Capture("OrchardHenCareCompleted",.12f);
                g.Advance(1220);Present();yield return null;Require(g.health>0&&g.henEggs==1&&GameObject.Find("Visible laid orchard egg 0")!=null,"actual dated care yields one physically visible egg");
                OrchardHenChecks.Stand(g,OrchardHen.CookTask);Present();yield return null;
                bool old=prefs.vi;prefs.vi=true;yield return Capture("OrchardEggReadyVI",.12f);prefs.vi=old;int meals=g.bag.Count(Item.Ration);
                yield return KeyUntil(Key.E,()=>g.HenActionBusy);Require(g.HenActionBusy,"actual E starts cooking egg");
                yield return WaitObserved(()=>!g.HenActionBusy,18,"orchard hen egg cooking");
                Present();yield return null;Require(!g.HenActionBusy&&g.henEggs==0&&g.bag.Count(Item.Wood)==wood&&g.bag.Count(Item.Ration)==meals+1&&GameObject.Find("Visible laid orchard egg 0")==null,"actual finite egg and fuel, real meal and empty nest");
                yield return Capture("OrchardHenCookedMeal",.12f);
                g.minutes=310;g.clockResidual=0;
                for(int i=0;i<100;i++)g.Step(0,0,false,false,false,.05f);
                Present();yield return null;
                Require(g.HenAtRoost&&!g.henPecking&&GameObject.Find("Hen roost rain cover")!=null,"actual hen shelters inside rendered lean-to");
                yield return Capture("OrchardHenNightRoost",.12f);
                OrchardHenChecks.SeasonalRoost();OrchardHenChecks.Husbandry();OrchardHenChecks.HenAlarmChecks();
                Require(sounds.HenClip(true).length>sounds.HenClip(false).length,"actual distinct bounded status sound assets");
                Require(g.SkillXP(PlayerSkill.Husbandry)==2,"actual timed care awards independent practice");
                Show(ScreenMode.Play);yield return KeyUntil(Key.H,()=>mode==ScreenMode.Record);skillsOpen=true;yield return null;
                practiceGuideOpen=true;practiceGuideSkill=PlayerSkill.Husbandry;yield return null;yield return Capture("HusbandryPracticeEN",.12f);
                prefs.vi=true;yield return Capture("HusbandryPracticeVI",.12f);prefs.vi=old;
                Debug.Log("Orchard hen smoke PASS: actual physical animal, real timed E care and visible resources, finite dated egg and cooking");inRun=false;RequestOrderlyExit();yield break;
            }
            if(residentialMainsSmoke)
            {
                void Require(bool ok,string why){if(ok)return;Debug.LogError("Residential mains smoke failed: "+why);inRun=false;RequestOrderlyExit(1);throw new System.InvalidOperationException(why);}
                var g=new Expedition{scares=false,silence=999,day=15,minutes=1070};g.enemies.Clear();g.camp.nextRaid=99;
                var panel=g.shelter.Find(Fixture.Panel);var lamp=g.shelter.Find(Fixture.Lamp);var oven=g.shelter.Find(Fixture.Microwave);
                void At(Fitting f){g.X=g.CameraX=f.X+(f.X>0?-.55f:.55f);g.Z=g.CameraZ=f.Z;g.Plant();g.Refresh(true);g.Travel(0);}
                At(panel);g.Act(panel,"Switch on");At(lamp);g.Act(lamp,"Switch on");
                float start=g.MealNow;Require(g.coldStorage.AddFish(start+200)&&g.coldStorage.AddMeal(start+15),"two actual cold stored foods");
                Enter(g);Present();yield return null;
                var lampProp=chunks[g.shelter.id].props.Find(p=>p.o==lamp);
                Require(g.ShelterMainsAvailable&&g.ColdStorageCooling&&lampProp!=null&&lampProp.bulb.enabled,"actual powered lamp and refrigerator before outage; mains="+g.ShelterMainsAvailable+" fridge="+g.ColdStorageCooling+" lampSwitch="+lamp.state.on+" indoors="+g.Indoors+" render="+(lampProp!=null&&lampProp.bulb.enabled));
                g.Advance(5);At(oven);g.bag.AddFish(g.MealNow+120);g.bag.AddVenison(g.MealNow+120);
                float prior=g.MealNow;g.Act(oven,"Cook fish");Require(g.notice=="Power will fail before cooking finishes"&&g.MealNow==prior&&g.bag.Count(Item.Fish)==1,"pending actual outage interrupts recipe before inputs spent");
                g.Act(oven,"Cook game");Require(g.MealNow==prior&&g.bag.Count(Item.Venison)==1,"venison also blocked by pending outage");
                g.Advance(5);At(panel);Present();yield return null;
                Require(!g.ShelterMainsAvailable&&panel.state.on&&!g.ColdStorageCooling&&!lampProp.bulb.enabled&&g.ShelterNextMainsTime=="20:00","actual circuit off despite unchanged switch and actual light");
                Require(choices.Contains(panel),"actual panel nearby");choice=choices.IndexOf(panel);context=true;yield return null;yield return Capture("RollingMainsOutage",.12f);
                bool old=prefs.vi;prefs.vi=true;yield return Capture("RollingMainsOutageVI",.12f);prefs.vi=old;context=false;
                g.Advance(130);Present();yield return null;
                float expectedCold=start+200+.5f*(10+Mathf.Max(0,g.minutes-1200));
                Require(g.ShelterMainsAvailable&&lampProp.bulb.enabled&&g.ColdStorageCooling&&Mathf.Abs(g.coldStorage.FishDeadline(0)-expectedCold)<.15f&&g.coldStorage.FreshMeals(1,g.MealNow)==0,"real outage/recovery only chills powered intervals and no stale revival; current="+g.minutes+" actual="+g.coldStorage.FishDeadline(0)+" expected="+expectedCold);
                yield return Capture("RollingMainsRestored",.12f);
                g.Act(panel,"Switch off");Require(!g.shelter.Power&&!g.ColdStorageCooling&&g.ShelterMainsAvailable,"manual switch independent of grid");
                string path=Path.Combine(output,"residential-mains-smoke-save.json");
                try{Require(SaveSlots.Write(path,g),"actual disposable save");var copy=SaveSlots.Read(path);Require(copy!=null&&copy.ShelterMainsAvailable&&!copy.shelter.Power&&!copy.ColdStorageCooling,"actual restore time derived and manual breaker preserved");}finally{if(File.Exists(path))File.Delete(path);}
                Debug.Log("Residential mains smoke PASS: clock-based outage, real lamp/oven/fridge, exact cold aging, bilingual breaker and save");inRun=false;RequestOrderlyExit();yield break;
            }
            if(venisonFreshnessSmoke)
            {
                void Require(bool ok,string why){if(ok)return;Debug.LogError("Venison freshness smoke failed: "+why);inRun=false;RequestOrderlyExit(1);throw new System.InvalidOperationException(why);}
                var g=new Expedition{scares=false,silence=999,minutes=750};g.enemies.Clear();g.camp.nextRaid=99;
                var fridge=g.shelter.Find(Fixture.Fridge);var panel=g.shelter.Find(Fixture.Panel);var oven=g.shelter.Find(Fixture.Microwave);
                void At(Fitting f){g.X=g.CameraX=f.X;g.Z=g.CameraZ=f.Z+.65f;g.Plant();g.Refresh(true);g.Travel(0);}
                At(panel);g.Act(panel,"Switch on");At(fridge);Enter(g);
                float stale=g.MealNow-1,fresh=g.MealNow+120;Require(g.bag.AddVenison(stale)&&g.bag.AddVenison(fresh),"two own-age raw venison portions");
                int slot=System.Array.FindIndex(g.bag.ids,id=>id==(int)Item.Venison);
                Show(ScreenMode.Pack);selected=slot;Require(g.bag.FreshVenison(slot,g.MealNow)==1,"actual mixed freshness");
                yield return Capture("RawVenisonMixedFreshness",.12f);bool old=prefs.vi;prefs.vi=true;yield return Capture("RawVenisonMixedVI",.12f);prefs.vi=old;Show(ScreenMode.Play);
                g.Act(fridge,"Open");g.Act(fridge,"Store chilled food",slot);g.Act(fridge,"Store chilled food",slot);g.Act(fridge,"Close");
                int cs=System.Array.FindIndex(g.coldStorage.ids,id=>id==(int)Item.Venison);
                Require(g.ColdStorageCooling&&g.coldStorage.Count(Item.Venison)==2&&g.coldStorage.Load==4,"real finite chilly compartment");
                g.Advance(20);Require(g.coldStorage.VenisonDeadline(cs)==stale&&Mathf.Abs(g.coldStorage.mealDeadlines[cs*4+1]-fresh-10)<.02f,"cool extends fresh age only");
                string path=Path.Combine(output,"venison-cold-smoke-save.json");
                try{Require(SaveSlots.Write(path,g),"actual disposable save");var copy=SaveSlots.Read(path);Require(copy!=null&&copy.coldStorage.VenisonDeadline(cs)==stale&&copy.coldStorage.FreshVenisonCount(copy.MealNow)==1,"save preserves mixed cold venison deadlines");}finally{if(File.Exists(path))File.Delete(path);}
                g.Act(fridge,"Open");g.Act(fridge,"Take chilled food",cs);g.Act(fridge,"Take chilled food",cs);
                At(oven);int meals=g.bag.Count(Item.Ration);g.Act(oven,"Cook game");
                Require(g.bag.Count(Item.Ration)==meals+1&&g.bag.Count(Item.Venison)==1&&g.bag.FreshVenisonCount(g.MealNow)==0,"actual oven cooks oldest eligible fresh portion only");
                g.Act(oven,"Cook game");Require(g.notice=="Need venison fresh enough to cook"&&g.bag.Count(Item.Ration)==meals+1,"stale meat cannot freshen");
                yield return Capture("StaleVenisonRefused",.12f);
                Debug.Log("Venison freshness smoke PASS: actual mixed ages, bilingual UI, cold storage, save and finite fresh cooking");inRun=false;RequestOrderlyExit();yield break;
            }
            if(craftingLedgerSmoke)
            {
                void Require(bool ok,string why){if(ok)return;Debug.LogError("Crafting ledger smoke failed: "+why);inRun=false;RequestOrderlyExit(1);throw new System.InvalidOperationException(why);}
                var g=new Expedition{scares=false,silence=999,minutes=750};g.enemies.Clear();g.camp.nextRaid=99;
                void At(float x,float z,int level=0){g.level=level;g.climb=0;g.X=g.CameraX=x;g.Z=g.CameraZ=z;g.Plant();g.Refresh(true);g.Travel(0);}
                At(0,0);g.bag.Add(Item.Cloth);Enter(g);Show(ScreenMode.Pack);work=true;
                yield return Capture("CraftingLedgerBrowse",.12f);
                craftQuery="bandage";craftSelected=craftPage=0;
                Require(CraftingLedger.Search(craftQuery,Tr).Count==1&&g.PreviewCraft(CraftRecipeId.Dressing).Ready,"search actual output and real available dressing");
                yield return Capture("CraftingDressingAvailable",.12f);bool old=prefs.vi;prefs.vi=true;craftQuery="bang gac";craftSelected=craftPage=0;Require(CraftingLedger.Search(craftQuery,Tr).Count==1,"accentless Vietnamese search");
                yield return Capture("CraftingDressingVietnamese",.12f);prefs.vi=old;craftQuery="bandage";
                int before=g.bag.Count(Item.Bandage);float time=g.MealNow;Require(g.ExecuteCraft(CraftRecipeId.Dressing)=="Field dressing prepared"&&g.bag.Count(Item.Bandage)==before+1&&g.bag.Count(Item.Cloth)==0&&Mathf.Abs(g.MealNow-time-8)<.01f,"actual finite dressing and elapsed time");
                Require(!g.PreviewCraft(CraftRecipeId.Dressing).Ready,"missing ingredients block another dressing");yield return Capture("CraftingDressingBlocked",.12f);
                Show(ScreenMode.Play);At(0,-6);Require(g.DrawWater().Contains("Jug")&&g.camp.jug==4,"actual raw water from well");
                Fitting oven=null;foreach(var house in g.parcels){var f=house.Find(Fixture.Oven);if(f!=null&&house.Power){oven=f;break;}}
                Require(oven!=null,"actual powered oven");At(oven.X+1.1f,oven.Z,oven.house.Level);
                Show(ScreenMode.Pack);work=true;craftQuery="raw jug";craftSelected=craftPage=0;
                Require(g.PreviewCraft(CraftRecipeId.TravelWater).Ready,"actual powered oven nearby");yield return Capture("CraftingTravelWater",.12f);
                before=g.bag.Count(Item.Water);time=g.MealNow;Require(g.ExecuteCraft(CraftRecipeId.TravelWater)=="Travel water boiled"&&g.camp.jug==3&&g.bag.Count(Item.Water)==before+1&&Mathf.Abs(g.MealNow-time-10)<.01f,"actual jug water spent and finite water output");
                Show(ScreenMode.Play);var breaker=oven.house.Find(Fixture.Panel);At(breaker.X-.7f,breaker.Z,breaker.house.Level);g.Act(breaker,"Switch off");At(oven.X+1.1f,oven.Z,oven.house.Level);
                Show(ScreenMode.Pack);work=true;craftQuery="raw jug";craftSelected=craftPage=0;Require(!g.PreviewCraft(CraftRecipeId.TravelWater).Ready,"actual power loss blocks water recipe");
                yield return Capture("CraftingTravelWaterBlocked",.12f);
                var spare=new Expedition{scares=false,silence=999,minutes=750};spare.enemies.Clear();spare.bag=new Pack();
                spare.gear[1]=(int)Item.Coat+1;spare.damage[1]=41;spare.bag.Insert(Item.Coat,14);spare.bag.Insert(Item.Coat,91);
                Enter(spare);Show(ScreenMode.Pack);work=true;craftQuery="salvage spare coat";craftSelected=craftPage=0;
                Require(spare.PreviewCraft(CraftRecipeId.SalvageCoat).Ready,"actual spare garments and reachable shelter");yield return Capture("SpareGarmentReclaimEN",.12f);
                prefs.vi=true;craftQuery="thu hoi vai tu ao khoac du phong";yield return Capture("SpareGarmentReclaimVI",.12f);
                Require(CraftingLedger.Search(craftQuery,Tr).Count==1&&spare.ExecuteCraft(CraftRecipeId.SalvageCoat)=="Spare garment reclaimed as cloth"&&
                    spare.bag.Count(Item.Cloth)==1&&spare.bag.Count(Item.Coat)==1&&spare.bag.wear[System.Array.FindIndex(spare.bag.ids,i=>i==(int)Item.Coat)]==14&&spare.damage[1]==41,
                    "real most-worn spare reclaimed and equipped coat untouched");prefs.vi=old;
                Debug.Log("Crafting ledger smoke PASS: actual searchable bilingual recipe UI, finite dressing and travel-water outputs, real power blockage");inRun=false;RequestOrderlyExit();yield break;
            }
            if(challengeStartsSmoke)
            {
                void Require(bool ok,string why){if(ok)return;Debug.LogError("Challenge starts smoke failed: "+why);inRun=false;RequestOrderlyExit(1);throw new System.InvalidOperationException(why);}
                Require(smoke&&latest==0&&!living[1]&&!living[2]&&!living[3]&&SlotPath(1).Contains("FieldSmokeSlots")&&!File.Exists(SlotPath(1)),"QA menu uses its own empty slot namespace before reading any real save");
                Show(ScreenMode.New);selectedStartChallenge=StartChallenge.LeanSupplies;selectedOrigin=SurvivorOrigin.FireResponder;
                yield return Capture("NewGameLeanSuppliesOption",.12f);bool old=prefs.vi;prefs.vi=true;yield return Capture("NewGameLeanSuppliesVI",.12f);prefs.vi=old;
                Begin();Require(game.StartPreset==StartChallenge.LeanSupplies&&game.Origin==SurvivorOrigin.FireResponder&&game.bag.Count(Item.Food)==0&&game.bag.Count(Item.Bandage)==2&&game.bag.Count(Item.Water)==2&&game.rounds==1&&game.Stage==0,"real creation preserves origin bonus and mission with lean supplies");
                Show(ScreenMode.Pack);yield return Capture("LeanSuppliesActualPack",.12f);
                Show(ScreenMode.Menu);Show(ScreenMode.New);selectedStartChallenge=StartChallenge.ExhaustedArrival;selectedOrigin=SurvivorOrigin.Morgan;
                yield return Capture("NewGameExhaustedArrivalOption",.12f);Begin();var g=game;
                Require(g.StartPreset==StartChallenge.ExhaustedArrival&&g.health==100&&g.Energy<=.65f&&g.Stage==0&&g.Home,"real exhaustion chosen without damage or altered mission");
                yield return Capture("ActualExhaustedArrival",.08f);
                string path=Path.Combine(output,"challenge-start-smoke-save.json");float hunger=g.hunger;
                try{Require(SaveSlots.Write(path,g),"disposable save");var copy=SaveSlots.Read(path);Require(copy!=null&&copy.StartPreset==StartChallenge.ExhaustedArrival&&Mathf.Abs(copy.hunger-hunger)<.001f&&!copy.ChooseStartChallenge(StartChallenge.LeanSupplies),"save persists identity without reapplying");}finally{if(File.Exists(path))File.Delete(path);}
                Show(ScreenMode.Menu);Show(ScreenMode.New);selectedStartChallenge=StartChallenge.Standard;levelIndex=Expedition.BabyDifficulty;
                Require(Tr("Baby")=="Baby"&&selectedRenewalPolicy==0&&!selectedFiniteTaps,"actual English baby option and default three-day renewal");
                CycleRenewalPolicy();Require(selectedRenewalPolicy==1,"actual seven-day sandbox renewal selected");
                ToggleFiniteTaps();Require(selectedFiniteTaps,"actual independently selected finite home taps");
                yield return Capture("NewGameBabyModeEN",.12f);
                ToggleLanguage();
                Require(prefs.vi&&Tr("Baby")=="Tập chơi"&&files[slot]=="Trống"&&Tr(SurvivorBackground.Role(SurvivorOrigin.Morgan))=="Cư dân Greywood",
                    "actual Vietnamese baby option and refreshed empty-slot summary");
                yield return Capture("NewGameBabyModeVI",.12f);
                ToggleLanguage();Require(!prefs.vi&&files[slot]=="Empty","actual English slot summary restored");
                Begin();var baby=game;
                Require(baby.BabyMode&&baby.hunger==0&&baby.thirst==0&&baby.Stage==0&&baby.scares&&baby.RenewalPolicy==1&&baby.ConfiguredRenewalMinutes==7*1440&&baby.finiteResidentialTaps,"actual baby run retains authored world, mission and selected renewal");
                baby.X=baby.CameraX=6.2f;baby.Z=baby.CameraZ=8.2f;baby.Refresh(true);baby.Travel(0);baby.Plant();
                var passive=new Infected(50199,baby.X+.85f,baby.Z){intent=Intent.Hunt,wind=.01f,memory=8};
                baby.enemies.Add(passive);float px=passive.x,pz=passive.z,hp=baby.health;
                baby.Noise(baby.X,baby.Z,29,"door");for(int i=0;i<60;i++)baby.Step(0,0,false,false,false,.05f);
                baby.Advance(120);Present();
                Require(passive.x==px&&passive.z==pz&&passive.intent==Intent.Idle&&baby.health==hp&&baby.hunger==0&&baby.thirst==0,"actual stationary infected and unchanged hunger/thirst during time and noise");
                yield return Capture("BabyModeRealWorld",.12f);
                path=Path.Combine(output,"baby-mode-smoke-save.json");
                try{Require(SaveSlots.Write(path,baby),"actual disposable baby save");var copy=SaveSlots.Read(path);Require(copy!=null&&copy.BabyMode&&copy.hunger==0&&copy.thirst==0&&copy.RenewalPolicy==1&&copy.finiteResidentialTaps,"new difficulty and renewal setting survive save/reload");}finally{if(File.Exists(path))File.Delete(path);}
                Debug.Log("Challenge starts smoke PASS: real bilingual presets and Baby menu, actual stationary nonattacking infected, free needs, origin/mission and disposable saves intact");inRun=false;RequestOrderlyExit();yield break;
            }
            if(countySeasonSmoke)
            {
                void Require(bool ok,string why){if(ok)return;Debug.LogError("County season smoke failed: "+why);inRun=false;RequestOrderlyExit(1);throw new System.InvalidOperationException(why);}
                int day=CountySeasonChecks.BonusDay(out int block);var g=CountySeasonChecks.Outside(day,block*150+10);g.transmitted=true;
                Require(g.Raining&&!WeatherCalendar.LegacyRainBlock(day,block)&&g.TryWeatherOutlook(out var rows)&&rows[0].Rain,"actual calendar bonus weather and forecast");
                float pond=g.pondLevel;g.Advance(25);Require(g.wetness>8&&g.pondLevel>pond,"actual raining changes wetness and pond");Enter(g);zoom=6.5f;
                yield return Capture("SeasonalRainInCounty",.12f);Show(ScreenMode.Journal);chroniclePage=false;personalPage=false;yield return null;objectiveInboxRun=game;fieldLeadsOpen=guideOpen=recoveryOpen=objectiveInboxOpen=false;weatherOutlookOpen=true;
                yield return Capture("CalendarSeasonForecast",.12f);Require(weatherOutlookOpen,"actual visible seasonal forecast panel");bool old=prefs.vi;prefs.vi=true;yield return Capture("CalendarSeasonForecastVI",.12f);prefs.vi=old;
                int winter=CountySeasonChecks.DryWinterNight();g=CountySeasonChecks.Outside(winter,10);var coated=CountySeasonChecks.Outside(winter,10);coated.gear[1]=(int)Item.Coat+1;
                g.Advance(30);coated.Advance(30);Require(g.chill>2&&coated.chill<g.chill&&g.health==100,"actual dry winter exposure and coat protection");
                Enter(g);Show(ScreenMode.Record);yield return Capture("WinterChillStatus",.12f);
                var crossing=CountySeasonChecks.Outside(14,1438);crossing.Advance(3);Require(crossing.day==15&&crossing.CalendarDate.Numeric=="01/09"&&crossing.CalendarSeason=="Autumn","actual month and season boundary");
                Debug.Log("County season smoke PASS: actual seasonal rain, pond/wetness, bilingual forecast, coat protection and clock boundary");inRun=false;RequestOrderlyExit();yield break;
            }
            if(shelterRefrigerationSmoke)
            {
                void Require(bool ok,string why){if(ok)return;Debug.LogError("Shelter refrigeration smoke failed: "+why);inRun=false;RequestOrderlyExit(1);throw new System.InvalidOperationException(why);}
                var g=new Expedition{scares=false,silence=999,minutes=750};g.enemies.Clear();g.camp.nextRaid=99;
                var fridge=g.shelter.Find(Fixture.Fridge);var panel=g.shelter.Find(Fixture.Panel);
                void At(Fitting f){g.X=g.CameraX=f.X;g.Z=g.CameraZ=f.Z+.65f;g.Plant();g.Refresh(true);g.Travel(0);}
                At(panel);g.Act(panel,"Switch on");At(fridge);Enter(g);yield return null;
                Require(g.HomeFridge(fridge)&&fridge.state.stock==3&&g.ColdStorageCooling,"actual closed powered fridge, original stock");
                float stale=g.MealNow+1;g.bag.AddFish(stale);g.Advance(2);float fresh=g.MealNow+60;g.bag.AddFish(fresh);
                g.Act(fridge,"Open");Require(!g.ColdStorageCooling,"actual open refrigerator stops cooling");
                Present();yield return null;
                Require(choices.Contains(fridge),"actual fridge nearby interaction");choice=choices.IndexOf(fridge);context=true;yield return null;
                ActOn(fridge,"Store chilled food");yield return Capture("FridgeActualFoodPicker",.12f);
                bool old=prefs.vi;prefs.vi=true;yield return Capture("FridgeActualFoodPickerVI",.12f);prefs.vi=old;placeSlot=-1;context=false;
                int slot=System.Array.FindIndex(g.bag.ids,id=>id==(int)Item.Fish);
                g.Act(fridge,"Store chilled food",slot);g.Act(fridge,"Store chilled food",slot);
                int cs=System.Array.FindIndex(g.coldStorage.ids,id=>id==(int)Item.Fish);
                Require(g.coldStorage.Count(Item.Fish)==2&&g.bag.Count(Item.Fish)==0&&fridge.state.stock==3,"bounded real compartment separate from search loot");
                g.Act(fridge,"Close");Require(g.ColdStorageCooling,"closing powered appliance enables cooling");
                g.Advance(40);Require(g.coldStorage.FishDeadline(cs)==stale&&g.coldStorage.mealDeadlines[cs*4+1]>=fresh+19&&g.coldStorage.FreshFish(cs,g.MealNow)==1,"cold decay is half-rate without reviving stale fish");
                string path=Path.Combine(output,"refrigerator-smoke-save.json");
                try{Require(SaveSlots.Write(path,g),"actual disposable save");var copy=SaveSlots.Read(path);Require(copy!=null&&copy.ColdStorageCooling&&Mathf.Abs(copy.coldStorage.mealDeadlines[cs*4+1]-g.coldStorage.mealDeadlines[cs*4+1])<.001f,"actual cold compartment deadlines persist");}finally{if(File.Exists(path))File.Delete(path);}
                At(panel);g.Act(panel,"Switch off");Require(!g.ColdStorageCooling,"actual breaker interrupts cooling");
                g.Advance(45);Require(g.coldStorage.FreshFishCount(g.MealNow)==0,"outage spoils remaining fish at normal rate");
                At(panel);g.Act(panel,"Switch on");At(fridge);g.Act(fridge,"Open");g.Act(fridge,"Take chilled food",cs);
                Require(g.bag.FreshFishCount(g.MealNow)==0&&g.coldStorage.Count(Item.Fish)==1,"restored power does not revive and take preserves age");
                Present();yield return Capture("FridgeOutageRecovered",.12f);
                Debug.Log("Shelter refrigeration smoke PASS: actual physical fridge, bilingual picker, finite real food, cold clock, save and outage");inRun=false;RequestOrderlyExit();yield break;
            }
            if(playerThreatStressSmoke)
            {
                void Require(bool ok,string why){if(ok)return;Debug.LogError("Player threat stress smoke failed: "+why);inRun=false;RequestOrderlyExit(1);throw new System.InvalidOperationException(why);}
                var g=new Expedition{scares=false,silence=999,minutes=750};g.enemies.Clear();g.camp.nextRaid=99;
                void At(float x,float z){g.level=0;g.climb=0;g.X=g.CameraX=x;g.Z=g.CameraZ=z;g.Plant();g.Refresh(true);g.Travel(0);}
                At(5.2f,-1);var e=new Infected(9910,11,-1){intent=Intent.Hunt,quarry=-1,tx=g.X,tz=g.Z};g.enemies.Add(e);
                Require(g.VisibleAt(e.x,e.z)&&g.VisualClear(g.X,g.Z,e.x,e.z),"actual visible nearby threat");
                g.Advance(75);Require(g.playerStress>=40&&g.stressPursuitMinutes==12,"sustained actually visible pursuit raises stress");
                Enter(g);zoom=5.5f;yield return Capture("ActualVisibleThreatStress",.08f);
                Show(ScreenMode.Record);skillsOpen=false;yield return Capture("SurvivorStressStatus",.15f);
                bool old=prefs.vi;prefs.vi=true;yield return Capture("SurvivorStressVietnamese",.15f);prefs.vi=old;
                Show(ScreenMode.Play);float prior=g.playerStress;At(0,0);
                Require(!g.VisualClear(g.X,g.Z,e.x,e.z),"actual shelter wall breaks visual contact");
                g.Advance(6);Require(g.playerStress<prior&&g.playerStress>prior-1&&g.stressPursuitMinutes>0,"known pursuit slows but never increases hidden stress");
                string path=Path.Combine(output,"player-threat-stress-smoke-save.json");
                try
                {
                    Require(SaveSlots.Write(path,g),"actual disposable save");var copy=SaveSlots.Read(path);
                    Require(copy!=null&&Mathf.Abs(copy.playerStress-g.playerStress)<.001f&&Mathf.Abs(copy.stressPursuitMinutes-g.stressPursuitMinutes)<.001f,"visible stress and known pursuit memory survive save");
                }finally{if(File.Exists(path))File.Delete(path);}
                float hidden=g.playerStress;g.Advance(30);Require(g.playerStress<hidden-8&&g.stressPursuitMinutes==0,"calm safe shelter recovery");
                e.hp=0;var chair=g.shelter.Find(Fixture.Chair);At(chair.X,chair.Z-.8f);float before=g.playerStress;g.Act(chair,"Rest");
                Require(g.playerStress<before&&g.Energy==1,"actual safe chair rest recovery");Show(ScreenMode.Record);yield return Capture("RecoveredStressStatus",.15f);
                Debug.Log("Player threat stress smoke PASS: visible actual threat, bilingual HUD/status, hidden-wall recovery, save and physical chair rest");inRun=false;RequestOrderlyExit();yield break;
            }
            if(rawFishFreshnessSmoke)
            {
                void Require(bool ok,string why){if(ok)return;Debug.LogError("Raw fish freshness smoke failed: "+why);inRun=false;RequestOrderlyExit(1);throw new System.InvalidOperationException(why);}
                var g=new Expedition{scares=false,silence=999,minutes=750};g.enemies.Clear();g.camp.nextRaid=99;
                var oven=g.shelter.Find(Fixture.Microwave);g.X=g.CameraX=oven.X;g.Z=g.CameraZ=oven.Z+.67f;g.Refresh(true);g.Travel(0);Enter(g);
                float oldDeadline=g.MealNow+2;Require(g.bag.AddFish(oldDeadline),"first raw fish");
                g.Advance(3);Require(g.bag.AddFish(g.MealNow+Expedition.RawFishLifetime),"second fresh raw fish");
                int fishSlot=System.Array.FindIndex(g.bag.ids,id=>id==(int)Item.Fish);
                Require(g.MealStatus(g.bag,fishSlot)=="Mixed freshness"&&g.bag.FreshFish(fishSlot,g.MealNow)==1,"mixed same-slot raw fish");
                Show(ScreenMode.Pack);selected=fishSlot;yield return Capture("RawFishMixedFreshness",.12f);
                bool old=prefs.vi;prefs.vi=true;yield return Capture("RawFishMixedVietnamese",.12f);prefs.vi=old;Show(ScreenMode.Play);
                string path=Path.Combine(output,"raw-fish-freshness-smoke-save.json");
                try
                {
                    Require(SaveSlots.Write(path,g),"actual disposable save");var copy=SaveSlots.Read(path);
                    Require(copy!=null&&copy.bag.FishDeadline(fishSlot)==oldDeadline&&copy.bag.FreshFish(fishSlot,copy.MealNow)==1,"actual save keeps separate deadlines");
                }finally{if(File.Exists(path))File.Delete(path);}
                Require(g.bag.TransferOne(g.locker,fishSlot)&&g.locker.FishDeadline(System.Array.FindIndex(g.locker.ids,id=>id==(int)Item.Fish))==oldDeadline,"locker takes oldest exact fish");
                int lockerSlot=System.Array.FindIndex(g.locker.ids,id=>id==(int)Item.Fish);
                Require(g.locker.TransferOne(g.bag,lockerSlot)&&g.bag.FishDeadline(fishSlot)==oldDeadline,"merge never refreshes");
                g.Drop(fishSlot);var drop=g.drops.Find(o=>o.state.item==(int)Item.Fish);
                Require(drop!=null&&drop.state.mealDeadline==oldDeadline,"raw fish physical ground deadline");g.Act(drop,"Pick up");
                int meals=g.bag.Count(Item.Ration);g.Act(oven,"Cook fish");
                Require(g.bag.Count(Item.Ration)==meals+1&&g.bag.Count(Item.Fish)==1&&g.bag.FreshFishCount(g.MealNow)==0,"actual oven cooks only fresh fish");
                g.Act(oven,"Cook fish");Require(g.bag.Count(Item.Ration)==meals+1&&g.bag.Count(Item.Fish)==1&&g.notice=="Need fish fresh enough to cook","stale fish cannot produce a new meal");
                yield return Capture("RawFishStaleCookingRefused",.12f);
                Debug.Log("Raw fish freshness smoke PASS: mixed age and Vietnamese, actual save/locker/drop, fresh cooking and stale refusal");inRun=false;RequestOrderlyExit();yield break;
            }
            if(infectedVocalSmoke)
            {
                void Require(bool ok,string why){if(ok)return;Debug.LogError("Infected vocal smoke failed: "+why);inRun=false;RequestOrderlyExit(1);throw new System.InvalidOperationException(why);}
                // Imported streaming player assets, not just test-assembly availability.
                foreach(InfectedVocal cue in System.Enum.GetValues(typeof(InfectedVocal)))
                for(int take=1;take<=3;take++)
                {
                    var clip=Resources.Load<AudioClip>("Art/Audio/Infected/"+cue.ToString().ToLowerInvariant()+"_"+take.ToString("00"));
                    Require(clip!=null&&clip==sounds.InfectedClip(cue,take)&&clip.channels==1&&clip.samples>1000,"original imported "+cue+" take "+take);
                }
                sounds.Volume=sounds.Effects=1;sounds.Spatial=true;
                var g=InfectedVoiceChecks.Road(out var actor);Enter(g);zoom=5.5f;
                var seen=new System.Collections.Generic.HashSet<InfectedVocal>();
                // Individual movement advances on capped gameplay timesteps.
                // Retain all four real playback requirements, but allow a
                // bounded slower machine to reach the actual attack state.
                float until=Time.unscaledTime+20;
                while(Time.unscaledTime<until)
                {
                    yield return null;
                    foreach(var v in sounds.LastInfectedStarts)
                    {
                        if(v.Id!=actor.id)continue;
                        bool exact=false;
                        for(int i=0;i<InfectedVocalDirector.MaxLiveVoices;i++)
                        {
                            var src=GameObject.Find("Infected individual voice "+i).GetComponent<AudioSource>();
                            if(src.clip==sounds.InfectedClip(v)&&Mathf.Abs(src.pitch-v.Pitch)<.001f&&src.volume>0&&src.spatialBlend>.9f&&Vector3.Distance(src.transform.position,new Vector3(v.X,v.Y,v.Z))<.01f)exact=true;
                        }
                        Require(exact,"real positional playback start "+v.Cue);
                        seen.Add(v.Cue);
                    }
                    if(seen.Contains(InfectedVocal.Noticed)&&seen.Contains(InfectedVocal.Pursuit)&&seen.Contains(InfectedVocal.Shamble)&&seen.Contains(InfectedVocal.Attack))break;
                }
                Require(seen.Contains(InfectedVocal.Noticed)&&seen.Contains(InfectedVocal.Pursuit)&&seen.Contains(InfectedVocal.Shamble)&&seen.Contains(InfectedVocal.Attack),"actual approaching and attacking gameplay state starts: "+string.Join(",",seen));
                yield return Capture("InfectedActualPursuitAudio",.02f);
                var wet=InfectedVoiceChecks.SurfaceRun(out var wetActor,true);Enter(wet);bool wetStep=false;
                float wetUntil=Time.unscaledTime+6;
                while(Time.unscaledTime<wetUntil&&!wetStep)
                {
                    yield return null;
                    foreach(var v in sounds.LastInfectedStarts)
                    {
                        if(v.Id!=wetActor.id||v.Cue!=InfectedVocal.Shamble)continue;
                        Require(v.Ground==FootGround.WetGrass,"actual approaching infected wet grass contact");
                        for(int i=0;i<InfectedVocalDirector.MaxLiveVoices;i++)
                        {
                            var src=GameObject.Find("Infected individual voice "+i).GetComponent<AudioSource>();
                            if(src.clip==sounds.InfectedClip(v)&&src.clip.name.Contains("wetgrass")&&src.volume>0)wetStep=true;
                        }
                    }
                }
                Require(wetStep,"actual individual wet terrain contact playback");
                yield return Capture("InfectedActualWetGrassAudio",.02f);
                var feedingRun=InfectedVoiceChecks.FeedingRun(out var feeder);
                // Enter does a standing zero-dt Step. The actual near but
                // behind-feeder test position is safe only when crouched:
                // keep depth/actor/feeding state, defer the actor during Enter
                // then restore the same actual actor with crouch already set.
                feedingRun.enemies.Clear();Enter(feedingRun);feedingRun.enemies.Clear();touchCrouch=true;feedingRun.enemies.Add(feeder);zoom=5.2f;
                Require(feeder.Feeding,"durable actual feeding state at crouched scene entry");
                bool heardFeeding=false;AudioSource feedingSource=null;float feedingUntil=Time.unscaledTime+5;
                while(Time.unscaledTime<feedingUntil&&!heardFeeding)
                {
                    yield return null;
                    foreach(var v in sounds.LastInfectedStarts)
                    {
                        if(v.Id!=feeder.id||v.Cue!=InfectedVocal.Feeding)continue;
                        Require(feeder.Feeding&&v.Gain>0,"actual active feeding state at audible positional cue");
                        for(int i=0;i<InfectedVocalDirector.MaxLiveVoices;i++)
                        {
                            var src=GameObject.Find("Infected individual voice "+i).GetComponent<AudioSource>();
                            if(src.clip==sounds.InfectedClip(v)&&src.volume>0&&src.spatialBlend>.9f&&
                                Vector3.Distance(src.transform.position,new Vector3(v.X,v.Y,v.Z))<.01f){heardFeeding=true;feedingSource=src;}
                        }
                    }
                }
                Require(heardFeeding&&feedingSource!=null,"actual distinct original feeding sound emitted at real actor");
                yield return Capture("InfectedActualFeedingAudio",.02f);
                feedingRun.Noise(feeder.x+1,feeder.z,8,"clatter");Require(!feeder.Feeding,"actual accepted noise interrupts feeding");
                yield return null;yield return null;
                Require(!feedingSource.isPlaying||!feedingSource.clip||!feedingSource.clip.name.StartsWith("feeding_"),
                    "actual interrupted feeding voice is stopped or replaced by real new status");
                touchCrouch=false;
                Show(ScreenMode.Pause);yield return null;yield return null;
                for(int i=0;i<InfectedVocalDirector.MaxLiveVoices;i++)
                    Require(GameObject.Find("Infected individual voice "+i).GetComponent<AudioSource>().clip==null,"pause clears real positional voices");
                Debug.Log("Infected vocal smoke PASS: all 30 real imported clips, actual feeding/approach/chase/attack state sources, positional pitch/gain and pause clear");inRun=false;RequestOrderlyExit();yield break;
            }
            if(fortAshfallSmoke)
            {
                void Require(bool ok,string why){if(ok)return;Debug.LogError("Fort Ashfall smoke failed: "+why);inRun=false;RequestOrderlyExit(1);throw new System.InvalidOperationException(why);}
                var g=new Expedition{scares=true,silence=999,minutes=740};g.enemies.Clear();g.camp.nextRaid=99;
                void At(float x,float z){g.level=0;g.climb=0;g.X=g.CameraX=x;g.Z=g.CameraZ=z;g.Plant();g.Refresh(true);g.Travel(0);g.Progress();}
                void Walk(float x,float z)
                {
                    for(int i=0;i<1800;i++){float dx=x-g.X,dz=z-g.Z,d=g.Range(x,z);if(d<.10f){g.Plant();return;}g.Step((dx+dz)*.7071f/d,(dz-dx)*.7071f/d,false,false,false,1f/60);}
                    Require(false,"actual compound walk stalled "+g.X+","+g.Z+" to "+x+","+z);
                }
                void Use(Fitting f,string action){Require(g.Range(f.X,f.Z)<2,"actual nearby fitting "+f.Title);g.Act(f,action);g.Progress();}
                Fitting Note(Parcel site,string label)=>site.items.Find(o=>o.label==label);
                At(-180,-120);Require(g.enemies.FindAll(e=>e.id>=FortAshfall.FirstInfected&&e.id<FortAshfall.FirstInfected+FortAshfall.InfectedCount).Count==6,"six actual authored fort occupants");
                At(-180,-87);Enter(g);zoom=9;yield return Capture("FortAshfallDangerousApproach",.12f);
                g=new Expedition{scares=false,silence=999,minutes=740};g.enemies.Clear();g.camp.nextRaid=99;for(int i=0;i<9;i++)if(!g.explored.Contains(i))g.explored.Add(i);
                var checkpoint=g.ByKey(Parcel.MilitaryCheckpoint);var barracks=g.ByKey(Parcel.MilitaryBarracks);var aid=g.ByKey(Parcel.MilitaryAidStore);
                At(-180,-95);Enter(g);zoom=8;Walk(-180,-87);Use(checkpoint.Find(Fixture.Door),"Open");Walk(-180,-82);Walk(-182.9f,-84.15f);Use(Note(checkpoint,Parcel.MilitaryLedger),"Inspect");
                Require(g.FortMissionActive&&g.fortMissionEvidence==1&&g.TrackFortMission(),"actual first checkpoint record");Present();yield return Capture("FortCheckpointRecords",.12f);
                Walk(-180,-82);Walk(-180,-87);g.Travel(0);Require(g.PlanKnownRoute().Ready,"actual known route through compound");
                Walk(-187,-87);Walk(-187,-70.5f);Walk(-191,-69.2f);Use(barracks.Find(Fixture.Door),"Open");Walk(-191,-66.7f);Walk(-196.55f,-66.7f);
                Use(Note(barracks,Parcel.MilitaryRollCall),"Inspect");Require(g.fortMissionEvidence==3,"physical barracks note");Present();yield return Capture("FortBarracksInterior",.12f);
                Walk(-191,-66.7f);Walk(-191,-70.5f);Walk(-169,-70.5f);Walk(-169,-69.2f);Use(aid.Find(Fixture.Door),"Open");Walk(-169,-66.65f);Walk(-174.1f,-66.65f);
                Use(Note(aid,Parcel.MilitaryAidLog),"Inspect");Require(g.fortMissionEvidence==7,"physical aid record");var supplies=aid.items.Find(o=>o.label=="Aid reserve");int count=g.bag.Count(Item.Bandage);
                Walk(-173.4f,-62.9f);Use(supplies,"Open");Use(supplies,"Search");g.Travel(4);Use(supplies,"Take");Require(supplies.state.stock==3&&g.bag.Count(Item.Bandage)==count+1,"finite actual aid reserve");Present();yield return Capture("FortAidWarehouse",.12f);
                Walk(-174.1f,-66.65f);Walk(-169,-66.65f);Walk(-169,-71.5f);Walk(-173,-71.5f);Walk(-173,-87);Walk(-180,-87);Walk(-180,-82);Walk(-176.8f,-84.45f);Use(checkpoint.Find(Fixture.Panel),"Switch on");Walk(-180,-82);Walk(-181.85f,-79.45f);
                int points=g.MissionSkillPoints;Require(g.FortMissionReady&&g.FortCanFile(true)&&g.FileFortMission(true)=="Compound report filed"&&g.fortMissionStatus==Expedition.FortMissionCleared&&g.MissionSkillPoints==points,"actual physical records and honest clear-at-time report");
                Show(ScreenMode.Journal);yield return null;chroniclePage=true;personalPage=false;chronicleChoice=20;bool old=prefs.vi;prefs.vi=true;yield return Capture("FortEvacuationReportVI",.12f);prefs.vi=old;
                Show(ScreenMode.Map);yield return null;CenterMap(-180,-70);yield return Capture("FortActualCountyMap",.12f);
                Debug.Log("Fort Ashfall smoke PASS: six finite authored occupants, actual three-building walk, finite aid supplies, real terminal and map report");inRun=false;RequestOrderlyExit();yield break;
            }
            if(infectedModelDiversitySmoke)
            {
                void Require(bool ok,string why){if(ok)return;Debug.LogError("Infected model diversity smoke failed: "+why);inRun=false;RequestOrderlyExit(1);throw new System.InvalidOperationException(why);}
                var g=new Expedition{X=-180,Z=-110,CameraX=-180,CameraZ=-107.2f,minutes=820,scares=false,silence=999};g.Refresh(true);g.Travel(0);g.Plant();g.enemies.Clear();
                void PlaceGroup(int kind,string[] assets)
                {
                    g.enemies.Clear();
                    foreach(string asset in assets)
                    {
                        Require(art.HasModel(asset),"actual same-kind fitted asset "+asset);
                        for(int n=0;n<2;n++)
                        {
                            int id=InfectedModelAppearance.IdFor(kind,asset,n);bool placed=false;
                            for(int i=0;i<48&&!placed;i++)
                            {
                                float x=g.X+(i%4-1.5f)*1.5f,z=g.Z+1.8f+(i/4)*1.5f;
                                if(g.Range(x,z)<1.25f||g.obstacles.Exists(q=>q.Overlaps(x,z))||!g.Clear(g.X,g.Z,x,z)||g.enemies.Exists(q=>Expedition.Distance(x,z,q.x,q.z)<1.1f))continue;
                                var e=new Infected(id,x,z,kind==2){brute=kind==3,crawler=kind==4,stagger=120,intent=Intent.Investigate,tx=g.X,tz=g.Z};
                                g.enemies.Add(e);placed=true;
                            }
                            Require(placed,"actual free road spot "+asset);
                        }
                    }
                }
                void CheckGroup(int kind,string[] assets)
                {
                    var models=new System.Collections.Generic.HashSet<string>();
                    foreach(var e in g.enemies)
                    {
                        var actor=walkers[g.enemies.IndexOf(e)];
                        Require(actor!=null&&actor.Type==kind&&actor.Variant==InfectedVariant.Classic&&actor.VisualModel==InfectedModelAppearance.Desired(kind,e.id)&&e.variant==InfectedVariant.Classic&&e.hp==(kind==2?45:65),"actual distinct model with unchanged kind and hp");
                        models.Add(actor.VisualModel);
                    }
                    Require(models.Count==assets.Length,"all actual same-kind source silhouettes present");
                }
                var walkerModels=new[]{"Walker","WalkerCivilianA","WalkerCivilianB","WalkerCivilianC"};
                PlaceGroup(1,walkerModels);Enter(g);zoom=4.25f;g.CameraX=g.X;g.CameraZ=g.Z+2.8f;Present();g.noticeTime=0;yield return Capture("SameKindWalkerIndividuals",.16f);CheckGroup(1,walkerModels);
                var runnerModels=new[]{"Runner","RunnerCivilianA","RunnerCivilianB"};
                PlaceGroup(2,runnerModels);Enter(g);zoom=4.25f;g.CameraX=g.X;g.CameraZ=g.Z+2.8f;Present();g.noticeTime=0;yield return Capture("SameKindRunnerIndividuals",.16f);CheckGroup(2,runnerModels);
                var bruteModels=new[]{"Brute","BruteCivilianA"};PlaceGroup(3,bruteModels);Enter(g);zoom=4.25f;g.CameraX=g.X;g.CameraZ=g.Z+2.8f;Present();g.noticeTime=0;yield return Capture("SameKindBruteIndividuals",.16f);CheckGroup(3,bruteModels);
                var crawlerModels=new[]{"Crawler","CrawlerCivilianA"};PlaceGroup(4,crawlerModels);Enter(g);zoom=4.25f;g.CameraX=g.X;g.CameraZ=g.Z+2.8f;Present();g.noticeTime=0;yield return Capture("SameKindCrawlerIndividuals",.16f);CheckGroup(4,crawlerModels);
                Debug.Log("Infected model diversity smoke PASS: real same-kind fitted individual geometry and unchanged enemy kind/health");inRun=false;RequestOrderlyExit();yield break;
            }
            if(marcusWatchSmoke)
            {
                void Require(bool ok,string why){if(ok)return;Debug.LogError("Marcus watch smoke failed: "+why);inRun=false;RequestOrderlyExit(1);throw new System.InvalidOperationException(why);}
                var g=new Expedition{scares=false,silence=999,minutes=750};g.enemies.Clear();for(int i=0;i<9;i++)if(!g.explored.Contains(i))g.explored.Add(i);
                void At(float x,float z){g.level=0;g.climb=0;g.X=g.CameraX=x;g.Z=g.CameraZ=z;g.Plant();g.Refresh(true);g.Travel(0);g.Progress();}
                At(0,0);g.Claim();g.Claim();g.camp.nextRaid=99;var p=g.WatchMarcus;At(p.x,p.z-.9f);Require(g.TalkNear()==p,"actual original Marcus");
                g.Recruit(p,"Talk");int food=g.bag.Count(Item.Food);Require(g.Recruit(p,"Help")=="Ready to travel"&&g.bag.Count(Item.Food)==food-1,"paid food rescue");
                g.Recruit(p,"Follow");p.level=0;p.x=g.camp.GateX;p.z=g.camp.GateZ;At(g.camp.GateX,g.camp.GateZ);for(int i=0;i<120&&!p.joined;i++)g.Step(0,0,false,false,false,1f/30);
                At(5.2f,-1);p.x=5.5f;p.z=-1;g.Refresh(true);Require(p.joined&&g.Assign(p,Duty.Guard).Contains("Guard")&&!g.MarcusWatchActive,"actual joined and assigned guard");
                g.enemies.Add(new Infected(9910,11,-1){stagger=999});g.Advance(5);Require(g.camp.watchCount==1&&!g.MarcusWatchActive,"one real sighting insufficient");
                g.enemies.Add(new Infected(9911,12,1){stagger=999});g.enemies.Add(new Infected(9912,60,60){stagger=999});At(80,80);g.Advance(5);Require(!g.MarcusWatchActive,"remote cannot activate");At(5.2f,-1);g.Advance(5);
                Require(g.camp.watchCount==2&&g.MarcusWatchActive&&g.TrackMarcusWatch()&&g.marcusWatchCount==2,"actual local independent guard scan");Enter(g);Show(ScreenMode.Journal);yield return null;chroniclePage=true;personalPage=false;chronicleChoice=19;yield return Capture("MarcusWatchReportRequest",.10f);
                Show(ScreenMode.Play);At(8.2f,-1);Require(g.MarcusSurveyReady&&g.SurveyMarcusWatch()=="Infected seen in route survey"&&g.marcusWatchSurveyCount==2,"actual local vantage sees two");Present();yield return Capture("MarcusActualRouteSurvey",.08f);
                At(p.x-.4f,p.z);int points=g.MissionSkillPoints;Require(g.MarcusWatchReady&&g.FileMarcusWatch(true)=="Caution report filed"&&g.marcusWatchStatus==Expedition.MarcusWatchCaution&&g.MissionSkillPoints==points&&g.enemies.Count==3,"actual matching local historical report, no rewards");
                Show(ScreenMode.Journal);chroniclePage=true;personalPage=false;chronicleChoice=19;bool old=prefs.vi;prefs.vi=true;yield return Capture("MarcusWatchFiledVI",.10f);prefs.vi=old;
                Debug.Log("Marcus watch smoke PASS: actual local guard sighting, physical vantage, real historical caution and no reward");inRun=false;RequestOrderlyExit();yield break;
            }
            if(callerRelaySmoke)
            {
                void Require(bool ok,string why){if(ok)return;Debug.LogError("Caller relay smoke failed: "+why);inRun=false;RequestOrderlyExit(1);throw new System.InvalidOperationException(why);}
                var g=CallerRelayChecks.ResidentRoad(out var caller,out var ally);var p=g.camp.people[0];g.Think(.05f,true);
                Require(caller.intent==Intent.Hunt&&caller.quarry==p.id+1&&caller.Calling&&ally.intent==Intent.Investigate&&ally.tx==8&&ally.tz==16&&ally.tz!=p.z,"real sighted resident and actual source relay");
                g.CameraZ=19;Enter(g);zoom=9;yield return Capture("CallerResidentRoad",.04f);
                g=CallerRelayChecks.PoliceCall(out caller,out ally);g.Think(.05f,false);
                Require(caller.Calling&&ally.heardWeight>0&&Expedition.Distance(ally.tx,ally.tz,-13.347084f,-76.64072f)<.025f&&Expedition.Distance(ally.tx,ally.tz,caller.x,caller.z)>.7f,"actual two-wall approximate acoustic relay");
                Enter(g);yield return Capture("CallerMuffledDetention",.04f);
                Debug.Log("Caller relay smoke PASS: actual survivor sight, source-local call and muffled approximate acoustic investigation");inRun=false;RequestOrderlyExit();yield break;
            }
            if(basinFlowSmoke)
            {
                void Require(bool ok,string why){if(ok)return;Debug.LogError("Basin flow smoke failed: "+why);inRun=false;RequestOrderlyExit(1);throw new System.InvalidOperationException(why);}
                var g=new Expedition{scares=false,silence=999,minutes=740};g.enemies.Clear();
                var lot=g.parcels.Find(p=>p.Find(Fixture.Sink)!=null&&p.Find(Fixture.Sink).state.stock>0);var basin=lot.Find(Fixture.Sink);
                g.level=lot.Level;g.X=g.CameraX=basin.X;g.Z=g.CameraZ=basin.Z-.75f;g.Refresh(true);g.Travel(0);g.Plant();Enter(g);zoom=3.1f;Present();yield return null;
                var prop=chunks[lot.id].props.Find(v=>v.o==basin);Require(prop!=null&&prop.basinFlow==null&&!prop.bulb.enabled,"real switched-off basin");
                g.Act(basin,"Switch on");Present();yield return null;Require(prop.basinFlow!=null&&prop.basinFlow.root.gameObject.activeSelf&&prop.bulb.enabled,"actual finite cistern flow");
                yield return Capture("BasinFlowRunning",.12f);
                int stock=basin.state.stock;for(int i=0;i<stock;i++)g.Act(basin,"Fill");Present();yield return null;
                Require(basin.state.stock==0&&!prop.basinFlow.root.gameObject.activeSelf&&!prop.bulb.enabled,"actual depleted cistern dry");yield return Capture("BasinFlowEmpty",.12f);
                g.pump=true;Present();yield return null;Require(prop.basinFlow.root.gameObject.activeSelf&&prop.bulb.enabled,"actual restored municipal pump state supplies tap");yield return Capture("BasinFlowNetwork",.12f);
                g.Act(basin,"Switch off");Present();yield return null;Require(!prop.basinFlow.root.gameObject.activeSelf&&!prop.bulb.enabled,"actual switched-off tap");
                var clinical=g.ByKey(Parcel.Mercy);basin=clinical.Find(Fixture.Sink);
                g.pump=false;g.level=0;g.X=g.CameraX=basin.X-.85f;g.Z=g.CameraZ=basin.Z;g.Refresh(true);g.Travel(0);g.Plant();g.enemies.Clear();Enter(g);zoom=3.4f;Present();yield return null;
                prop=chunks[Parcel.Mercy].props.Find(v=>v.o==basin);Require(prop!=null&&prop.model.name=="MedicalWashBasin.0"&&prop.basinFlow==null,"actual fitted clinical sink, initially dry");
                int medicalStock=basin.state.stock,medicalWater=g.bag.Count(Item.Water);
                g.Act(basin,"Switch on");Present();yield return null;
                Require(prop.basinFlow!=null&&prop.basinFlow.clinical&&prop.basinFlow.root.gameObject.activeSelf,"actual clinical fitted water flow");
                foreach(var drop in prop.basinFlow.droplets)Require(Mathf.Abs(drop.localPosition.z-BasinFlowAppearance.ClinicalZ)<.001f&&drop.localPosition.y>=BasinFlowAppearance.ClinicalDrainY&&drop.localPosition.y<=BasinFlowAppearance.ClinicalOutletY,"actual new basin outlet and drain geometry");
                yield return Capture("MedicalBasinActualWaterFlow",.12f);
                g.Act(basin,"Fill");Require(basin.state.stock==medicalStock-1&&g.bag.Count(Item.Water)==medicalWater+1,"original real paid finite water");
                g.Act(basin,"Switch off");Present();yield return null;Require(!prop.basinFlow.root.gameObject.activeSelf,"actual new basin switch off");
                Debug.Log("Basin flow smoke PASS: real cistern Fill, exhausted state, restored pump state and switch-off visibility");inRun=false;RequestOrderlyExit();yield break;
            }
            if(fittedWheelSmoke)
            {
                void Require(bool ok,string why){if(ok)return;Debug.LogError("Fitted wheel smoke failed: "+why);inRun=false;RequestOrderlyExit(1);throw new System.InvalidOperationException(why);}
                bool old=economy;var rotation=view.transform.rotation;economy=false;
                var g=new Expedition{scares=false,silence=999,minutes=760};g.enemies.Clear();Enter(g);zoom=2.28f;
                void Frame(Vehicle car)
                {
                    g.X=car.AtX(-1.75f,1.35f);g.Z=car.AtZ(-1.75f,1.35f);g.CameraX=car.x;g.CameraZ=car.z;
                    view.transform.rotation=Quaternion.Euler(20,car.yaw*Mathf.Rad2Deg-69,0);g.Refresh(true);g.Travel(0);g.Plant();Present();
                }
                var sedan=g.fleet[0];var suv=g.fleet[1];var burn=g.fleet[2];
                // Actual vehicles, temporarily moved in the isolated QA
                // expedition to an existing exposed county road segment so
                // foreground houses/lamp posts cannot conceal the wheels.
                sedan.x=-96;sedan.z=47;sedan.yaw=0;
                suv.x=-96;suv.z=55;suv.yaw=0;
                Frame(sedan);g.noticeTime=g.eventTime=0;yield return null;
                var a=rigs[sedan];var full=a.fittedWheel[0].sharedMesh;
                Require(a.fittedWheel.Length==4&&full==a.fittedWheel[3].sharedMesh&&full.subMeshCount==2,"actual shared sedan wheel");
                int WheelCentres(CarRig rig)
                {
                    int count=0;
                    foreach(var wheel in rig.fittedWheel)
                    {
                        var screen=view.WorldToViewportPoint(wheel.transform.position);
                        if(screen.z>0&&screen.x>.10f&&screen.x<.90f&&screen.y>.13f&&screen.y<.87f)count++;
                    }
                    return count;
                }
                Require(WheelCentres(a)>=2,"actual sedan wheel centres in camera");

                yield return Capture("SedanFittedWheel",.07f);
                Frame(suv);g.noticeTime=g.eventTime=0;yield return null;
                var b=rigs[suv];Require(b.fittedWheel[0].sharedMesh!=full,"actual distinct SUV rim");
                Require(WheelCentres(b)>=2,"actual SUV wheel centres in camera");
                yield return Capture("SuvFittedWheel",.07f);
                int suvFull=b.fittedWheel[0].sharedMesh.vertexCount;economy=true;Present();Require(b.fittedWheel[0].sharedMesh.vertexCount<suvFull*.65f&&
                    b.fittedWheel[0].sharedMesh.name.EndsWith("economy"),"actual live quality swap");
                yield return Capture("SuvFittedWheelEconomy",.07f);
                Frame(burn);Require(rigs[burn].fittedWheel==null&&rigs[burn].wheel[1].childCount==0,"authored burnt missing wheel retained");
                g.level=Parcel.WardFloor;RoadScene(0);Require(rigs.Count==0&&full,"actual axle stream retirement with shared mesh preserved");
                economy=old;view.transform.rotation=rotation;
                Debug.Log("Fitted wheel smoke PASS: actual fitted sedan/SUV, live economy switch, original burnt wheel loss and shared cache retirement");inRun=false;RequestOrderlyExit();yield break;
            }
            if(windshieldWiperSmoke)
            {
                void Require(bool ok,string why){if(ok)return;Debug.LogError("Windshield wiper smoke failed: "+why);inRun=false;RequestOrderlyExit(1);throw new System.InvalidOperationException(why);}
                var g=VehicleRainChecks.Cabin(100);var car=g.Car;bool old=economy,quiet=prefs.quietCamera;economy=false;prefs.quietCamera=false;
                Enter(g);zoom=3.2f;Present();yield return null;
                var rig=rigs[car];Require(rig.wipers!=null&&rig.wipers.root.parent==rig.glass&&rig.wipers.angle==WindshieldWiperAppearance.Park,"actual glass-mounted parked wipers");
                yield return Capture("WipersRainEngineOffParked",.05f);
                g.Ignition();Require(car.running&&g.Raining,"actual occupied started engine in rain");
                for(int i=0;i<100&&rig.wipers.angle<-25;i++){RoadScene(.04f);yield return null;}
                Require(rig.wipers.angle>=-25,"actual windshield sweep observed");
                yield return Capture("WipersRainRunningSweep",.02f);
                prefs.quietCamera=true;Present();Require(rig.wipers.angle==WindshieldWiperAppearance.Park,"actual quiet park");prefs.quietCamera=false;
                g.minutes=740;Present();Require(!g.Raining&&rig.wipers.angle==WindshieldWiperAppearance.Park,"actual dry running park");
                yield return Capture("WipersDryRunningParked",.05f);
                car.parts[(int)CarPart.Windows]=0;Present();Require(!rig.wipers.root.gameObject.activeInHierarchy,"actual missing glass hides arms");
                economy=old;prefs.quietCamera=quiet;Debug.Log("Windshield wiper smoke PASS: actual fitted glass arms, engine/rain sweep, quiet/dry/missing response");inRun=false;RequestOrderlyExit();yield break;
            }
            if(vehicleRainSmoke)
            {
                void Require(bool ok,string why){if(ok)return;Debug.LogError("Vehicle rain smoke failed: "+why);inRun=false;RequestOrderlyExit(1);throw new System.InvalidOperationException(why);}
                var g=VehicleRainChecks.Cabin(0);var wetCar=g.Car;Enter(g);
                Require(g.Raining&&g.RainCover&&g.VehicleRainIngress>.6f&&g.VehicleRainLabel=="Rain enters broken glazing","actual boarded broken glass exposure");
                g.Advance(85);Require(g.wetness>25&&g.health==100,"real partial rain soaking, no invented direct damage");Present();bool old=prefs.vi;prefs.vi=true;yield return Capture("BrokenVehicleRainVI",.12f);prefs.vi=old;
                wetCar.speed=0;Require(g.Disembark(),"actual safe exit");g.boarding=0;g.bag.Add(Item.Hammer);g.bag.Add(Item.Parts);int parts=g.bag.Count(Item.Parts);
                Require(g.Service(wetCar,"Fix",(int)CarPart.Windows)=="Windows serviced"&&wetCar.parts[7]==40&&g.bag.Count(Item.Parts)==parts-1,"real paid window repair");
                Require(g.Board(wetCar),"actual reboard");g.boarding=0;float wetStart=g.wetness;g.Advance(20);
                Require(g.VehicleRainIngress==0&&g.VehicleRainLabel==null&&g.wetness<wetStart,"actual renewed shelter dries clothing");Present();yield return Capture("RepairedVehicleShelter",.12f);
                var icy=VehicleRainChecks.WinterGlass();var icedCar=icy.Car;Enter(icy);zoom=3.1f;icy.noticeTime=icy.eventTime=0;Present();yield return null;
                Require(icedCar.windshieldFrost>.45f&&icy.VehicleGlassFrostLabel=="Frost on glazing","actual outdoor intact glass froze through elapsed winter time");
                var iceGlass=rigs[icedCar].glass.GetComponent<Renderer>();var block=new MaterialPropertyBlock();iceGlass.GetPropertyBlock(block);
                Require(!block.isEmpty&&block.GetColor("_BaseColor").r>iceGlass.sharedMaterial.GetColor("_BaseColor").r&&rigs[icedCar].frostPattern.gameObject.activeSelf,"actual frosted glass material and crystal edge on existing vehicle");
                yield return Capture("WinterActualFrostedGlass",.12f);icy.Ignition();icy.Advance(18);Present();yield return null;iceGlass.GetPropertyBlock(block);
                Require(icedCar.windshieldFrost==0&&block.isEmpty&&!rigs[icedCar].frostPattern.gameObject.activeSelf,"actual running engine cleared original glass and edge");
                yield return Capture("WinterActualDefrostedGlass",.12f);
                VehicleRainChecks.GlassFrostChecks();
                Debug.Log("Vehicle rain smoke PASS: actual broken glazing weather, paid repair, renewed shelter and bilingual driver HUD");inRun=false;RequestOrderlyExit();yield break;
            }
            if(openBobSmoke)
            {
                void Require(bool ok,string why){if(ok)return;Debug.LogError("Open bob smoke failed: "+why);inRun=false;RequestOrderlyExit(1);throw new System.InvalidOperationException(why);}
                Show(ScreenMode.Character);OpenCharacterPreview(SurvivorOrigin.Projectionist);for(int i=0;i<60&&!characterPreviewReady;i++)yield return null;
                Require(characterPreviewReady&&survivor.ActiveHair==OriginHairStyle.OpenBob&&survivor.VisibleHairCount==1,"actual Inez separate healthy open bob");
                yield return Capture("InezOpenBobOutfit",.12f);ToggleCharacterPreviewDetail();for(int i=0;i<60&&!characterPreviewReady;i++)yield return null;yield return Capture("InezOpenBobFront",.12f);
                TurnCharacterFace();for(int i=0;i<60&&!characterPreviewReady;i++)yield return null;yield return Capture("InezOpenBobOrbit",.12f);CloseCharacterPreview();
                var g=new Expedition{scares=false,silence=999};g.ChooseOrigin(SurvivorOrigin.Projectionist);g.enemies.Clear();Enter(g);zoom=3.2f;g.bag.Add(Item.Coat);g.Equip(System.Array.IndexOf(g.bag.ids,(int)Item.Coat));Present();yield return null;
                Require(survivor.ActiveUpperGarment==OriginUpperGarment.Jacket&&survivor.ActiveHair==OriginHairStyle.OpenBob,"actual fitted coat preserves new short hair");
                touchCrouch=true;for(int i=0;i<10;i++){g.Step(.2f,0,false,true,false,.05f);Present();yield return null;}yield return Capture("InezOpenBobCoat",.12f);touchCrouch=false;
                g.gear[0]=(int)Item.Helmet+1;Present();yield return null;Require(survivor.VisibleHairCount==0,"actual helmet hides hair");
                g.gear[0]=0;Present();yield return null;Require(survivor.VisibleHairCount==1&&survivor.ActiveHair==OriginHairStyle.OpenBob,"actual helmet removal restores new bob");
                Debug.Log("Open bob smoke PASS: actual fitted separate Inez bob, preview, coat/crouch and helmet");inRun=false;RequestOrderlyExit();yield break;
            }
            if(healthyBlinkSmoke)
            {
                void Require(bool ok,string why){if(ok)return;Debug.LogError("Healthy blink smoke failed: "+why);inRun=false;RequestOrderlyExit(1);throw new System.InvalidOperationException(why);}

                Show(ScreenMode.Character);
                foreach(var id in new[]{SurvivorOrigin.Morgan,SurvivorOrigin.ClinicAide})
                {
                    OpenCharacterPreview(id);for(int i=0;i<60&&!characterPreviewReady;i++)yield return null;
                    ToggleCharacterPreviewDetail();for(int i=0;i<60&&!characterPreviewReady;i++)yield return null;
                    Require(characterPreviewReady&&survivor.HealthyBlinkReady,"actual healthy eyelid shape in portrait "+id);
                    survivor.HoldSmokeBlink(0f);yield return Portrait(false,characterPreviewGeneration);
                    Require(survivor.HealthyBlinkWeight<.01f,"true open eyelids");yield return Capture("HealthyEyesOpen_"+id,.05f);
                    survivor.HoldSmokeBlink(1f);yield return Portrait(false,characterPreviewGeneration);
                    Require(survivor.HealthyBlinkWeight>.99f,"true closed eyelids");yield return Capture("HealthyEyesClosed_"+id,.05f);
                    survivor.HoldSmokeBlink(null);CloseCharacterPreview();
                }
                var g=new Expedition{scares=false,silence=999};g.enemies.Clear();Enter(g);bool open=false,closed=false;
                for(int i=0;i<700;i++)
                {
                    survivor.Tick(Vector3.zero,.01f,false,false,0,0,false,false,Vector3.forward,0,g);
                    open|=survivor.HealthyBlinkWeight<.01f;closed|=survivor.HealthyBlinkWeight>.95f;
                }
                Require(open&&closed,"actual natural timed motion on gameplay rig");
                Debug.Log("Healthy blink smoke PASS: real open and closed source eyelid shape, natural gameplay blink timing");inRun=false;RequestOrderlyExit();yield break;
            }
            if(irisAuditSmoke)
            {
                void Require(bool ok,string why){if(ok)return;Debug.LogError("Iris audit smoke failed: "+why);inRun=false;RequestOrderlyExit(1);throw new System.InvalidOperationException(why);}
                var g=new Expedition{scares=false,silence=999};g.enemies.Clear();g.camp.claimed=true;g.camp.nextRaid=99;for(int i=0;i<9;i++)if(!g.explored.Contains(i))g.explored.Add(i);
                void At(int l,float x,float z){g.level=l;g.climb=0;g.X=g.CameraX=x;g.Z=g.CameraZ=z;g.Plant();g.Refresh(true);g.Travel(0);g.Progress();}
                void Use(Fitting f,string action){At(f.house.Level,f.X,f.Z-.7f);g.Act(f,action);g.Progress();}
                var mallSite=g.ByKey(Parcel.Mall);var upperMall=mallSite.above;var security=upperMall.items.Find(o=>o.label==Parcel.Shutter);
                Use(upperMall.Find(Fixture.Panel),"Switch on");Use(upperMall.Find(Fixture.InnerDoor),"Open");Use(security,"Inspect");Require(g.shutterOverride&&!g.IrisAuditActive,"actual powered reset");
                var gate=mallSite.items.Find(o=>o.label=="Outfitters shutter");Use(gate,"Release");Require(!gate.state.locked&&gate.state.open,"actual original shutter release");
                At(0,mallSite.x,mallSite.z);g.Establish();var baseCamp=g.Current;baseCamp.nextRaid=99;Require(baseCamp.id==Parcel.Mall&&baseCamp.claimed,"actual mall outpost");
                var p=g.AuditIris;At(p.level,p.x,p.z-.8f);Require(g.TalkNear()==p,"actual original Iris");g.Recruit(p,"Talk");int food=g.bag.Count(Item.Food);Require(g.Recruit(p,"Help")=="Ready to travel"&&g.bag.Count(Item.Food)==food-1,"paid rescue");g.Recruit(p,"Follow");
                p.level=0;p.x=baseCamp.GateX;p.z=baseCamp.GateZ;At(0,baseCamp.GateX,baseCamp.GateZ);for(int i=0;i<120&&!p.joined;i++)g.Step(0,0,false,false,false,1f/30);At(0,p.x+.7f,p.z);
                Require(p.joined&&g.IrisAuditActive&&g.TrackIrisAudit()&&g.IrisAuditCache.state.stock==4,"actual local request and existing cache");Enter(g);Show(ScreenMode.Journal);yield return null;chroniclePage=true;personalPage=false;chronicleChoice=18;yield return Capture("IrisAuditRequest",.12f);Show(ScreenMode.Play);
                var supplies=g.IrisAuditCache;if(!supplies.state.open)Use(supplies,"Open");if(!supplies.state.searched){Use(supplies,"Search");g.Travel(4);}Use(supplies,"Inspect");Require(g.irisAuditObserved&&supplies.state.stock==4,"actual inspected finite cache");
                int parts=g.bag.Count(Item.Parts),points=g.MissionSkillPoints;Use(supplies,"Take");Require(g.irisAuditTaken==1&&supplies.state.stock==3&&g.bag.Count(Item.Parts)==parts+1,"actual finite pickup");Use(supplies,"Close");Present();yield return Capture("IrisAuditReserve",.12f);
                Use(security,"Inspect");Require(g.IrisAuditCanFile(true)&&!g.IrisAuditCanFile(false)&&g.FileIrisAudit(true)=="Mall audit filed"&&g.IrisAuditRemaining==3&&g.MissionSkillPoints==points,"actual closed reserve and matching powered console report");
                Show(ScreenMode.Journal);chroniclePage=true;personalPage=false;chronicleChoice=18;bool old=prefs.vi;prefs.vi=true;yield return Capture("IrisAuditFiledVI",.12f);prefs.vi=old;
                Require(g.FileIrisAudit(false)=="Mall audit already filed"&&supplies.state.stock==3,"historical one-time record without duplication");
                Debug.Log("Iris audit smoke PASS: actual rescued resident, inspected finite cache, partial pickup, reserved remaining supplies and powered filing");inRun=false;RequestOrderlyExit();yield break;
            }
            if(followerBreakSmoke)
            {
                void Require(bool ok,string why){if(ok)return;Debug.LogError("Follower break smoke failed: "+why);inRun=false;RequestOrderlyExit(1);throw new System.InvalidOperationException(why);}
                var g=FollowerBreakChecks.ShelterPause();var p=g.camp.people[0];float x0=p.x,z0=p.z;Enter(g);
                for(int i=0;i<160&&!g.FieldRestSafe(p);i++)
                {
                    float x=p.x,z=p.z;g.Step(0,0,false,false,false,.05f);Require(p.Gap(x,z)<.32f&&!g.obstacles.Exists(b=>b.Overlaps(p.x,p.z)),"actual local step");
                }
                Require(p.Gap(x0,z0)>.30f&&p.fieldPause==2&&g.FieldRestSafe(p)&&p.order==Order.Follow,"actual tired follower reaches covered rest");
                float tired=p.fatigue,stock=g.bag.Load;Present();yield return Capture("FollowerShelteredPause",.05f);
                for(int i=0;i<80;i++)g.Step(0,0,false,false,false,.05f);
                Require(g.FieldRestSafe(p)&&p.fatigue<tired&&g.bag.Load==stock,"existing fatigue recovery, no free supplies");
                g.Step(1,0,false,false,false,.05f);Require(p.fieldPause==0&&p.order==Order.Follow&&!g.FieldRestSafe(p),"actual leader movement resumes following");Present();yield return Capture("FollowerResumed",.05f);
                Debug.Log("Follower break smoke PASS: physical covered rest and real fatigue recovery, actual leader movement interruption");inRun=false;RequestOrderlyExit();yield break;
            }
            if(gardenDetailSmoke)
            {
                void Require(bool ok,string why){if(ok)return;Debug.LogError("Garden detail smoke failed: "+why);inRun=false;RequestOrderlyExit(1);throw new System.InvalidOperationException(why);}
                var g=new Expedition{scares=false,silence=999,minutes=740};g.enemies.Clear();g.camp.claimed=true;g.camp.nextRaid=99;g.camp.seeds=2;g.camp.raw=4;
                var bed=new Installation{kind=Facility.Garden,bay=0,soil=100};g.camp.sites.Add(bed);g.X=g.CameraX=0;g.Z=g.CameraZ=0;g.Refresh(true);g.Travel(0);Enter(g);DrawCommunity(0);
                int Count(string name)=>System.Array.FindAll(yard[0].GetComponentsInChildren<Renderer>(),r=>r.name.StartsWith("Garden detail / ")&&r.name.EndsWith(name)).Length;
                Require(Count("Worked soil")>0&&Count("Crop stem")==0,"actual empty worked bed");g.Tend(bed,2,"Plant");DrawCommunity(0);Require(Count("Crop stem")>0&&Count("Ripe crop")==0,"real planted seedlings");Present();yield return Capture("GardenDrySeedlings",.12f);
                g.Tend(bed,0,"Water");DrawCommunity(0);g.Advance(12*60);g.Tend(bed,0,"Water");g.Advance(12*60);g.Tend(bed,0,"Water");g.Advance(60);DrawCommunity(0);
                Require(bed.Stage==5&&Count("Ripe crop")>0,"actual calendar-grown ripe tomatoes");g.X=g.CameraX=bed.X+1;g.Z=g.CameraZ=bed.Z;g.Refresh(true);g.Travel(0);zoom=3.6f;Present();yield return Capture("GardenRipeTomatoes",.12f);
                int ripeCount=Count("Ripe crop");g.hunger=g.thirst=g.fatigue=0;g.hungerPerHour=g.thirstPerHour=g.fatiguePerHour=0;g.Advance(2880);DrawCommunity(0);
                Require(bed.HarvestLoss==1&&Count("Ripe crop")==0&&Count("Late crop")>0&&Count("Late crop")<ripeCount,"actual aging replaces healthy fruit with fewer weathered ones");
                Present();yield return Capture("GardenActualOverripeTomatoes",.12f);
                int food=g.locker.Count(Item.Food);Require(g.Tend(bed,0,"Harvest").StartsWith("Stored"),"actual finite harvest");DrawCommunity(0);
                Require(Count("Ripe crop")==0&&Count("Worked soil")>0&&g.locker.Count(Item.Food)>food,"actual crop removal and retained worked soil");Present();yield return Capture("GardenHarvestedSoil",.12f);
                var mulchedGame=GardeningPracticeChecks.Ready(out var mulchedBed);
                mulchedGame.locker.Add(Item.Herbs,2);Enter(mulchedGame);DrawCommunity(0);
                int herbs=mulchedGame.Stock(Item.Herbs);Require(mulchedGame.ApplyGardenMulch(mulchedBed)=="Mulched • slower moisture loss"&&mulchedGame.Stock(Item.Herbs)==herbs-2,"actual paid nearby mulch action");
                DrawCommunity(0);Require(yard[0].GetComponentsInChildren<Transform>(true).Length>0&&System.Array.Exists(yard[0].GetComponentsInChildren<Transform>(true),t=>t.name=="Actual garden mulch"),"actual bounded mulched bed mesh");
                zoom=3.6f;Present();yield return Capture("GardenActualMulch",.12f);
                mulchedBed.mulchMinutes=1;mulchedGame.Advance(2);DrawCommunity(0);
                Require(!mulchedBed.Mulched&&!System.Array.Exists(yard[0].GetComponentsInChildren<Transform>(true),t=>t.name=="Actual garden mulch"),"actual mulch depletion retires visible layer");
                Debug.Log("Garden detail smoke PASS: real planted, grown and harvested bed reflect actual crop state");inRun=false;RequestOrderlyExit();yield break;
            }
            if(vehicleRouteSmoke)
            {
                void Require(bool ok,string why){if(ok)return;Debug.LogError("Vehicle route smoke failed: "+why);inRun=false;RequestOrderlyExit(1);throw new System.InvalidOperationException(why);}
                var g=MapRoadPlanChecks.DriveFixture();Enter(g);Require(g.Car!=null&&g.boarding==0,"actual stationary occupied vehicle");
                yield return KeyUntil(Key.M,()=>mode==ScreenMode.Map);Require(mode==ScreenMode.Map,"actual stationary driver can open map without disembarking");
                mapRouteShown=true;mapRouteDirty=true;yield return null;Require(mapRoute!=null&&mapRoute.Ready&&mapRoute.Status=="Estimated road route to approach","actual map displays conservative vehicle road estimate");
                CenterMap(8,15);yield return Capture("VehicleSurveyedRouteEN",.12f);bool old=prefs.vi;prefs.vi=true;yield return Capture("VehicleSurveyedRouteVI",.12f);prefs.vi=old;
                Require(g.Car!=null&&g.pin>=0&&g.Car.speed<=.35f,"view retained driver and existing tracking");MapRoadPlanChecks.DriveChecks();Debug.Log("Vehicle route smoke PASS: actual stopped driver map, surveyed road graph and exterior approach, bilingual route and no travel or fuel mutation");inRun=false;RequestOrderlyExit();yield break;
            }
            if(surveyedRouteSmoke)
            {
                void Require(bool ok,string why){if(ok)return;Debug.LogError("Surveyed route smoke failed: "+why);inRun=false;RequestOrderlyExit(1);throw new System.InvalidOperationException(why);}
                var g=MapRoadPlanChecks.KnownHomeDetour();Enter(g);yield return KeyUntil(Key.M,()=>mode==ScreenMode.Map);
                Require(mode==ScreenMode.Map,"actual map screen");yield return null;mapRouteShown=true;mapRouteDirty=true;
                yield return new WaitForSecondsRealtime(.20f);
                Require(mapRoute!=null&&mapRoute.Ready&&mapRoute.Length>14.2f&&mapRoute.Points.Length>=6,"actual obstacle-aware route drawn in map");
                Require(g.X==-7&&g.Z==0&&g.pin==0&&g.marks.Count==1,"no movement, no new notes or tracking");
                yield return Capture("SurveyedRouteHomeDetour",.10f);
                g.marks[0].x=60;g.marks[0].z=95;mapRouteDirty=true;bool old=prefs.vi;prefs.vi=true;
                yield return WaitObserved(()=>!mapRouteDirty,5,"map repainted for unsurveyed destination");
                Require(mapRoute!=null&&!mapRoute.Ready&&mapRoute.Status=="Destination is not surveyed","actual UI refuses unsurveyed route");
                yield return Capture("SurveyedRouteUnknownVI",.10f);prefs.vi=old;
                Debug.Log("Surveyed route smoke PASS: actual drawn map route around shelter, read-only tracking, unexplored refusal and bilingual display");inRun=false;RequestOrderlyExit();yield break;
            }
            if(generatorServiceSmoke)
            {
                void Require(bool ok,string why){if(ok)return;Debug.LogError("Generator service smoke failed: "+why);inRun=false;RequestOrderlyExit(1);throw new System.InvalidOperationException(why);}
                var g=new Expedition{scares=false,silence=999,minutes=740};var home=g.parcels.Find(q=>q.Find(Fixture.Generator)!=null&&!q.Find(Fixture.Generator).state.broken);var generator=home.Find(Fixture.Generator);
                g.level=home.Level;g.X=g.CameraX=generator.X;g.Z=g.CameraZ=generator.Z-.5f;g.Refresh(true);g.Travel(0);g.enemies.Clear();g.Plant();generator.state.on=false;generator.state.fuel=0;Enter(g);Present();zoom=3.4f;yield return null;
                var prop=chunks[home.id].props.Find(v=>v.o==generator);
                Require(prop!=null&&prop.generatorService!=null&&prop.generatorService.state==GeneratorServiceLook.Off&&!prop.generatorService.exhaust.enabled&&!prop.bulb.enabled,"real unpowered fixture");
                g.bag.Add(Item.Fuel);g.Act(generator,"Refuel");g.Act(generator,"Switch on");Present();yield return null;
                Require(g.bag.Count(Item.Fuel)==0&&prop.generatorService.state==GeneratorServiceLook.Running&&prop.generatorService.exhaust.enabled&&prop.bulb.enabled,"actual paid running fixture");
                yield return Capture("GeneratorRunning",.12f);
                g.Advance(360);Present();yield return null;Require(generator.state.fuel==1&&prop.generatorService.state==GeneratorServiceLook.LowFuel,"real final fuel cycle");yield return Capture("GeneratorLowFuel",.12f);
                g.Advance(180);Present();yield return null;Require(!generator.state.on&&prop.generatorService.state==GeneratorServiceLook.Off&&!prop.generatorService.exhaust.enabled&&!prop.bulb.enabled,"actual fuel exhausted");yield return Capture("GeneratorExhausted",.12f);
                g=new Expedition{scares=false,silence=999,minutes=740};g.camp.claimed=true;g.camp.nextRaid=99;g.enemies.Clear();var generatorSite=new Installation{kind=Facility.Generator,bay=0,work=4};g.camp.sites.Add(generatorSite);Enter(g);DrawCommunity(0);Require(yardGeneratorDetails[0]==null,"unfinished site has no running detail");
                Require(g.Construct(generatorSite,"Work")=="Construction complete","actual final construction");DrawCommunity(0);Require(yardGeneratorDetails[0]!=null&&!yardGeneratorDetails[0].exhaust.enabled,"completed site off");
                g.bag.Add(Item.Fuel);Require(g.WaterAction("Fuel")=="Generator fueled","paid diesel");DrawCommunity(0);Require(yardGeneratorDetails[0].state==GeneratorServiceLook.Running&&yardGeneratorDetails[0].exhaust.enabled,"actual powered site");Present();yield return Capture("CampGeneratorRunning",.12f);
                g.Advance(305);DrawCommunity(0);Require(yardGeneratorDetails[0].state==GeneratorServiceLook.LowFuel,"actual low diesel");g.Advance(65);DrawCommunity(0);Require(yardGeneratorDetails[0].state==GeneratorServiceLook.Off&&!yardGeneratorDetails[0].exhaust.enabled,"actual depleted diesel");
                Debug.Log("Generator service smoke PASS: actual fixture and camp generator art follow paid fuel and depletion");inRun=false;RequestOrderlyExit();yield break;
            }
            if(adultFaceSmoke)
            {
                void Require(bool ok,string why){if(ok)return;Debug.LogError("Adult face smoke failed: "+why);inRun=false;RequestOrderlyExit(1);throw new System.InvalidOperationException(why);}
                Show(ScreenMode.Character);
                foreach(var id in new[]{SurvivorOrigin.ClinicAide,SurvivorOrigin.Projectionist,SurvivorOrigin.Morgan,SurvivorOrigin.RailTechnician})
                {
                    OpenCharacterPreview(id);for(int i=0;i<60&&!characterPreviewReady;i++)yield return null;
                    Require(characterPreviewReady&&survivor.ActiveFace.Equals(OriginFaceGeometry.Profile(id)),"actual selected geometry "+id);
                    var actor=GameObject.Find("Survivor");Require(actor,"real animated survivor");
                    var all=actor.GetComponentsInChildren<SkinnedMeshRenderer>(true);var eyes=System.Array.Find(all,q=>q.name=="Eyes");var cornea=System.Array.Find(eyes.sharedMaterials,m=>m.name=="Cornea");
                    Require(cornea&&Mathf.Abs(cornea.GetColor("_BaseColor").a-.08f)<.001f&&cornea.renderQueue==(int)UnityEngine.Rendering.RenderQueue.Transparent&&cornea.GetTexture("_BaseMap")==Texture2D.whiteTexture&&cornea.GetFloat("_ZWrite")==0,"true living eye cornea material");
                    ToggleCharacterPreviewDetail();for(int i=0;i<60&&!characterPreviewReady;i++)yield return null;yield return Capture(id+"AdultFaceFront",.12f);
                    TurnCharacterFace();for(int i=0;i<60&&!characterPreviewReady;i++)yield return null;yield return Capture(id+"AdultFaceSide",.12f);CloseCharacterPreview();
                }
                Debug.Log("Adult face smoke PASS: real synchronized adult geometry and true living eye cornea with actual portraits");inRun=false;RequestOrderlyExit();yield break;
            }
            if(civilianCoverSmoke)
            {
                void Require(bool ok,string why){if(ok)return;Debug.LogError("Civilian cover smoke failed: "+why);inRun=false;RequestOrderlyExit(1);throw new System.InvalidOperationException(why);}
                var g=CivilianCoverChecks.Worksite();var p=g.camp.people[0];var e=g.enemies[0];float load=g.locker.Load;Enter(g);
                g.Step(0,0,false,false,false,.05f);Require(p.civilianCover&&p.activity=="Moving behind cover"&&p.job==Duty.Farmer,"actual visible encounter interrupts ordinary task");
                for(int i=0;i<60&&p.activity!="Waiting behind cover";i++){float x=p.x,z=p.z;g.Step(0,0,false,false,false,.05f);Require(p.Gap(x,z)<.25f&&!g.obstacles.Exists(b=>b.Overlaps(p.x,p.z)),"physical cover route");}
                Require(p.activity=="Waiting behind cover"&&!g.VisualClear(p.x,p.z,e.x,e.z)&&p.Gap(-8,-8)>.9f&&g.locker.Load==load,"reached genuine occluded cover without reward");Present();yield return Capture("CivilianBehindCover",.04f);
                g.enemies.Clear();for(int i=0;i<160;i++)g.Step(0,0,false,false,false,.05f);
                Require(!p.civilianCover&&p.job==Duty.Farmer&&p.activity=="Waiting for supplies or task","bounded response resumes real role");
                Debug.Log("Civilian cover smoke PASS: actual visible cue, physical reachable cover, finite wait, original duty");inRun=false;RequestOrderlyExit();yield break;
            }
            if(linhGardenSmoke)
            {
                void Require(bool ok,string why){if(ok)return;Debug.LogError("Linh garden smoke failed: "+why);inRun=false;RequestOrderlyExit(1);throw new System.InvalidOperationException(why);}
                var g=new Expedition{scares=false,silence=999,minutes=700};g.enemies.Clear();for(int i=0;i<9;i++)if(!g.explored.Contains(i))g.explored.Add(i);
                void At(float x,float z){g.level=0;g.climb=0;g.X=g.CameraX=x;g.Z=g.CameraZ=z;g.Plant();g.Refresh(true);g.Travel(0);g.Progress();}
                At(0,0);g.Claim();g.Claim();Require(g.camp.claimed,"actual claim");g.camp.nextRaid=99;
                At(-2,-6);g.Salvage();Require(g.camp.seeds==5&&g.bag.Count(Item.Wood)==5,"finite timber and seeds");
                var linhPlot=new Installation{kind=Facility.Garden,bay=0};Require(g.PlaceSite(linhPlot).Contains("Materials")&&linhPlot.work>0,"paid building");while(linhPlot.work>0)g.Construct(linhPlot,"Work");
                var p=g.GardenLinh;At(p.x,p.z-.9f);Require(g.TalkNear()==p,"real Linh");g.Recruit(p,"Talk");int water=g.bag.Count(Item.Water);Require(g.Recruit(p,"Help")=="Ready to travel"&&g.bag.Count(Item.Water)==water-1,"actual paid rescue");g.Recruit(p,"Follow");
                p.level=0;p.x=g.camp.GateX;p.z=g.camp.GateZ;At(g.camp.GateX,g.camp.GateZ);for(int i=0;i<120&&!p.joined;i++)g.Step(0,0,false,false,false,1f/30);At(p.x+.7f,p.z);
                Require(p.joined&&g.LinhGardenActive&&g.TrackLinhGarden(),"actual joined gate and local request");Enter(g);Show(ScreenMode.Journal);yield return null;chroniclePage=true;personalPage=false;chronicleChoice=17;yield return Capture("LinhGardenRequest",.10f);Show(ScreenMode.Play);
                At(0,-6);Require(g.DrawWater().Contains("Jug")&&g.WaterAction("Pour")=="Poured 4 L","actual standpipe water");At(linhPlot.X+1.2f,linhPlot.Z);int seed=g.camp.seeds;
                Require(g.Tend(linhPlot,1,"Plant")=="Planted Carrots"&&g.camp.seeds==seed-1&&g.Tend(linhPlot,0,"Water")=="Watered • 1 L"&&g.camp.raw==3,"actual seed and water used");
                g.Advance(725);Require(linhPlot.Stage==5&&p.hp>0,"actual calendar growth");Present();yield return Capture("LinhMatureGarden",.12f);
                int food=g.locker.Count(Item.Food),seeds=g.camp.seeds;Require(g.Tend(linhPlot,0,"Harvest").StartsWith("Stored")&&g.linhGardenStatus==Expedition.LinhGardenHarvested&&g.locker.Count(Item.Food)==food+Seed.All[1].yield&&g.camp.seeds==seeds+2,"finite real harvest");
                Require(g.Tend(linhPlot,0,"Plant")=="Planted Potatoes"&&g.camp.seeds==seeds+1,"real optional replant");At(p.x+.7f,p.z);int points=g.MissionSkillPoints;Require(g.LinhGardenReady&&g.FileLinhGarden()=="Harvest and sowing filed"&&g.linhGardenStatus==Expedition.LinhGardenReplanted&&g.MissionSkillPoints==points,"actual local report without repeat currency");
                Show(ScreenMode.Journal);chroniclePage=true;personalPage=false;chronicleChoice=17;bool old=prefs.vi;prefs.vi=true;yield return Capture("LinhGardenFiledVI",.12f);prefs.vi=old;
                Debug.Log("Linh garden smoke PASS: actual rescue, paid garden, growth, finite harvest and optional real replant report");inRun=false;RequestOrderlyExit();yield break;
            }
            if(neighborAppearanceSmoke)
            {
                void Require(bool ok,string why){if(ok)return;Debug.LogError("Neighbor appearance smoke failed: "+why);inRun=false;RequestOrderlyExit(1);throw new System.InvalidOperationException(why);}
                var g=ResidentSocialChecks.SocialHome();economy=false;Enter(g);zoom=4.7f;
                yield return new WaitForSecondsRealtime(.35f);
                DrawCommunity(0);
                yield return new WaitForSecondsRealtime(.25f);
                Require(neighbors[0]!=null&&neighbors[1]!=null&&neighbors[0].NeighborName=="Linh"&&neighbors[1].NeighborName=="Marcus","actual community actors visible");
                Require(neighbors[0].ActiveHair==OriginHairStyle.LayeredBob&&neighbors[0].NeighborGarment==OriginUpperGarment.Shirt&&neighbors[0].VisibleHairCount==1,"Linh has her own real bob and working shirt");
                Require(neighbors[1].ActiveHair==OriginHairStyle.ShortCropped&&neighbors[1].NeighborGarment==OriginUpperGarment.Jacket&&neighbors[1].VisibleHairCount==0,"Marcus has his own physique and actual helmet");
                Require(faces[0]&&faces[1]&&faces[0].width==256&&faces[1].height==352,"actual desktop resident portraits");
                var lin=GameObject.Find("Neighbor 1");var marc=GameObject.Find("Neighbor 2");
                Require(lin&&marc&&System.Array.TrueForAll(lin.GetComponentsInChildren<Renderer>(true),r=>r.gameObject.layer!=22)&&System.Array.TrueForAll(marc.GetComponentsInChildren<Renderer>(true),r=>r.gameObject.layer!=23),"photo capture restores real world render layers");
                yield return Capture("IndividualNeighbors",.16f);
                Show(ScreenMode.Camp);section=3;member=0;yield return Capture("LinhPortrait",.15f);
                member=1;yield return Capture("MarcusPortrait",.15f);
                Require(g.camp.people[0].Name=="Linh"&&g.camp.people[1].Name=="Marcus","unchanged game identities");
                Debug.Log("Neighbor appearance smoke PASS: actual distinct neighbor hair, fitted garments, helmet and higher-resolution crew portraits");inRun=false;RequestOrderlyExit();yield break;
            }
            if(strapRouteSmoke)
            {
                void Require(bool ok,string why){if(ok)return;Debug.LogError("Strap route smoke failed: "+why);inRun=false;RequestOrderlyExit(1);throw new System.InvalidOperationException(why);}
                Show(ScreenMode.Character);foreach(var id in new[]{SurvivorOrigin.ClinicAide,SurvivorOrigin.Projectionist})
                {
                    OpenCharacterPreview(id);for(int i=0;i<60&&!characterPreviewReady;i++)yield return null;
                    Require(characterPreviewReady&&survivor.OriginAccessoriesMatch(id)&&survivor.ActiveUpperGarment==OriginUpperGarment.Shirt,"actual longer collar route on true fitted shirt");
                    yield return Capture("StrapRouteOutfit_"+id,.12f);ToggleCharacterPreviewDetail();for(int i=0;i<60&&!characterPreviewReady;i++)yield return null;yield return Capture("StrapRouteClose_"+id,.12f);CloseCharacterPreview();
                }
                var g=new Expedition{scares=false,silence=999};g.ChooseOrigin(SurvivorOrigin.ClinicAide);g.enemies.Clear();Enter(g);zoom=3.1f;g.bag.Add(Item.Coat);g.Equip(System.Array.IndexOf(g.bag.ids,(int)Item.Coat));Present();yield return null;
                Require(survivor.ActiveUpperGarment==OriginUpperGarment.Jacket&&survivor.OriginAccessoriesMatch(g.Origin),"actual coat keeps same fitted strap");touchCrouch=true;for(int i=0;i<12;i++){g.Step(.2f,0,false,true,false,.05f);Present();yield return null;}yield return Capture("StrapRouteCoatCrouch",.12f);touchCrouch=false;
                Debug.Log("Strap route smoke PASS: actual role cloth collar-to-pouch and badge routing, coat and crouch");inRun=false;RequestOrderlyExit();yield break;
            }
            if(listenerOrientSmoke)
            {
                void Require(bool ok,string why){if(ok)return;Debug.LogError("Listener orientation smoke failed: "+why);inRun=false;RequestOrderlyExit(1);throw new System.InvalidOperationException(why);}
                var g=ListenerOrientChecks.RoadListener(out var e);float x=e.x,z=e.z,initial=e.listenerOrientTime,life=e.memory;
                Require(e.ListeningForCue&&e.intent==Intent.Investigate&&initial>.35f,"actual weak accepted cue initiates bounded pause");
                for(int i=0;i<3;i++){g.Think(.05f,true);Require(e.x==x&&e.z==z&&e.ListeningForCue,"actual planted orientation");}
                Require(e.memory<life&&e.listenerOrientTime<initial,"normal memory budget consumed");
                g.CameraX=(g.X+e.x)*.5f;g.CameraZ=(g.Z+e.z)*.5f;Enter(g);zoom=7.5f;yield return Capture("ListenerPausesForActualSound",.04f);
                for(int i=0;i<18;i++)g.Think(.05f,true);
                Require(!e.ListeningForCue&&Expedition.Distance(e.x,e.z,x,z)>.35f,"real movement resumes toward retained cue");Present();yield return Capture("ListenerFollowsOldSound",.12f);
                g=ListenerOrientChecks.PoliceListener(out var muffled);Require(muffled.ListeningForCue&&muffled.listenerOrientTime>.5f,"actual obstructed acoustic cue");
                Enter(g);yield return Capture("ListenerMuffledPoliceCue",.04f);
                Debug.Log("Listener orientation smoke PASS: actual distant and muffled acoustic cues, bounded pause and real movement");inRun=false;RequestOrderlyExit();yield break;
            }
            if(expertMendingSmoke)
            {
                void Require(bool ok,string why){if(ok)return;Debug.LogError("Expert mending smoke failed: "+why);inRun=false;RequestOrderlyExit(1);throw new System.InvalidOperationException(why);}
                var g=new Expedition{scares=false,silence=999,minutes=740};g.camp.claimed=true;g.camp.nextRaid=99;g.X=g.CameraX=-2;g.Z=g.CameraZ=-6;g.Refresh(true);g.Travel(0);g.enemies.Clear();g.Plant();g.locker.Add(Item.Wood);g.locker.Add(Item.Parts,22);
                var stove=new Installation{bay=1,kind=Facility.Hearth};Require(g.PlaceSite(stove)=="Materials committed • work here or assign a builder","actual paid construction");while(!stove.Ready)g.Construct(stove,"Work");
                Require(g.SkillXP(PlayerSkill.Workshop)==2&&!g.ExpertMendingUnlocked,"actual early rank before mastery");Enter(g);Show(ScreenMode.Record);skillsOpen=true;yield return null;specializationsOpen=false;pointLedgerOpen=false;practiceGuideOpen=true;practiceGuideSkill=PlayerSkill.Workshop;yield return Capture("ExpertMendingLocked",.12f);Show(ScreenMode.Play);
                while(g.SkillXP(PlayerSkill.Workshop)<20){if(g.SkillDaily(PlayerSkill.Workshop)==5){g.day++;g.minutes=740;}stove.hp=stove.MaxHealth-20;int stock=g.Stock(Item.Parts);Require(g.Construct(stove,"Repair")=="Repaired"&&g.Stock(Item.Parts)==stock-1,"actual finite workshop practice");}
                Require(g.ExpertMendingUnlocked&&g.SkillRank(PlayerSkill.Workshop)==3&&g.TalentRank(PlayerSkill.Workshop)==0,"actual XP mastery no purchased rank");
                var table=g.shelter.Find(Fixture.Table);g.X=g.CameraX=table.X;g.Z=g.CameraZ=table.Z-.85f;g.Refresh(true);g.Travel(0);g.gear[1]=(int)Item.Coat+1;g.damage[1]=80;g.locker.Add(Item.Cloth);
                int earned=g.SkillPointsEarned,cloth=g.locker.Count(Item.Cloth);float minute=g.minutes;Require(g.ExpertMendWornGarment(1)=="Expert mending complete"&&g.damage[1]==30&&g.locker.Count(Item.Cloth)==cloth-1&&Mathf.Abs(g.minutes-minute-8)<.01f&&g.SkillPointsEarned==earned,"actual one-cloth eight-minute mastery action");
                Show(ScreenMode.Record);skillsOpen=true;practiceGuideOpen=true;practiceGuideSkill=PlayerSkill.Workshop;bool old=prefs.vi;prefs.vi=true;yield return Capture("ExpertMendingUnlockedVI",.12f);prefs.vi=old;
                Debug.Log("Expert mending smoke PASS: genuine paid practice mastery, usable skill action, finite cloth and unchanged points");inRun=false;RequestOrderlyExit();yield break;
            }
            if(residentialFloorWearSmoke)
            {
                void Require(bool ok,string why){if(ok)return;Debug.LogError("Residential floor wear smoke failed: "+why);inRun=false;RequestOrderlyExit(1);throw new System.InvalidOperationException(why);}
                var g=new Expedition{scares=false,silence=999,minutes=850};g.enemies.Clear();var house=g.ByKey(2);var chair=house.Find(Fixture.Chair);g.X=g.CameraX=chair.X+1;g.Z=g.CameraZ=chair.Z+.6f;g.Refresh(true);g.Travel(0);g.Plant();Enter(g);Present();yield return null;
                var trace=chunks[house.id].residentialFloor.Find(q=>q.fixture==chair);Require(trace!=null&&trace.rim.gameObject.activeSelf&&!trace.shadow.gameObject.activeSelf,"actual original occupied footprint");var at=trace.shadow.position;int objects=house.items.Count,drop=g.drops.Count;
                yield return Capture("ResidentialChairBefore",.12f);g.Act(chair,"Move");Present();yield return null;
                Require(ResidentialFloorWear.Exposed(chair)&&trace.shadow.gameObject.activeSelf&&trace.shadow.position==at&&house.items.Count==objects&&g.drops.Count==drop,"actual moved chair exposes dust without fake item");yield return Capture("ResidentialChairMoved",.12f);
                g.X=g.CameraX=chair.X+1;g.Z=g.CameraZ=chair.Z;g.Refresh(true);g.Act(chair,"Dismantle");Present();yield return null;
                Require(chair.state.removed&&trace.shadow.gameObject.activeSelf&&trace.shadow.position==at,"actual dismantling retains historical floor wear");yield return Capture("ResidentialChairDismantled",.12f);
                // Actual versioned new-game homes, varied floors and
                // physically supported domestic detail; legacy above remains
                // exactly the existing move/dismantle scenario.
                var upgraded=new Expedition{scares=false,silence=999,minutes=800};
                Require(upgraded.EnableResidentialIdentity(),"actual new-version layout opt-in");
                upgraded.enemies.Clear();bool originalEconomy=economy;economy=false;Enter(upgraded);
                bool oldLanguage=prefs.vi;int examples=0;
                foreach(var id in new[]{19,21,23})
                {
                    var h=upgraded.ByKey(id);
                    upgraded.X=upgraded.CameraX=h.x;upgraded.Z=upgraded.CameraZ=h.z-h.d-4;
                    upgraded.Refresh(true);upgraded.Travel(0);zoom=7;Present();
                    yield return Capture("CountyRoof"+id,.24f);
                }
                foreach(var id in new[]{23,21,46,19,172,593})
                {
                    var h=upgraded.ByKey(id);Require(h!=null&&h.residentialLayout==ResidentialIdentity.Version,"real versioned parcel "+id);
                    var front=h.Find(Fixture.Table)??h.Find(Fixture.Desk)??h.Find(Fixture.Sofa);
                    bool foundApproach=false;float px=0,pz=0;
                    for(int n=0;n<3&&!foundApproach;n++)for(int k=0;k<24;k++)
                    {
                        float a=(float)(k*System.Math.PI/12),r=1.2f+n*.27f;
                        px=front.X+Mathf.Cos(a)*r;pz=front.Z+Mathf.Sin(a)*r;
                        if(h.Room(px,pz)==0&&ResidentialIdentity.Free(h,px,pz)&&h.Sight(px,pz,front.X,front.Z)){foundApproach=true;break;}
                    }
                    Require(foundApproach,"actual unobstructed front room approach "+id);
                    upgraded.level=h.Level;upgraded.X=upgraded.CameraX=px;upgraded.Z=upgraded.CameraZ=pz;
                    upgraded.Refresh(true);upgraded.Travel(0);upgraded.Plant();zoom=3.6f;upgraded.noticeTime=upgraded.eventTime=0;
                    prefs.vi=examples%2!=0;
                    if(examples>=4)
                    {
                        bool rain=false;
                        for(int day=1;day<11&&!rain;day++)for(int minute=1170;minute<1440;minute+=30)
                            if(WeatherCalendar.Raining(day,minute,upgraded.CalendarOffset))
                            {upgraded.day=day;upgraded.minutes=minute;rain=true;break;}
                        Require(upgraded.Raining&&upgraded.Night,"actual dark/rain county weather");
                    }
                    Present();yield return null;
                    int key=h.below?.id??h.id;
                    Require(chunks.TryGetValue(key,out var room)&&room.parcel==h&&room.residenceInterior&&room.residenceInterior.gameObject.activeSelf&&
                        room.residenceFloorMeshes.Count>=2,"actual streamed residential floor and room mesh "+id);
                    var renderers=room.residenceInterior.GetComponentsInChildren<MeshRenderer>();
                    var names=new System.Collections.Generic.HashSet<string>();
                    foreach(var r in renderers)names.Add(r.sharedMaterial.name);
                    Require(names.Count>=2&&room.residenceInterior.GetComponentsInChildren<Collider>(true).Length==0,
                        "actual distinct textured floors, no false physical surfaces "+id);
                    Require(room.props.Exists(p=>p.residentialDressing&&p.residentialDressing.GetComponentsInChildren<Collider>(true).Length==0),
                        "actual supported cosmetic household effects "+id);
                    if(h.below!=null)
                    {
                        // The upper finish mesh must not occupy the walkable
                        // opening shared with the actual authored staircase.
                        var low=h.below.Find(Fixture.Stairs);var high=h.Find(Fixture.Stairs);
                        var point=new Vector2(low.X-h.x,(low.Z+high.Z)*.5f-h.z);
                        bool inside=false;
                        foreach(var mesh in room.residenceFloorMeshes)
                        {
                            var verts=mesh.vertices;var tri=mesh.triangles;
                            for(int j=0;j<tri.Length;j+=3)
                            {
                                var A=verts[tri[j]];var B=verts[tri[j+1]];var C=verts[tri[j+2]];
                                float Min(float a,float b,float c)=>Mathf.Min(a,Mathf.Min(b,c));
                                float Max(float a,float b,float c)=>Mathf.Max(a,Mathf.Max(b,c));
                                if(point.x>Min(A.x,B.x,C.x)&&point.x<Max(A.x,B.x,C.x)&&point.y>Min(A.z,B.z,C.z)&&point.y<Max(A.z,B.z,C.z))inside=true;
                            }
                        }
                        Require(!inside,"actual upper finish leaves physical stair opening");
                    }
                    yield return Capture("Residence_"+id+"_Interior",.12f);
                    zoom=2.65f;Present();yield return Capture("Residence_"+id+"_Detail",.12f);
                    if(id==21)
                    {
                        var trunk=h.items.Find(f=>ResidentialIdentity.Trunk(f)>0);
                        Require(trunk!=null,"real trunk");
                        BathWaterChecks.Stand(upgraded,trunk);Present();yield return null;
                        var prop=chunks[h.id].props.Find(p=>p.o==trunk);
                        Require(prop.trunkLid && prop.model.gameObject.activeInHierarchy,"visible hinged chest");
                        yield return Capture("CountyChestClosed",.12f);
                        upgraded.Act(trunk,"Open");
                        yield return WaitObserved(()=>Quaternion.Angle(Quaternion.identity,prop.trunkLid.localRotation)>80,8,"chest hinge");
                        yield return Capture("CountyChestOpen",.12f);
                        upgraded.Act(trunk,"Close");
                        var range=h.Find(Fixture.Oven);
                        Require(range!=null&&ResidentialIdentity.DetailedRange(range),"actual ordinary Oak cooker");
                        BathWaterChecks.Stand(upgraded,range);upgraded.enemies.Clear();Present();yield return null;
                        var cooker=chunks[h.id].props.Find(p=>p.o==range);
                        Require(cooker!=null&&cooker.model.name.StartsWith("ResidenceRange.")&&cooker.moving&&cooker.moving.name.StartsWith("ResidenceRangeDoor.")&&
                            cooker.model.GetComponentsInChildren<Collider>(true).Length==0,"actual imported detailed cooker and original collision unchanged");
                        if(range.state.open)upgraded.Act(range,"Close");
                        yield return WaitObserved(()=>Quaternion.Angle(cooker.model.rotation,cooker.moving.rotation)<2,8,"actual cooker closed door");
                        yield return Capture("ResidenceDetailedCookerClosed",.12f);
                        upgraded.Act(range,"Open");
                        yield return WaitObserved(()=>Quaternion.Angle(cooker.model.rotation,cooker.moving.rotation)>90,8,"actual bottom-hinged open oven");
                        Require(range.state.open&&Quaternion.Angle(cooker.model.rotation,cooker.moving.rotation)>90,"actual accepted oven state and physical downward door");
                        yield return Capture("ResidenceDetailedCookerOpen",.12f);
                        var fridge=h.Find(Fixture.Fridge);
                        Require(fridge!=null&&ResidentialIdentity.DetailedChiller(fridge),"actual ordinary Oak refrigerator");
                        BathWaterChecks.Stand(upgraded,fridge);upgraded.enemies.Clear();Present();yield return null;
                        var fridgeProp=chunks[h.id].props.Find(p=>p.o==fridge);
                        Require(fridgeProp!=null&&fridgeProp.model.name.StartsWith("ResidenceChiller.")&&fridgeProp.moving&&fridgeProp.moving.name.StartsWith("ResidenceChillerDoor.")&&
                            fridgeProp.model.GetComponentsInChildren<Collider>(true).Length==0,"actual imported refrigerator and same original collider envelope");
                        int beforeStock=fridge.state.stock;
                        if(fridge.state.open)upgraded.Act(fridge,"Close");
                        yield return WaitObserved(()=>Quaternion.Angle(fridgeProp.model.rotation,fridgeProp.moving.rotation)<2,8,"actual refrigerator closed door");
                        yield return Capture("ResidenceDetailedChillerClosed",.12f);
                        upgraded.Act(fridge,"Open");
                        yield return WaitObserved(()=>Quaternion.Angle(fridgeProp.model.rotation,fridgeProp.moving.rotation)>90,8,"actual open refrigerator door");
                        Require(fridge.state.open&&fridge.state.stock==beforeStock,"opening visual interior did not create or take stock");
                        yield return Capture("ResidenceDetailedChillerOpen",.12f);
                        var sink=h.Find(Fixture.Sink);
                        Require(sink!=null&&ResidentialIdentity.DetailedSink(sink),"actual ordinary Oak kitchen basin");
                        BathWaterChecks.Stand(upgraded,sink);upgraded.enemies.Clear();
                        if(!sink.state.on)upgraded.Act(sink,"Switch on");Present();yield return null;
                        var sinkProp=chunks[h.id].props.Find(p=>p.o==sink);
                        Require(sink.state.on&&sinkProp!=null&&sinkProp.model.name.StartsWith("ResidenceKitchenSink.")&&sinkProp.basinFlow!=null&&sinkProp.basinFlow.residence&&
                            sinkProp.basinFlow.root.gameObject.activeSelf&&Mathf.Abs(sinkProp.basinFlow.ripple.localPosition.y-BasinFlowAppearance.ResidenceDrainY)<.001f,"actual imported recessed bowl and aligned real tap flow");
                        int sinkStock=sink.state.stock,waterBefore=upgraded.bag.Count(Item.Water);
                        Require(sinkStock>0,"original finite cistern present");upgraded.Act(sink,"Fill");
                        Require(sink.state.stock==sinkStock-1&&upgraded.bag.Count(Item.Water)==waterBefore+1,"actual unchanged bottle draw and cistern");
                        Require(highlight.enabled&&highlight.intensity<=.48f&&highlight.intensity>=.34f&&highlight.range<=2.06f,
                            "actual subtle focus accent, preserves native visual interaction cue without old overbright spotlight");
                        yield return Capture("ResidenceDetailedBasinFlow",.12f);
                        upgraded.Act(sink,"Switch off");Present();yield return null;
                        Require(!sinkProp.basinFlow.root.gameObject.activeSelf,"actual tap off hides flow");
                        var toilet=h.Find(Fixture.Toilet);
                        Require(toilet!=null&&ResidentialIdentity.DetailedToilet(toilet),"actual Oak residential toilet");
                        BathWaterChecks.Stand(upgraded,toilet);upgraded.enemies.Clear();Present();yield return null;
                        var toiletProp=chunks[h.id].props.Find(p=>p.o==toilet);
                        Require(toiletProp!=null&&toiletProp.model.name.StartsWith("ResidencePorcelainToilet.")&&toiletProp.model.GetComponentsInChildren<Collider>(true).Length==0,"actual original fitted hollow porcelain, no added collision");
                        int waterAfter=upgraded.bag.Count(Item.Water);upgraded.Act(toilet,"Inspect");
                        Require(upgraded.notice=="The tank is dry."&&upgraded.bag.Count(Item.Water)==waterAfter,"actual original dry toilet inspection, no invented water");
                        yield return Capture("ResidenceDetailedPorcelainToilet",.12f);
                        var bed=h.Find(Fixture.Bed);
                        Require(ResidentialIdentity.DetailedBed(bed),"actual ordinary Oak bed");
                        BathWaterChecks.Stand(upgraded,bed);upgraded.enemies.Clear();Present();yield return null;
                        var bedProp=chunks[h.id].props.Find(p=>p.o==bed);
                        Require(bedProp!=null&&bedProp.model.name.StartsWith("ResidenceSingleBed.")&&
                            bedProp.model.GetComponentsInChildren<Collider>(true).Length==0&&
                            bedProp.model.GetComponentsInChildren<MeshRenderer>(true).Length>0&&
                            bed.Solid&&bed.Actions(upgraded).Contains("Sleep"),"actual fitted single bed retains original rest and collision");
                        yield return Capture("ResidenceDetailedSingleBed",.12f);
                        var clockFixture=h.Find(Fixture.Clock);
                        Require(clockFixture!=null&&ResidentialIdentity.DetailedClock(clockFixture),"actual ordinary Oak tabletop clock");
                        BathWaterChecks.Stand(upgraded,clockFixture);upgraded.enemies.Clear();
                        float priorClockMinutes=upgraded.minutes;upgraded.minutes=375;Present();yield return null;
                        var clockProp=chunks[h.id].props.Find(p=>p.o==clockFixture);
                        Require(clockProp!=null&&clockProp.model.name.StartsWith("ResidenceClock.")&&clockProp.clockHour&&clockProp.clockMinute&&
                            clockProp.clockHour.parent==clockProp.model&&clockProp.clockMinute.parent==clockProp.model&&
                            clockProp.model.GetComponentsInChildren<Collider>(true).Length==0&&
                            Quaternion.Angle(clockProp.clockHour.localRotation,Quaternion.Euler(0,0,-187.5f))<.2f&&
                            Quaternion.Angle(clockProp.clockMinute.localRotation,Quaternion.Euler(0,0,-90))<.2f,"actual imported clock face and independent fitted 06:15 hands");
                        upgraded.Act(clockFixture,"Inspect");Require(upgraded.notice=="Clock reads 6:15","actual same fixture reading as its moving hands");
                        yield return Capture("ResidenceClock0615",.12f);
                        upgraded.minutes=720;Present();yield return null;
                        Require(Quaternion.Angle(clockProp.clockMinute.localRotation,Quaternion.identity)<.2f&&Quaternion.Angle(clockProp.clockHour.localRotation,Quaternion.identity)<.2f,"actual clock hands update to noon rather than stale cached pose");
                        yield return Capture("ResidenceClockNoon",.12f);
                        upgraded.minutes=priorClockMinutes;
                        var wardrobe=h.Find(Fixture.Wardrobe);
                        Require(ResidentialIdentity.DetailedWardrobe(wardrobe),"actual Oak wardrobe");
                        BathWaterChecks.Stand(upgraded,wardrobe);upgraded.enemies.Clear();Present();yield return null;
                        var wardrobeProp=chunks[h.id].props.Find(p=>p.o==wardrobe);
                        Require(wardrobeProp!=null&&wardrobeProp.model.name.StartsWith("ResidenceWardrobe.")&&wardrobeProp.moving&&
                            wardrobeProp.moving.name.StartsWith("ResidenceWardrobeDoor.")&&wardrobeProp.model.GetComponentsInChildren<Collider>(true).Length==0,
                            "actual detailed housing and existing single hinged wardrobe door");
                        int originalWardrobeStock=wardrobe.state.stock;
                        if(wardrobe.state.open)upgraded.Act(wardrobe,"Close");
                        yield return WaitObserved(()=>Quaternion.Angle(wardrobeProp.model.rotation,wardrobeProp.moving.rotation)<2,8,"actual closed wardrobe");
                        yield return Capture("ResidenceDetailedWardrobeClosed",.12f);
                        upgraded.Act(wardrobe,"Open");
                        yield return WaitObserved(()=>Quaternion.Angle(wardrobeProp.model.rotation,wardrobeProp.moving.rotation)>90,8,"actual open wardrobe");
                        Require(wardrobe.state.open&&wardrobe.state.stock==originalWardrobeStock,"actual unchanged finite wardrobe contents");
                        yield return Capture("ResidenceDetailedWardrobeOpen",.12f);
                        var hamper=h.Find(Fixture.Laundry);
                        Require(ResidentialIdentity.DetailedHamper(hamper),"actual ordinary Oak hamper");
                        BathWaterChecks.Stand(upgraded,hamper);upgraded.enemies.Clear();Present();yield return null;
                        var hamperProp=chunks[h.id].props.Find(p=>p.o==hamper);
                        Require(hamperProp!=null&&hamperProp.model.name.StartsWith("ResidenceHamper.")&&hamperProp.moving&&hamperProp.moving.name.StartsWith("ResidenceHamperLid.")&&!hamperProp.model.GetComponentInChildren<Collider>(),"actual original hollow hamper and independent hinge");
                        int hamperStock=hamper.state.stock;
                        if(hamper.state.open)upgraded.Act(hamper,"Close");
                        yield return WaitObserved(()=>Quaternion.Angle(hamperProp.model.rotation,hamperProp.moving.rotation)<2,8,"actual fitted hamper lid closed");
                        yield return Capture("ResidenceHamperClosed",.12f);
                        upgraded.Act(hamper,"Open");
                        yield return WaitObserved(()=>Quaternion.Angle(hamperProp.model.rotation,hamperProp.moving.rotation)>75,8,"actual fitted hamper lid opened");
                        Require(hamper.state.open&&hamper.state.stock==hamperStock,"opening actual hamper leaves original stock untouched");
                        upgraded.Act(hamper,"Search");upgraded.Travel(4);Present();yield return null;
                        Require(hamper.state.searched&&hamperProp.content&&hamperProp.content.gameObject.activeSelf&&
                            (hamperProp.content.position-hamperProp.model.position).sqrMagnitude<.16f,"actual timed search shows existing finite cloth inside original fitted opening");
                        yield return Capture("ResidenceHamperOpen",.12f);
                        var washer=h.Find(Fixture.Washer);
                        Require(Expedition.HouseholdWasher(washer)&&washer.id==2129,"actual existing Oak household washer");
                        BathWaterChecks.Stand(upgraded,washer);upgraded.enemies.Clear();Present();yield return null;
                        var washerProp=chunks[h.id].props.Find(p=>p.o==washer);
                        Require(washerProp!=null&&washerProp.model.gameObject.activeSelf&&washerProp.model.name.StartsWith("ResidenceWasher.")&&
                            washerProp.moving&&washerProp.moving.name.StartsWith("ResidenceWasherDoor.")&&washerProp.washerCloth&&washerProp.washerCloth.gameObject.activeInHierarchy&&
                            !washerProp.model.GetComponentInChildren<Collider>(),"actual streamed detailed household washer with original trapped cloth and no added collision");
                        bool glazed=false;
                        foreach(var rr in washerProp.moving.GetComponentsInChildren<MeshRenderer>())foreach(var mat in rr.sharedMaterials)
                            if(mat.name=="ResidenceWasherWindow")glazed=mat.renderQueue==(int)UnityEngine.Rendering.RenderQueue.Transparent&&Mathf.Abs(mat.GetColor("_BaseColor").a-.23f)<.001f;
                        Require(glazed,"actual fitted translucent washer glazing");
                        // The shipped mesh intentionally has Read/Write off.
                        // Do not access CPU triangle buffers. The full art gate
                        // already verified 4908 triangles; assert the exact
                        // imported 9248-vertex shared body mesh from Resources
                        // is used by the actual streamed prop (not its cloth).
                        var washerAsset=Resources.Load<GameObject>("Art/Models/ResidenceWasher");
                        var bodyMeshes=washerAsset.GetComponentsInChildren<MeshFilter>(true).Select(m=>m.sharedMesh).Where(m=>m).ToArray();
                        var liveMeshes=washerProp.model.GetComponentsInChildren<MeshFilter>(true).Select(m=>m.sharedMesh).Where(m=>m).ToArray();
                        Debug.Log("Actual rear washer mesh vertices: imported="+bodyMeshes.Sum(m=>m.vertexCount)+" live="+string.Join(",",liveMeshes.Select(m=>m.name+":"+m.vertexCount)));
                        Require(bodyMeshes.Sum(m=>m.vertexCount)==9248&&bodyMeshes.All(m=>liveMeshes.Contains(m)),"actual exact imported recessed rear cabinet geometry in native scene");
                        yield return Capture("ResidenceHouseholdLaundryTrapped",.12f);
                        var priorWasherCamera=view.transform.rotation;
                        view.transform.rotation=Quaternion.Euler(35,washer.yaw+180,0);Present();yield return Capture("ResidenceHouseholdLaundryFront",.12f);
                        view.transform.rotation=priorWasherCamera;Present();
                        int clothBefore=upgraded.bag.Count(Item.Cloth);float laundryStart=upgraded.MealNow;
                        upgraded.Act(washer,Expedition.SalvageWasherClothAction);
                        Require(washer.state.spent&&upgraded.bag.Count(Item.Cloth)==clothBefore+1&&upgraded.MealNow-laundryStart>=2.99f,
                            "actual one-time recovered washer cloth with paid time");
                        Require(upgraded.RecoverWasherCloth(washer)=="The drum is empty."&&upgraded.bag.Count(Item.Cloth)==clothBefore+1,"actual spent fixture cannot repeat");
                        yield return WaitObserved(()=>Quaternion.Angle(washerProp.model.rotation,washerProp.moving.rotation)>90,8,"actual recovered washer opens real fitted hatch");
                        Require(washer.state.open&&!washerProp.washerCloth.gameObject.activeSelf,"actual recovered cloth visually disappears");
                        yield return Capture("ResidenceHouseholdLaundryEmpty",.12f);
                        if(!h.Power)
                        {
                            var panel=h.Find(Fixture.Panel);BathWaterChecks.Stand(upgraded,panel);upgraded.enemies.Clear();
                            if(!panel.state.on)upgraded.Act(panel,"Switch on");
                            BathWaterChecks.Stand(upgraded,washer);upgraded.enemies.Clear();
                        }
                        Require(h.Power,"actual Oak household circuit for washer");
                        upgraded.finiteResidentialTaps=true;upgraded.playerGrime=90;
                        Require(upgraded.bag.Add(Item.Water,2),"actual carried clean bottles for fixture regression");
                        int beforeWashWater=upgraded.bag.Count(Item.Water);laundryStart=upgraded.MealNow;
                        upgraded.Act(washer,Expedition.MachineWashAction);
                        Require(upgraded.notice=="Machine wash complete"&&upgraded.playerGrime==0&&upgraded.bag.Count(Item.Water)==beforeWashWater-2&&
                            upgraded.MealNow-laundryStart>=13.99f&&upgraded.wetness>=20,"actual powered machine wash costs two bottles/time, damp clean clothes");
                        upgraded.finiteResidentialTaps=false;Present();
                        yield return WaitObserved(()=>Quaternion.Angle(washerProp.model.rotation,washerProp.moving.rotation)<2,8,"actual powered wash closes real hatch");
                        Require(!washer.state.open&&!washerProp.washerCloth.gameObject.activeSelf,"actual closed spent washer remains empty");
                        yield return Capture("ResidenceHouseholdLaundry",.12f);
                        int originalWashDay=upgraded.day;float originalWashMinute=upgraded.minutes;double originalWashResidual=upgraded.clockResidual;
                        upgraded.day=31;upgraded.minutes=415;upgraded.clockResidual=0;upgraded.playerGrime=90;upgraded.enemies.Clear();
                        Require(h.Power&&upgraded.bag.Add(Item.Water,2),"actual Oak powered before rolling outage");
                        int remainingWater=upgraded.bag.Count(Item.Water);float startingForecast=upgraded.MealNow;
                        upgraded.Act(washer,Expedition.MachineWashAction);Require(upgraded.notice=="Power will fail before laundry finishes"&&upgraded.MealNow==startingForecast&&upgraded.bag.Count(Item.Water)==remainingWater&&upgraded.playerGrime==90,"actual native forecast prevents cost-free failure");
                        yield return Capture("ResidenceLaundryPowerForecast",.12f);
                        upgraded.minutes=406;upgraded.clockResidual=0;upgraded.Act(washer,Expedition.MachineWashAction);
                        Require(upgraded.notice=="Machine wash complete"&&!h.Power&&upgraded.playerGrime==0&&upgraded.bag.Count(Item.Water)==remainingWater-2,"real 14-minute wash finishing on the actual off-edge succeeds");
                        Present();yield return Capture("ResidenceLaundryPowerBoundary",.12f);upgraded.day=originalWashDay;upgraded.minutes=originalWashMinute;upgraded.clockResidual=originalWashResidual;
                    }
                    examples++;
                }
                // Original fixture and actual usable approach in Linden flat.
                var showerHouse=upgraded.ByKey(20);var shower=showerHouse.Find(Fixture.Shower);
                Require(ResidentialIdentity.DetailedShower(shower),"actual Linden domestic shower");
                upgraded.level=showerHouse.Level;BathWaterChecks.Stand(upgraded,shower);upgraded.enemies.Clear();
                Present();yield return null;
                var showerProp=chunks[showerHouse.id].props.Find(p=>p.o==shower);
                Require(showerProp!=null&&showerProp.model.name.StartsWith("ResidenceShower.")&&showerProp.model.GetComponentsInChildren<Collider>(true).Length==0,
                    "actual new original recessed shower tray and old physical obstacle retained");
                var showerMaterials=new System.Collections.Generic.HashSet<string>();
                foreach(var renderer in showerProp.model.GetComponentsInChildren<MeshRenderer>(true))
                    foreach(var material in renderer.sharedMaterials)showerMaterials.Add(material.name);
                Require(System.Linq.Enumerable.Any(showerMaterials,n=>n.StartsWith("ResidenceShowerTile"))&&System.Linq.Enumerable.Any(showerMaterials,n=>n.StartsWith("ResidenceShowerCloth")),"mapped tile and curtain materials");
                yield return Capture("ResidenceDetailedShower",.12f);
                upgraded.pump=true;upgraded.playerGrime=80;float washStart=upgraded.MealNow;
                int drinkableBefore=upgraded.bag.Count(Item.Water);
                upgraded.Act(shower,"Wash");
                Require(upgraded.notice=="Shower finished"&&upgraded.playerGrime<40&&upgraded.MealNow-washStart>=5.99f&&
                    upgraded.bag.Count(Item.Water)==drinkableBefore,"actual reachable shower pays time, retains water inventory");
                upgraded.finiteResidentialTaps=true;upgraded.playerGrime=80;washStart=upgraded.MealNow;
                Require(upgraded.TakeShower(shower)=="No running water in this house"&&upgraded.playerGrime==80&&upgraded.MealNow==washStart,
                    "actual optional dry household does not permit free washing");
                upgraded.finiteResidentialTaps=false;
                // Move outside all front-door peek distances while keeping
                // this actual building streamed, then re-enter the same fixture.
                upgraded.X=upgraded.CameraX=showerHouse.x;upgraded.Z=upgraded.CameraZ=showerHouse.z-showerHouse.d-3.4f;
                upgraded.Refresh(true);upgraded.Travel(0);upgraded.Plant();Present();yield return null;
                Require(chunks.TryGetValue(showerHouse.id,out var cachedHome)&&cachedHome.props.Contains(showerProp)&&showerProp.presentationHidden&&
                    !showerProp.model.gameObject.activeSelf,"actual same streamed fixture hidden outside");
                Present();yield return null;
                Require(hiddenFixtureSkips>0&&!showerProp.model.gameObject.activeSelf,"already hidden actual fixture stays hidden without duplicate hide operations");
                BathWaterChecks.Stand(upgraded,shower);upgraded.enemies.Clear();Present();yield return null;
                Require(chunks[showerHouse.id].props.Contains(showerProp)&&!showerProp.presentationHidden&&showerProp.model.gameObject.activeSelf,
                    "same cached actual shower revealed immediately on real interior return");
                prefs.vi=oldLanguage;economy=originalEconomy;
                Require(examples==6,"all ordinary plan archetypes and upper floor captured");
                Debug.Log("Residential floor wear smoke PASS: legacy real movement and dismantle; actual versioned floor/fixture variation, supported clutter and stair opening");inRun=false;RequestOrderlyExit();yield break;
            }
            if(regentVigilSmoke)
            {
                void Require(bool ok,string why){if(ok)return;Debug.LogError("Regent vigil smoke failed: "+why);inRun=false;RequestOrderlyExit(1);throw new System.InvalidOperationException(why);}
                var g=new Expedition{scares=false,silence=999};g.enemies.Clear();g.camp.nextRaid=99;for(int i=0;i<9;i++)if(!g.explored.Contains(i))g.explored.Add(i);
                void At(int l,float x,float z){g.level=l;g.climb=0;g.X=g.CameraX=x;g.Z=g.CameraZ=z;g.Plant();g.Refresh(true);g.Travel(0);g.Progress();}
                void Use(Fitting o,string action){At(o.house.Level,o.X,o.Z-.7f);g.Act(o,action);g.Progress();}
                var cinema=g.ByKey(Parcel.Cinema);var booth=cinema.above;var register=cinema.items.Find(o=>o.label==Parcel.CinemaLedger);var control=booth.items.Find(o=>o.label==Parcel.CinemaControl);var gate=cinema.items.Find(o=>o.label==Parcel.ScreenGate);
                Use(register,"Inspect");Use(booth.Find(Fixture.Panel),"Switch on");Use(control,"Inspect");Use(gate,"Release");
                Require(g.cinemaProjection&&g.RegentVigilActive&&g.TrackRegentVigil(),"actual restored cinema and local event");Enter(g);Show(ScreenMode.Journal);yield return null;chroniclePage=true;personalPage=false;chronicleChoice=16;yield return Capture("RegentVigilCall",.12f);Show(ScreenMode.Play);
                var door=booth.Find(Fixture.InnerDoor);if(!door.state.open)Use(door,"Open");Use(booth.items.Find(o=>o.label=="Final screening"),"Inspect");Require(g.regentVigilChecks==1,"actual original note");
                var seat=cinema.items.Find(o=>o.label=="Auditorium seat");float start=g.MealNow;Use(seat,"Rest");Require(g.regentVigilChecks==3&&g.MealNow-start>=9.99f,"actual paid-in-time vigil in cleared auditorium");Present();yield return Capture("RegentLastAudience",.12f);
                int points=g.SkillPointsEarned;Use(register,"Inspect");Require(g.RegentVigilCanFile(true)&&g.FileRegentVigil(true)=="Vigil filed"&&g.regentVigilStatus==Expedition.RegentVigilLit&&g.SkillPointsEarned==points&&cinema.Power&&booth.Power,"one-time actual lights-left-on choice no rewards");
                Show(ScreenMode.Journal);chroniclePage=true;personalPage=false;chronicleChoice=16;bool old=prefs.vi;prefs.vi=true;yield return Capture("RegentVigilReportVI",.12f);prefs.vi=old;
                Debug.Log("Regent vigil smoke PASS: actual projection, authored note, finite ten-minute seat vigil and actual power choice");inRun=false;RequestOrderlyExit();yield break;
            }
            if(fittedAdultSmoke)
            {
                void Require(bool ok,string why){if(ok)return;Debug.LogError("Fitted adult smoke failed: "+why);inRun=false;RequestOrderlyExit(1);throw new System.InvalidOperationException(why);}
                Show(ScreenMode.Character);foreach(var id in new[]{SurvivorOrigin.ClinicAide,SurvivorOrigin.Projectionist})
                {
                    OpenCharacterPreview(id);for(int i=0;i<60&&!characterPreviewReady;i++)yield return null;
                    Require(characterPreviewReady&&survivor.OriginPhysiqueMeshCount==6&&survivor.ActivePhysique.fittedAdult>0&&survivor.ActivePhysique.Equals(OriginPhysiqueAppearance.Profile(id))&&survivor.ActiveUpperGarment==OriginUpperGarment.Shirt&&survivor.OriginAccessoriesMatch(id),"actual individual fitted adult role");
                    yield return Capture("FittedAdultOutfit_"+id,.12f);ToggleCharacterPreviewDetail();for(int i=0;i<60&&!characterPreviewReady;i++)yield return null;yield return Capture("FittedAdultFace_"+id,.12f);CloseCharacterPreview();
                }
                foreach(var id in new[]{SurvivorOrigin.ClinicAide,SurvivorOrigin.Projectionist})
                {
                    var g=new Expedition{scares=false,silence=999};g.ChooseOrigin(id);g.enemies.Clear();Enter(g);zoom=3.0f;
                    Require(survivor.ActivePhysique.Equals(OriginPhysiqueAppearance.Profile(id))&&survivor.ActiveFace.Equals(OriginFaceGeometry.Profile(id)),"existing face and matched physique");
                    touchCrouch=true;for(int i=0;i<12;i++){g.Step(.2f,0,false,true,false,.05f);Present();yield return null;}touchCrouch=false;yield return Capture("FittedAdultCrouch_"+id,.12f);
                    g.bag.Add(Item.Coat);g.Equip(System.Array.IndexOf(g.bag.ids,(int)Item.Coat));Present();yield return null;Require(survivor.ActiveUpperGarment==OriginUpperGarment.Jacket&&survivor.ActivePhysique.fittedAdult>0,"actual coat fits same physique");yield return Capture("FittedAdultCoat_"+id,.12f);
                    g.Unequip(1);g.wetness=75;Present();yield return null;Require(survivor.ActiveUpperGarment==OriginUpperGarment.Shirt&&survivor.PlayerWetLook==FabricWetLook.Soaked&&survivor.OriginAccessoriesMatch(id),"actual fitted wet shirt and accessories");
                }
                Debug.Log("Fitted adult smoke PASS: two actual distinct body/face profile fits, real shirt/coat/crouch and wetness");inRun=false;RequestOrderlyExit();yield break;
            }
            if(bloodTraceSmoke)
            {
                void Require(bool ok,string why){if(ok)return;Debug.LogError("Blood trace smoke failed: "+why);inRun=false;RequestOrderlyExit(1);throw new System.InvalidOperationException(why);}
                var g=BloodTraceChecks.NearbyClue(out var walker);float wx=walker.x,wz=walker.z;
                Require(g.bloodTraces.Count>=6&&g.bloodTraces.Count<=Expedition.MaxBloodTraces&&g.Range(wx,wz)>4.5f,"real bleeding player's actual earlier footprints and remote idle walker");
                g.Think(.05f,true);var mark=g.bloodTraces.Find(m=>m.id==walker.lastBloodTrace);Require(mark!=null&&walker.intent==Intent.Investigate&&walker.heardWeight==0&&Expedition.Distance(wx,wz,mark.x,mark.z)<2.8f&&Expedition.Distance(walker.tx,walker.tz,mark.x,mark.z)>.3f&&Expedition.Distance(walker.tx,walker.tz,mark.x,mark.z)<.7f,"actual approximate old clue, not current player location");
                g.CameraX=(g.X+wx)*.5f;g.CameraZ=(g.Z+wz)*.5f;Enter(g);zoom=6.9f;Present();yield return Capture("OldBleedingTraceInvestigation",.12f);
                var shapes=new System.Collections.Generic.HashSet<Mesh>();
                foreach(StainFamily family in System.Enum.GetValues(typeof(StainFamily)))for(int i=0;i<StainVariants;i++)
                {
                    var mesh=StainMeshVariant(family,i);
                    Require(shapes.Add(mesh)&&mesh.vertexCount>20&&mesh.vertexCount<160&&mesh.bounds.size.y<.001f&&mesh.bounds.size.x<1.8f&&mesh.bounds.size.z<1.8f,
                        "actual bounded distinct flat source-shaped irregular mark "+family+"/"+i);
                    var vs=mesh.vertices;
                    Require(vs.Length==mesh.vertexCount&&vs[1]!=vs[2]&&StainMeshVariant(family,i)==mesh,"actual distinctive mesh and stable bounded reuse");
                }
                Require(shapes.Count==24&&System.Array.Exists(traceMarks,t=>t&&t.gameObject.activeSelf&&t.GetComponent<MeshFilter>().sharedMesh.name.StartsWith("Original irregular Trace")&&
                    !t.GetComponent<Collider>()&&t.GetComponent<Renderer>().sharedMaterial.GetFloat("_Metallic")==0),"actual bleeding player uses irregular matte trace geometry instead of a round sphere");
                int serial=g.bloodTraceSerial;g.enemies.Clear();int bandages=g.bag.Count(Item.Bandage);g.Consume(Item.Bandage);for(int i=0;i<30;i++)g.Step(1,1,false,false,false,.05f);
                Require(g.bleeding==0&&g.bag.Count(Item.Bandage)==bandages-1&&g.bloodTraceSerial==serial,"real bandage stops new visible traces");
                g.Advance(20);Require(g.bloodTraces.Count==0,"real short-lived cues expire");Present();yield return Capture("ExpiredTraceAfterCare",.12f);
                var hitRun=BloodTraceChecks.ImpactScene(out var target);Enter(hitRun);zoom=2.9f;Present();yield return null;
                int beforeHealth=target.hp;float startZ=target.z;
                hitRun.Attack(false,0,1,ZoneHit.Torso);Present();
                Require(target.hp<beforeHealth&&target.z>startZ&&target.stagger>0&&lastVisibleImpactKind==CombatImpactKind.Melee&&ActiveCombatDrops>0&&ActiveCombatSurfaceMarks>0&&
                    lastVisibleImpactPoint.y>Footing(hitRun.X,hitRun.Z).y+.30f,"actual directional melee contact and blood droplets anchored at animated actor");
                yield return Capture("ActualMeleeContactBlood",.04f);
                target.stagger=99;
                // Real airborne contact effects advance in capped simulation
                // timesteps. A fixed wall-clock .68 seconds can end before a
                // torso-height droplet lands, especially on a loaded GPU.
                // Wait for every actual particle to land or expire, not just
                // its renderer visibility, retaining a strict real-time bound.
                float landingDeadline=Time.realtimeSinceStartup+4f;
                while(System.Array.Exists(combatDrops,d=>d!=null&&d.active)&&Time.realtimeSinceStartup<landingDeadline)
                    yield return null;
                Present();
                Debug.Log("Melee landing: active="+System.Array.FindAll(combatDrops,d=>d!=null&&d.active).Length+" stains="+ActiveCombatStains+" traces="+hitRun.bloodTraces.Count);
                Require(!System.Array.Exists(combatDrops,d=>d!=null&&d.active)&&ActiveCombatStains>0&&ActiveCombatStains<=CombatStainCapacity&&hitRun.bloodTraces.Count==0,"actual droplets land on visible free floor, no artificial player scent marks");
                Require(System.Array.Exists(combatStains,t=>t!=null&&t.life>0&&t.root&&t.root.gameObject.activeSelf&&
                    t.root.GetComponent<MeshFilter>().sharedMesh.name.StartsWith("Original irregular Contact")&&
                    t.root.GetComponent<Renderer>().sharedMaterial.GetFloat("_Metallic")==0&&
                    Mathf.Abs(t.root.localScale.z-t.root.localScale.x*t.stretch)<.001f&&t.stretch>=.85f),
                    "actual accepted combat contact uses irregular nonmetallic ground marks and directional stretch");
                yield return Capture("ActualMeleeGroundStain",.08f);
                hitRun.weaponDelay=0;target.stagger=0;beforeHealth=target.hp;int shots=hitRun.rounds;
                hitRun.Attack(true,0,1,ZoneHit.Torso);Present();
                Require(target.hp<beforeHealth&&hitRun.rounds==shots-1&&lastVisibleImpactKind==CombatImpactKind.Shot&&ActiveCombatDrops>0,"actual accepted fictional shot and contact blood");
                yield return Capture("ActualShotContactBlood",.04f);
                var bitRun=BloodTraceChecks.BiteScene(out var attacker);Enter(bitRun);zoom=2.9f;Present();yield return null;
                for(int i=0;i<60&&bitRun.combatImpacts.Count==0;i++)bitRun.Think(.05f,false);
                Present();Require(bitRun.health<100&&bitRun.bleeding>0&&bitRun.damageFlash>0&&lastVisibleImpactKind==CombatImpactKind.PlayerBite&&ActiveCombatDrops>0&&ActiveCombatSurfaceMarks>0,
                    "actual accepted player bite, visible blood and injury feedback");
                yield return Capture("ActualBiteContactBlood",.04f);
                attacker.stagger=99;landingDeadline=Time.realtimeSinceStartup+4f;
                while(System.Array.Exists(combatDrops,d=>d!=null&&d.active)&&Time.realtimeSinceStartup<landingDeadline)
                    yield return null;
                Present();
                Debug.Log("Bite landing: active="+System.Array.FindAll(combatDrops,d=>d!=null&&d.active).Length+" stains="+ActiveCombatStains);
                Require(!System.Array.Exists(combatDrops,d=>d!=null&&d.active)&&ActiveCombatStains>0,"actual bite blood reaches physical floor");
                yield return Capture("ActualBiteGroundStain",.08f);
                string impactPath=Path.Combine(output,"combat-contact-smoke-save.json");
                try{Require(SaveSlots.Write(impactPath,bitRun),"actual synthetic injury save");var copy=SaveSlots.Read(impactPath);Require(copy!=null&&copy.combatImpacts.Count==0&&copy.bleeding==bitRun.bleeding&&Mathf.Abs(copy.health-bitRun.health)<.01f,"actual injury retained without stale transient effects replay");}
                finally{if(File.Exists(impactPath))File.Delete(impactPath);}
                bitRun.Consume(Item.Bandage);bitRun.Advance(60);Present();Require(ActiveCombatStains==0&&ActiveCombatSurfaceMarks==0,"actual visual floor and body contact stains expire through game time");
                var aftermath=AftermathChecks.Scene(out var feeder,out var sceneBody);aftermath.Think(.05f,true);
                Require(feeder.Feeding&&feeder.feedingId==sceneBody.id,"actual authored body and local feeding");
                int savedGore=prefs.gore;bool savedMotion=prefs.quietCamera;
                prefs.gore=1;prefs.quietCamera=false;Enter(aftermath);zoom=7.2f;
                aftermath.CameraX=(aftermath.X+sceneBody.x)*.5f;aftermath.CameraZ=(aftermath.Z+sceneBody.z)*.5f;
                Present();yield return null;Present();
                Require(VisibleAuthoredCorpses>0&&activeCorpseMarks>0&&activeCorpseDamage==0&&walkers[0].AppliedFeedingPose,
                    "actual grounded body, limited stain and feeding pose");
                Require(System.Array.Exists(corpseMarks,t=>t&&t.gameObject.activeSelf&&t.GetComponent<MeshFilter>().sharedMesh.name.StartsWith("Original irregular Pool")&&
                    t.GetComponent<Renderer>().sharedMaterial.GetFloat("_Metallic")==0),"actual grounded body uses asymmetric matte pool");
                yield return Capture("AftermathLimited",.08f);
                prefs.gore=0;Present();Require(VisibleAuthoredCorpses>0&&activeCorpseMarks==0&&activeCorpseDamage==0,
                    "gore off preserves actual inert bodies but hides graphic decoration");
                prefs.gore=2;Present();Require(activeCorpseDamage>0&&activeCorpseMarks>0&&corpseReliefMesh&&
                    corpseReliefMesh.subMeshCount==AftermathDamageMesh.MaterialCount&&corpseReliefMesh.vertexCount<=AftermathDamageMesh.MaxVertices,
                    "full setting adds actual bounded under-clothing corpse damage mesh");
                prefs.quietCamera=true;Present();Require(CurrentGore==GoreDetail.Limited&&activeCorpseDamage==0,
                    "reduced-motion accessibility caps full depiction");
                aftermath.Noise(feeder.x+1,feeder.z,8,"clatter");Present();
                Require(!feeder.Feeding&&!walkers[0].AppliedFeedingPose,"accepted real cue interrupts visual feeding");
                prefs.gore=savedGore;prefs.quietCamera=savedMotion;
                Debug.Log("Blood trace smoke PASS: actual bleeding footsteps, fair old clues, accepted melee/shot/bite contact, bone-based blood, bounded floor stains, finite care and expiry");inRun=false;RequestOrderlyExit();yield break;
            }
            if(prisonReviewSmoke)
            {
                void Require(bool ok,string why){if(ok)return;Debug.LogError("Prison review smoke failed: "+why);inRun=false;RequestOrderlyExit(1);throw new System.InvalidOperationException(why);}
                var g=new Expedition{scares=false,silence=999};g.enemies.Clear();g.camp.claimed=true;g.camp.nextRaid=99;for(int i=0;i<9;i++)if(!g.explored.Contains(i))g.explored.Add(i);
                void At(int l,float x,float z){g.level=l;g.climb=0;g.X=g.CameraX=x;g.Z=g.CameraZ=z;g.Plant();g.Refresh(true);g.Travel(0);g.Progress();}
                void Use(Fitting o,string action){At(o.house.Level,o.X,o.Z-.7f);g.Act(o,action);}
                var prison=g.ByKey(Parcel.Prison);var upper=prison.above;Use(prison.items.Find(o=>o.label==Parcel.GuardCard),"Inspect");Use(prison.Find(Fixture.Panel),"Switch on");Use(prison.Find(Fixture.Computer),"Inspect");var gate=upper.items.Find(o=>o.kind==Fixture.InnerDoor&&o.X<upper.x);Use(gate,"Release");Require(g.guardPass&&g.lockdownOverride&&!gate.state.locked,"actual prison rescue access");
                At(0,prison.x,prison.z);g.Establish();var home=g.Current;home.nextRaid=99;Require(home.id==Parcel.Prison&&home.claimed,"real claimed prison");var p=g.PrisonOwen;At(p.level,p.x,p.z-.35f);g.Recruit(p,"Talk");Require(g.Recruit(p,"Help")=="Ready to travel","actual paid initial rescue");g.Recruit(p,"Follow");p.level=0;p.x=home.GateX;p.z=home.GateZ;At(0,home.GateX,home.GateZ);for(int i=0;i<90&&!p.joined;i++)g.Step(0,0,false,false,false,1f/30);
                At(0,p.x+.7f,p.z);Require(p.joined&&g.PrisonReviewActive&&g.TrackPrisonReview(),"genuine Owen meeting");Enter(g);Show(ScreenMode.Journal);yield return null;chroniclePage=true;personalPage=false;chronicleChoice=15;yield return Capture("OwenPrisonRequest",.12f);Show(ScreenMode.Play);
                var left=upper.items.Find(o=>o.kind==Fixture.Bed&&o.X<upper.x);var right=upper.items.Find(o=>o.kind==Fixture.Bed&&o.X>upper.x);var otherGate=upper.items.Find(o=>o.kind==Fixture.InnerDoor&&o.X>upper.x);var camera=upper.items.Find(o=>o.label=="Camera feed");
                Use(gate,"Open");Use(camera,"Inspect");Require(g.prisonReviewChecks==0,"no premature report");Use(left,"Inspect");Require(g.prisonReviewChecks==1,"actual first empty cell");Use(otherGate,"Release");Use(right,"Inspect");Require(g.prisonReviewChecks==3,"actual second empty cell");Use(upper.Find(Fixture.Panel),"Switch on");Use(camera,"Inspect");
                Require(g.prisonReviewChecks==7&&g.PrisonReviewCanFile(true)&&!g.PrisonReviewCanFile(false),"actual camera and gate state choice");Present();yield return Capture("OwenPrisonChecked",.12f);
                int points=g.SkillPointsEarned;Require(g.FilePrisonReview(true)=="Prison review filed"&&g.prisonReviewStatus==Expedition.PrisonReviewExit&&g.SkillPointsEarned==points,"actual historical open-gate choice no invented rewards");
                Show(ScreenMode.Journal);chroniclePage=true;personalPage=false;chronicleChoice=15;bool old=prefs.vi;prefs.vi=true;yield return Capture("OwenPrisonReviewVI",.12f);prefs.vi=old;
                Debug.Log("Prison review smoke PASS: actual Owen rescue and real empty cell inspections, powered camera, explicit gate choice");inRun=false;RequestOrderlyExit();yield break;
            }
            if(weatherwiseTalentSmoke)
            {
                void Require(bool ok,string why){if(ok)return;Debug.LogError("Weatherwise talent smoke failed: "+why);inRun=false;RequestOrderlyExit(1);throw new System.InvalidOperationException(why);}
                var g=new Expedition{scares=false,silence=999,minutes=740};
                void At(float x,float z){g.level=0;g.X=g.CameraX=x;g.Z=g.CameraZ=z;g.Refresh(true);g.Travel(0);g.enemies.Clear();g.Plant();g.Progress();}
                for(int i=0;i<6;i++)At((i%3-1)*60,(i/3-1)*60);int available=g.SkillPointsAvailable;Require(available>=3&&g.TrainTalent(TalentPath.Weatherwise)&&g.SkillPointsAvailable==available-3&&g.WeatherCareMinutes==13,"actual purchased finite recovery skill");
                At(0,0);g.camp.claimed=true;g.camp.nextRaid=99;var hearth=g.camp.sites.Find(o=>o.kind==Facility.Hearth);if(hearth==null){hearth=new Installation{kind=Facility.Hearth,bay=0};g.camp.sites.Add(hearth);}
                g.wetness=85;g.chill=75;g.locker.Add(Item.Wood);int stock=g.Stock(Item.Wood);float minute=g.minutes;
                Require(g.DryAtHearth(hearth)=="Dried and warmed up"&&Mathf.Abs(g.minutes-minute-13)<.01f&&g.Stock(Item.Wood)==stock-1,"actual timed stove and finite plank");
                At(Foxglove.RingX,Foxglove.RingZ+1.2f);g.minutes=750;g.fieldFireFuel=0;g.bag.Add(Item.Wood);Require(g.TendFieldFire("Add fuel")=="Campfire lit","actual lit campfire");g.wetness=70;g.chill=75;minute=g.minutes;
                Require(g.TendFieldFire("Warm up")=="Warmed by campfire"&&Mathf.Abs(g.minutes-minute-13)<.01f&&Mathf.Abs(g.fieldFireFuel-107)<.01f,"actual 13 minute warming and fuel consumed");
                Enter(g);Show(ScreenMode.Record);skillsOpen=true;yield return null;specializationsOpen=true;pointLedgerOpen=false;specializationPage=1;bool old=prefs.vi;prefs.vi=true;yield return Capture("WeatherwiseSpecializationVI",.12f);pointLedgerOpen=true;ledgerSpentOpen=true;yield return Capture("WeatherwiseLedgerVI",.12f);prefs.vi=old;
                Require(g.SpentSkillLedger().Count==Expedition.TalentPathCount,"all real talent paths");Debug.Log("Weatherwise talent smoke PASS: actual finite purchase and timed paid stove/campfire recovery");inRun=false;RequestOrderlyExit();yield break;
            }
            if(openFringeSmoke)
            {
                void Require(bool ok,string why){if(ok)return;Debug.LogError("Open fringe smoke failed: "+why);inRun=false;RequestOrderlyExit(1);throw new System.InvalidOperationException(why);}
                Show(ScreenMode.Character);OpenCharacterPreview(SurvivorOrigin.ClinicAide);for(int i=0;i<60&&!characterPreviewReady;i++)yield return null;
                Require(characterPreviewReady&&survivor.ActiveHair==OriginHairStyle.TiedBack&&survivor.VisibleHairCount==1&&survivor.OriginAccessoriesMatch(SurvivorOrigin.ClinicAide),"actual tied-back healthy wardrobe style");
                ToggleCharacterPreviewDetail();for(int i=0;i<60&&!characterPreviewReady;i++)yield return null;yield return Capture("MaraTiedFront",.12f);TurnCharacterFace();for(int i=0;i<60&&!characterPreviewReady;i++)yield return null;yield return Capture("MaraTiedSide",.12f);CloseCharacterPreview();
                var g=new Expedition{scares=false,silence=999};g.ChooseOrigin(SurvivorOrigin.ClinicAide);g.enemies.Clear();Enter(g);zoom=3.2f;g.bag.Add(Item.Coat);g.Equip(System.Array.IndexOf(g.bag.ids,(int)Item.Coat));Present();yield return null;
                Require(survivor.ActiveUpperGarment==OriginUpperGarment.Jacket&&survivor.ActiveHair==OriginHairStyle.TiedBack,"actual equipped coat preserves hairstyle");
                touchCrouch=true;for(int i=0;i<10;i++){g.Step(.2f,0,false,true,false,.05f);Present();yield return null;}yield return Capture("MaraCoatBack",.12f);touchCrouch=false;
                g.gear[0]=(int)Item.Helmet+1;Present();yield return null;Require(survivor.VisibleHairCount==0,"actual helmet hides ponytail");g.gear[0]=0;Present();yield return null;Require(survivor.VisibleHairCount==1&&survivor.ActiveHair==OriginHairStyle.TiedBack,"actual helmet removal restores hair");
                Debug.Log("Open fringe smoke PASS: real Mara healthy tied-back mesh, wardrobe/coat/animation/helmet");inRun=false;RequestOrderlyExit();yield break;
            }
            if(vehicleBodyDetailSmoke)
            {
                void Require(bool ok,string why){if(ok)return;Debug.LogError("Vehicle body detail smoke failed: "+why);inRun=false;RequestOrderlyExit(1);throw new System.InvalidOperationException(why);}
                var g=new Expedition{scares=false,silence=999};var engine=g.fleet.Find(v=>v.id==Expedition.FireEngineId);g.X=g.CameraX=engine.x+1.83f;g.Z=g.CameraZ=engine.z+.22f;g.Refresh(true);g.Travel(0);g.enemies.Clear();Enter(g);Present();yield return null;
                var rig=rigs[engine];Require(rig.bodyLook==VehicleBodyLook.Weathered&&rig.bodyWeather[0].gameObject.activeSelf&&!rig.bodyWeather[1].gameObject.activeSelf,"actual body condition72 weathered engine");
                Require(Mathf.Abs(rig.shell.localPosition.y-VehicleBodyAppearance.BaseLift(engine.type)-engine.heave)<.01f&&Mathf.Abs(rig.wheel[0].localPosition.y-VehicleBodyAppearance.WheelRadius(engine.type)-engine.rise[0])<.01f,"authored type2 visual wheel alignment");zoom=4.4f;yield return Capture("FireEngineCoachwork",.12f);
                engine.parts[(int)CarPart.Body]=55;Present();yield return null;Require(rig.bodyLook==VehicleBodyLook.Battered&&rig.bodyWeather[0].gameObject.activeSelf&&rig.bodyWeather[1].gameObject.activeSelf,"controlled real body damage visual state");yield return Capture("BodyWeathered",.12f);
                g.bag.Add(Item.Hammer);g.bag.Add(Item.Parts);int scrap=g.bag.Count(Item.Parts);Require(g.Service(engine,"Fix",(int)CarPart.Body).Contains("serviced")&&engine.parts[(int)CarPart.Body]==95&&g.bag.Count(Item.Parts)==scrap-1,"actual paid body repair");Present();yield return null;
                Require(rig.bodyLook==VehicleBodyLook.Clean&&!rig.bodyWeather[0].gameObject.activeSelf&&!rig.bodyWeather[1].gameObject.activeSelf,"actual repair removes wear marks");yield return Capture("BodyRepaired",.12f);
                var aged=VehicleRainChecks.AgedBody();var agedCar=aged.Car;
                Require(agedCar.bodyWeatherDamage>0&&aged.Disembark(),"actual elapsed rain damage and exit");aged.boarding=0;Enter(aged);zoom=4.4f;Present();yield return null;
                InspectCar(agedCar);repairPart=(int)CarPart.Body;bool old=prefs.vi;prefs.vi=false;yield return Capture("ActualRainWeatheredCarEN",.12f);prefs.vi=true;yield return Capture("ActualRainWeatheredCarVI",.12f);prefs.vi=old;
                aged.bag.Add(Item.Hammer);aged.bag.Add(Item.Parts);Require(aged.Service(agedCar,"Fix",(int)CarPart.Body)=="Body serviced"&&agedCar.bodyWeatherDamage==0,"actual finite paid rain-weather maintenance");
                var leak=VehicleRainChecks.LeakingTank(out var leaking);Enter(leak);zoom=4.4f;Present();yield return null;
                var leakRig=rigs[leaking];Require(leakRig.leakDetail&&leakRig.leakDetail.gameObject.activeSelf&&leakRig.leakDetail.GetComponent<Collider>()==null,"actual active leak wet patch, no gameplay collider");
                yield return Capture("ActualLeakingTankWetPatch",.12f);InspectCar(leaking);repairPart=(int)CarPart.Tank;prefs.vi=false;yield return Capture("ActualTankLeakEN",.12f);prefs.vi=true;yield return Capture("ActualTankLeakVI",.12f);prefs.vi=old;
                leak.bag.Add(Item.Hammer);leak.bag.Add(Item.Parts);Require(leak.Service(leaking,"Fix",(int)CarPart.Tank)=="Tank serviced"&&leaking.FuelLeakPerHour==0,"actual paid tank service stops leak");
                Show(ScreenMode.Play);Present();yield return null;Require(!leakRig.leakDetail.gameObject.activeSelf,"active wet patch ends after actual repair");
                Debug.Log("Vehicle body detail smoke PASS: real authored engine detail, condition-dependent marks, paid restoration and aligned wheels");inRun=false;RequestOrderlyExit();yield break;
            }
            if(pondSurveySmoke)
            {
                void Require(bool ok,string why){if(ok)return;Debug.LogError("Pond survey smoke failed: "+why);inRun=false;RequestOrderlyExit(1);throw new System.InvalidOperationException(why);}
                var g=new Expedition{scares=false,silence=999};g.enemies.Clear();g.camp.nextRaid=99;for(int i=0;i<9;i++)if(!g.explored.Contains(i))g.explored.Add(i);
                void At(float x,float z){g.X=g.CameraX=x;g.Z=g.CameraZ=z;g.Plant();g.Refresh(true);g.Travel(0);g.Progress();}
                void Walk(float x,float z){for(int i=0;i<1800;i++){float dx=x-g.X,dz=z-g.Z,mag=g.Range(x,z);if(mag<.09f){g.Plant();return;}g.Step((dx+dz)*.7071f/mag,(dz-dx)*.7071f/mag,false,false,false,1f/60);}Require(false,"physical path stalled");}
                At(Reedwater.PierEnd-.2f,Reedwater.Z);Require(!g.PondSurveyActive,"initial normal water no event");At(0,0);float oldWater=g.pondLevel;g.Advance(180);Require(g.pondLevel>=Expedition.PondSurveyThreshold&&g.pondLevel>oldWater&&!g.PondSurveyActive,"genuine rainfall and no remote invention");
                At(Reedwater.PierEnd-.2f,Reedwater.Z);Require(g.PondSurveyActive&&g.TrackPondSurvey(),"real local rain-swollen survey");Enter(g);Show(ScreenMode.Journal);yield return null;chroniclePage=true;personalPage=false;chronicleChoice=14;yield return Capture("PondSurveyCall",.12f);Show(ScreenMode.Play);
                Walk(Expedition.PondSurveyInner-.15f,Reedwater.Z);Require(g.pondSurveyStatus==Expedition.PondSurveyBack&&g.pondSurveyReading>=Expedition.PondSurveyThreshold,"real physical outward survey");Present();yield return Capture("PondWaterlineMeasured",.12f);
                float measurement=g.pondSurveyReading;Walk(Reedwater.PierEnd-.2f,Reedwater.Z);Require(g.pondSurveyStatus==Expedition.PondSurveyReport&&g.pondSurveyReading==measurement&&!g.PondSurveyReady,"actual return, no remote filing");
                Walk(-124.9f,63);Walk(-120.8f,66);foreach(var waypoint in Reedwater.Trails[1])Walk(waypoint.x,waypoint.z);
                Require(g.PondSurveyReady,"real path to ranger cabin");int points=g.SkillPointsEarned,stock=g.ByKey(Reedwater.Cabin).items.Find(o=>o.label=="Ranger emergency cache").state.stock;
                Require(g.FilePondSurvey()=="Survey filed"&&g.FilePondSurvey()=="Survey already filed"&&g.pondSurveyReading==measurement&&g.SkillPointsEarned==points&&g.ByKey(Reedwater.Cabin).items.Find(o=>o.label=="Ranger emergency cache").state.stock==stock,"genuine one-time report without free loot or points");
                Show(ScreenMode.Journal);chroniclePage=true;personalPage=false;chronicleChoice=14;bool old=prefs.vi;prefs.vi=true;yield return Capture("PondSurveyReportVI",.12f);prefs.vi=old;
                Debug.Log("Pond survey smoke PASS: actual rain trigger, continuous outward and return boardwalk, actual cabin route, historical reading");inRun=false;RequestOrderlyExit();yield break;
            }
            if(residentMealBreakSmoke)
            {
                void Require(bool ok,string why){if(ok)return;Debug.LogError("Resident meal break smoke failed: "+why);inRun=false;RequestOrderlyExit(1);throw new System.InvalidOperationException(why);}
                var g=ResidentMealBreakChecks.MealWorksite(true);var p=g.camp.people[0];var q=g.camp.people[1];Enter(g);
                for(int i=0;i<280&&!(p.activity=="Eating together"&&q.activity=="Eating together");i++){float x=p.x,z=p.z,xx=q.x,zz=q.z;g.Step(0,0,false,false,false,.05f);Require(p.Gap(x,z)<.28f&&q.Gap(xx,zz)<.28f&&!g.obstacles.Exists(b=>b.Overlaps(p.x,p.z)||b.Overlaps(q.x,q.z)),"actual separate physical meal paths");}
                Require(p.activity=="Eating together"&&q.activity=="Eating together"&&p.Gap(q.x,q.z)>=.95f&&p.Gap(q.x,q.z)<=2.7f&&g.locker.Count(Item.Ration)==0&&p.hunger<15&&q.hunger<15,"two actual nearby diners consume two real servings");Present();yield return Capture("WorkersEatingTogether",.12f);
                Show(ScreenMode.Camp);section=3;member=0;bool old=prefs.vi;prefs.vi=true;yield return Capture("SharedMealRosterVI",.12f);prefs.vi=old;Show(ScreenMode.Play);
                for(int i=0;i<180;i++)g.Step(0,0,false,false,false,.05f);Require(p.waterBreakState==0&&q.waterBreakState==0&&p.job==Duty.Farmer&&q.job==Duty.Builder,"actual work resumes");
                Debug.Log("Resident meal break smoke PASS: actual two physical workers, exact finite shared meal and duty return");inRun=false;RequestOrderlyExit();yield break;
            }
            if(trainingNotesSmoke)
            {
                void Require(bool ok,string why){if(ok)return;Debug.LogError("Training notes smoke failed: "+why);inRun=false;RequestOrderlyExit(1);throw new System.InvalidOperationException(why);}
                var g=new Expedition{scares=false,silence=999,minutes=740};var notes=new[]{g.ByKey(Parcel.Market).items.Find(o=>o.label==Expedition.ColdStoreTrainingNote),g.ByKey(Parcel.Mall+400).items.Find(o=>o.label==Expedition.MaintenanceTrainingNote),g.ByKey(Parcel.ObservationPost).items.Find(o=>o.label=="Observation log"),g.ByKey(Parcel.School+400).items.Find(o=>o.label==Expedition.SchoolTrainingNote)};
                void At(float x,float z,int l){g.level=l;g.X=g.CameraX=x;g.Z=g.CameraZ=z;g.Refresh(true);g.Travel(0);g.enemies.Clear();g.Plant();g.Progress();}
                void Reach(Fitting n){foreach(float radius in new[]{.55f,.88f,1.15f,1.45f,1.75f,1.95f})for(int i=0;i<24;i++){float a=i*.2617994f,x=n.X+radius*Mathf.Cos(a),z=n.Z+radius*Mathf.Sin(a);if(!n.house.Contains(x,z)||!n.house.Sight(x,z,n.X,n.Z))continue;At(x,z,n.house.Level);if(g.inside==n.house&&!g.obstacles.Exists(b=>b.Overlaps(x,z)))return;}Require(false,"real note reachable");}
                for(int i=0;i<notes.Length;i++)
                {
                    var note=notes[i];Reach(note);int earned=g.SkillPointsEarned,stock=note.state.stock,xp=g.SkillXP(PlayerSkill.Workshop);float minute=g.minutes;g.Act(note,"Inspect");
                    Require(g.TrainingSkillPoints==i&&g.notice==note.house.clue,"original authored clue preserved");
                    g.Act(note,"Study training notes");Require(g.TrainingSkillPoints==i+1&&g.SkillPointsEarned==earned+1&&Mathf.Abs(g.minutes-minute-8)<.02f&&note.state.stock==stock&&g.SkillXP(PlayerSkill.Workshop)==xp,"actual one-point eight-minute safe reading");
                    g.Act(note,"Study training notes");Require(g.TrainingSkillPoints==i+1&&!System.Linq.Enumerable.Contains(note.Actions(g),"Study training notes"),"persistent once-only real note");
                    Enter(g);yield return Capture("TrainingNote_"+i,.12f);
                }
                Show(ScreenMode.Record);skillsOpen=true;yield return null;pointLedgerOpen=true;ledgerSpentOpen=false;bool old=prefs.vi;prefs.vi=true;yield return Capture("TrainingNoteLedgerVI",.12f);prefs.vi=old;
                Require(g.TrainingSkillPoints==4,"all four genuine location points");
                Debug.Log("Training notes smoke PASS: four original map fixtures, exact paid time and persistent once-only point ledger");inRun=false;RequestOrderlyExit();yield break;
            }
            if(roleWardrobeSmoke)
            {
                void Require(bool ok,string why){if(ok)return;Debug.LogError("Role wardrobe smoke failed: "+why);inRun=false;RequestOrderlyExit(1);throw new System.InvalidOperationException(why);}
                foreach(var id in new[]{SurvivorOrigin.ClinicAide,SurvivorOrigin.Projectionist,SurvivorOrigin.ForestSurveyor,SurvivorOrigin.RailTechnician})
                {
                    var g=new Expedition{scares=false,silence=999,callsign=SurvivorBackground.Name(id)};g.enemies.Clear();g.ChooseOrigin(id);Enter(g);zoom=3.15f;var expected=OriginOutfitAppearance.Base(id);
                    Require(survivor.ActiveUpperGarment==expected&&survivor.VisibleUpperGarments==1&&survivor.OriginPhysiqueMeshCount==6&&survivor.OriginAccessoriesMatch(id),"actual fitted role upper garment "+id);yield return Capture("RoleOutfit_"+id,.12f);
                    g.bag.Add(Item.Coat);int slot=System.Array.IndexOf(g.bag.ids,(int)Item.Coat);g.Equip(slot);Present();yield return null;
                    Require(g.gear[1]==(int)Item.Coat+1&&survivor.ActiveUpperGarment==OriginUpperGarment.Jacket&&survivor.VisibleUpperGarments==1,"actual equipped outer coat");
                    if(id==SurvivorOrigin.ClinicAide)yield return Capture("MaraEquippedCoat",.12f);
                    g.Unequip(1);g.wetness=70;Present();yield return null;Require(g.gear[1]==0&&survivor.ActiveUpperGarment==expected&&survivor.PlayerWetLook==FabricWetLook.Soaked,"actual unequip restores wet role garment");
                    touchCrouch=true;for(int i=0;i<10;i++){g.Step(.2f,0,false,true,false,.05f);Present();yield return null;}Require(survivor.ActiveUpperGarment==expected&&survivor.OriginAccessoriesMatch(id),"actual crouched fitted clothing");yield return Capture("RoleWetCrouch_"+id,.12f);touchCrouch=false;
                }
                Debug.Log("Role wardrobe smoke PASS: actual distinct fitted shirt/hood/jacket, gear toggle, wetness and animation");inRun=false;RequestOrderlyExit();yield break;
            }
            if(responseEngineSmoke)
            {
                void Require(bool ok,string why){if(ok)return;Debug.LogError("Response engine smoke failed: "+why);inRun=false;RequestOrderlyExit(1);throw new System.InvalidOperationException(why);}
                var g=new Expedition{scares=false,silence=999,minutes=740,transmitted=true};g.enemies.Clear();g.camp.claimed=true;g.camp.nextRaid=99;for(int i=0;i<9;i++)if(!g.explored.Contains(i))g.explored.Add(i);
                void At(int l,float x,float z){g.level=l;g.climb=0;g.X=g.CameraX=x;g.Z=g.CameraZ=z;g.Refresh(true);g.Travel(0);g.Progress();}
                void Use(Fitting o,string a){At(o.house.Level,o.X,o.Z-.65f);g.Act(o,a);}
                var fireSite=g.ByKey(Parcel.FireStation);var tower=fireSite.above;Use(fireSite.Find(Fixture.Note),"Inspect");Use(fireSite.Find(Fixture.Panel),"Switch on");Use(fireSite.items.Find(o=>o.label==Parcel.WaterManifold),"Charge water main");Use(tower.items.Find(o=>o.label==Parcel.Dormitory),"Release");
                Require(g.fireCrewCall&&g.fireWaterOnline&&!tower.items.Find(o=>o.label==Parcel.Dormitory).Solid,"actual track and rescue release");At(0,fireSite.x,fireSite.z);g.Establish();var home=g.Current;home.nextRaid=99;
                var p=g.ResponseMateo;At(p.level,p.x,p.z-.35f);g.Recruit(p,"Talk");Require(g.Recruit(p,"Help")=="Ready to travel","actual paid rescue");g.Recruit(p,"Follow");p.level=0;p.x=home.GateX;p.z=home.GateZ;At(0,home.GateX,home.GateZ);
                for(int i=0;i<90&&!p.joined;i++)g.Step(0,0,false,false,false,1f/30);
                At(0,p.x+.7f,p.z);Require(p.joined&&g.ResponseEngineActive&&g.TrackResponseEngine(),"actual local response request");Enter(g);Show(ScreenMode.Journal);yield return null;chroniclePage=true;personalPage=false;chronicleChoice=13;yield return Capture("MateoEngineRequest",.13f);Show(ScreenMode.Play);
                var truck=g.ResponseEngine;var tool=tower.items.Find(o=>o.label=="Rescue tools");Use(tool,"Open");Use(tool,"Search");g.Travel(4);Use(tool,"Take");At(0,truck.x+1.83f,truck.z+.22f);
                Require(g.Service(truck,"Fix",0)=="Need 2 scrap"&&truck.parts[0]==16,"no free engine repair");int slot=System.Array.IndexOf(truck.trunk.ids,(int)Item.Parts);
                Require(g.Cargo(truck,true,slot)=="Took Scrap"&&g.Cargo(truck,true,slot)=="Took Scrap"&&truck.trunk.Count(Item.Parts)==0,"real finite trunk cargo");
                Require(g.Service(truck,"Fix",0).Contains("serviced")&&truck.parts[0]==56&&g.bag.Count(Item.Parts)==0&&g.ResponseEngineStep==2,"actual paid repair");
                Present();yield return Capture("MateoRepairedEngine",.12f);Require(g.Board(truck),"actual engine board");for(int i=0;i<25;i++)g.Drive(0,0,false,.0333f);
                g.Ignition();for(int i=0;i<20;i++)g.Drive(0,0,false,.05f);Require(truck.running&&g.responseEngineDriven==0,"stationary actual test no drive progress");
                for(int i=0;i<300&&g.responseEngineDriven<Expedition.ResponseTestMeters;i++)g.Drive(-1,0,false,.05f);
                Require(g.responseEngineDriven>=Expedition.ResponseTestMeters,"real accepted drive progress");
                for(int i=0;i<120&&Mathf.Abs(truck.speed)>.2f;i++)g.Drive(0,0,true,.05f);
                Require(g.Disembark(),"actual parked disembark");for(int i=0;i<30&&g.boarding!=0;i++)g.Step(0,0,false,false,false,.0333f);
                Require(g.ResponseEngineReady,"actual parked at claimed responder gate");Present();yield return Capture("MateoRoadTestParked",.12f);
                At(0,p.x+.7f,p.z);float morale=p.morale;int points=g.SkillPointsEarned,bond=p.RelationshipLevel;Require(g.FileResponseEngine()=="Engine report filed"&&g.responseEngineStatus==Expedition.ResponseFiled&&truck.owned&&p.morale==Mathf.Min(100,morale+3)&&g.SkillPointsEarned==points&&p.RelationshipLevel==bond,"real report no extra loot/skills");Show(ScreenMode.Journal);chroniclePage=true;personalPage=false;chronicleChoice=13;bool old=prefs.vi;prefs.vi=true;yield return Capture("MateoEngineReportVI",.13f);prefs.vi=old;
                Debug.Log("Response engine smoke PASS: real Mateo request, finite repair, actual physical driving and safe report");inRun=false;RequestOrderlyExit();yield break;
            }
            if(residentWaterBreakSmoke)
            {
                void Require(bool ok,string why){if(ok)return;Debug.LogError("Resident water break smoke failed: "+why);inRun=false;RequestOrderlyExit(1);throw new System.InvalidOperationException(why);}
                var g=ResidentWaterBreakChecks.Worksite();var p=g.camp.people[0];var chest=g.camp.sites[0];Enter(g);g.Step(0,0,false,false,false,.05f);
                Require(p.waterBreakState==1&&g.camp.water==2,"clock queues real movement, no early consumption");
                for(int i=0;i<260&&p.waterBreakState!=2;i++){float x=p.x,z=p.z;g.Step(0,0,false,false,false,.05f);Require(p.Gap(x,z)<.25f&&!g.obstacles.Exists(b=>b.Overlaps(p.x,p.z)),"physical path");}
                Require(p.waterBreakState==2&&p.activity=="Drinking water"&&g.camp.water==1&&p.thirst<10&&p.Gap(chest.X,chest.Z)<1.8f,"actual chest arrival and exact one litre");Present();yield return Capture("WorkerAtWaterChest",.12f);
                Show(ScreenMode.Camp);section=3;member=0;bool old=prefs.vi;prefs.vi=true;yield return Capture("WorkerDrinkingVI",.12f);prefs.vi=old;Show(ScreenMode.Play);
                for(int i=0;i<180;i++)g.Step(0,0,false,false,false,.05f);Require(p.waterBreakState==0&&p.job==Duty.Farmer&&p.bay==3&&g.camp.water==1,"returns original job without double spend");Present();yield return Capture("WorkerResumesGarden",.12f);
                g=ResidentWaterBreakChecks.HygieneHome(out p);
                Enter(g);zoom=4.2f;Present();yield return null;g.Step(0,0,false,false,false,.05f);
                Require(p.washState==1&&g.camp.water==4,"actual wash route with no premature payment");
                for(int i=0;i<400&&p.washState!=2;i++)g.Step(0,0,false,false,false,.05f);
                Require(p.washState==2&&p.activity=="Washing clothes"&&g.camp.water==4&&p.clothingGrime>=50,"actual safe wash arrival");
                g.CameraX=p.x;g.CameraZ=p.z;Present();yield return null;Present();
                Require(neighbors[0]!=null&&neighbors[0].NeighborGrimeLook>=2&&neighbors[0].ResidentWashingPose&&neighbors[0].WardrobeHandsFree,"actual named survivor's dirty attire and two-hand wash pose");
                yield return Capture("ResidentWashingActualDirtyClothes",.12f);
                for(int i=0;i<300&&p.washState!=0;i++)g.Step(0,0,false,false,false,.05f);
                Require(p.washState==0&&p.clothingGrime<20&&g.camp.water==3,"actual one surplus litre cleans resident without duplicate");
                Present();yield return null;Require(neighbors[0].NeighborGrimeLook==0&&!neighbors[0].ResidentWashingPose,"actual original clothing palette returns");
                yield return Capture("ResidentWashedClothes",.12f);
                Debug.Log("Resident water break smoke PASS: actual path to chest, one finite litre, original job resumed");inRun=false;RequestOrderlyExit();yield break;
            }
            if(nutritionTalentSmoke)
            {
                void Require(bool ok,string why){if(ok)return;Debug.LogError("Nutrition talent smoke failed: "+why);inRun=false;RequestOrderlyExit(1);throw new System.InvalidOperationException(why);}
                var g=new Expedition{scares=false,silence=999,minutes=740};
                void At(float x,float z){g.X=g.CameraX=x;g.Z=g.CameraZ=z;g.Refresh(true);g.Travel(0);g.enemies.Clear();g.Plant();g.Progress();}
                for(int i=0;i<6;i++)At((i%3-1)*60,(i/3-1)*60);int avail=g.SkillPointsAvailable;Require(avail>=3&&g.TrainTalent(TalentPath.Nutrition)&&g.SkillPointsAvailable==avail-3&&g.FreshMealHungerRelief==71,"actual earned finite rank purchase");
                At(0,0);g.bag.AddFish(g.MealNow+Expedition.RawFishLifetime);var oven=g.shelter.Find(Fixture.Microwave);At(oven.X,oven.Z+.67f);g.Act(oven,"Cook fish");
                Require(g.bag.Count(Item.Fish)==0&&g.bag.Count(Item.Ration)==1&&g.bag.MealFresh(g.bag.OldestMealSlot(),g.MealNow),"actual finite fresh meal");g.hunger=95;g.Consume(Item.Ration);Require(g.hunger==24&&g.bag.Count(Item.Ration)==0,"genuine purchased fresh meal benefit");
                g.bag.AddMeal(g.MealNow+1);g.Advance(2);g.hunger=95;g.Consume(Item.Ration);Require(g.hunger==76,"stale unchanged");g.hunger=24;
                Enter(g);yield return KeyUntil(Key.H,()=>mode==ScreenMode.Record);Require(mode==ScreenMode.Record,"actual Record key");skillsOpen=true;yield return null;specializationsOpen=true;pointLedgerOpen=false;bool old=prefs.vi;prefs.vi=true;yield return Capture("NutritionSpecializationVI",.12f);pointLedgerOpen=true;ledgerSpentOpen=true;yield return Capture("NutritionSpentLedgerVI",.12f);prefs.vi=old;
                Require(g.SpentSkillLedger().Count==Expedition.TalentPathCount,"all exact talent paths");
                Debug.Log("Nutrition talent smoke PASS: actual finite earned points, purchased rank, real fresh/stale meal consumption and bilingual ledger");inRun=false;RequestOrderlyExit();yield break;
            }
            if(craftedAccessoriesSmoke)
            {
                void Require(bool ok,string why){if(ok)return;Debug.LogError("Crafted accessories smoke failed: "+why);inRun=false;RequestOrderlyExit(1);throw new System.InvalidOperationException(why);}
                Show(ScreenMode.Character);var original=game;var initial=selectedOrigin;
                foreach(var id in new[]{SurvivorOrigin.ClinicAide,SurvivorOrigin.RailTechnician,SurvivorOrigin.ForestSurveyor,SurvivorOrigin.Projectionist})
                {
                    OpenCharacterPreview(id);for(int i=0;i<60&&!characterPreviewReady;i++)yield return null;
                    Require(characterPreviewReady&&survivor.OriginAccessoriesMatch(id)&&survivor.OriginAccessoryCount==OriginAppearance.Count(id)&&survivor.WardrobeHandsFree&&game==original&&selectedOrigin==initial,"actual crafted role attachments with no selection mutation");yield return Capture("AccessoryOutfit_"+id,.12f);
                    ToggleCharacterPreviewDetail();for(int i=0;i<60&&!characterPreviewReady;i++)yield return null;Require(characterPreviewReady&&survivor.OriginAccessoriesMatch(id),"actual close render intact");yield return Capture("AccessoryClose_"+id,.12f);CloseCharacterPreview();
                }
                var g=new Expedition{scares=false,silence=999};g.ChooseOrigin(SurvivorOrigin.ForestSurveyor);g.enemies.Clear();Enter(g);zoom=3.0f;touchCrouch=true;for(int i=0;i<8;i++){g.Step(.2f,0,false,true,false,.05f);Present();yield return null;}Require(survivor.OriginAccessoriesMatch(g.Origin),"actual animated attachment fit");yield return Capture("AccessoryFieldCrouch",.12f);
                Debug.Log("Crafted accessories smoke PASS: actual four role outfit renders, close inspection and physical crouch");inRun=false;RequestOrderlyExit();yield break;
            }
            if(characterPhysiqueSmoke)
            {
                void Require(bool ok,string why){if(ok)return;Debug.LogError("Character physique smoke failed: "+why);inRun=false;RequestOrderlyExit(1);throw new System.InvalidOperationException(why);}
                foreach(var id in new[]{SurvivorOrigin.Projectionist,SurvivorOrigin.RailTechnician,SurvivorOrigin.ForestSurveyor,SurvivorOrigin.Morgan})
                {
                    var g=new Expedition{scares=false,silence=999,minutes=740,callsign=SurvivorBackground.Name(id)};g.ChooseOrigin(id);g.enemies.Clear();Enter(g);zoom=3.1f;
                    Require(survivor.OriginPhysiqueMeshCount==6&&survivor.ActivePhysique.Equals(OriginPhysiqueAppearance.Profile(id))&&survivor.ActiveFace.Equals(OriginFaceGeometry.Profile(id))&&survivor.OriginAccessoriesMatch(id),"real matched body/garment silhouettes and face "+id);
                    int points=g.SkillPointsEarned;yield return Capture("PhysiqueIdle_"+id,.12f);
                    for(int i=0;i<20;i++){g.Step(.4f,0,false,false,false,.05f);Present();yield return null;}
                    touchCrouch=true;for(int i=0;i<12;i++){g.Step(.2f,0,false,true,false,.05f);Present();yield return null;}
                    Require(survivor.ActivePhysique.Equals(OriginPhysiqueAppearance.Profile(id))&&survivor.VisibleHairCount==1&&g.SkillPointsEarned==points,"actual crouched animation and cosmetic-only physique");
                    yield return Capture("PhysiqueCrouched_"+id,.12f);touchCrouch=false;
                    g.gear[0]=(int)Item.Helmet+1;Present();yield return null;Require(survivor.VisibleHairCount==0,"helmet compatibility remains");
                    g.gear[0]=0;g.wetness=80;Present();yield return null;Require(survivor.PlayerWetLook==FabricWetLook.Soaked&&survivor.ActivePhysique.Equals(OriginPhysiqueAppearance.Profile(id)),"wet garment follows actual selected physique");
                    yield return Capture("PhysiqueWet_"+id,.12f);
                }
                Debug.Log("Character physique smoke PASS: actual matched garments and source body profiles, live animation, helmet and wetness");inRun=false;RequestOrderlyExit();yield break;
            }
            if(readingCornerSmoke)
            {
                void Require(bool ok,string why){if(ok)return;Debug.LogError("Reading corner smoke failed: "+why);inRun=false;RequestOrderlyExit(1);throw new System.InvalidOperationException(why);}
                var g=new Expedition{scares=false,silence=999,minutes=740,transmitted=true};g.enemies.Clear();g.camp.claimed=true;g.camp.nextRaid=99;
                for(int i=0;i<9;i++)if(!g.explored.Contains(i))g.explored.Add(i);
                void At(int l,float x,float z){g.level=l;g.climb=0;g.X=g.CameraX=x;g.Z=g.CameraZ=z;g.Refresh(true);g.Travel(0);g.Progress();}
                void Use(Fitting f,string a){At(f.house.Level,f.X,f.Z-.65f);g.Act(f,a);}
                var school=g.ByKey(Parcel.School);var gate=school.above.items.Find(o=>o.label=="Class 2B barricade");
                Use(school.items.Find(o=>o.label==Parcel.ClassFile),"Inspect");Use(gate,"Release");Require(g.classKey&&!gate.Solid,"real classroom access");var p=g.ReadingMaya;At(p.level,p.x,p.z-.35f);g.Recruit(p,"Talk");Require(g.Recruit(p,"Help")=="Ready to travel"&&!g.ReadingCornerActive,"actual paid rescue");
                g.Recruit(p,"Follow");var home=g.Base(p.homeId);p.level=0;p.x=home.GateX;p.z=home.GateZ;At(0,home.GateX,home.GateZ);for(int i=0;i<90&&!p.joined;i++)g.Step(0,0,false,false,false,1f/30);
                At(0,p.x+.7f,p.z);Require(p.joined&&g.ReadingCornerActive&&!g.ReadingCornerReady,"physical arrival and safe local request");Enter(g);yield return KeyUntil(Key.J,()=>mode==ScreenMode.Journal);Require(mode==ScreenMode.Journal,"actual Journal shortcut");
                chroniclePage=true;personalPage=false;chronicleChoice=12;yield return Capture("MayaReadingRequest",.12f);Require(g.TrackReadingCorner(),"real mission tracked");Show(ScreenMode.Play);
                var shelf=school.items.Find(o=>o.label=="Library");Use(shelf,"Open");Use(shelf,"Search");g.Travel(4);Use(shelf,"Take");
                Require(shelf.state.stock==1&&g.bag.Count(Item.Journal)==1&&g.ReadingCornerReady&&g.GiveReadingCornerBook()=="Meet Maya safely at her settlement","actual finite library book and remote refusal");Present();yield return Capture("MayaLibraryRecovery",.12f);
                At(0,p.x+.7f,p.z);float morale=p.morale;int bond=p.RelationshipLevel,points=g.SkillPointsEarned;Require(g.GiveReadingCornerBook()=="Book shared with Maya"&&g.bag.Count(Item.Journal)==0&&shelf.state.stock==1&&p.morale==Mathf.Min(100,morale+3)&&p.RelationshipLevel==bond&&g.SkillPointsEarned==points,"actual paid book gift only");
                Show(ScreenMode.Journal);chroniclePage=true;personalPage=false;chronicleChoice=12;bool old=prefs.vi;prefs.vi=true;yield return Capture("MayaReadingCompletedVI",.15f);prefs.vi=old;
                Require(g.GiveReadingCornerBook()=="Maya already received her book","once only");Debug.Log("Reading corner smoke PASS: real rescue entry, actual school library evidence, finite gift and no duplicated reward");inRun=false;RequestOrderlyExit();yield break;
            }
            if(residentSocialSmoke)
            {
                void Require(bool ok,string why){if(ok)return;Debug.LogError("Resident social smoke failed: "+why);inRun=false;RequestOrderlyExit(1);throw new System.InvalidOperationException(why);}
                var g=ResidentSocialChecks.SocialHome();var p=g.camp.people[0];var q=g.camp.people[1];float start=p.Gap(q.x,q.z);int points=g.MissionSkillPoints;Enter(g);
                for(int i=0;i<200&&!p.socialTalking;i++){float x=p.x,z=p.z;g.Step(0,0,false,false,false,.05f);Require(p.Gap(x,z)<.25f&&!g.obstacles.Exists(b=>b.Overlaps(p.x,p.z)||b.Overlaps(q.x,q.z)),"actual physical chat approach");}
                Require(p.socialTalking&&q.socialTalking&&p.Gap(q.x,q.z)<start&&p.Gap(q.x,q.z)<=2.15f&&g.MissionSkillPoints==points,"actual social pairing no invented rewards");Present();yield return Capture("ResidentsChatting",.12f);Show(ScreenMode.Camp);section=3;member=0;bool old=prefs.vi;prefs.vi=true;yield return Capture("ResidentChatRosterVI",.12f);prefs.vi=old;
                Show(ScreenMode.Play);g.Command(p,Order.Stay);g.Step(0,0,false,false,false,.05f);Require(p.socialBuddy==0&&q.socialBuddy==0&&p.team&&p.order==Order.Stay,"explicit order interrupts both");
                Debug.Log("Resident social smoke PASS: actual physical off-duty discussion and immediate player command");inRun=false;RequestOrderlyExit();yield break;
            }
            if(blazeAftermathSmoke)
            {
                void Require(bool ok,string why){if(ok)return;Debug.LogError("Blaze aftermath smoke failed: "+why);inRun=false;RequestOrderlyExit(1);throw new System.InvalidOperationException(why);}
                var g=new Expedition{scares=false,silence=999};g.enemies.Clear();var blaze=g.fires[1];g.X=g.CameraX=blaze.x;g.Z=g.CameraZ=blaze.z;g.Refresh(true);g.Travel(0);Enter(g);DrawBlazeAftermath();
                var trace=blazeTraces[1];Require(trace!=null&&trace.root.gameObject.activeSelf&&trace.mesh.subMeshCount==3&&!trace.root.GetComponent<Collider>(),"actual active fire soot mesh without collision");yield return Capture("TimberFireBefore",.12f);
                g.camp.jug=2;g.Douse();g.Douse();DrawBlazeAftermath();Require(blaze.charred&&g.camp.jug==0&&blazeTraces[1]==trace&&trace.root.gameObject.activeSelf,"actual paid douse leaves original soot mesh");
                Present();yield return Capture("CharredTimberFloor",.15f);
                g.X=g.CameraX=0;g.Z=g.CameraZ=0;g.Refresh(true);g.Travel(0);DrawBlazeAftermath();Require(!trace.root.gameObject.activeSelf,"indoor scar hidden outside");
                g.X=g.CameraX=60;g.Z=g.CameraZ=60;g.Refresh(true);g.Travel(0);DrawBlazeAftermath();Require(blazeTraces[1]==null,"actual mesh retired");
                Debug.Log("Blaze aftermath smoke PASS: actual active fire, two finite water uses, persistent char and streaming cleanup");inRun=false;RequestOrderlyExit();yield break;
            }
            if(practiceGuideSmoke)
            {
                void Require(bool ok,string why){if(ok)return;Debug.LogError("Practice guide smoke failed: "+why);inRun=false;RequestOrderlyExit(1);throw new System.InvalidOperationException(why);}
                var g=new Expedition{scares=false,silence=999,minutes=750};
                void At(float x,float z){g.X=g.CameraX=x;g.Z=g.CameraZ=z;g.level=0;g.Refresh(true);g.Travel(0);g.enemies.Clear();g.Plant();}
                for(int i=0;i<6;i++)At((i%3-1)*60,(i/3-1)*60);
                var trail=SkillPracticeGuide.Progress(g,PlayerSkill.Trailcraft);Require(trail.XP==5&&trail.CanEarnToday==0&&trail.XPToNext==5&&!trail.CanRankToday,"actual discovery XP and daily cap");
                At(0,0);g.health=70;g.bleeding=1;g.woundLoad=40;g.bag.Add(Item.Bandage);g.Consume(Item.Bandage);Require(SkillPracticeGuide.Progress(g,PlayerSkill.Care).XP==1,"actual meaningful treatment");
                Enter(g);yield return KeyUntil(Key.H,()=>mode==ScreenMode.Record);Require(mode==ScreenMode.Record,"actual Record key");skillsOpen=true;yield return null;practiceGuideOpen=true;practiceGuideSkill=PlayerSkill.Trailcraft;int earned=g.SkillPointsEarned,xp=g.SkillXP(PlayerSkill.Trailcraft);yield return Capture("TrailcraftPracticeCap",.12f);
                practiceGuideSkill=PlayerSkill.Care;bool old=prefs.vi;prefs.vi=true;yield return Capture("CarePracticeVI",.15f);practiceGuideSkill=PlayerSkill.Workshop;yield return Capture("WorkshopPracticeVI",.15f);prefs.vi=old;
                Require(g.SkillPointsEarned==earned&&g.SkillXP(PlayerSkill.Trailcraft)==xp,"read only");
                Debug.Log("Practice guide smoke PASS: actual exploration and treatment XP, daily cap, bilingual read-only action guidance");inRun=false;RequestOrderlyExit();yield break;
            }
            if(characterHairSmoke)
            {
                void Require(bool ok,string why){if(ok)return;Debug.LogError("Character hair smoke failed: "+why);inRun=false;RequestOrderlyExit(1);throw new System.InvalidOperationException(why);}
                foreach(var id in new[]{SurvivorOrigin.Morgan,SurvivorOrigin.ClinicAide,SurvivorOrigin.RailTechnician,SurvivorOrigin.ForestSurveyor,SurvivorOrigin.Projectionist,SurvivorOrigin.FireResponder})
                {
                    var g=new Expedition{scares=false,silence=999,minutes=740,callsign=SurvivorBackground.Name(id)};g.ChooseOrigin(id);g.enemies.Clear();Enter(g);zoom=3.2f;
                    Require(survivor.ActiveHair==OriginHeadAppearance.Hair(id)&&survivor.VisibleHairCount==1&&survivor.OriginFaceMeshCount==3&&survivor.ActiveFace.Equals(OriginFaceGeometry.Profile(id))&&survivor.OriginAccessoriesMatch(id),"real selected origin hair and clothing "+id);
                    yield return Capture("CharacterHead_"+id,.12f);
                    Show(ScreenMode.Record);for(int i=0;i<60&&(portraitCamera==null||portraitCamera.enabled||portrait==null);i++)yield return null;
                    Require(portrait!=null&&portrait.width==PortraitTargetWidth&&!portraitCamera.enabled,"actual studio detail rendered");yield return Capture("CharacterRecord_"+id,.12f);
                    Show(ScreenMode.Play);g.gear[0]=(int)Item.Helmet+1;Present();yield return null;Require(survivor.VisibleHairCount==0,"actual helmet suppresses hair clipping");
                    if(id==SurvivorOrigin.ClinicAide)yield return Capture("CharacterHelmet",.12f);
                    g.gear[0]=0;Present();yield return null;Require(survivor.VisibleHairCount==1&&survivor.ActiveHair==OriginHeadAppearance.Hair(id),"actual helmet removal restores correct hairstyle");
                    g.Step(.2f,0,false,false,false,.05f);Present();yield return null;Require(survivor.VisibleHairCount==1,"actual locomotion preserves hairstyle");
                }
                Debug.Log("Character hair smoke PASS: six actual rigs with distinct face geometry, three skinned hairstyles, portrait detail, helmet and locomotion");inRun=false;RequestOrderlyExit();yield break;
            }
            if(personalBondsSmoke)
            {
                void Require(bool ok,string why){if(ok)return;Debug.LogError("Personal bonds smoke failed: "+why);inRun=false;RequestOrderlyExit(1);throw new System.InvalidOperationException(why);}
                var g=new Expedition{scares=false,silence=999,minutes=740};g.enemies.Clear();g.camp.claimed=true;g.camp.nextRaid=99;
                for(int i=0;i<9;i++)if(!g.explored.Contains(i))g.explored.Add(i);
                void At(float x,float z){g.X=g.CameraX=x;g.Z=g.CameraZ=z;g.Refresh(true);g.Travel(0);}
                var p=g.camp.people[0];p.x=2;p.z=-8;p.level=0;At(2,-7);g.Recruit(p,"Talk");while(g.bag.Take(Item.Water)){}
                g.bag.Add(Item.Water);Require(g.Recruit(p,"Help")=="Ready to travel"&&p.relationshipRescuePending&&p.RelationshipLevel==0,"actual paid aid waits for physical arrival");
                g.Recruit(p,"Follow");At(5,0);for(int i=0;i<180&&!p.joined;i++)g.Step(0,0,false,false,false,1f/30);
                Require(p.joined&&p.RelationshipLevel==1,"actual successful escort");int points=g.MissionSkillPoints;At(p.x+.5f,p.z);
                p.hunger=80;g.bag.Add(Item.Food);g.Supply(p,Item.Food);Require(p.RelationshipLevel==2&&p.hunger==30,"actual meaningful paid food");
                p.thirst=80;g.bag.Add(Item.Water);g.Supply(p,Item.Water);Require(p.RelationshipLevel==2&&p.thirst==25,"shared cooldown");
                g.Advance(720);At(p.x+.5f,p.z);p.thirst=80;g.bag.Add(Item.Water);g.Supply(p,Item.Water);
                Require(p.RelationshipLevel==3&&g.MissionSkillPoints==points,"later genuine aid without bonus mission currency");Enter(g);
                Show(ScreenMode.Camp);section=3;member=0;yield return Capture("ResidentBondEvidence",.16f);bool old=prefs.vi;prefs.vi=true;yield return Capture("ResidentBondEvidenceVI",.16f);prefs.vi=old;
                Debug.Log("Personal bonds smoke PASS: real rescue arrival, meaningful supplies, cooldown and individual evidence");inRun=false;RequestOrderlyExit();yield break;
            }
            if(residentRainRestSmoke)
            {
                void Require(bool ok,string why){if(ok)return;Debug.LogError("Resident rain rest smoke failed: "+why);inRun=false;RequestOrderlyExit(1);throw new System.InvalidOperationException(why);}
                var g=ResidentRainRestChecks.ExposedBunk();var p=g.camp.people[0];Enter(g);yield return Capture("RainRestOutdoorStart",.12f);
                void Walk(){for(int i=0;i<450;i++){float x=p.x,z=p.z;g.Step(0,0,false,false,false,.05f);Require(p.Gap(x,z)<.25f&&!g.obstacles.Exists(b=>b.Overlaps(p.x,p.z)),"actual physical route");}}
                Walk();Require(g.Raining&&g.shelter.Contains(p.x,p.z)&&p.activity=="Sheltering from rain","real resident under cover");Present();yield return Capture("RainRestShelterArrival",.12f);
                g.minutes=600;Walk();Require(!g.Raining&&!g.shelter.Contains(p.x,p.z)&&p.Gap(g.camp.sites[0].X,g.camp.sites[0].Z)<1.51f,"actual dry return");
                Present();yield return Capture("RainRestDryBunk",.12f);
                Debug.Log("Resident rain rest smoke PASS: actual exposed bunk, physical sheltered rest and dry return");inRun=false;RequestOrderlyExit();yield break;
            }
            if(interiorLampSmoke)
            {
                void Require(bool ok,string why){if(ok)return;Debug.LogError("Interior lamp smoke failed: "+why);inRun=false;RequestOrderlyExit(1);throw new System.InvalidOperationException(why);}
                var g=new Expedition{scares=false,silence=999,minutes=740};g.enemies.Clear();var h=g.ByKey(19);var lamp=h.Find(Fixture.Lamp);var panel=h.Find(Fixture.Panel);
                void Use(Fitting f,string action){g.X=g.CameraX=f.X;g.Z=g.CameraZ=f.Z-.5f;g.Refresh(true);g.Travel(0);g.Act(f,action);}
                Use(panel,"Switch on");Use(lamp,"Switch on");Enter(g);Present();yield return null;
                var prop=chunks[19].props.Find(o=>o.o==lamp);Require(prop!=null&&prop.interiorLamp!=null&&prop.bulb.enabled&&Mathf.Abs(prop.bulb.intensity-4)<.02f,"actual healthy lamp and real switch");
                yield return Capture("RoomLampOn",.12f);Use(lamp,"Switch off");Present();yield return null;Require(!prop.bulb.enabled,"real lamp switch off");yield return Capture("RoomLampOff",.12f);
                Use(lamp,"Switch on");lamp.state.condition=55;Present();yield return null;Require(prop.bulb.enabled&&prop.bulb.intensity>=2.71f&&prop.bulb.intensity<=3.37f,"condition dim range");yield return Capture("RoomLampWorn",.12f);
                lamp.state.condition=100;lamp.state.broken=true;Present();yield return null;Require(!prop.bulb.enabled,"real broken state");
                g.bag.Add(Item.Parts);Use(lamp,"Repair");Present();yield return null;Require(!lamp.state.broken&&prop.bulb.enabled,"ordinary paid repair restores actual healthy light");
                yield return Capture("RoomLampRepaired",.12f);Use(panel,"Switch off");Present();yield return null;Require(!prop.bulb.enabled,"actual breaker disables light");
                Debug.Log("Interior lamp smoke PASS: real house lamp fixture, switch, condition, broken and paid repair, breaker");inRun=false;RequestOrderlyExit();yield break;
            }
            if(weatherOutlookSmoke)
            {
                void Require(bool ok,string why){if(ok)return;Debug.LogError("Weather outlook smoke failed: "+why);inRun=false;RequestOrderlyExit(1);throw new System.InvalidOperationException(why);}
                var g=new Expedition{scares=false,silence=999,minutes=1345};g.enemies.Clear();Enter(g);Show(ScreenMode.Journal);chroniclePage=false;personalPage=false;yield return null;weatherOutlookOpen=true;yield return Capture("WeatherOutlookUnavailable",.12f);
                Require(!g.TryWeatherOutlook(out _),"no radio unavailable");Show(ScreenMode.Play);var site=g.ByKey(Parcel.ObservationPost);var receiver=site.items.Find(o=>o.label=="Weather receiver");
                void At(Fitting f){g.X=g.CameraX=f.X;g.Z=g.CameraZ=f.Z-.5f;g.level=f.house.Level;g.Refresh(true);g.Travel(0);g.enemies.Clear();g.Plant();}
                var panel=site.Find(Fixture.Panel);At(panel);g.Act(panel,"Switch on");At(receiver);g.Act(receiver,"Switch on");
                Require(g.WeatherRadio==WeatherRadioSource.LocalReceiver&&g.TryWeatherOutlook(out var rows)&&rows[0].Rain==g.Raining,"actual powered receiver");g.TryWeatherOutlook(out var period);Require(period[period.Count-1].End-period[0].Start==360&&period[period.Count-1].EndDay>g.day,"six actual hours crossing midnight");
                int points=g.SkillPointsEarned,track=g.tracking;float minutes=g.minutes,water=g.pondLevel;g.TryWeatherOutlook(out _);
                Require(g.SkillPointsEarned==points&&g.tracking==track&&g.minutes==minutes&&g.pondLevel==water,"outlook read only");
                Present();Show(ScreenMode.Journal);chroniclePage=false;personalPage=false;weatherOutlookOpen=true;bool old=prefs.vi;prefs.vi=true;yield return Capture("WeatherOutlookPoweredVI",.15f);prefs.vi=old;
                Show(ScreenMode.Play);At(receiver);g.Act(receiver,"Switch off");Require(!g.TryWeatherOutlook(out _),"real switched off receiver unavailable");
                Debug.Log("Weather outlook smoke PASS: genuine powered receiver, six-hour calendar across midnight and actual read-only state");inRun=false;RequestOrderlyExit();yield break;
            }
            if(recoveryEpilogueSmoke)
            {
                void Require(bool ok,string why){if(ok)return;Debug.LogError("Recovery epilogue smoke failed: "+why);inRun=false;RequestOrderlyExit(1);throw new System.InvalidOperationException(why);}
                var g=new Expedition{scares=false,silence=999,minutes=740,callsign="Mara"};g.enemies.Clear();Require(g.ChooseOrigin(SurvivorOrigin.ClinicAide),"actual chosen identity");
                g.camp.claimed=true;g.boards=2;g.Open=false;g.Kit=g.Done=g.rested=g.transmitted=g.pump=true;
                for(int i=0;i<9;i++)if(!g.explored.Contains(i))g.explored.Add(i);
                void SetupServices(Settlement b,int guardId,int medicId)
                {
                    b.nextRaid=99;b.water=2;b.diesel=180;var storage=b==g.camp?g.locker:b.stores;storage.Add(Item.Food,2);storage.Add(Item.Bandage,2);
                    int index=0;foreach(var kind in new[]{Facility.Hearth,Facility.Garden,Facility.Generator,Facility.Infirmary,Facility.Beacon})
                    {
                        var site=new Installation{kind=kind,bay=index,placed=true,worldX=b.X+6+index%2*2,worldZ=b.Z+6+index/2*2};if(kind==Facility.Garden){site.crop=0;site.wet=60;}b.sites.Add(site);index++;
                    }
                    var guard=g.camp.people[guardId];guard.joined=guard.seen=true;guard.level=0;guard.hp=100;guard.homeId=b.id;guard.job=Duty.Guard;guard.x=b.GateX;guard.z=b.GateZ;guard.hunger=guard.thirst=5;
                    var medic=g.camp.people[medicId];medic.joined=medic.seen=true;medic.level=0;medic.hp=100;medic.homeId=b.id;medic.job=Duty.Medic;medic.x=b.X;medic.z=b.Z;medic.hunger=medic.thirst=5;
                }
                void At(float x,float z){g.level=0;g.climb=0;g.X=g.CameraX=x;g.Z=g.CameraZ=z;g.Refresh(true);g.Travel(0);}
                SetupServices(g.camp,0,1);var hospital=g.ByKey(Parcel.Mercy);At(hospital.x,hospital.z);g.Establish();var b=g.Current;Require(b.id==Parcel.Mercy,"real hospital settlement");SetupServices(b,2,3);
                var policeSite=g.ByKey(Parcel.Police);At(policeSite.x,policeSite.z);g.Establish();var c=g.Current;Require(c.id==Parcel.Police,"real police settlement");SetupServices(c,4,5);
                Require(g.StabilizedDistricts==3&&!g.recoveryGoalAchieved&&!g.RecoveryEpilogueActive,"real district condition, not yet awarded");
                g.Advance(20);Require(g.recoveryGoalAchieved&&g.RecoveryEpilogueActive,"actual clock awards genuine regional milestone");Enter(g);
                yield return KeyUntil(Key.J,()=>mode==ScreenMode.Journal);Require(mode==ScreenMode.Journal,"actual Journal shortcut");chroniclePage=true;chronicleChoice=11;yield return Capture("RecoveryCharterOffer",.13f);
                Require(g.TrackRecoveryEpilogue()&&g.Destination(out float x,out float z)&&x==0&&z==0&&g.FileRecoveryEpilogue(Expedition.RecoveryCountyCharter)=="Return to the safe home radio","real home objective and remote refusal");
                Show(ScreenMode.Play);At(0,0);g.selectedCamp=0;g.Open=false;g.enemies.Clear();Present();
                var live=g.RecoveryEpilogueLive();int food=g.locker.Count(Item.Food),bandages=g.bag.Count(Item.Bandage),points=g.MissionSkillPoints;
                Require(live.stable==3&&live.claims==3&&live.residents==6&&g.RecoveryEpilogueReflection.StartsWith("Mara"),"actual six resident/service summary and personal reflection");
                Require(g.FileRecoveryEpilogue(Expedition.RecoveryCountyCharter)=="Recovery charter recorded"&&g.RecoveryEpilogueFiled&&g.RecoveryEpilogueRecorded.stable==live.stable&&g.locker.Count(Item.Food)==food&&g.bag.Count(Item.Bandage)==bandages&&g.MissionSkillPoints==points,"actual durable narrative choice without extra resources or points");
                Show(ScreenMode.Journal);chroniclePage=true;chronicleChoice=11;bool old=prefs.vi;prefs.vi=true;yield return Capture("RecoveryCharterRecordedVI",.15f);prefs.vi=old;Show(ScreenMode.Play);
                var gate=policeSite.Find(Fixture.Door);At(gate.X,gate.Z-.7f);g.Act(gate,"Open");g.Advance(20);
                Require(g.StabilizedDistricts<3&&g.RecoveryEpilogueRecorded.stable==3&&g.RecoveryEpilogueFiled,"ongoing real state may reverse, recorded epilogue remains honest");g.Advance(10);Require(g.RecoveryEpilogueFiled,"free play continues");
                Debug.Log("Recovery epilogue smoke PASS: genuine three-district recovery milestone, safe home choice, immutable actual summary and continuing world");inRun=false;RequestOrderlyExit();yield break;
            }
            if(characterPreviewSmoke)
            {
                void Require(bool ok,string why){if(ok)return;Debug.LogError("Character preview smoke failed: "+why);inRun=false;RequestOrderlyExit(1);throw new System.InvalidOperationException(why);}
                Show(ScreenMode.Character);nameField="Mirai preview test";var original=game;var selectedBefore=selectedOrigin;string originalName=nameField;
                foreach(var id in new[]{SurvivorOrigin.Morgan,SurvivorOrigin.ClinicAide,SurvivorOrigin.RailTechnician,SurvivorOrigin.ForestSurveyor,SurvivorOrigin.Projectionist,SurvivorOrigin.FireResponder})
                {
                    characterPage=(int)id/3;OpenCharacterPreview(id);for(int i=0;i<60&&!characterPreviewReady;i++)yield return null;
                    Require(characterPreviewReady&&survivor.OriginAccessoriesMatch(id)&&survivor.ActiveHair==OriginHeadAppearance.Hair(id)&&survivor.VisibleHairCount==1&&survivor.OriginFaceMeshCount==3&&survivor.ActiveFace.Equals(OriginFaceGeometry.Profile(id))&&survivor.OriginPhysiqueMeshCount==6&&survivor.ActivePhysique.Equals(OriginPhysiqueAppearance.Profile(id))&&survivor.WardrobeHandsFree&&portrait&&portrait.width==PortraitTargetWidth&&portrait.height==PortraitTargetWidth*11/8&&portraitStudioLights!=null&&System.Array.TrueForAll(portraitStudioLights,l=>l&&!l.enabled&&l.cullingMask==PortraitLightMask)&&portraitCamera&&!portraitCamera.enabled&&game==original&&selectedOrigin==selectedBefore&&nameField==originalName,"actual preview rig without selection or save mutation "+id);
                    if(id==SurvivorOrigin.Projectionist||id==SurvivorOrigin.FireResponder){bool old=prefs.vi;prefs.vi=true;yield return Capture("PreviewVI_"+id,.14f);prefs.vi=old;}
                    else yield return Capture("Preview_"+id,.12f);
                    ToggleCharacterPreviewDetail();for(int i=0;i<60&&!characterPreviewReady;i++)yield return null;
                    Require(characterPreviewReady&&characterPreviewClose&&Mathf.Abs(portraitCamera.orthographicSize-.30f)<.001f&&survivor.ActiveFace.Equals(OriginFaceGeometry.Profile(id))&&game==original&&selectedOrigin==selectedBefore,"actual close face without selection mutation");
                    bool priorVI=prefs.vi;prefs.vi=id==SurvivorOrigin.Projectionist||id==SurvivorOrigin.FireResponder;yield return Capture("FaceDetail_"+id,.12f);prefs.vi=priorVI;
                    if(id==SurvivorOrigin.Projectionist)
                    {
                        TurnCharacterFace();for(int i=0;i<60&&!characterPreviewReady;i++)yield return null;
                        Require(characterPreviewReady&&characterPreviewAngle==-32&&game==original&&selectedOrigin==selectedBefore,"actual left face inspection without character selection");
                        yield return Capture("FaceDetail_Left_"+id,.10f);
                        TurnCharacterFace();for(int i=0;i<60&&!characterPreviewReady;i++)yield return null;
                        Require(characterPreviewReady&&characterPreviewAngle==32,"actual alternate face inspection");
                        yield return Capture("FaceDetail_Right_"+id,.10f);
                    }
                    CloseCharacterPreview();Require(!characterPreviewOpen&&survivor.OriginAccessoriesMatch(SurvivorOrigin.Morgan)&&characterPage==(int)id/3,"close restores original menu rig and list page");
                }
                OpenCharacterPreview(SurvivorOrigin.ClinicAide);CloseCharacterPreview();OpenCharacterPreview(SurvivorOrigin.FireResponder);for(int i=0;i<60&&!characterPreviewReady;i++)yield return null;
                Require(characterPreviewReady&&survivor.OriginAccessoriesMatch(SurvivorOrigin.FireResponder),"rapid preview changes keep latest real rig");
                ChooseCharacter(SurvivorOrigin.FireResponder);Require(mode==ScreenMode.New&&selectedOrigin==SurvivorOrigin.FireResponder&&nameField==originalName&&survivor.OriginAccessoriesMatch(SurvivorOrigin.Morgan),"explicit choose retains custom name and restores menu baseline");
                Begin();Require(game.Origin==SurvivorOrigin.FireResponder&&game.callsign==originalName&&survivor.OriginAccessoriesMatch(game.Origin),"actual new game uses chosen appearance only after explicit select");
                yield return KeyUntil(Key.H,()=>mode==ScreenMode.Record);yield return Capture("PreviewThenActualRecord",.18f);
                Debug.Log("Character preview smoke PASS: actual six render rigs, no preselection/save mutation, closing/race/new game/Record and custom names");inRun=false;RequestOrderlyExit();yield break;
            }
            if(collectorDetailSmoke)
            {
                void Require(bool ok,string why){if(ok)return;Debug.LogError("Collector detail smoke failed: "+why);inRun=false;RequestOrderlyExit(1);throw new System.InvalidOperationException(why);}
                var g=new Expedition{day=1,minutes=450,scares=false,silence=999};g.Claim();g.Claim();g.locker.Add(Item.Wood,20);g.locker.Add(Item.Parts,10);g.camp.nextRaid=99;Enter(g);
                var s=new Installation{kind=Facility.Collector,bay=7};Require(g.PlaceSite(s).StartsWith("Materials committed"),"actual paid collector construction");
                // Stand beside the genuine yard fixture, not merely moving
                // a camera value that the running player immediately restores.
                g.X=g.CameraX=s.X+1.65f;g.Z=g.CameraZ=s.Z+1.05f;g.Refresh(true);g.Travel(0);g.Plant();g.enemies.Clear();
                Require(!g.Indoors&&!g.obstacles.Exists(q=>q.Overlaps(g.X,g.Z))&&g.Range(s.X,s.Z)<2.6f,"actual clear outdoor collector viewpoint");
                void Frame(){g.CameraX=s.X+.4f;g.CameraZ=s.Z+.3f;zoom=2.85f;Present();g.noticeTime=g.eventTime=0;var screen=view.WorldToViewportPoint(new Vector3(s.X,.55f,s.Z));Require(screen.z>0&&screen.x>.20f&&screen.x<.80f&&screen.y>.20f&&screen.y<.80f,"actual collector centred in visible camera");}
                Frame();Require(yard[s.bay].name.EndsWith("MaterialsSet")&&yardCollectors[s.bay]==null,"actual unfinished collector has no raw gauge");
                yield return Capture("CollectorCommitted",.10f);
                for(int i=0;i<8&&s.work>0;i++)g.Construct(s,"Work");
                Require(s.Ready,"actual paid work completed");g.camp.raw=0;Frame();var built=yard[s.bay];var rig=yardCollectors[s.bay];
                Require(s.Ready&&rig!=null&&!rig.fill.gameObject.activeSelf&&built.Find("Fitted metal rain catchment"),"actual operational empty source barrel and catchment");
                yield return Capture("CollectorReadyEmpty",.10f);
                g.Advance(100);Frame();Require(g.camp.raw>0&&yard[s.bay]==built&&yardCollectors[s.bay]==rig&&rig.fill.gameObject.activeSelf,"actual rain fills finite shared raw gauge without rebuild");
                yield return Capture("CollectorRainFill",.10f);
                s.hp=0;Frame();Require(yardCollectors[s.bay]==null&&yard[s.bay].name.EndsWith("Wreck"),"actual destroyed barrel no active gauge");
                yield return Capture("CollectorDestroyed",.10f);
                Require(g.Construct(s,"Repair")=="Repaired","actual paid repair");Frame();
                Require(yardCollectors[s.bay]!=null&&s.Ready,"actual repaired collector reinstates real gauge");yield return Capture("CollectorRepaired",.10f);
                Debug.Log("Collector detail smoke PASS: genuine source barrel, actual paid work, finite real rain gauge, damage and repair");inRun=false;RequestOrderlyExit();yield break;
            }
            if(campConstructionSmoke)
            {
                void Require(bool ok,string why){if(ok)return;Debug.LogError("Camp construction smoke failed: "+why);inRun=false;RequestOrderlyExit(1);throw new System.InvalidOperationException(why);}
                var g=new Expedition{scares=false,silence=999};g.enemies.Clear();g.Claim();g.Claim();g.locker.Add(Item.Wood,20);g.locker.Add(Item.Parts,10);g.camp.nextRaid=99;Enter(g);zoom=8.2f;
                var workshop=new Installation{kind=Facility.Workshop,bay=7};Require(g.PlaceSite(workshop).StartsWith("Materials committed"),"actual finite materials committed");Present();yield return Capture("CampMaterialsCommitted",.14f);
                Require(CampConstructionAppearance.Look(workshop)==CampBuildLook.MaterialsSet&&yard[7]&&yard[7].name.EndsWith("MaterialsSet"),"real committed stage visible");
                g.Construct(workshop,"Work");g.Construct(workshop,"Work");Present();yield return Capture("CampFramework",.14f);Require(CampConstructionAppearance.Look(workshop)==CampBuildLook.Framework&&yard[7].name.EndsWith("Framework"),"actual work progresses framework");
                g.Construct(workshop,"Work");Present();yield return Capture("CampFinalFit",.14f);Require(CampConstructionAppearance.Look(workshop)==CampBuildLook.FinalFit&&yard[7].name.EndsWith("FinalFit")&&yard[7].GetComponentsInChildren<Collider>().Length==0,"actual final fit render-only");
                g.Construct(workshop,"Work");Present();Require(workshop.Ready&&CampConstructionAppearance.Look(workshop)==CampBuildLook.Original,"actual completed authored workshop");
                var fence=new Installation{kind=Facility.Fence,bay=10};Require(g.PlaceSite(fence).StartsWith("Materials committed"),"actual fence paid");while(fence.work>0)g.Construct(fence,"Work");Require(fence.Ready,"actual finished fence");
                fence.hp=20;Present();yield return Capture("PalisadeBattered",.14f);Require(CampConstructionAppearance.Look(fence)==CampBuildLook.Battered&&System.Array.Exists(yard[10].GetComponentsInChildren<Transform>(),q=>q.name=="Palisade / battered wood and metal"),"actual damage appearance");
                fence.hp=0;int parts=g.Stock(Item.Parts);Require(g.Construct(fence,"Repair")=="Repaired"&&g.Stock(Item.Parts)==parts-1,"real paid repair");Present();yield return Capture("PalisadeRepaired",.14f);
                Require(CampConstructionAppearance.Look(fence)==CampBuildLook.Original&&!System.Array.Exists(yard[10].GetComponentsInChildren<Transform>(),q=>q.name.StartsWith("Palisade / ")),"actual repair restores original view");
                Debug.Log("Camp construction smoke PASS: actual committed materials, timed staged construction, real battered fence and finite paid repair");inRun=false;RequestOrderlyExit();yield break;
            }
            if(residentHeatSmoke)
            {
                void Require(bool ok,string why){if(ok)return;Debug.LogError("Resident heat smoke failed: "+why);inRun=false;RequestOrderlyExit(1);throw new System.InvalidOperationException(why);}
                var g=ResidentHeatChecks.WreckDetour();var p=g.camp.people[0];var blaze=g.fires[0];float min=99f;
                for(int i=0;i<480&&p.Gap(13.76f,-9)>.45f;i++)
                {
                    float x=p.x,z=p.z;g.Step(0,0,false,false,false,.05f);
                    min=Mathf.Min(min,p.Gap(blaze.x,blaze.z));Require(min>=2.849f&&!g.obstacles.Exists(o=>o.Overlaps(p.x,p.z))&&p.Gap(x,z)<=.34f&&p.activity!="Escaping heat","actual safe movement around burning wreck");
                }
                Require(p.Gap(13.76f,-9)<.45f&&p.order==Order.Move&&p.aimX==13.76f&&p.aimZ==-9,"original actual move completed via safe route");
                g.CameraX=(blaze.x+p.x)*.5f;g.CameraZ=blaze.z;Enter(g);zoom=8.6f;yield return Capture("ResidentFireDetour",.15f);
                Debug.Log("Resident heat smoke PASS: actual authored burning wreck, real physical safe detour, preserved Move order and no spurious emergency");inRun=false;RequestOrderlyExit();yield break;
            }
            if(garmentConditionSmoke)
            {
                void Require(bool ok,string why){if(ok)return;Debug.LogError("Garment condition smoke failed: "+why);inRun=false;RequestOrderlyExit(1);throw new System.InvalidOperationException(why);}
                var g=new Expedition{X=-90,Z=49,CameraX=-90,CameraZ=49,day=1,minutes=450,scares=false,silence=999};g.enemies.Clear();g.Refresh(true);
                g.gear[1]=(int)Item.Coat+1;g.damage[1]=80;g.bag.Add(Item.Cloth);
                Require(g.MendWornGarment(1)=="Return to a safe shelter table or camp workshop"&&g.bag.Count(Item.Cloth)==1&&g.damage[1]==80,"actual remote mend refused");
                var table=g.shelter.Find(Fixture.Table);g.X=g.CameraX=table.X;g.Z=g.CameraZ=table.Z-.85f;g.Refresh(true);g.Travel(0);Enter(g);
                yield return KeyUntil(Key.H,()=>mode==ScreenMode.Record);Require(mode==ScreenMode.Record,"actual Record shortcut");skillsOpen=false;yield return Capture("WornCoatCondition",.15f);
                Show(ScreenMode.Play);float before=g.minutes;
                Require(g.MendWornGarment(1)=="Clothing mended"&&g.damage[1]==45&&g.bag.Count(Item.Cloth)==0&&Mathf.Abs(g.minutes-before-12)<.01f,"actual local cloth repair and time cost");
                Require(g.MendWornGarment(1)=="Need one cloth to mend clothing"&&g.damage[1]==45,"no free repair");
                g.Unequip(1);int slot=System.Array.FindIndex(g.bag.ids,i=>i==(int)Item.Coat);Require(slot>=0&&g.bag.wear[slot]==45,"real condition follows garment");
                g.locker.Add(Item.Cloth);Require(g.MendPackedGarment(slot)=="Clothing mended"&&g.bag.wear[slot]==10&&g.locker.Count(Item.Cloth)==0,"actual local locker material mends packed garment");g.Equip(slot);
                Require(g.gear[1]==(int)Item.Coat+1&&g.damage[1]==10&&g.GarmentProtection(1)>.89f,"repaired coat re-equips intact");
                Show(ScreenMode.Record);skillsOpen=false;bool old=prefs.vi;prefs.vi=true;yield return Capture("MendedCoatVietnamese",.15f);prefs.vi=old;
                var hit=new Expedition{X=0,Z=0,Open=true,minutes=750,scares=false};hit.enemies.Clear();hit.obstacles.Clear();hit.gear[1]=(int)Item.Coat+1;hit.gear[2]=(int)Item.Jeans+1;hit.gear[3]=(int)Item.Boots+1;hit.enemies.Add(new Infected(991,.7f,0));
                for(int i=0;i<30;i++)hit.Think(.02f,false);
                Require(hit.bleeding==1&&hit.damage[1]==6&&hit.damage[2]==2&&hit.health==92,"actual accepted bite preserves intact armor and wears clothing");
                Debug.Log("Garment condition smoke PASS: real remote refusal, finite local cloth repairs, equipment transfers, actual bite wear and native VI");inRun=false;RequestOrderlyExit();yield break;
            }
            if(muddyBootLookSmoke)
            {
                void Require(bool ok,string why){if(ok)return;Debug.LogError("Muddy boot look smoke failed: "+why);inRun=false;RequestOrderlyExit(1);throw new System.InvalidOperationException(why);}
                var g=FootstepSurfaceChecks.MudTracks();Enter(g);zoom=2.25f;Present();g.noticeTime=g.eventTime=0;yield return null;
                Require(survivor.PlayerMudLook==3&&g.mudBootSteps>0,"actual walked wet ground leaves visible original boot material state");
                yield return Capture("ActualMuddyBoots",.12f);
                // A second real daylight rain footstep improves visibility of
                // the same original dark boots without inventing dirt.
                g=FootstepSurfaceChecks.DaylightMud();
                Enter(g);zoom=2f;Present();g.noticeTime=g.eventTime=0;yield return null;
                Require(survivor.PlayerMudLook==3&&g.mudBootSteps>0,"actual daylight footstep carry");
                yield return Capture("ActualDaylightMuddyBoots",.12f);
                g.Advance(35);Present();g.noticeTime=g.eventTime=0;yield return null;Require(g.mudBootSteps==0&&survivor.PlayerMudLook==0,"actual existing finite carry expires and restores boot material");
                yield return Capture("ActualBootsAfterCarry",.12f);
                Debug.Log("Muddy boot look smoke PASS: actual finite footstep carry, original boot material tint, real restoration and no extra gameplay state");inRun=false;RequestOrderlyExit();yield break;
            }
            if(playerWetLookSmoke)
            {
                void Require(bool ok,string why){if(ok)return;Debug.LogError("Player wet look smoke failed: "+why);inRun=false;RequestOrderlyExit(1);throw new System.InvalidOperationException(why);}
                var g=new Expedition{scares=false,silence=999,minutes=455};Require(g.ChooseOrigin(SurvivorOrigin.ForestSurveyor),"actual Noa initial origin");
                if(g.gear[1]>0)g.Unequip(1);g.X=g.CameraX=-90;g.Z=g.CameraZ=49;g.Refresh(true);g.Travel(0);g.enemies.Clear();Enter(g);zoom=4.65f;
                Require(g.Raining&&!g.RainCover&&survivor.PlayerFabricSlots>0,"actual exposed forest and player fabric slots");yield return Capture("NoaDryFabric",.15f);Require(survivor.PlayerWetLook==FabricWetLook.Dry,"actual dry");
                g.Advance(45);Present();yield return Capture("NoaDampFabric",.15f);Require(g.wetness>=15&&g.wetness<55&&survivor.PlayerWetLook==FabricWetLook.Damp,"real rain exposure changes damp fabric");
                g.Advance(45);Present();yield return Capture("NoaSoakedFabric",.15f);Require(g.wetness>=55&&survivor.PlayerWetLook==FabricWetLook.Soaked&&survivor.OriginAccessoriesMatch(SurvivorOrigin.ForestSurveyor),"actual soaked fabric preserves role accessories");
                g.X=g.CameraX=0;g.Z=g.CameraZ=0;g.Refresh(true);g.Travel(0);g.Advance(160);Present();yield return Capture("NoaDriedFabric",.15f);
                Require(g.RainCover&&g.wetness<15&&survivor.PlayerWetLook==FabricWetLook.Dry&&survivor.OriginAccessoriesMatch(SurvivorOrigin.ForestSurveyor),"actual covered drying restores original look");
                g=FootstepSurfaceChecks.DirtyClothes();Enter(g);Present();yield return null;
                Require(g.playerGrime>=20&&survivor.PlayerGrimeLook>0,"actual wet-ground walking creates visible persistent clothes grime");yield return Capture("PlayerActualDirtyFabric",.12f);
                string grimePath=Path.Combine(output,"player-grime-save.json");
                try{Require(SaveSlots.Write(grimePath,g),"actual grime save");var copy=SaveSlots.Read(grimePath);Require(copy!=null&&Mathf.Abs(copy.playerGrime-g.playerGrime)<.001f,"actual saved dirt");}finally{if(File.Exists(grimePath))File.Delete(grimePath);}
                var sink=g.shelter.Find(Fixture.Sink);g.X=g.CameraX=sink.X;g.Z=g.CameraZ=sink.Z+.7f;g.Refresh(true);g.Travel(0);g.Plant();g.enemies.Clear();g.bag.Add(Item.Water);
                Require(g.CleanClothes(sink)=="Clothes cleaned"&&g.playerGrime<20,"actual nearby paid clothes wash");Present();yield return null;
                Require(survivor.PlayerGrimeLook==0,"actual original fabric palette restored");yield return Capture("PlayerClothesWashed",.12f);
                Debug.Log("Player wet look smoke PASS: actual forest rain dry/damp/soaked, real shelter drying and preserved personal rig, persistent grime and actual paid wash");inRun=false;RequestOrderlyExit();yield break;
            }
            if(curtainSightSmoke)
            {
                void Require(bool ok,string why){if(ok)return;Debug.LogError("Curtain sight smoke failed: "+why);inRun=false;RequestOrderlyExit(1);throw new System.InvalidOperationException(why);}
                var g=CurtainSightChecks.WindowScene(out var window,out var curtain,out var e);
                Require(window.state.open&&!curtain.state.open&&g.Clear(g.X,g.Z,e.x,e.z,movement:true)&&!g.VisualClear(g.X,g.Z,e.x,e.z)&&!g.VisibleAt(e.x,e.z),"real open window with closed curtain blocks vision not movement");
                g.Think(.05f,false);Require(e.intent==Intent.Idle,"actual visible acquisition refused");g.Noise(g.X,g.Z,4,"step");Require(e.intent==Intent.Investigate&&e.tx==g.X&&e.tz==g.Z,"normal hearing still works");
                g=CurtainSightChecks.WindowScene(out window,out curtain,out e);Enter(g);zoom=4.8f;yield return Capture("CurtainClosedConcealment",.12f);
                g.Act(curtain,"Open");Require(curtain.state.open&&g.VisualClear(g.X,g.Z,e.x,e.z),"actual open curtain restores vision");g.Think(.05f,false);Require(e.intent==Intent.Hunt,"actual open drape permits pursuit");Present();yield return Capture("CurtainOpenedExposure",.12f);
                g.Act(curtain,"Close");Require(!curtain.state.open&&g.Clear(g.X,g.Z,e.x,e.z)&&!g.VisualClear(g.X,g.Z,e.x,e.z),"normal close restores visual screen, physical aperture unchanged");
                string path=Path.Combine(output,"curtain-smoke-save.json");try{Require(SaveSlots.Write(path,g),"synthetic closed curtain save");var copy=SaveSlots.Read(path);Require(copy!=null&&!copy.ByKey(curtain.house.id).Find(Fixture.Curtain).state.open,"actual curtain state survives save");}finally{if(File.Exists(path))File.Delete(path);}
                g=CurtainSightChecks.WindowScene(out window,out curtain,out e,true);Enter(g);g.enemies.Clear();Present();yield return null;
                float exteriorX=e.x,exteriorZ=e.z;int cloth=g.bag.Count(Item.Cloth);float start=g.MealNow;
                Require(g.CurtainScreened(g.X,g.Z,exteriorX,exteriorZ)&&Expedition.SalvageableCurtain(curtain),"actual closed ordinary recoverable curtain screens genuine open window");
                yield return Capture("CurtainSalvageBefore",.12f);
                g.Act(curtain,Expedition.SalvageCurtainAction);Present();yield return null;
                var curtainProp=chunks[curtain.house.id].props.Find(p=>p.o==curtain);
                Require(curtain.state.removed&&curtain.state.spent&&g.bag.Count(Item.Cloth)==cloth+1&&g.MealNow-start>=3.99f&&window.state.open&&
                    g.VisualClear(g.X,g.Z,exteriorX,exteriorZ)&&(curtainProp==null||!curtainProp.model.gameObject.activeSelf),"actual one-time cloth and paid removal reflected by actual render and gaze");
                bool priorVi=prefs.vi;prefs.vi=true;yield return Capture("CurtainSalvageExposedVI",.12f);prefs.vi=priorVi;
                Require(g.SalvageCurtain(curtain)=="No salvageable curtain"&&g.bag.Count(Item.Cloth)==cloth+1,"actual no respawn or duplicate salvage");
                try{Require(SaveSlots.Write(path,g),"synthetic removed curtain save");var copy=SaveSlots.Read(path);var saved=copy.ByKey(curtain.house.id).items.Find(f=>f.id==curtain.id);Require(saved.state.removed&&saved.state.spent&&!Expedition.SalvageableCurtain(saved),"actual native save retains removed curtain and never creates cloth again");}finally{if(File.Exists(path))File.Delete(path);}
                Debug.Log("Curtain sight smoke PASS: physical open window, reciprocal visual cover, hearing, real open/close/pursuit, finite ordinary salvage and save");inRun=false;RequestOrderlyExit();yield break;
            }
            if(pointLedgerSmoke)
            {
                void Require(bool ok,string why){if(ok)return;Debug.LogError("Point ledger smoke failed: "+why);inRun=false;RequestOrderlyExit(1);throw new System.InvalidOperationException(why);}
                var g=new Expedition{scares=false,silence=999,Open=true,X=14,Z=0,CameraX=14,CameraZ=0};g.enemies.Clear();g.Refresh(true);g.Travel(0);Enter(g);
                yield return KeyUntil(Key.E,()=>g.Kit);Require(g.Kit&&g.SkillPointsAvailable==4,"actual clinic and exploration award four points");
                Require(g.TrainTalent(TalentPath.Endurance)&&g.SkillPointsAvailable==1,"actual three point spend");
                int earned=g.SkillPointsEarned,spent=g.SkillPointsSpent;var claims=g.EarnedSkillLedger();var ranks=g.SpentSkillLedger();
                Require(System.Linq.Enumerable.Sum(claims,q=>q.Points)==earned&&System.Linq.Enumerable.Sum(ranks,q=>q.Points)==spent&&ranks.Count==Expedition.TalentPathCount,"exact authoritative earned and spent totals");
                yield return KeyUntil(Key.H,()=>mode==ScreenMode.Record);Require(mode==ScreenMode.Record,"actual Record short cut");skillsOpen=true;yield return null;pointLedgerOpen=true;ledgerSpentOpen=false;skillLedgerPage=0;
                yield return Capture("PointLedgerEarned",.15f);bool old=prefs.vi;prefs.vi=true;yield return Capture("PointLedgerEarnedVI",.15f);
                ledgerSpentOpen=true;yield return Capture("PointLedgerSpentVI",.15f);prefs.vi=old;Require(g.SkillPointsEarned==earned&&g.SkillPointsSpent==spent&&g.SkillPointsAvailable==1,"ledger reading never changes earned balance");
                Debug.Log("Point ledger smoke PASS: real earned discovery/mission points, all actual spent rank paths, native bilingual ledger and unchanged balance");inRun=false;RequestOrderlyExit();yield break;
            }
            if(flightReliefSmoke)
            {
                void Require(bool ok,string why){if(ok)return;Debug.LogError("Flight relief smoke failed: "+why);inRun=false;RequestOrderlyExit(1);throw new System.InvalidOperationException(why);}
                var g=new Expedition{scares=false,silence=999,minutes=720};g.enemies.Clear();for(int i=0;i<9;i++)if(!g.explored.Contains(i))g.explored.Add(i);g.camp.claimed=true;g.camp.nextRaid=99;
                var term=g.ByKey(Parcel.AirportTerminal);var cabin=g.ByKey(Parcel.AirportCabin);
                var radio=term.items.Find(o=>o.label==Parcel.AirportDispatch);var manifest=cabin.items.Find(o=>o.label==Parcel.CabinManifest);var pouch=cabin.items.Find(o=>o.label=="Cabin first-aid pouch");var bulkhead=cabin.items.Find(o=>o.label==Parcel.CockpitDoor);var notes=cabin.items.Find(o=>o.label==Parcel.PilotLog);var kit=cabin.items.Find(o=>o.label=="Cockpit emergency kit");
                void At(float x,float z){g.level=0;g.climb=0;g.X=g.CameraX=x;g.Z=g.CameraZ=z;g.Refresh(true);g.Travel(0);g.enemies.Clear();Present();}
                void Use(Fitting o,string action){Require(o!=null,"actual airport fixture");At(o.X,o.Z-.65f);g.Act(o,action);}
                void Target(Fitting o){Require(g.Destination(out float x,out float z)&&x==o.X&&z==o.Z,"actual airport target "+o.label);}
                void Search(Fitting o){Use(o,"Open");Use(o,"Search");g.Travel(4);Require(o.state.open&&o.state.searched,"actual finite search");}
                Require(!g.TrackFlightRelief()&&!ObjectiveInbox.Build(g).Exists(q=>q.Kind==ObjectiveInboxKind.Flight),"no hidden flight quest");
                Use(radio,Parcel.AirportBroadcast);Require(!g.airportBroadcast&&!g.FlightReliefActive,"actual unpowered refusal");
                Use(bulkhead,"Release");Require(bulkhead.Solid,"original physical lock");
                Use(term.Find(Fixture.Panel),"Switch on");int marks=g.marks.Count;Use(radio,Parcel.AirportBroadcast);Require(g.FlightReliefActive&&g.FlightReliefStep==1&&g.marks.Count==marks+1,"real powered call and original marker");
                Enter(g);yield return KeyUntil(Key.J,()=>mode==ScreenMode.Journal);Require(mode==ScreenMode.Journal,"native Journal key");
                objectiveInboxOpen=true;var row=ObjectiveInbox.Build(g).Find(q=>q.Kind==ObjectiveInboxKind.Flight);int beforeTrack=g.tracking;OpenObjectiveInboxEntry(row);
                Require(chronicleChoice==10&&g.tracking==beforeTrack,"inbox opens real flight details without auto-tracking");
                yield return Capture("FlightReliefInbox",.15f);Require(g.TrackFlightRelief(),"explicit actual track");Show(ScreenMode.Play);
                var cargo=g.ByKey(Parcel.AirportCargo);
                g.noticeTime=g.eventTime=0;
                Require(County.StreetDistance(cargo.x,cargo.z)>cargo.w+4,"freight building leaves road clear");
                At(cargo.x,cargo.z-cargo.d-3);zoom=7;yield return Capture("AirportCargoExterior",.28f);
                At(cargo.x,cargo.z-3);zoom=4.2f;yield return Capture("AirportCargoInterior",.25f);
                Require(g.inside==cargo && chunks[cargo.id].tiles.gameObject.activeSelf,"cargo terminal floor");
                var bag=cargo.Find(Fixture.Case);Search(bag);
                Require(bag.state.stock==2,"cargo luggage has finite stock");
                At(184,81);zoom=7;yield return Capture("AirportRunway",.25f);
                Target(manifest);Use(manifest,"Inspect");Require(g.FlightReliefStep==2,"real cabin manifest");Target(pouch);Search(pouch);int bandages=g.bag.Count(Item.Bandage);Use(pouch,"Take");Require(pouch.state.stock==1&&g.bag.Count(Item.Bandage)==bandages+1&&g.FlightReliefStep==3,"true finite cabin bandage");
                Target(bulkhead);Use(bulkhead,"Release");Require(!bulkhead.Solid&&g.FlightReliefStep==4,"actual cockpit release");Target(notes);Use(notes,"Inspect");Require(g.FlightReliefStep==5,"real recorder");
                Target(kit);Search(kit);Use(kit,"Take");Require(g.FlightReliefReady&&kit.state.stock==1,"actual finite cockpit medical kit");yield return Capture("FlightReliefCockpit",.12f);
                Require(ObjectiveInbox.Build(g).Exists(q=>q.Kind==ObjectiveInboxKind.Flight&&q.Status=="RETURN")&&g.FileFlightRelief(true)=="Return to a safe claimed settlement depot","actual return instruction and remote refusal");
                string path=Path.Combine(output,"flight-relief-smoke.json");try{Require(SaveSlots.Write(path,g),"synthetic return-ready save");var copy=SaveSlots.Read(path);Require(copy!=null&&copy.FlightReliefReady&&copy.FlightRecoveredBandages==1&&copy.FlightRecoveredKits==1,"actual source depletion persists");}finally{if(File.Exists(path))File.Delete(path);}
                At(0,0);g.selectedCamp=0;int locker=g.locker.Count(Item.Bandage),pack=g.bag.Count(Item.Bandage),skill=g.MissionSkillPoints;
                Require(g.FileFlightRelief(true)=="Flight report filed • Bandage donated"&&g.bag.Count(Item.Bandage)==pack-1&&g.locker.Count(Item.Bandage)==locker+1&&g.MissionSkillPoints==skill&&!g.FlightReliefActive&&g.FileFlightRelief(true)=="Flight report already filed","real donation choice, no duplicate reward");Require(!ObjectiveInbox.Build(g).Exists(q=>q.Kind==ObjectiveInboxKind.Flight),"closed flight removed from index");
                Show(ScreenMode.Journal);chroniclePage=true;chronicleChoice=10;bool old=prefs.vi;prefs.vi=true;yield return Capture("FlightReliefDonatedVietnamese",.15f);prefs.vi=old;
                Debug.Log("Flight relief smoke PASS: actual powered broadcast, original cockpit, finite cabin/cockpit evidence, explicit tracking, real depot donation, once-only closure");inRun=false;RequestOrderlyExit();yield break;
            }
            if(radioLureSmoke)
            {
                void Require(bool ok,string why){if(ok)return;Debug.LogError("Radio lure smoke failed: "+why);inRun=false;RequestOrderlyExit(1);throw new System.InvalidOperationException(why);}
                var g=RadioLureChecks.MercyReceiver(out var radio);int battery=g.bag.Count(Item.Cell);int pulses=0;float px=0,pz=0;
                g.Sound=(name,x,z)=>{if(name=="interference"){pulses++;px=x;pz=z;}};
                var walker=new Infected(9941,radio.X+2.3f,radio.Z+.25f){level=g.level};g.enemies.Add(walker);int hp=walker.hp;
                g.Act(radio,"Start battery lure");Require(g.RadioLureActive(radio)&&g.bag.Count(Item.Cell)==battery-1&&pulses==0,"actual single battery finite delayed lure");
                for(int i=0;i<15;i++)g.TickClock(.05);
                Require(pulses==1&&px==radio.X&&pz==radio.Z&&walker.intent==Intent.Investigate&&walker.tx==radio.X&&walker.tz==radio.Z&&walker.hp==hp,"actual radio cue redirects hearing without damage");
                g=RadioLureChecks.MercyReceiver(out radio);battery=g.bag.Count(Item.Cell);Enter(g);zoom=4.8f;g.Act(radio,"Start battery lure");Present();
                yield return Capture("MercyBatteryLure",.12f);Require(g.RadioLureActive(radio)&&g.bag.Count(Item.Cell)==battery-1,"actual active upper radio");Require(chunks.TryGetValue(radio.house.below.id,out var c),"actual upper radio streamed");
                var prop=c.props.Find(q=>q.o==radio);Require(prop?.bulb!=null&&prop.bulb.enabled,"actual receiver light indicates active lure");bool old=prefs.vi;prefs.vi=true;yield return Capture("MercyBatteryLureVI",.15f);prefs.vi=old;
                g.Act(radio,"Stop battery lure");Present();yield return null;Require(!g.RadioLureActive(radio)&&g.bag.Count(Item.Cell)==battery-1&&!prop.bulb.enabled,"stopped radio no refund and light off");
                Debug.Log("Radio lure smoke PASS: one real cell, delayed actual radio sound and fair AI priority, existing ward renderer and finite stop");inRun=false;RequestOrderlyExit();yield break;
            }
            if(ridgeWaterServiceSmoke)
            {
                void Require(bool ok,string why){if(ok)return;Debug.LogError("Ridge water service smoke failed: "+why);inRun=false;RequestOrderlyExit(1);throw new System.InvalidOperationException(why);}
                var g=RidgeWaterServiceChecks.ActualSupply(out var from,out var to);
                int raw=g.WaterGridSource.raw,water=g.bag.Count(Item.Water);Enter(g);zoom=4.8f;Present();yield return null;
                Require(choices.Contains(from)&&System.Linq.Enumerable.Contains(from.Actions(g),RidgeWaterService.PumpDraw),"actual local pump fixture offers finite raw withdrawal");
                g.Act(from,RidgeWaterService.PumpDraw);int carried=g.camp.jug;
                Require(carried>0&&g.WaterGridSource.raw==raw-carried&&g.bag.Count(Item.Water)==water,"actual outage withdrawal debits real municipal tank only");
                yield return Capture("RidgeMunicipalRawWithdrawal",.14f);
                BathWaterChecks.Stand(g,to);g.enemies.Clear();Present();yield return null;
                Require(choices.Contains(to)&&System.Linq.Enumerable.Contains(to.Actions(g),RidgeWaterService.Store),"actual Ridge fixture offers local deposit");
                g.Act(to,RidgeWaterService.Store);Require(g.ridgeRawReserve==carried&&g.camp.jug==0,"real tower deposit");
                bool old=prefs.vi;prefs.vi=true;g.Act(to,RidgeWaterService.Inspect);Present();
                yield return Capture("RidgeRawReserveVI",.14f);prefs.vi=old;
                string file=Path.Combine(output,"ridge-raw-service-disposable.json");
                try
                {
                    Require(SaveSlots.Write(file,g),"actual local disposable save");
                    var copy=SaveSlots.Read(file);Require(copy!=null&&copy.ridgeRawReserve==carried&&copy.camp.jug==0,"actual finite reserve persisted");
                    var tap=copy.ByKey(RidgeWaterService.TowerId).Find(Fixture.Sink);BathWaterChecks.Stand(copy,tap);copy.enemies.Clear();
                    Enter(copy);Present();copy.Act(tap,RidgeWaterService.Draw);
                    Require(copy.ridgeRawReserve==0&&copy.camp.jug==carried&&copy.bag.Count(Item.Water)==water,"actual native reload withdraws exact raw cache without new potable supply");
                    yield return Capture("RidgeRawReserveReloaded",.14f);
                }
                finally{if(File.Exists(file))File.Delete(file);}
                Debug.Log("Ridge water service smoke PASS: actual finite municipal tank, local raw carrier, staging cache, bilingual status and persisted withdrawal");inRun=false;RequestOrderlyExit();yield break;
            }
            if(regionalFacilityArchitectureSmoke)
            {
                void Require(bool ok,string why){if(ok)return;Debug.LogError("Regional facility architecture smoke failed: "+why);inRun=false;RequestOrderlyExit(1);throw new System.InvalidOperationException(why);}
                var g=new Expedition{minutes=735,day=1,scares=false,silence=999};g.enemies.Clear();
                for(int n=0;n<9;n++)if(!g.explored.Contains(n))g.explored.Add(n);
                bool oldEco=economy;economy=false;Enter(g);zoom=6.4f;
                void Stand(Parcel h,float x,float z)
                {
                    g.level=h.Level;g.climb=0;g.X=g.CameraX=x;g.Z=g.CameraZ=z;g.Plant();
                    g.Refresh(true);g.Travel(0);g.revision++;Present();
                }
                foreach(var entry in new[]{(91,"RidgeWaterTower"),(96,"MarketWarehouse"),(97,"EastSchoolAnnex"),(104,"AshPlayground"),(105,"SouthTerraceShops")})
                {
                    var h=g.ByKey(entry.Item1);var name=entry.Item2;
                    Require(h!=null&&RegionalFacilityArchitecture.Supports(h),"actual supported parcel "+name);
                    var door=h.Find(Fixture.Door);
                    Require(door!=null&&!door.state.open,"actual original closed entry "+name);
                    var originalWalls=h.walls.ToArray();
                    var originalFixtures=h.items.ConvertAll(f=>(f.id,f.kind,f.X,f.Z,f.state.stock,f.loot));
                    var originalPassages=h.items.FindAll(f=>f.Passage);
                    var specs=RegionalFacilityArchitecture.Parts(h);
                    Stand(h,h.x,h.z-h.d-3.7f);yield return null;yield return null;
                    Require(chunks.TryGetValue(h.id,out var c)&&c.parcel==h&&c.detailed&&c.regionalArchitecture&&
                        c.regionalArchitecture.gameObject.activeSelf&&c.facade.Contains(c.regionalArchitecture),"actual streamed exterior not hidden by cutaway "+name);
                    Require(c.roof.name.StartsWith(RegionalFacilityArchitecture.FlatRoof(h)?"MedicalRoof.":"Roof."),"correct real roof silhouette "+name);
                    Require(c.regionalArchitecture.childCount==specs.FindAll(p=>!p.Indoor&&!p.GroundPaint).Count+1&&
                        c.regionalArchitecture.Find("Purpose-specific sign plate")&&c.regionalArchitecture.Find("Historic facility stencil")&&
                        c.regionalArchitecture.Find("Historic facility stencil").GetComponent<TextMesh>().text==RegionalFacilityArchitecture.Sign(h),
                        "actual full exterior parts and mounted identification "+name);
                    // Match every rendered name and count in its intended root. Extra fabricated colliders/pickups are disallowed.
                    foreach(var group in System.Linq.Enumerable.GroupBy(specs,p=>(p.Indoor,p.GroundPaint,p.Name)))
                    {
                        var k=group.Key;var root=k.Indoor?c.regionalIndoor:k.GroundPaint?c.regionalGround:c.regionalArchitecture;
                        Require(root!=null,"actual render mount group "+k.Name);
                        int count=0;foreach(Transform child in root)if(child.name==k.Name)
                        {
                            count++;Require(child.GetComponent<MeshRenderer>()&&child.GetComponent<MeshRenderer>().sharedMaterial&&
                                child.GetComponent<MeshFilter>()&&child.GetComponent<MeshFilter>().sharedMesh&&child.GetComponentsInChildren<Collider>(true).Length==0,"actual fitted collider-free art "+k.Name);
                        }
                        Require(count==System.Linq.Enumerable.Count(group),"actual native part count "+k.Name);
                    }
                    foreach(var root in new[]{c.regionalArchitecture,c.regionalIndoor,c.regionalGround})
                        if(root)Require(root.GetComponentsInChildren<Collider>(true).Length==0&&Mathf.Abs(root.position.x-h.x)<.001f&&Mathf.Abs(root.position.z-h.z)<.001f,"actual parcel-local mount, no physics blocker "+name);
                    Require(c.props.Count==h.items.FindAll(f=>f.kind!=Fixture.Stairs).Count&&c.props.Exists(p=>p.o==door)&&
                        c.props.FindAll(p=>p.o.Passage).Count==originalPassages.Count,"original actual props and passages, no fabricated interactive geometry "+name);
                    if(h.id==RegionalFacilityArchitecture.RidgeWaterTower)
                    {
                        var tank=c.regionalArchitecture.Find("Raised municipal storage tank");
                        Require(tank&&c.regionalCylinder&&tank.GetComponent<MeshFilter>().sharedMesh==c.regionalCylinder&&c.regionalCylinder.vertexCount==102&&
                            tank.GetComponent<MeshRenderer>().bounds.min.y>h.Elevation+5,"actual shared cylinder and raised tower above existing roof");
                    }
                    yield return Capture(name+"Exterior",.16f);
                    Stand(h,door.X,door.Z-1f);Require(g.local.Exists(f=>f.id==door.id),"actual entrance in interaction range "+name);
                    g.Act(door,"Open");Require(door.state.open&&g.Clear(g.X,g.Z,door.X,door.Z),"original door opens, passage is unobstructed "+name);
                    Stand(h,h.x,h.z-h.d+1.25f);yield return null;yield return null;
                    Require(chunks.TryGetValue(h.id,out c)&&h.Contains(g.X,g.Z)&&!c.regionalArchitecture.gameObject.activeSelf&&!c.roof.gameObject.activeSelf&&
                        c.residenceInterior&&c.residenceInterior.gameObject.activeSelf&&c.residenceFloorMeshes.Count>=2,"actual interior floor cutaway and roof concealment "+name);
                    var floorNames=new System.Collections.Generic.HashSet<string>();
                    foreach(var m in c.residenceInterior.GetComponentsInChildren<MeshRenderer>(true))floorNames.Add(m.sharedMaterial.name);
                    Require(floorNames.Count>=2&&c.residenceInterior.GetComponentsInChildren<Collider>(true).Length==0,"actual differentiated finishes without new collision "+name);
                    if(c.regionalIndoor)
                    {
                        var board=c.regionalIndoor.Find(h.id==RegionalFacilityArchitecture.EastSchoolAnnex?"Classroom worn chalk board":"Faded paper price board");
                        Require(board&&board.position.y>h.Elevation+.8f&&Mathf.Abs(board.position.z-h.Divider)<.3f&&c.indoor.Contains(board),"actual wall-mounted room board "+name);
                        Stand(h,board.position.x,board.position.z-1.15f);yield return null;
                        Require(board.gameObject.activeSelf,"actual appropriate room reveal of wall board "+name);
                    }
                    yield return Capture(name+"Interior",.16f);
                    if(h.id==RegionalFacilityArchitecture.MarketWarehouse)
                    {
                        var fitted=c.props.FindAll(p=>RegionalFacilityArchitecture.WarehouseModel(p.o)!=null);
                        Require(fitted.Count==3&&fitted.TrueForAll(p=>p.model.name==RegionalFacilityArchitecture.WarehouseModel(p.o)+".0"&&p.model.GetComponentsInChildren<Collider>(true).Length==0),"three fitted original warehouse FBX on real fixture identities: "+string.Join(", ",fitted.ConvertAll(p=>p.o.id+":"+p.model.name+"/"+p.model.GetComponentsInChildren<Collider>(true).Length)));
                        var rack=fitted.Find(p=>RegionalFacilityArchitecture.WarehouseRack(p.o));int stock=rack.o.state.stock;
                        Require(stock==3&&rack.o.loot==Item.Journal&&rack.o.Title=="Receiving stock rack","finite original receiving ledger stock");
                        Stand(h,rack.o.X,rack.o.Z-1.05f);g.Act(rack.o,"Open");Require(rack.o.state.open,"real receiving shelf opens");
                        g.Act(rack.o,"Search");Require(g.searching==rack.o,"actual timed receiving shelf search starts");
                        yield return WaitObserved(()=>g.searching==null,20,"warehouse receiving stock search");
                        Present();yield return null;Require(rack.o.state.searched&&rack.o.state.stock==stock&&rack.content&&rack.content.gameObject.activeSelf,"actual visible stock sits on warehouse shelf after search");
                        yield return Capture("MarketWarehouseActualReceivingShelf",.12f);
                        int before=g.bag.Count(rack.o.loot);g.Act(rack.o,"Take");Require(rack.o.state.stock==stock-1&&g.bag.Count(rack.o.loot)==before+1,"actual finite receiving stock transferred exactly once");
                        g.Act(rack.o,"Close");
                        // The intentional Take above changes exactly one original stock entry.
                        // Keep the full parcel comparison strict for every other fixture and property.
                        int rackIndex=h.items.IndexOf(rack.o);
                        Require(rackIndex>=0&&originalFixtures[rackIndex].id==rack.o.id&&originalFixtures[rackIndex].stock==stock,
                            "receiving shelf is the original snapshotted fixture");
                        var prior=originalFixtures[rackIndex];
                        originalFixtures[rackIndex]=(prior.id,prior.kind,prior.X,prior.Z,prior.stock-1,prior.loot);
                    }
                    Stand(h,door.X,door.Z-1f);g.Act(door,"Close");Require(!door.state.open&&door.Solid,"original door closes and still blocks passage "+name);
                    if(h.id==RegionalFacilityArchitecture.AshPlayground)
                    {
                        Stand(h,h.x-3,h.z+h.d+2);yield return null;
                        Require(chunks.TryGetValue(h.id,out c)&&c.regionalGround&&c.regionalGround.childCount==29&&
                            c.regionalGround.gameObject.activeInHierarchy&&c.regionalGround.GetComponentsInChildren<Collider>(true).Length==0,
                            "actual rear chalk court stays ground-only");
                        yield return Capture(name+"RearCourt",.16f);
                    }
                    Require(System.Linq.Enumerable.SequenceEqual(originalWalls,h.walls)&&
                        System.Linq.Enumerable.SequenceEqual(originalFixtures,h.items.ConvertAll(f=>(f.id,f.kind,f.X,f.Z,f.state.stock,f.loot))),
                        "exact original walls, fittings, locations and finite stock unchanged "+name);
                }
                economy=oldEco;
                Debug.Log("Regional facility architecture smoke PASS: five actual native streamed structures, original walls, doors, stock, rooms, no fabricated collider; exterior/interior and rear court captures");inRun=false;RequestOrderlyExit();yield break;
            }
            if(streetWeatherSmoke)
            {
                void Require(bool ok,string why){if(ok)return;Debug.LogError("Street weather smoke failed: "+why);inRun=false;RequestOrderlyExit(1);throw new System.InvalidOperationException(why);}
                var g=new Expedition{scares=false,silence=999,day=1,minutes=450,X=8,Z=6,CameraX=8,CameraZ=6};g.enemies.Clear();g.Refresh(true);Enter(g);zoom=6.4f;
                bool oldEco=economy,oldQuiet=prefs.quietCamera;economy=false;prefs.quietCamera=false;Present();
                var mats=System.Linq.Enumerable.SelectMany(terrainRoot.GetComponentsInChildren<Renderer>(true),r=>r.sharedMaterials);
                var asphalt=System.Linq.Enumerable.First(mats,m=>m&&m.name=="worn_asphalt");var pavement=System.Linq.Enumerable.First(mats,m=>m&&m.name=="concrete_pavement_02");var stripe=System.Linq.Enumerable.First(mats,m=>m&&m.name=="Stripe");
                var color=stripe.GetColor("_BaseColor");var asphaltMap=asphalt.mainTexture;
                var roadSlots=System.Linq.Enumerable.ToArray(System.Linq.Enumerable.Distinct(
                    System.Linq.Enumerable.SelectMany(streets,t=>System.Linq.Enumerable.SelectMany(t.GetComponentsInChildren<Renderer>(true),r=>r.sharedMaterials))));
                var roadAsphalt=System.Linq.Enumerable.ToArray(System.Linq.Enumerable.Where(roadSlots,m=>m&&m.name=="worn_asphalt"));
                var roadPavement=System.Linq.Enumerable.ToArray(System.Linq.Enumerable.Where(roadSlots,m=>m&&m.name=="concrete_pavement_02"));
                Require(roadAsphalt.Length>=7&&roadAsphalt.Length<=RegionalRoadAppearance.VariantCount+1&&roadPavement.Length==roadAsphalt.Length&&
                    System.Linq.Enumerable.All(roadAsphalt,m=>m.mainTexture==asphaltMap&&m.GetTexture("_BumpMap")==asphalt.GetTexture("_BumpMap")&&Mathf.Abs(m.GetFloat("_Smoothness")-.55f)<.001f)&&
                    System.Linq.Enumerable.All(roadPavement,m=>m.mainTexture==pavement.mainTexture&&m.GetTexture("_BumpMap")==pavement.GetTexture("_BumpMap")&&Mathf.Abs(m.GetFloat("_Smoothness")-.38f)<.001f),
                    "actual bounded regional road slots preserve shared textures, normals and wet behavior");
                Require(g.Raining&&Mathf.Abs(asphalt.GetFloat("_Smoothness")-.55f)<.001f&&Mathf.Abs(pavement.GetFloat("_Smoothness")-.38f)<.001f,"actual wet shared asphalt and pavement finishes");
                yield return Capture("WetGreywoodStreet",.15f);
                prefs.quietCamera=true;Present();Require(Mathf.Abs(asphalt.GetFloat("_Smoothness")-.43f)<.001f,"subdued wet gloss");prefs.quietCamera=false;
                g.minutes=600;Present();Require(!g.Raining&&StreetWeatherAppearance.Condition(g)==StreetSurfaceCondition.Damp&&Mathf.Abs(asphalt.GetFloat("_Smoothness")-.37f)<.001f,"actual residual damp");
                yield return Capture("DampGreywoodStreet",.15f);
                g.minutes=650;Present();Require(StreetWeatherAppearance.Condition(g)==StreetSurfaceCondition.Dry&&Mathf.Abs(asphalt.GetFloat("_Smoothness")-.28f)<.001f&&stripe.GetColor("_BaseColor")==color&&asphalt.mainTexture==asphaltMap&&System.Linq.Enumerable.All(roadAsphalt,m=>Mathf.Abs(m.GetFloat("_Smoothness")-.28f)<.001f)&&System.Linq.Enumerable.All(roadPavement,m=>Mathf.Abs(m.GetFloat("_Smoothness")-.19f)<.001f),"dry restored across regional palette, marking and texture unchanged");
                yield return Capture("DryGreywoodStreet",.15f);
                void VisitRoad(float x,float z){g.X=g.CameraX=x;g.Z=g.CameraZ=z;g.Refresh(true);g.Travel(0);Present();}
                VisitRoad(-210,-153);
                Require(regionalShoulderRenderer&&regionalShoulderRenderer.gameObject.activeSelf&&regionalShoulderPlan.Count>=3&&
                    regionalShoulderMesh.vertexCount==regionalShoulderPlan.Count*RegionalRoadShoulder.VerticesPerPatch&&
                    regionalShoulderRenderer.sharedMaterials.Length==2&&regionalShoulderRenderer.sharedMaterials[0].mainTexture==
                    Resources.Load<Texture2D>("Art/Maps/woodland_packed_trail")&&regionalShoulderRenderer.sharedMaterials[1].mainTexture==Resources.Load<Texture2D>("Art/Maps/rail_ballast"),
                    "actual streamed rural shoulder drifts reuse source earth and gravel textures");
                var crossing=junctions.Find(q=>Mathf.Abs(q.position.x+210)<.01f&&Mathf.Abs(q.position.z+150)<.01f);
                Require(junctions.Count==90&&crossing&&crossing.gameObject.activeSelf&&crossing.GetComponent<MeshFilter>().sharedMesh==junctionAsphalt&&
                    crossing.GetComponent<MeshRenderer>().sharedMaterial.name=="worn_asphalt"&&crossing.GetComponentsInChildren<Collider>(true).Length==0&&junctionClipped.Count>0&&junctionClipped.Count<=20,
                    "actual rural intersection uses shared original asphalt and clipped source shoulders");
                yield return Capture("RegionalRuralRoadShoulders",.15f);
                VisitRoad(-171,150);Require(regionalShoulderRenderer.gameObject.activeSelf&&regionalShoulderPlan.Count>=2,"freight shoulder context");
                yield return Capture("RegionalFreightRoadShoulders",.15f);
                VisitRoad(8,6);Require(regionalShoulderPlan.Count==0&&!regionalShoulderRenderer.gameObject.activeSelf,"clean urban road has no broad rural drifts");
                economy=oldEco;prefs.quietCamera=oldQuiet;
                Debug.Log("Street weather smoke PASS: real shared regional asphalt/pavement rain, damp and dry, unchanged markings and bounded rural/freight shoulder drifts");inRun=false;RequestOrderlyExit();yield break;
            }
            if(objectiveFilterSmoke)
            {
                void Require(bool ok,string why){if(ok)return;Debug.LogError("Objective filter smoke failed: "+why);inRun=false;RequestOrderlyExit(1);throw new System.InvalidOperationException(why);}
                var g=new Expedition{scares=true};Require(g.ChooseOrigin(SurvivorOrigin.ClinicAide),"actual chosen story");g.Kit=g.Done=true;Require(g.StartFieldLead(Expedition.RangerLead),"actual accepted field report");g.X=g.CameraX=-90;g.Z=g.CameraZ=49;g.minutes=450;g.explored.Add(6);g.Refresh(true);g.Travel(0);Require(g.RainMissionActive,"actual rain-triggered relief call");g.enemies.Clear();Enter(g);
                yield return KeyUntil(Key.J,()=>mode==ScreenMode.Journal);yield return null;objectiveInboxOpen=true;
                var all=ObjectiveInbox.Build(g);int track=g.tracking,pin=g.pin,guide=g.guideTracking,known=g.visited.Count;
                foreach(var filter in new[]{ObjectiveInboxFilter.All,ObjectiveInboxFilter.Story,ObjectiveInboxFilter.Calls,ObjectiveInboxFilter.Reports})
                {
                    objectiveInboxFilter=filter;objectiveInboxPage=0;Require(ObjectiveInbox.Filter(all,filter).Count==ObjectiveInbox.FilterCount(all,filter),"actual filtered objective count");
                    yield return Capture("Objectives"+filter,.12f);
                }
                Require(ObjectiveInbox.Filter(all,ObjectiveInboxFilter.Calls).Exists(r=>r.Kind==ObjectiveInboxKind.Storm)&&ObjectiveInbox.Filter(all,ObjectiveInboxFilter.Story).Exists(r=>r.Kind==ObjectiveInboxKind.Personal)&&ObjectiveInbox.Filter(all,ObjectiveInboxFilter.Reports).Exists(r=>r.Kind==ObjectiveInboxKind.FieldLead),"actual known categories only");
                bool old=prefs.vi;prefs.vi=true;objectiveInboxFilter=ObjectiveInboxFilter.Calls;yield return Capture("ReliefCallsVI",.12f);prefs.vi=old;
                Require(g.tracking==track&&g.pin==pin&&g.guideTracking==guide&&g.visited.Count==known,"actual read-only view without mission changes");
                Debug.Log("Objective filter smoke PASS: actual story, rain relief and accepted field lead, four visible categories, bilingual counts and no tracking mutation");inRun=false;RequestOrderlyExit();yield break;
            }
            if(objectiveInboxSmoke)
            {
                void Require(bool ok,string why){if(ok)return;Debug.LogError("Objective inbox smoke failed: "+why);inRun=false;RequestOrderlyExit(1);throw new System.InvalidOperationException(why);}
                var g=new Expedition{scares=false,silence=999,minutes=740};Require(g.ChooseOrigin(SurvivorOrigin.ClinicAide),"actual survivor selection");g.enemies.Clear();g.Kit=true;g.Done=true;g.camp.claimed=true;g.camp.nextRaid=99;
                Require(g.StartFieldLead(Expedition.RangerLead),"actual accepted field lead");g.tracking=0;
                Enter(g);yield return KeyUntil(Key.J,()=>mode==ScreenMode.Journal);Require(mode==ScreenMode.Journal,"native Journal keyboard");yield return Capture("ObjectiveInboxRadioLog",.12f);
                var rows=ObjectiveInbox.Build(g);Require(rows.Exists(q=>q.Kind==ObjectiveInboxKind.Personal)&&rows.Exists(q=>q.Kind==ObjectiveInboxKind.FieldLead)&&!rows.Exists(q=>q.Kind==ObjectiveInboxKind.Flight||q.Kind==ObjectiveInboxKind.Medical),"known opened actual objectives only");
                objectiveInboxOpen=true;int tracked=g.tracking,pin=g.pin,guide=g.guideTracking;var personal=rows.Find(q=>q.Kind==ObjectiveInboxKind.Personal);OpenObjectiveInboxEntry(personal);
                Require(personalPage&&g.tracking==tracked&&g.pin==pin&&g.guideTracking==guide,"open actual personal notebook without changing target");
                yield return Capture("ObjectiveInboxPersonal",.15f);Require(g.TrackPersonalStory(),"explicit actual track");bool old=prefs.vi;prefs.vi=true;yield return Capture("ObjectiveInboxTrackedVI",.15f);prefs.vi=old;
                Debug.Log("Objective inbox smoke PASS: actual discovered/accepted personal and field objectives, hidden events absent, read-only navigation, explicit tracking, EN/VI");inRun=false;RequestOrderlyExit();yield break;
            }
            if(medicalAppealSmoke)
            {
                void Require(bool ok,string why){if(ok)return;Debug.LogError("Medical appeal smoke failed: "+why);inRun=false;RequestOrderlyExit(1);throw new System.InvalidOperationException(why);}
                var g=new Expedition{scares=false,silence=999,minutes=740,transmitted=true,X=80,Z=80,CameraX=80,CameraZ=80};g.enemies.Clear();for(int i=0;i<9;i++)if(!g.explored.Contains(i))g.explored.Add(i);
                g.camp.claimed=true;g.camp.nextRaid=99;var p=g.camp.people[0];p.joined=p.seen=true;p.homeId=0;p.level=0;p.x=5.5f;p.z=1;p.hunger=p.thirst=5;
                // Controlled injured resident uses exactly the real persistent trauma
                // fields exercised by actual infected-injury tests.
                p.hp=50;p.woundSeverity=75;p.bleedRate=1.2f;g.Refresh(true);g.Advance(5);
                Require(!g.MedicalAppealActive,"sustained injury threshold not yet reached");
                g.Advance(5);g.Progress();Require(g.MedicalAppealActive&&g.MedicalPatient==p,"genuine persistent severe wound calls for help");
                Enter(g);yield return KeyUntil(Key.J,()=>mode==ScreenMode.Journal);Require(mode==ScreenMode.Journal,"actual Journal key");chroniclePage=true;chronicleChoice=9;
                yield return Capture("MedicalAppealCall",.15f);Require(g.TrackMedicalAppeal()&&g.Destination(out float x,out float z)&&x==p.x&&z==p.z,"real wounded resident tracked");
                Show(ScreenMode.Map);yield return Capture("MedicalAppealMap",.13f);Require(g.TreatMedicalAppeal(Item.Kit)=="Approach the injured resident","no remote healing");
                string path=Path.Combine(output,"medical-appeal-smoke.json");try{Require(SaveSlots.Write(path,g),"synthetic open appeal");var copy=SaveSlots.Read(path);Require(copy!=null&&copy.MedicalAppealActive&&copy.MedicalPatient.id==p.id&&copy.tracking==Expedition.MedicalAppealTracking,"actual injured target and status persists");}finally{if(File.Exists(path))File.Delete(path);}
                Show(ScreenMode.Play);g.X=g.CameraX=p.x+.9f;g.Z=g.CameraZ=p.z;g.Refresh(true);g.Travel(0);g.Progress();Present();
                while(g.bag.Take(Item.Kit)){}while(g.locker.Take(Item.Kit)){}
                Require(g.TreatMedicalAppeal(Item.Kit)=="Need Med kit"&&p.bleedRate>0,"no phantom medical supplies");yield return Capture("MedicalAppealPatient",.12f);
                Require(g.bag.Add(Item.Kit),"finite actual kit");float morale=p.morale;int points=g.MissionSkillPoints;
                Require(g.TreatMedicalAppeal(Item.Kit).Contains(p.Name)&&g.bag.Count(Item.Kit)==0&&p.bleedRate==0&&p.woundSeverity==0&&g.medicalAppealStatus==Expedition.MedicalStabilized&&g.medicalAppealCompleted==1&&p.morale>=Mathf.Min(100,morale+3)-.01f&&g.MissionSkillPoints==points,"only actual finite treatment resolves appeal and morale");
                Show(ScreenMode.Journal);chroniclePage=true;chronicleChoice=9;bool old=prefs.vi;prefs.vi=true;yield return Capture("MedicalAppealStabilizedVI",.15f);prefs.vi=old;
                Debug.Log("Medical appeal smoke PASS: actual wound threshold, radio, tracked patient, finite supply and treatment, stable status and save");inRun=false;RequestOrderlyExit();yield break;
            }
            if(mapNoteCategorySmoke)
            {
                void Require(bool ok,string why){if(ok)return;Debug.LogError("Map note categories smoke failed: "+why);inRun=false;RequestOrderlyExit(1);throw new System.InvalidOperationException(why);}
                MapRoadPlanChecks.NoteCategories();var g=new Expedition{scares=false,silence=999};g.enemies.Clear();Enter(g);
                yield return KeyUntil(Key.M,()=>mode==ScreenMode.Map);Require(mode==ScreenMode.Map,"actual map keyboard opening");yield return null;
                int loot=g.AddMapNote(-17,8,"Clinic",MapNoteKind.Supplies),risk=g.AddMapNote(20,13,"Crowd",MapNoteKind.Risk),rest=g.AddMapNote(9,-18,"Shelter",MapNoteKind.Rest);
                Require(loot>=0&&risk>=0&&rest>=0&&g.ToggleMapNote(risk),"actual typed map state and tracking");
                chartScale=9;pan=Vector2.zero;marker=risk;note=g.marks[risk].text;noteKind=g.marks[risk].Category;
                yield return Capture("MapTypedNotesEN",.12f);bool old=prefs.vi;prefs.vi=true;yield return Capture("MapTypedNotesVI",.12f);
                knownPlacesOpen=true;mapIndexPage=0;yield return Capture("MapTypedNoteIndexVI",.12f);prefs.vi=old;
                string path=Path.Combine(output,"map-note-categories-smoke.json");
                try{Require(SaveSlots.Write(path,g),"actual disposable typed note save");var copy=SaveSlots.Read(path);Require(copy!=null&&copy.pin==risk&&copy.marks[loot].Category==MapNoteKind.Supplies&&copy.marks[risk].Category==MapNoteKind.Risk&&copy.marks[rest].Category==MapNoteKind.Rest&&copy.Objective=="Crowd","actual all categories and tracking preserved on load");}
                finally{if(File.Exists(path))File.Delete(path);}
                Require(g.UpdateMapNote(rest,"Rest here",MapNoteKind.Rest)&&g.RemoveMapNote(loot)&&g.marks[g.pin].text=="Crowd","actual edit removal preserves selected note identity");
                Debug.Log("Map note categories smoke PASS: actual map, distinct original symbols, bilingual categories, finite note editing and exact saved tracking");inRun=false;RequestOrderlyExit();yield break;
            }
            if(mapIndexSmoke)
            {
                void Require(bool ok,string why){if(ok)return;Debug.LogError("Map index smoke failed: "+why);inRun=false;RequestOrderlyExit(1);throw new System.InvalidOperationException(why);}
                var g=new Expedition{scares=false,silence=999,minutes=800};g.enemies.Clear();Enter(g);
                var initial=CountyMapIndex.Build(g);Require(!initial.Exists(q=>q.Kind==MapFocusKind.Landmark)&&initial.Exists(q=>q.Kind==MapFocusKind.Home),"no undiscovered named landmarks leaked");
                yield return KeyUntil(Key.M,()=>mode==ScreenMode.Map);Require(mode==ScreenMode.Map,"actual map keyboard shortcut");yield return Capture("MapOriginalNotes",.12f);
                knownPlacesOpen=true;mapIndexPage=0;yield return Capture("MapKnownOnlyInitial",.12f);
                Show(ScreenMode.Play);
                foreach(int id in new[]{Parcel.Mercy,Parcel.Cinema,Parcel.FireStation})
                {
                    var site=g.ByKey(id);g.X=g.CameraX=site.x;g.Z=g.CameraZ=site.z-site.d-1.2f;g.Refresh(true);g.Travel(0);g.Progress();
                }
                var rows=CountyMapIndex.Build(g);Require(rows.Exists(q=>q.Kind==MapFocusKind.Landmark&&q.Title==g.ByKey(Parcel.Mercy).name)&&rows.Exists(q=>q.Kind==MapFocusKind.Landmark&&q.Title==g.ByKey(Parcel.Cinema).name)&&!rows.Exists(q=>q.Kind==MapFocusKind.Landmark&&q.Title==g.ByKey(Parcel.Prison).name),"actual discovery only");
                g.marks.Add(new Mark{x=10,z=2,text="Shelter",labelKind=2});g.pin=g.marks.Count-1;int tracking=g.tracking,pin=g.pin,visits=g.visited.Count;
                Show(ScreenMode.Map);knownPlacesOpen=true;mapIndexPage=0;bool old=prefs.vi;prefs.vi=true;yield return Capture("MapKnownPlacesVI",.15f);
                rows=CountyMapIndex.Build(g);Require(rows[0].Title=="Shelter"&&!rows[0].Localize,"custom tracked name stays raw");
                var chosen=rows.Find(q=>q.Kind==MapFocusKind.Landmark&&q.Title==g.ByKey(Parcel.Cinema).name);CenterMap(chosen.X,chosen.Z);
                Require(g.pin==pin&&g.tracking==tracking&&g.visited.Count==visits&&pan==new Vector2(-chosen.X,chosen.Z)*chartScale,"center selection changes only chart");
                yield return Capture("MapKnownCentered",.12f);Require(CountyMapIndex.PageCount(rows.Count)>=2,"actual multiple discovered places span pages");mapIndexPage=1;yield return Capture("MapKnownSecondPage",.12f);Require(mapIndexPage==1,"second known-place page rendered");prefs.vi=old;
                Debug.Log("Map index smoke PASS: actual discovery only, original notes, raw tracked name, center-only selection and bilingual pages");inRun=false;RequestOrderlyExit();yield break;
            }
            if(stairTrafficSmoke)
            {
                void Require(bool ok,string why){if(ok)return;Debug.LogError("Stair traffic smoke failed: "+why);inRun=false;RequestOrderlyExit(1);throw new System.InvalidOperationException(why);}
                var g=StairTrafficChecks.MercyOpposed();var e=g.enemies[0];var p=g.camp.people[0];float x=p.x,z=p.z;bool yielded=false,firstArrived=false,secondTraversed=false;
                for(int i=0;i<750&&(e.stair.Active||p.stair.Active);i++)
                {
                    float ex=e.x,ez=e.z,px=p.x,pz=p.z;bool ef=e.stair.InFlight,pf=p.stair.InFlight;
                    g.Step(0,0,false,false,false,.05f);Require(!(e.stair.InFlight&&p.stair.InFlight),"opposite actors never occupy same physical flight");
                    if(p.stair.Active&&!p.stair.InFlight&&p.Gap(x,z)>.75f)yielded=true;
                    if(e.level!=0)firstArrived=true;if(p.stair.InFlight)secondTraversed=true;
                    if(ef&&e.stair.InFlight)Require(Expedition.Distance(ex,ez,e.x,e.z)<.06f,"real bounded infected flight");
                    if(!pf&&p.stair.Active&&!p.stair.InFlight)Require(p.Gap(px,pz)<.09f,"real bounded teammate yielding");
                }
                Require(yielded&&firstArrived&&secondTraversed&&p.level==0&&!p.stair.Active,"both actual opposite routes completed with yielding");
                // Render the actual resulting Mercy stair area (the fixture does
                // not reposition either tested actor for the crossing proof).
                var h=g.ByKey(Parcel.Mercy);var stair=h.Find(Fixture.Stairs);g.X=g.CameraX=stair.X-.75f;g.Z=g.CameraZ=stair.Z;g.level=0;g.Refresh(true);g.Travel(0);
                e.stagger=120;p.order=Order.Stay;Enter(g);zoom=5.1f;yield return Capture("MercyStairTrafficClearLower",.15f);
                var upper=h.above.Find(Fixture.Stairs);g.X=g.CameraX=upper.X-.75f;g.Z=g.CameraZ=upper.Z;g.level=h.above.Level;g.Refresh(true);g.Travel(0);Present();yield return Capture("MercyStairTrafficClearUpper",.15f);
                Debug.Log("Stair traffic smoke PASS: actual Mercy opposite infected/follower routes, bounded yielding and completed physical flights");inRun=false;RequestOrderlyExit();yield break;
            }
            if(streamingPerformanceSmoke)
            {
                void Require(bool ok,string why){if(ok)return;Debug.LogError("Streaming performance smoke failed: "+why);inRun=false;RequestOrderlyExit(1);throw new System.InvalidOperationException(why);}
                var g=new Expedition{scares=false,silence=999,minutes=800};var hospital=g.ByKey(Parcel.Mercy);g.X=g.CameraX=hospital.x;g.Z=g.CameraZ=hospital.z-hospital.d-3;g.Refresh(true);g.Travel(0);Enter(g);zoom=8.2f;
                IEnumerator Measure(string label)
                {
                    // Actual rendered frames, not a simulated FPS number. Keep as
                    // observational evidence because laptop load can vary.
                    for(int i=0;i<30;i++)yield return null;
                    var samples=new float[120];long hiddenTransitions=0,hiddenSkips=0;
                    for(int i=0;i<samples.Length;i++)
                    {
                        yield return null;samples[i]=Time.unscaledDeltaTime*1000;
                        hiddenTransitions+=hiddenFixtureTransitions;hiddenSkips+=hiddenFixtureSkips;
                    }
                    bool Off(Transform t)=>!t||!t.gameObject.activeSelf;
                    foreach(var chunk in chunks.Values)foreach(var prop in chunk.props)
                        if(prop.presentationHidden)Require(Off(prop.model)&&Off(prop.moving)&&Off(prop.content)&&Off(prop.board)&&Off(prop.gate)&&
                            Off(prop.alderPaper)&&(!prop.bulb||!prop.bulb.enabled),"actual hidden cached fixture cannot leak a model, content or light");
                    if(label=="HospitalRenderSample"||label=="CrowdedPassiveRenderSample")
                        Require(hiddenSkips>0,"actual hidden fixture repeat work avoided: "+label);
                    Debug.Log($"Hidden fixture presentation {label}: {hiddenTransitions} actual hide transitions, {hiddenSkips} repeat hidden updates avoided");
                    System.Array.Sort(samples);float med=(samples[59]+samples[60])*.5f,p95=samples[113];
                    Require(mode==ScreenMode.Play&&g.health>0&&med>0&&p95>=med&&!float.IsNaN(p95),$"actual live gameplay rendered timing {label}: mode={mode}, health={g.health}, median={med}, p95={p95}");
                    Debug.Log($"Render sample {label}: median {med:F2} ms; p95 {p95:F2} ms; {samples.Length} actual frames; streamed {chunks.Count} chunks, {g.enemies.Count} current actors");
                    yield return Capture(label,.10f);
                }
                yield return Measure("HospitalRenderSample");
                g.X=g.CameraX=Reedwater.X+5;g.Z=g.CameraZ=Reedwater.Z;g.minutes=450;g.health=100;g.Refresh(true);g.Travel(0);g.Plant();Present();zoom=9.0f;
                yield return Measure("RainWoodlandRenderSample");
                // Also observe real curved role webbing updates on the actual
                // characters that use them, not only the base Morgan rig.
                foreach(var id in new[]{SurvivorOrigin.ClinicAide,SurvivorOrigin.Projectionist})
                {
                    g=new Expedition{scares=false,silence=999,minutes=800};Require(g.ChooseOrigin(id),"actual fitted role for render measure");
                    var site=g.ByKey(Parcel.Mercy);g.X=g.CameraX=site.x;g.Z=g.CameraZ=site.z-site.d-3;g.Refresh(true);g.Travel(0);Enter(g);zoom=8.2f;
                    yield return Measure("FittedRoleRenderSample_"+id);
                }
                // Keep the four original comparative samples unchanged and
                // add a real expanded-world sample rather than benchmarking
                // only legacy populations.
                // Use the actual supported Baby preset for this fifth
                // rendering-only stress sample. A player surrounded by the
                // genuine active crowd can die during 150 measured frames,
                // particularly on slow hardware; that is not a render fault.
                // The separate normal-mode ambient population smoke still
                // independently captures this genuine active crowd encounter.
                g=new Expedition{ambientPopulation=AmbientPopulation.Crowded,difficulty=Expedition.BabyDifficulty,scares=false,silence=999,minutes=800};
                g.EnablePopulationRenewal();AmbientPopulationChecks.Discover(g,2);g.PopulateSupplementalDistrict(2);
                int visibleCrowd=AmbientPopulationChecks.CrowdView(g,2);
                Require(g.BabyMode&&visibleCrowd>=3&&g.ConfiguredExpandedPopulation==210,"actual passive expanded crowd for render measure");
                Enter(g);zoom=10;yield return Measure("CrowdedPassiveRenderSample");
                Debug.Log("Streaming performance smoke PASS: actual hospital, rainy woodland, fitted-role and expanded passive-crowd render samples; active encounter separately exercised; no hardware-dependent pass threshold");inRun=false;RequestOrderlyExit();yield break;
            }
            if(specializationsSmoke)
            {
                void Require(bool ok,string why){if(ok)return;Debug.LogError("Specializations smoke failed: "+why);inRun=false;RequestOrderlyExit(1);throw new System.InvalidOperationException(why);}
                var g=new Expedition{scares=false,silence=999,minutes=750};g.enemies.Clear();
                void At(Expedition run,float x,float z,int level=0){run.level=level;run.X=run.CameraX=x;run.Z=run.CameraZ=z;run.Refresh(true);run.Travel(0);run.enemies.Clear();run.Plant();run.Progress();}
                for(int district=0;district<9;district++)At(g,(district%3-1)*60,(district/3-1)*60);
                Require(g.SkillPointsAvailable>=6,"actual exploration earns shared talent currency");
                At(g,0,-9);Enter(g);yield return KeyUntil(Key.H,()=>mode==ScreenMode.Record);Require(mode==ScreenMode.Record,"actual character record shortcut");
                skillsOpen=true;specializationsOpen=true;yield return Capture("SpecializationsBefore",.15f);
                int available=g.SkillPointsAvailable;var xp=(int[])g.skillExperience.Clone();
                Require(g.TrainTalent(TalentPath.Endurance)&&g.TrainTalent(TalentPath.Scavenging)&&g.SkillPointsAvailable==available-6,"two real point-only talents bought for six existing points");
                Require(Mathf.Abs(g.SprintStaminaMultiplier-.95f)<.001f&&Mathf.Abs(g.SearchDurationMultiplier-.93f)<.001f&&System.Linq.Enumerable.SequenceEqual(xp,g.skillExperience),"bounded effects and unchanged original XP");
                yield return Capture("SpecializationsDeveloped",.15f);bool old=prefs.vi;prefs.vi=true;yield return Capture("SpecializationsVietnamese",.15f);prefs.vi=old;
                Show(ScreenMode.Play);
                float Sprint(Expedition run){At(run,0,-9);run.Energy=1;run.health=100;run.fatigue=22;for(int i=0;i<24;i++)run.Step(1,0,true,false,false,.05f);return 1-run.Energy;}
                var baseline=new Expedition{scares=false,silence=999,minutes=750};float raw=Sprint(baseline),trained=Sprint(g);
                Require(raw>.1f&&Mathf.Abs(trained/raw-.95f)<.005f,"actual sprint stamina reduced by five percent");
                float Search(Expedition run)
                {
                    var site=run.ByKey(Parcel.Cinema);var item=site.items.Find(o=>o.label=="Concessions counter");At(run,item.X+.65f,item.Z,item.house.Level);
                    if(!item.state.open)run.Act(item,"Open");run.Act(item,"Search");Require(run.searching==item,"actual finite timed search");return run.period;
                }
                float basicSearch=Search(baseline),trainedSearch=Search(g);Require(Mathf.Abs(trainedSearch/basicSearch-.93f)<.005f,"actual scavenging search timer reduced seven percent");
                string path=Path.Combine(output,"specializations-smoke-save.json");try{Require(SaveSlots.Write(path,g),"synthetic talent save");var copy=SaveSlots.Read(path);Require(copy!=null&&copy.TalentRank(TalentPath.Endurance)==1&&copy.TalentRank(TalentPath.Scavenging)==1&&copy.SkillPointsSpent==6,"new ranks and spent points saved");}finally{if(File.Exists(path))File.Delete(path);}
                Debug.Log("Specializations smoke PASS: actual exploration points, two permanent talents, native EN/VI UI, real sprint and timed search, save");inRun=false;RequestOrderlyExit();yield break;
            }
            if(autoReliefSmoke)
            {
                void Require(bool ok,string why){if(ok)return;Debug.LogError("Automatic relief smoke failed: "+why);inRun=false;RequestOrderlyExit(1);throw new System.InvalidOperationException(why);}
                var g=new Expedition{scares=false,silence=999,minutes=740,transmitted=true};g.enemies.Clear();for(int i=0;i<9;i++)if(!g.explored.Contains(i))g.explored.Add(i);g.camp.claimed=true;g.camp.nextRaid=99;
                var house=g.ByKey(87);g.X=g.CameraX=house.x;g.Z=g.CameraZ=house.z;g.Refresh(true);g.Establish();var target=g.Current;target.nextRaid=99;
                Require(target.id==87&&target.claimed,"actual recipient outpost");
                for(int i=0;i<2;i++){var p=g.camp.people[i];p.joined=p.seen=p.armed=true;p.homeId=target.id;p.level=0;p.x=target.GateX+i*.7f;p.z=target.GateZ;p.hunger=70;p.thirst=0;}
                g.selectedCamp=0;g.X=g.CameraX=6;g.Z=g.CameraZ=0;g.Refresh(true);g.Travel(0);
                var courier=g.camp.people[3];courier.joined=courier.seen=courier.armed=true;courier.homeId=0;courier.level=0;courier.x=5.65f;courier.z=0;courier.hunger=courier.thirst=5;
                var guard=g.camp.people[4];guard.joined=guard.seen=guard.armed=true;guard.homeId=0;guard.level=0;guard.x=6;guard.z=2;guard.hunger=guard.thirst=5;guard.job=Duty.Guard;
                Require(g.locker.Add(Item.Food,7),"actual finite origin stock");int bagFood=g.bag.Count(Item.Food);
                g.Advance(120);g.Progress();Require(g.CommunityAidActive&&g.communityRequested==2&&!g.camp.autoRelief&&!courier.courier.Active&&g.locker.Count(Item.Food)==7,"genuine appeal but automatic action default OFF");
                Enter(g);Show(ScreenMode.Camp);section=7;yield return Capture("AutoReliefDefaultOff",.15f);
                Require(g.ToggleAutoRelief()==Expedition.ReliefPolicyOn&&g.AutoReliefReserve(g.camp)==5,"explicit toggle and local reserve");
                g.Advance(5);Require(courier.courier.Active&&courier.courier.amount==2&&g.locker.Count(Item.Food)==5&&g.bag.Count(Item.Food)==bagFood&&g.communityServed==0&&target.communityTrust==0,"actual helper with exact locker cargo, player pack untouched and no dispatch reward");
                yield return Capture("AutoReliefDispatched",.15f);bool old=prefs.vi;prefs.vi=true;yield return Capture("AutoReliefVietnamese",.15f);prefs.vi=old;
                string path=Path.Combine(output,"auto-relief-smoke-save.json");try{Require(SaveSlots.Write(path,g),"synthetic mid-route save");var copy=SaveSlots.Read(path);Require(copy!=null&&copy.camp.autoRelief&&copy.camp.people[3].courier.Active&&copy.camp.people[3].courier.amount==2,"policy and finite cargo persist");}finally{if(File.Exists(path))File.Delete(path);}
                target.stores.limit=0;g.Advance(90);Require(courier.courier.Active&&courier.courier.amount==2&&g.communityServed==0,"full destination cannot receive or duplicate");target.stores.limit=90;g.Advance(15);g.Progress();
                Require(g.communityStatus==Expedition.AidFulfilled&&g.communityServed==2&&target.communityTrust==1&&g.locker.Count(Item.Food)==5,"actual courier arrival consumes only finite servings, relationship follows delivery");
                yield return Capture("AutoReliefArrived",.15f);
                Debug.Log("Automatic relief smoke PASS: default off, explicit opt-in, reserve, real courier and locker debit, save, full-destination wait, actual delivery");inRun=false;RequestOrderlyExit();yield break;
            }
            if(woodlandWeatherSmoke)
            {
                void Require(bool ok,string why){if(ok)return;Debug.LogError("Woodland weather smoke failed: "+why);inRun=false;RequestOrderlyExit(1);throw new System.InvalidOperationException(why);}
                var g=new Expedition{X=Reedwater.X+8,Z=Reedwater.Z,CameraX=Reedwater.X+8,CameraZ=Reedwater.Z,day=1,minutes=600,pondLevel=50,scares=false,silence=999};g.enemies.Clear();g.Refresh(true);Enter(g);zoom=8.5f;
                bool oldEco=economy,oldQuiet=prefs.quietCamera;economy=false;prefs.quietCamera=false;Present();yield return Capture("WoodlandDry",.15f);
                Require(!g.Raining&&boardwalkLook==BoardwalkFinish.Dry&&Mathf.Abs(boardwalkFinishes[0].GetFloat("_Smoothness"))<.001f,"actual dry boardwalk");
                g.minutes=450;g.pondLevel=50;Present();yield return Capture("WoodlandRain",.15f);
                Require(g.Raining&&boardwalkLook==BoardwalkFinish.RainSlick&&Mathf.Abs(boardwalkFinishes[0].GetFloat("_Smoothness")-.46f)<.001f,"actual calendar rain changes wood finish");
                Require(woodlandTreeSway.Count>0&&woodlandRushSway.Count>0&&woodlandTreeSway.FindAll(t=>t.moved).Count<=WoodlandWeatherAppearance.CanopyCap&&woodlandRushSway.FindAll(t=>t.moved).Count<=WoodlandWeatherAppearance.RushCap,"bounded existing wind transforms");
                prefs.quietCamera=true;Present();yield return null;
                Require(woodlandTreeSway.TrueForAll(t=>!t.moved&&Quaternion.Angle(t.node.localRotation,t.rest)<.001f)&&woodlandRushSway.TrueForAll(t=>!t.moved&&Quaternion.Angle(t.node.localRotation,t.rest)<.001f),"reduced-motion exact resting geometry");
                g.minutes=600;g.pondLevel=80;Present();Require(!g.Raining&&boardwalkLook==BoardwalkFinish.Damp,"actual residual pond level keeps boardwalk damp");yield return Capture("WoodlandDamp",.15f);
                g.pondLevel=50;prefs.quietCamera=oldQuiet;economy=oldEco;Present();Require(boardwalkLook==BoardwalkFinish.Dry,"dry state returns");
                Debug.Log("Woodland weather smoke PASS: actual dry/rain/damp boardwalk, bounded canopy and reeds, reduced-motion and reversible finish");inRun=false;RequestOrderlyExit();yield break;
            }
            if(companionAlertSmoke)
            {
                void Require(bool ok,string why){if(ok)return;Debug.LogError("Companion alert smoke failed: "+why);inRun=false;RequestOrderlyExit(1);throw new System.InvalidOperationException(why);}
                var g=CompanionAlertChecks.CornerScene();var p=g.camp.people[0];var e=g.enemies[0];
                Require(g.Clear(g.X,g.Z,p.x,p.z)&&g.Clear(p.x,p.z,e.x,e.z)&&!g.Clear(g.X,g.Z,e.x,e.z),"real physical corner creates asymmetric sight");
                g.Step(0,0,false,false,false,.05f);Require(g.notice=="Linh • Infected around the corner"&&p.order==Order.Follow,"real spoken warning with order preserved");
                Enter(g);zoom=5.4f;yield return Capture("CompanionSawCornerThreat",.15f);bool old=prefs.vi;prefs.vi=true;yield return Capture("CompanionThreatVietnamese",.15f);prefs.vi=old;
                g=CompanionAlertChecks.CornerScene();p=g.camp.people[0];p.morale=20;g.Step(0,0,false,false,false,.05f);Require(g.notice=="Linh • We should fall back"&&p.order==Order.Follow,"real low-morale request respects order");
                Enter(g);yield return Capture("CompanionRetreatRequest",.15f);
                g=CompanionAlertChecks.CareScene();Enter(g);g.noticeTime=0;g.Step(0,0,false,false,false,.05f);
                Require(g.notice=="Linh • You should drink some water"&&g.camp.people[0].order==Order.Follow,"actual bonded follower reacts to real nearby player thirst");
                yield return Capture("CompanionActualCareAdviceEN",.12f);prefs.vi=true;yield return Capture("CompanionActualCareAdviceVI",.12f);prefs.vi=old;
                g=CompanionAlertChecks.QuietScene(out p,out e);
                // Enter's initial zero-dt presentation is standing. Start
                // this disposable real AI encounter only after the supported
                // crouch input has been selected, with the original scene actor.
                g.enemies.Clear();Enter(g);g.enemies.Clear();touchCrouch=true;g.enemies.Add(e);
                yield return WaitObserved(()=>neighbors[p.id]!=null&&neighbors[p.id].CrouchBlend>.25f,5,"actual rendered quiet follower pose");
                Require(g.QuietCompanion(p)&&p.order==Order.Avoid&&e.intent!=Intent.Hunt&&neighbors[p.id]!=null&&
                    neighbors[p.id].CrouchBlend>.25f,"actual crouched Avoid teammate rendered quiet formation without rear-distance acquisition");
                yield return Capture("CompanionActualQuietFormation",.12f);
                // A follower can physically walk out of the enemy's
                // range during the screenshot. Re-enter the same disposable
                // authored road encounter, not teleport a live actor, and
                // exercise the actual near-rear transition before it moves
                // away. Both states use the real game's normal Update.
                g=CompanionAlertChecks.QuietScene(out p,out e);g.enemies.Clear();Enter(g);g.enemies.Clear();touchCrouch=true;g.enemies.Add(e);
                yield return null;
                Require(g.QuietCompanion(p)&&e.intent!=Intent.Hunt&&g.Clear(p.x,p.z,e.x,e.z)&&p.Gap(e.x,e.z)<6.5f,"actual nearby quiet follower before standing");
                touchCrouch=false;yield return WaitObserved(()=>e.intent==Intent.Hunt&&e.quarry==p.id+1,2,"standing near-rear follower acquisition");
                Debug.Log("Actual standing follower gap="+p.Gap(e.x,e.z)+" intent="+e.intent+" quarry="+e.quarry);
                Require(!g.QuietCompanion(p)&&e.intent==Intent.Hunt&&e.quarry==p.id+1,
                    "actual standing player restores original follower detection");
                yield return Capture("CompanionActualQuietEnds",.12f);
                Debug.Log("Companion alert smoke PASS: actual occluded-threat warning, care, quiet Avoid formation and preserved orders");inRun=false;RequestOrderlyExit();yield break;
            }
            if(mealFreshnessSmoke)
            {
                void Require(bool ok,string why){if(ok)return;Debug.LogError("Meal freshness smoke failed: "+why);inRun=false;RequestOrderlyExit(1);throw new System.InvalidOperationException(why);}
                var g=new Expedition{scares=false,silence=999,minutes=750};g.enemies.Clear();for(int i=0;i<9;i++)if(!g.explored.Contains(i))g.explored.Add(i);
                g.bag.AddMeal(g.MealNow+5);g.bag.AddFish(g.MealNow+Expedition.RawFishLifetime);var oven=g.shelter.Find(Fixture.Microwave);
                g.X=g.CameraX=oven.X;g.Z=g.CameraZ=oven.Z+.67f;g.Refresh(true);g.Travel(0);Enter(g);
                g.Act(oven,"Cook fish");int mealSlot=g.bag.OldestMealSlot();
                Require(g.bag.Count(Item.Ration)==2&&g.bag.Count(Item.Fish)==0&&g.bag.FreshMeals(mealSlot,g.MealNow)==1&&g.MealStatus(g.bag,mealSlot)=="Mixed freshness","old meal expires but real new cooked fish stays fresh");
                yield return KeyUntil(Key.Tab,()=>mode==ScreenMode.Pack);Require(mode==ScreenMode.Pack,"actual inventory keyboard shortcut");selected=mealSlot;yield return Capture("MealMixedFreshness",.15f);
                bool old=prefs.vi;prefs.vi=true;yield return Capture("MealMixedVietnamese",.15f);prefs.vi=old;Show(ScreenMode.Play);
                string path=Path.Combine(output,"meal-freshness-smoke-save.json");
                try{Require(SaveSlots.Write(path,g),"synthetic meal save");var copy=SaveSlots.Read(path);Require(copy!=null&&copy.bag.Count(Item.Ration)==2&&copy.bag.FreshMeals(copy.bag.OldestMealSlot(),copy.MealNow)==1,"separate freshness survives actual save");}finally{if(File.Exists(path))File.Delete(path);}
                var original=g.bag.MealDeadline(mealSlot);g.bag.Move(mealSlot,11,true);
                Require(g.bag.MealDeadline(11)==original&&g.bag.FreshMeals(11,g.MealNow)==0&&g.bag.FreshMeals(mealSlot,g.MealNow)==1,"split preserves individual meals");
                Require(g.bag.TransferOne(g.locker,11)&&g.bag.TransferOne(g.locker,mealSlot)&&g.locker.Count(Item.Ration)==2&&g.locker.FreshMeals(g.locker.OldestMealSlot(),g.MealNow)==1,"store and merge retained servings");
                Require(g.locker.TransferOne(g.bag,g.locker.OldestMealSlot()),"restore actual oldest serving");
                g.Drop(g.bag.OldestMealSlot());var drop=g.drops.Find(o=>o.state.item==(int)Item.Ration);
                Require(drop!=null&&drop.state.mealDeadline==original,"dropped actual stale meal retains age");g.Act(drop,"Pick up");
                Require(g.bag.MealDeadline(g.bag.OldestMealSlot())==original&&g.bag.Count(Item.Ration)==1,"actual pickup does not refresh");
                g.hunger=95;g.Consume(Item.Ration);Require(g.hunger==76,"stale nutrition");Require(g.locker.TransferOne(g.bag,g.locker.OldestMealSlot()),"actual remaining fresh serving");
                g.hunger=95;g.Consume(Item.Ration);Require(g.hunger==27&&g.bag.Count(Item.Ration)==0,"fresh nutrition and finite consumption");yield return Capture("MealConsumed",.12f);
                Require(g.bag.AddMeal(g.MealNow-600),"actual known old meal serving");
                mealSlot=g.bag.OldestMealSlot();Require(g.MealUpsetRisk(g.bag,mealSlot),"actual old serving risk");
                Show(ScreenMode.Pack);selected=mealSlot;yield return Capture("KnownStaleMealRiskEN",.12f);prefs.vi=true;yield return Capture("KnownStaleMealRiskVI",.12f);prefs.vi=old;
                g.hunger=90;g.Consume(Item.Ration,mealSlot);
                Require(g.mealUpset==32&&g.hunger==71&&g.bag.Count(Item.Ration)==0,"finite long-expired serving adds actual limited upset");
                Show(ScreenMode.Record);yield return Capture("TemporaryMealUpsetRecordEN",.12f);prefs.vi=true;yield return Capture("TemporaryMealUpsetRecordVI",.12f);prefs.vi=old;
                g.hungerPerHour=g.thirstPerHour=g.fatiguePerHour=0;g.thirst=20;g.Advance(60);Require(Mathf.Abs(g.mealUpset-23)<.01f&&g.thirst>20,"actual elapsed need effects");
                g.Advance(200);Require(g.mealUpset<.01f,"actual recovery");
                Debug.Log("Meal freshness smoke PASS: actual cooking, mixed UI and Vietnamese, save, split, locker, drop, pickup, exact old/new nutrition");inRun=false;RequestOrderlyExit();yield break;
            }
            if(vehicleConditionSmoke)
            {
                void Require(bool ok,string why){if(ok)return;Debug.LogError("Vehicle condition smoke failed: "+why);inRun=false;RequestOrderlyExit(1);throw new System.InvalidOperationException(why);}
                var g=new Expedition{X=5.1f,Z=6,CameraX=5.1f,CameraZ=6,minutes=820,scares=false,silence=999};g.enemies.Clear();g.Refresh(true);
                var v=g.fleet[0];v.locked=true;g.bag.Add(Item.Parts,3);g.bag.Add(Item.Hammer);g.bag.Add(Item.Cell);Enter(g);zoom=3.9f;
                Require(g.Service(v,"Force")=="Lock forced • alarm triggered"&&v.parts[(int)CarPart.Windows]==0,"actual finite forced lock changes windows");Present();yield return Capture("VehicleBrokenGlass",.15f);
                Require(rigs.TryGetValue(v,out var rig)&&rig.windowLook==WindowLook.Missing&&!rig.glass.gameObject.activeSelf&&rig.windowStages[2].gameObject.activeSelf&&rig.cabinDetail&&rig.cabinDetail.gameObject.activeSelf&&rig.exteriorDetail,"actual damaged rig has open glazing and edge remnants");
                int scrap=g.bag.Count(Item.Parts);
                Require(g.Service(v,"Fix",(int)CarPart.Windows)=="Windows serviced"&&v.parts[(int)CarPart.Windows]==40,"first actual paid repair");Present();yield return Capture("VehicleCrackedGlass",.15f);
                Require(rig.windowLook==WindowLook.Hairline&&rig.glass.gameObject.activeSelf&&rig.windowStages[0].gameObject.activeSelf,"real hairline stage");
                Require(g.Service(v,"Fix",(int)CarPart.Windows)=="Windows serviced"&&v.parts[(int)CarPart.Windows]==80&&g.bag.Count(Item.Parts)==scrap-2,"second finite repair");Present();yield return Capture("VehicleRepairedGlass",.15f);
                Require(rig.windowLook==WindowLook.Clear&&rig.glass.gameObject.activeSelf&&!rig.cabinDetail.gameObject.activeSelf&&System.Array.TrueForAll(rig.windowStages,t=>!t.gameObject.activeSelf),"actual clear glass restored");
                v.lights=true;v.parts[(int)CarPart.Battery]=0;Present();yield return null;
                Require(!rig.front[0].sharedMaterial.IsKeywordEnabled("_EMISSION")&&(!rig.beams||!rig.beams.enabled),"real dead battery no phantom illumination");
                Require(g.Service(v,"Fix",(int)CarPart.Battery)=="Battery serviced"&&v.parts[(int)CarPart.Battery]>0,"actual paid battery");v.parts[(int)CarPart.Lights]=80;v.lights=true;Present();yield return Capture("VehicleRestoredLights",.15f);
                Require(rig.front[0].sharedMaterial.IsKeywordEnabled("_EMISSION"),"real powered lamp returns");
                g.X=g.CameraX=v.x+40;g.Z=g.CameraZ=v.z;g.Refresh(true);g.Travel(0);Present();yield return null;
                Require(!rigs.ContainsKey(v)&&!rig.root,"actual distant rig cleanup");
                var flip=g.fleet.Find(car=>car.wreck==Wreck.Overturned);
                g.X=g.CameraX=flip.AtX(-1.84f,0);g.Z=g.CameraZ=flip.AtZ(-1.84f,0);g.Refresh(true);g.Travel(0);g.Plant();g.enemies.Clear();Present();yield return null;
                Require(rigs.TryGetValue(flip,out var wreckRig)&&wreckRig.undercarriage&&wreckRig.undercarriage.name=="OverturnedWreckUnderside"&&
                    wreckRig.undercarriage.GetComponentsInChildren<Collider>(true).Length==0&&wreckRig.windowLook==WindowLook.Missing&&!wreckRig.glass.gameObject.activeSelf&&
                    wreckRig.wheel[VehicleWreckAppearance.MissingWheel(flip)].childCount==0&&
                    Quaternion.Angle(wreckRig.root.rotation,Quaternion.Euler(0,flip.yaw*Mathf.Rad2Deg,180))<.01f,"actual broken overturned shell, imported underside, missing wheel and original flipped orientation");
                int missing=VehicleWreckAppearance.MissingWheel(flip);
                Require(wreckRig.fittedWheel!=null&&wreckRig.fittedWheel[missing]==null&&
                    System.Array.FindAll(wreckRig.fittedWheel,f=>f!=null).Length==3&&
                    wreckRig.wheelMaterials[1].color==Enamel(0x575b56).color,"actual three recessed worn rims and still-empty damaged axle");
                var steel=System.Array.Find(wreckRig.undercarriage.GetComponentsInChildren<Renderer>(true),ren=>
                    System.Array.Exists(ren.sharedMaterials,m=>m.name=="WreckSteel"));
                Require(steel!=null,"actual fitted neutral scraped steel material");
                var steelFinish=System.Array.Find(steel.sharedMaterials,m=>m.name=="WreckSteel");
                Require(steelFinish.GetFloat("_Metallic")>.5f&&steelFinish.GetTexture("_BumpMap")==Resources.Load<Texture2D>("Art/Maps/rusty_painted_metal_N")&&
                    steelFinish.GetTexture("_BaseMap")!=Resources.Load<Texture2D>("Art/Maps/rusty_painted_metal")&&
                    Mathf.Abs(steelFinish.color.r-steelFinish.color.g)<.1f&&Mathf.Abs(steelFinish.color.g-steelFinish.color.b)<.1f,"actual distinct neutral steel relief surface");
                bool oldEconomy=economy;economy=!oldEconomy;UpdateFittedWheelQuality(wreckRig,flip.type);
                Require(wreckRig.fittedWheel[missing]==null&&System.Array.TrueForAll(wreckRig.fittedWheel,f=>!f||f.sharedMesh==FittedWheelMesh(flip.type,economy)),"actual wreck quality change keeps missing wheel empty");
                economy=oldEconomy;UpdateFittedWheelQuality(wreckRig,flip.type);
                int savedFuel=flip.trunk.Count(Item.Fuel),savedBody=flip.parts[(int)CarPart.Body];
                Require(flip.Ruined&&!VehicleConditionAppearance.Powered(flip)&&savedFuel==1&&savedBody==8,"actual authored wreck remains salvage-only with original stock");
                zoom=3.6f;yield return Capture("ActualOverturnedBrokenCar",.16f);
                g.X=g.CameraX=flip.AtX(1.84f,0);g.Z=g.CameraZ=flip.AtZ(1.84f,0);g.Refresh(true);g.Travel(0);Present();yield return Capture("ActualOverturnedBrokenCarOtherSide",.16f);
                Debug.Log("Vehicle condition smoke PASS: actual force/repair, three real glass stages, battery-driven light and streaming cleanup");inRun=false;RequestOrderlyExit();yield break;
            }
            if(infectedFocusSmoke)
            {
                void Require(bool ok,string why){if(ok)return;Debug.LogError("Infected focus smoke failed: "+why);inRun=false;RequestOrderlyExit(1);throw new System.InvalidOperationException(why);}
                var g=InfectedFocusChecks.Scene();var e=g.enemies[0];var p=g.camp.people[0];g.Think(.05f,false);
                Require(e.quarry==-1&&e.x>10,"actual visible closest player begins pursuit");
                for(int i=0;i<10;i++)
                {
                    p.x=e.x;p.z=e.z+g.Range(e.x,e.z)+(i%2==0?-.25f:.25f);
                    float x=e.x,z=e.z;g.Think(.05f,false);
                    Require(e.quarry==-1&&e.tx==g.X&&e.tz==g.Z&&Expedition.Distance(x,z,e.x,e.z)<.072f,"tiny visible distance differences do not cause erratic switching");
                }
                p.x=e.x;p.z=e.z+1.35f;g.Think(.05f,false);Require(e.quarry==1&&e.tz==p.z,"meaningfully nearer visible resident becomes target");
                // Capture genuine target positions reached by native simulation.
                e.stagger=120;g.CameraX=g.X;g.CameraZ=g.Z;Enter(g);zoom=5.2f;yield return Capture("InfectedVisibleTargetCommitment",.13f);
                Debug.Log("Infected focus smoke PASS: actual physical pursuit, bounded target commitment and genuinely nearer resident switch");inRun=false;RequestOrderlyExit();yield break;
            }
            if(raidRecoverySmoke)
            {
                void Require(bool ok,string why){if(ok)return;Debug.LogError("Raid recovery smoke failed: "+why);inRun=false;RequestOrderlyExit(1);throw new System.InvalidOperationException(why);}
                var g=new Expedition{scares=true,silence=999,day=2,minutes=750,X=80,Z=80,CameraX=80,CameraZ=80,transmitted=true};
                g.enemies.Clear();for(int i=0;i<9;i++)if(!g.explored.Contains(i))g.explored.Add(i);g.camp.claimed=true;g.camp.heat=35;g.camp.nextRaid=2;
                var fence=new Installation{kind=Facility.Fence,bay=0};g.camp.sites.Add(fence);
                g.enemies.Add(new Infected(1001,5,15));g.enemies.Add(new Infected(1002,6,-15));g.Refresh(true);
                g.Advance(5);Require(g.camp.physicalRaid,"actual physical wave starts");
                for(int i=0;i<45&&!fence.raidRecoveryPending;i++)g.Advance(5);
                Require(fence.raidRecoveryPending&&fence.hp<=60&&g.camp.physicalRaid&&!g.RaidRecoveryActive,"actual damage in ongoing wave, no premature mission");
                foreach(var e in g.enemies)e.hp=0;
                g.Advance(5);g.Progress();Require(!g.camp.physicalRaid&&g.RaidRecoveryActive&&g.RaidRecoveryFence==fence,"actual post-wave radio call");
                Enter(g);yield return KeyUntil(Key.J,()=>mode==ScreenMode.Journal);Require(mode==ScreenMode.Journal,"native Journal key");chroniclePage=true;chronicleChoice=8;yield return Capture("RaidRecoveryCall",.15f);
                Require(g.TrackRaidRecovery()&&g.Destination(out float x,out float z)&&x==fence.X&&z==fence.Z,"real damaged fence map objective");Show(ScreenMode.Map);yield return Capture("RaidRecoveryMap",.15f);
                Require(g.Construct(fence,"Repair")=="Return to a safe camp","remote repair rejected");Show(ScreenMode.Play);
                g.X=g.CameraX=0;g.Z=g.CameraZ=0;g.Refresh(true);g.Travel(0);g.enemies.Clear();Present();zoom=6.8f;
                while(g.bag.Take(Item.Parts)){}while(g.locker.Take(Item.Parts)){}
                Require(g.Construct(fence,"Repair")=="Need scrap","refuse free repair");yield return Capture("RaidRecoveryDamagedFence",.12f);
                g.locker.Add(Item.Parts);int points=g.MissionSkillPoints;Require(g.Construct(fence,"Repair")=="Repaired","real player repair");g.Progress();Present();
                Require(fence.hp==fence.MaxHealth&&g.locker.Count(Item.Parts)==0&&!g.RaidRecoveryActive&&g.raidRecoveryCompleted==1&&g.tracking==0&&g.MissionSkillPoints==points,"actual paid full repair once, no farming");
                yield return Capture("RaidRecoveryRepairedFence",.14f);
                string path=Path.Combine(output,"raid-recovery-smoke.json");try{Require(SaveSlots.Write(path,g),"synthetic save");var copy=SaveSlots.Read(path);Require(copy!=null&&copy.raidRecoveryCompleted==1&&!copy.RaidRecoveryActive&&copy.camp.At(0).hp==fence.MaxHealth,"completed defense survives save");}finally{if(File.Exists(path))File.Delete(path);}
                Debug.Log("Raid recovery smoke PASS: physical wave damage, radio, paginated Journal, actual map target and finite repair, save");inRun=false;RequestOrderlyExit();yield break;
            }
            if(infectedCrowdSmoke)
            {
                void Require(bool ok,string why){if(ok)return;Debug.LogError("Infected crowd smoke failed: "+why);inRun=false;RequestOrderlyExit(1);throw new System.InvalidOperationException(why);}
                var g=InfectedCrowdChecks.ShelterCrowd();int count=g.enemies.Count;
                var xs=new float[count];var zs=new float[count];
                for(int i=0;i<110;i++)
                {
                    for(int j=0;j<count;j++){xs[j]=g.enemies[j].x;zs[j]=g.enemies[j].z;}
                    g.Think(.05f,true);Require(g.enemies.Count==count,"finite actors");
                    for(int j=0;j<count;j++){var e=g.enemies[j];Require(Expedition.Distance(xs[j],zs[j],e.x,e.z)<=.0717f&&!g.obstacles.Exists(o=>o.Overlaps(e.x,e.z)),"bounded physical crowd step without wall clipping");}
                }
                Require(g.enemies.FindAll(e=>e.x<3.65f).Count>=2,"actual open doorway admits multiple initially overlapping infected");
                // Capture the very same crowd positions; pause their movement only for
                // an unobstructed rendered evidence frame, not the actual path test.
                foreach(var e in g.enemies)e.stagger=120;
                g.X=g.CameraX=5.5f;g.Z=g.CameraZ=-1.8f;g.Refresh(true);g.silence=999;Enter(g);zoom=5.6f;yield return Capture("InfectedCrowdDoorway",.15f);
                Debug.Log("Infected crowd smoke PASS: six overlapping real actors, bounded movement, genuine open doorway, no clipping or added actors");inRun=false;RequestOrderlyExit();yield break;
            }
            if(infectedAppearanceSmoke)
            {
                void Require(bool ok,string why){if(ok)return;Debug.LogError("Infected appearance smoke failed: "+why);inRun=false;RequestOrderlyExit(1);throw new System.InvalidOperationException(why);}
                var g=new Expedition{X=8,Z=5,CameraX=8,CameraZ=5,minutes=820,scares=false,silence=999};g.Refresh(true);g.enemies.Clear();
                var selected=new System.Collections.Generic.List<int>(InfectedIndividualChecks.GroupIds());
                selected.Add(9000+Parcel.School*10);selected.Add(9000+Parcel.Prison*10);selected.Add(9000+Parcel.Mall*10);selected.Add(Parcel.PoliceOfficer);selected.Add(Parcel.BurnedFirefighter);selected.Add(16550);
                foreach(int id in selected)
                {
                    bool placed=false;
                    for(int i=0;i<96&&!placed;i++)
                    {
                        float x=g.X+(i%12-5.5f)*1.15f,z=g.Z+(i/12-3.5f)*1.15f;
                        if(g.Range(x,z)<1.1f||g.obstacles.Exists(o=>o.Overlaps(x,z))||!g.Clear(g.X,g.Z,x,z)||g.enemies.Exists(q=>Expedition.Distance(x,z,q.x,q.z)<1))continue;
                        g.enemies.Add(new Infected(id,x,z){armored=id==Parcel.PoliceOfficer,firefighter=id==Parcel.BurnedFirefighter,stagger=120});placed=true;
                    }
                    Require(placed,"real clear outdoor location for actor "+id);
                }
                Enter(g);zoom=6.5f;g.noticeTime=0;yield return Capture("CivilianAndInstitutionWear",.18f);
                for(int i=0;i<selected.Count;i++)
                {
                    var e=g.enemies[i];var actor=walkers[i];
                    Require(actor!=null&&actor.Identity==e.id&&actor.Attire==InfectedAppearance.Attire(e.id,e.armored,e.firefighter,e.variant)&&actor.InfectedTrimCount==InfectedAppearance.TrimCount(actor.Attire),"actual distinct rig identity and bounded clothing "+e.id);
                }
                var original=g.enemies[0];var oldView=walkers[0];int replacement=80;while(InfectedAppearance.Pattern(replacement)==InfectedAppearance.Pattern(original.id))replacement++;
                g.enemies[0]=new Infected(replacement,original.x,original.z){stagger=120};Present();yield return null;
                Require(walkers[0]!=oldView&&walkers[0].Identity==replacement,"new same-type actor never inherits prior pooled clothing");
                yield return Capture("InfectedReplacementWear",.12f);
                // Actual clear farmland used by the existing model-diversity
                // checks gives the six same-mesh garments room to be seen.
                g.X=g.CameraX=-180;g.Z=-110;g.CameraZ=g.Z+2.8f;g.Refresh(true);g.Travel(0);g.Plant();g.enemies.Clear();
                for(int i=0;i<InfectedAppearance.CivilianContrastCount;i++)
                {
                    int id=InfectedAppearance.ContrastIdFor(1,"Walker",i);bool placed=false;
                    Require(id>0,"actual contrast ID "+i);
                    for(int n=0;n<48&&!placed;n++)
                    {
                        float x=g.X+(n%4-1.5f)*1.5f,z=g.Z+1.8f+(n/4)*1.5f;
                        if(g.Range(x,z)<1.25f||g.obstacles.Exists(q=>q.Overlaps(x,z))||!g.Clear(g.X,g.Z,x,z)||g.enemies.Exists(q=>Expedition.Distance(x,z,q.x,q.z)<1.1f))continue;
                        g.enemies.Add(new Infected(id,x,z){stagger=120,intent=Intent.Investigate,tx=g.X,tz=g.Z});placed=true;
                    }
                    Require(placed,"clear actual spot for washed color "+i);
                }
                Enter(g);zoom=4.25f;g.CameraX=g.X;g.CameraZ=g.Z+2.8f;Present();g.noticeTime=0;yield return null;
                for(int i=0;i<g.enemies.Count;i++)
                {
                    var e=g.enemies[i];var actor=walkers[i];
                    Require(actor!=null&&actor.Identity==e.id&&actor.VisualModel=="Walker"&&actor.GarmentTintMatches("Cloth_shirt",InfectedAppearance.Tint(InfectedAttire.Civilian,e.id,"Cloth_shirt")),"same actual Walker renderer accent "+i);
                }
                yield return Capture("SameWalkerFadedClothingColors",.15f);
                Debug.Log("Infected appearance smoke PASS: real renderer identities, sixteen distinct civilian combinations, institutional/military roles, bounded trim and pool replacement");inRun=false;RequestOrderlyExit();yield break;
            }
            if(journalLayoutSmoke)
            {
                void Require(bool ok,string why){if(ok)return;Debug.LogError("Journal layout smoke failed: "+why);inRun=false;RequestOrderlyExit(1);throw new System.InvalidOperationException(why);}
                Require(MinimapContains(60,0,63)&&!MinimapContains(60,60,63)&&Mathf.Abs(MinimapChord(0,59)-59)<.001f&&MinimapChord(61,59)==0,
                    "circular map clips corners and actual roads to radius");
                var mapRun=new Expedition{scares=false,silence=999,minutes=740};mapRun.enemies.Clear();
                mapRun.X=mapRun.CameraX=8;mapRun.Z=mapRun.CameraZ=30;mapRun.Refresh(true);mapRun.Travel(0);mapRun.Plant();mapRun.enemies.Clear();
                Enter(mapRun);Show(ScreenMode.Play);zoom=6.8f;Present();yield return Capture("CircularMinimapOutdoor",.12f);
                var mapHouse=mapRun.ByKey(21);var mapBed=mapHouse.Find(Fixture.Bed);
                Require(NapChecks.Stand(mapRun,mapBed)&&mapRun.inside==mapHouse,"actual ordinary indoor map scene");
                Present();yield return Capture("CircularMinimapIndoor",.12f);
                var g=new Expedition{Kit=true,Done=true,rested=true,transmitted=true,pump=true,scares=false,silence=999};g.enemies.Clear();Enter(g);
                bool oldVi=prefs.vi;float oldType=prefs.type;prefs.vi=true;prefs.type=1.18f;
                Require(FieldJournalLayout.Pages(9)==3&&FieldJournalLayout.First(2,9)==8&&FieldJournalLayout.End(2,9)==9,"nine actual campaign/world rows fit three pages");
                yield return KeyUntil(Key.J,()=>mode==ScreenMode.Journal);Require(mode==ScreenMode.Journal,"actual Journal keyboard shortcut");chroniclePage=true;personalPage=false;chronicleChoice=0;
                yield return Capture("JournalCampaignLargeVI",.15f);
                chronicleChoice=4;yield return Capture("JournalWorldEventsLargeVI",.15f);
                chronicleChoice=8;yield return Capture("JournalRaidPageLargeVI",.15f);
                int originalTrack=g.tracking,originalPin=g.pin,originalGuide=g.guideTracking;
                SetJournalPane(0);yield return Capture("SimplifiedMissionsVI",.15f);
                Require(objectiveInboxOpen&&!journalToolsOpen,"actual direct missions pane");
                SetJournalPane(2);yield return Capture("SimplifiedJournalToolsVI",.15f);
                Require(journalToolsOpen&&!objectiveInboxOpen,"actual secondary tools menu");
                SetJournalPane(3);Require(fieldLeadsOpen&&!journalToolsOpen,"field reports remain accessible");
                SetJournalPane(4);Require(guideOpen&&!fieldLeadsOpen,"trail guide remains accessible");
                SetJournalPane(5);Require(recoveryOpen&&!guideOpen,"recovery remains accessible");
                SetJournalPane(6);Require(weatherOutlookOpen&&!recoveryOpen,"weather remains accessible");
                SetJournalPane(1);Require(!objectiveInboxOpen&&!fieldLeadsOpen&&!guideOpen&&!recoveryOpen&&!weatherOutlookOpen&&!journalToolsOpen&&g.tracking==originalTrack&&g.pin==originalPin&&g.guideTracking==originalGuide,
                    "navigation retains all tools without changing actual quest selection");
                g.entries.Clear();
                foreach(int id in new[]{Parcel.Mercy,Parcel.Police,Parcel.FireStation,Parcel.School,Parcel.Prison,Parcel.Mall,Parcel.Cinema,Parcel.Graveyard,Parcel.AirportTerminal})
                {
                    string clue=g.ByKey(id).clue;Require(!string.IsNullOrEmpty(clue)&&Tr(clue)!=clue,"actual generated landmark clue localized "+id);g.LogEntry(clue);
                }
                Require(FieldJournalLayout.Pages(g.entries.Count)==3&&g.entries.TrueForAll(line=>FieldLocalization.Journal(line,true)!=line),"nine actual translated log entries have three pages");
                fieldLeadsOpen=guideOpen=recoveryOpen=false;leaf=0;radioScroll=Vector2.zero;yield return Capture("JournalRadioLongEntriesVI",.15f);
                Require(radioBody!=null&&radioBody.wordWrap,"actual measured wrapped radio text style");
                leaf=1;radioScroll=Vector2.zero;yield return Capture("JournalRadioOlderVI",.15f);
                leaf=2;radioScroll=Vector2.zero;yield return Capture("JournalRadioOldestVI",.15f);
                prefs.vi=oldVi;prefs.type=oldType;yield return Capture("JournalRadioEnglish",.12f);
                Debug.Log("Journal layout smoke PASS: three Chronicle pages, nine real log entries, actual wrapped view and accessibility text size in VI/EN");inRun=false;RequestOrderlyExit();yield break;
            }
            if(communityAidSmoke)
            {
                void Require(bool ok,string why){if(ok)return;Debug.LogError("Community aid smoke failed: "+why);inRun=false;RequestOrderlyExit(1);throw new System.InvalidOperationException(why);}
                var g=new Expedition{scares=false,silence=999,minutes=740,transmitted=true};g.enemies.Clear();
                for(int i=0;i<9;i++)if(!g.explored.Contains(i))g.explored.Add(i);
                g.camp.claimed=true;g.camp.nextRaid=99;
                var house=g.ByKey(87);g.X=g.CameraX=house.x;g.Z=g.CameraZ=house.z;g.Refresh(true);g.Establish();var b=g.Current;
                Require(b.id==87&&b.claimed,"actual outpost established");b.nextRaid=99;
                void Stand(float x,float z){g.X=g.CameraX=x;g.Z=g.CameraZ=z;g.Refresh(true);g.Travel(0);g.Progress();Present();}
                g.selectedCamp=0;g.X=g.CameraX=0;g.Z=g.CameraZ=0;g.Refresh(true);g.Travel(0);
                var p=g.camp.people[0];p.joined=p.seen=p.armed=true;p.homeId=b.id;p.level=0;p.x=b.GateX;p.z=b.GateZ;p.hunger=70;p.thirst=0;
                g.Progress();g.Advance(115);Require(!g.CommunityAidActive,"no fake early request");g.Advance(5);g.Progress();
                Require(g.CommunityAidActive&&g.CommunityAidItem==Item.Food&&g.communityRequested==1,"actual sustained food shortage");
                Enter(g);yield return KeyUntil(Key.J,()=>mode==ScreenMode.Journal);Require(mode==ScreenMode.Journal,"real Journal key");chroniclePage=true;chronicleChoice=7;yield return Capture("CommunityAidCall",.14f);
                Require(g.TrackCommunityAid()&&g.PledgeCommunityAid()&&g.Destination(out float x,out float z)&&x==b.GateX&&z==b.GateZ&&!g.ShowClinicTargetLabel,"real gate target and explicit pledge");
                int food=g.bag.Count(Item.Food);Require(g.DeliverCommunityAid()=="Bring supplies to the marked gate"&&g.bag.Count(Item.Food)==food,"remote relief rejected");
                Show(ScreenMode.Map);yield return Capture("CommunityAidMap",.14f);
                Show(ScreenMode.Play);Stand(b.GateX,b.GateZ-.7f);g.enemies.Clear();float hunger=p.hunger;int points=g.MissionSkillPoints;
                Require(g.DeliverCommunityAid()=="Relief delivered"&&g.communityStatus==Expedition.AidFulfilled&&g.bag.Count(Item.Food)==food-1&&p.hunger<hunger-39&&b.communityTrust==1,"finite player relief consumed and real resident served");
                g.Progress();Require(g.MissionSkillPoints==points+2&&g.tracking==0&&g.DeliverCommunityAid()=="No active community appeal","one finite mission award");
                Show(ScreenMode.Camp);section=7;yield return Capture("CommunityAidNetwork",.15f);
                bool lan=prefs.vi;prefs.vi=true;yield return Capture("CommunityAidVietnamese",.13f);prefs.vi=lan;
                string path=Path.Combine(output,"community-aid-smoke-save.json");
                try{Require(SaveSlots.Write(path,g),"synthetic save");var copy=SaveSlots.Read(path);Require(copy!=null&&copy.communityStatus==Expedition.AidFulfilled&&copy.Base(b.id).communityTrust==1&&copy.communityAidEverFulfilled,"persistent local relief relationship");}finally{if(File.Exists(path))File.Delete(path);}
                Debug.Log("Community aid smoke PASS: real sustained shortage, Journal and map, explicit pledge, physical finite relief, local relationship, VI and save");inRun=false;RequestOrderlyExit();yield break;
            }
            if(infectedAcousticsSmoke)
            {
                void Require(bool ok,string why){if(ok)return;Debug.LogError("Infected acoustics smoke failed: "+why);inRun=false;RequestOrderlyExit(1);throw new System.InvalidOperationException(why);}
                var g=InfectedAcousticsChecks.ActualPoliceScene(out var e);g.CameraX=g.X;g.CameraZ=g.Z;g.silence=999;
                Require(e.intent==Intent.Investigate&&!g.Clear(e.x,e.z,g.X,g.Z)&&Expedition.Distance(e.tx,e.tz,-13.347084f,-76.64072f)<.025f,"actual police walls cause an approximate cue");
                float sourceX=g.X,sourceZ=g.Z;int count=g.enemies.Count;
                // Native simulation ticks without variable render-frame time. The actual
                // authored obstruction can be rounded, after which direct sight is legal.
                for(int i=0;i<8;i++)
                {
                    float oldX=e.x,oldZ=e.z;g.Think(.05f,true);
                    Require(g.enemies.Count==count&&Expedition.Distance(oldX,oldZ,e.x,e.z)<.35f,"bounded physical acoustic search step");
                    if(!g.Clear(e.x,e.z,sourceX,sourceZ))Require(Expedition.Distance(e.tx,e.tz,sourceX,sourceZ)>.025f,"no exact hidden source through authored walls");
                }
                g=InfectedAcousticsChecks.ActualPoliceScene(out e);g.CameraX=g.X;g.CameraZ=g.Z;g.silence=999;
                Enter(g);zoom=5.1f;g.noticeTime=0;yield return Capture("PoliceMuffledCue",.05f);
                // Recreate the same real floor and cue before the strong alarm, rather
                // than testing elapsed variable native frame count or ambient spawns.
                g=InfectedAcousticsChecks.ActualPoliceScene(out e);g.CameraX=g.X;g.CameraZ=g.Z;g.silence=999;
                g.Noise(sourceX,sourceZ,24,"alarm");
                Require(e.intent==Intent.Investigate&&Expedition.Distance(e.tx,e.tz,sourceX,sourceZ)<.025f,"audible strong alarm replaces approximate cue");
                Enter(g);zoom=5.1f;yield return Capture("PoliceAlarmCue",.10f);
                Debug.Log("Infected acoustics smoke PASS: actual police detention walls, approximate weak sound, physical movement, real louder alarm, no extra actors");inRun=false;RequestOrderlyExit();yield break;
            }
            if(facadeConditionSmoke)
            {
                void Require(bool ok,string why){if(ok)return;Debug.LogError("Facade condition smoke failed: "+why);inRun=false;RequestOrderlyExit(1);throw new System.InvalidOperationException(why);}
                var g=new Expedition{scares=false,silence=999,minutes=850};g.enemies.Clear();
                var h=g.ByKey(19);var w=h.Find(Fixture.Window);g.X=g.CameraX=h.x;g.Z=g.CameraZ=h.z-h.d-1.15f;g.Refresh(true);g.Travel(0);Enter(g);zoom=4.8f;
                void Stand(float x,float z){g.X=g.CameraX=x;g.Z=g.CameraZ=z;g.Refresh(true);g.Travel(0);g.Plant();g.enemies.Clear();Present();}
                yield return Capture("AshFacadeNotice",.12f);
                Require(chunks.TryGetValue(19,out var c)&&c.decay!=null&&c.decay.roots.Exists(t=>t&&t.name=="Facade story / torn evacuation notice"),"actual rendered Ash facade notice");
                var hardware=c.decay.roots.Find(t=>t&&t.name=="Residence / address and door hardware");
                bool hardwareMapped=FacadeConditionPlanner.TryResidenceHardware(h,out _,out float hardwareX,out var address);
                Require(hardware&&hardware.GetComponent<MeshFilter>().sharedMesh.vertexCount>20&&!hardware.GetComponent<Collider>()&&
                    hardwareMapped&&address==119,"actual unique grounded exterior address and inert door hardware");
                Stand(hardwareX,h.z-h.d-1.2f);zoom=3.3f;yield return Capture("ResidenceAddressHardware",.12f);zoom=4.8f;
                Stand(w.X,w.Z-1.02f);yield return Capture("FacadePaneHealthy",.12f);var prop=c.props.Find(q=>q.o==w);var rig=prop?.passageCondition;Require(rig!=null,"actual supported window exterior");
                Require(rig.panelTier==0&&rig.remnant==null&&!prop.board.gameObject.activeSelf,"healthy passage state");
                w.state.condition=55;Present();yield return Capture("FacadePaneDamage",.12f);Require(rig.panelTier==2,"controlled real state tier");
                g.bag.Add(Item.Wood,2);g.Act(w,"Board");w.state.barricadeIntegrity=20;Present();yield return Capture("FacadeBoardDamaged",.12f);
                Require(w.state.boarded&&prop.board.gameObject.activeSelf&&rig.boardTier==3&&rig.panelTier==2,"real board independent wear");
                g.Act(w,"Unboard");Present();yield return null;Require(!w.state.boarded&&!prop.board.gameObject.activeSelf,"real unboard clears board");
                g.Act(w,"Break");Present();yield return Capture("FacadeWindowBroken",.12f);Require(w.state.broken&&!w.Solid&&!prop.model.gameObject.activeSelf&&rig.remnant!=null&&rig.remnant.root.gameObject.activeSelf&&!rig.remnant.root.GetComponent<Collider>(),"real broken frame visible and nonblocking");
                var remnant=rig.remnant.root;
                // Real Dale window 1902, as in the physical model regression.
                g.Energy=1;float beforeGlassHealth=g.health;g.Plant();g.enemies.Clear();
                // Do not interleave manually advanced sprint frames with the
                // normal Update's neutral keyboard frames: that can cross the
                // aperture after momentum has already slowed below a run.
                // Hold the actual virtual keyboard through the real crossing.
                kb.MakeCurrent();InputSystem.QueueStateEvent(kb,new KeyboardState(Key.W,Key.D,Key.LeftShift));
                yield return WaitObserved(()=>g.Z>w.Z+.42f,8,"actual held sprint crosses ordinary broken window");
                InputSystem.QueueStateEvent(kb,new KeyboardState());yield return null;
                Debug.Log("Actual Dale glass crossing z="+g.Z+" plane="+w.Z+" health="+g.health+" leg="+g.legWound+" bleeding="+g.bleeding);
                Require(g.Z>w.Z+.35f&&g.health<beforeGlassHealth&&g.legWound>0&&g.bleeding>0,"actual accepted sprint through Dale window causes minor lower-body cut");
                yield return Capture("FacadeWindowSprintCut",.12f);
                g.Consume(Item.Bandage);
                for(int frame=0;frame<30;frame++){g.Step(0,0,false,false,false,.05f);g.enemies.Clear();Present();yield return null;}
                Stand(w.X,w.Z-1.02f);
                Require(Expedition.SharpWindow(w)&&g.bag.Add(Item.Cloth),"actual ordinary sharp glass and paid clearing supply");
                float beforeClearing=g.MealNow;int clothBeforeClear=g.bag.Count(Item.Cloth);
                g.Act(w,Expedition.ClearWindowGlassAction);Present();yield return null;
                Require(w.state.glassCleared&&!w.Solid&&g.bag.Count(Item.Cloth)==clothBeforeClear-1&&
                    g.MealNow-beforeClearing>=2.99f&&!remnant.gameObject.activeSelf,"actual glass clearing spends cloth/time and hides only the existing remnant");
                yield return Capture("FacadeWindowGlassCleared",.12f);
                g.bag.Add(Item.Parts);int scrap=g.bag.Count(Item.Parts);g.Act(w,"Repair");Present();yield return Capture("FacadeWindowRepaired",.12f);
                Require(!w.state.broken&&!w.state.glassCleared&&w.state.condition==100&&g.bag.Count(Item.Parts)==scrap-1&&!remnant.gameObject.activeSelf&&rig.panelTier==0,"actual repair restores view and consumes scrap");
                int savedDay=g.day;float savedMinute=g.minutes;g.day=CountySeasonChecks.FrostDay();g.minutes=325;if(w.state.open)g.Act(w,"Close");Present();yield return null;
                Require(rig.frost!=null&&rig.frost.root.gameObject.activeSelf&&rig.frost.root.parent==prop.model&&rig.frost.root.GetComponent<Collider>()==null,"actual real closed pane has frost edges");
                zoom=3.1f;yield return Capture("AshActualFrostedPane",.12f);g.minutes=740;Present();yield return null;
                Require(!rig.frost.root.gameObject.activeSelf,"actual noon thaw hides pane frost");yield return Capture("AshActualThawedPane",.12f);
                g.day=savedDay;g.minutes=savedMinute;zoom=4.8f;

                var shop=g.ByKey(33);var panel=shop.Find(Fixture.Panel);Stand(shop.x,shop.z-shop.d-1.15f);yield return Capture("FacadeStoreDay",.14f);
                Require(prop.passageCondition==null&&(!remnant||!remnant.gameObject.activeSelf),"stream cleanup releases old aperture");
                Require(chunks.TryGetValue(shop.id,out var store)&&store.facadeSign!=null&&!store.facadeSign.lit,"actual store day sign");var sign=store.facadeSign;
                Require(!sign.root.GetComponent<Collider>()&&!sign.root.GetComponent<Light>()&&sign.root.parent==store.storefrontLip,"sign is render-only and mounted on actual visible storefront trim");
                g.minutes=1220;Stand(panel.X-.70f,panel.Z);if(!panel.state.on)g.Act(panel,"Switch on");Stand(shop.x,shop.z-shop.d-1.15f);yield return Capture("FacadeStorePoweredNight",.15f);
                Require(shop.Power&&sign.lit,"power and night light original sign");
                Stand(panel.X-.70f,panel.Z);g.Act(panel,"Switch off");Stand(shop.x,shop.z-shop.d-1.15f);yield return Capture("FacadeStoreUnpowered",.15f);Require(!shop.Power&&!sign.lit,"actual off switch dims sign");
                Debug.Log("Facade condition smoke PASS: actual board, break, repair, streaming cleanup, daylight and powered/unpowered storefront");inRun=false;RequestOrderlyExit();yield break;
            }
            if(fixtureWearSmoke)
            {
                void Require(bool ok,string why){if(ok)return;Debug.LogError("Fixture wear smoke failed: "+why);inRun=false;RequestOrderlyExit(1);throw new System.InvalidOperationException(why);}
                var g=new Expedition{scares=false,silence=999,minutes=800};g.enemies.Clear();var h=g.ByKey(19);var fridge=h.Find(Fixture.Fridge);Require(fridge!=null&&fridge.state.stock==3,"real preexisting stocked fridge");
                g.X=g.CameraX=fridge.X+1.02f;g.Z=g.CameraZ=fridge.Z;g.Refresh(true);g.Travel(0);Enter(g);g.noticeTime=0;zoom=4.2f;yield return null;
                Require(chunks.TryGetValue(19,out var c),"Ash household chunk");var p=c.props.Find(prop=>prop.o==fridge);Require(p!=null&&p.wear!=null&&p.wear.exterior!=null&&p.wear.empty!=null,"selected physical surface and empty rub marks");
                Require(!p.wear.exterior.root.GetComponent<Collider>()&&!p.wear.empty.root.GetComponent<Collider>(),"render-only detail");
                Require(p.wear.state==FixtureWearState.Weathered&&p.content==null&&!p.wear.empty.root.gameObject.activeSelf,"closed fixture cannot reveal hidden stock");yield return Capture("FixtureWeatheredClosed",.15f);
                g.Act(fridge,"Open");Present();yield return Capture("FixtureUnsearchedOpen",.32f);Require(p.wear.state==FixtureWearState.Weathered&&p.content==null&&!p.wear.empty.root.gameObject.activeSelf,"unsearched open fixture cannot leak exact contents");
                g.Act(fridge,"Search");for(int i=0;i<100&&!fridge.state.searched;i++)g.Step(0,0,false,false,false,.05f);Present();yield return Capture("FixtureSearchedStock",.28f);
                Require(fridge.state.searched&&p.wear.state==FixtureWearState.SearchedOpen&&p.content!=null&&!p.wear.empty.root.gameObject.activeSelf,"real search reveals actual existing stock");
                fridge.state.condition=25;Present();yield return null;Require(p.wear.tier==3&&p.wear.state==FixtureWearState.SearchedOpen,"actual visible item condition tier, cabinet remains state correct");
                int qty=fridge.state.stock;for(int i=0;i<qty;i++)g.Act(fridge,"Take");Present();yield return Capture("FixtureKnownEmpty",.3f);Require(fridge.state.stock==0&&p.wear.state==FixtureWearState.EmptyOpen&&p.content==null&&p.wear.empty.root.gameObject.activeSelf,"actual emptied stock visible, no imaginary item");
                g.Act(fridge,"Close");Present();yield return Capture("FixtureSearchedClosed",.25f);Require(p.wear.state==FixtureWearState.SearchedClosed&&!p.wear.empty.root.gameObject.activeSelf,"closed door hides empty cavity");
                var exterior=p.wear.exterior.root;var empty=p.wear.empty.root;g.X=g.CameraX=h.x+46;g.Z=g.CameraZ=h.z;g.Refresh(true);g.Travel(0);Present();yield return null;Require(p.wear==null&&(!exterior||!exterior.gameObject.activeSelf)&&(!empty||!empty.gameObject.activeSelf),"unload detaches marks before pooled fixture return");
                g.X=g.CameraX=fridge.X+1.02f;g.Z=g.CameraZ=fridge.Z;g.Refresh(true);g.Travel(0);Present();yield return null;Require(chunks.TryGetValue(19,out var revisit),"actual chunk revisited");var again=revisit.props.Find(prop=>prop.o==fridge);Require(again?.wear!=null&&again.wear.state==FixtureWearState.SearchedClosed&&fridge.state.stock==0,"deterministic detail on revisit with actual retained search state");
                Debug.Log("Fixture wear smoke PASS: actual weathered, unsearched, searched stocked, emptied, closed and pooled revisit states");inRun=false;RequestOrderlyExit();yield break;
            }
            if(sceneryClearanceSmoke)
            {
                void Require(bool ok,string why){if(ok)return;Debug.LogError("Scenery clearance smoke failed: "+why);inRun=false;RequestOrderlyExit(1);throw new System.InvalidOperationException(why);}
                var g=new Expedition{scares=false,silence=999,minutes=800};g.enemies.Clear();for(int i=0;i<9;i++)if(!g.explored.Contains(i))g.explored.Add(i);
                Require(foliage.Count>50,"real decorative plants retained");foreach(var t in foliage)Require(t&&SceneryClearance.BuildingFree(g.parcels,t.position.x,t.position.z,.04f),"no decorative plant anchor in any building: "+t.position);
                var floor=g.ByKey(Parcel.Mall+400);Require(floor!=null,"Galleria upper gallery exists");var trace=LandmarkTracePlanner.Layout(floor,false)[0];g.level=floor.Level;g.X=g.CameraX=trace.x+.28f;g.Z=g.CameraZ=trace.z+.24f;g.Refresh(true);g.Travel(0);Enter(g);g.noticeTime=0;zoom=4.8f;yield return Capture("SceneryCleanMallGallery",.2f);
                Require(chunks.TryGetValue(Parcel.Mall,out var c)&&c.parcel.id==floor.id,"actual gallery streamed");Require(reedwaterCanopies.Count>0,"authored woodland canopy retained");
                Debug.Log("Scenery clearance smoke PASS: no county-building foliage anchors, real clean Mall gallery and forest retained");inRun=false;RequestOrderlyExit();yield break;
            }
            if(originAccessoriesSmoke)
            {
                void Require(bool ok,string why){if(ok)return;Debug.LogError("Origin accessories smoke failed: "+why);inRun=false;RequestOrderlyExit(1);throw new System.InvalidOperationException(why);}
                Show(ScreenMode.Character);yield return Capture("OriginOutfitsSelection",.12f);scareMode=false;
                foreach(var origin in new[]{SurvivorOrigin.Morgan,SurvivorOrigin.ClinicAide,SurvivorOrigin.RailTechnician,SurvivorOrigin.ForestSurveyor,SurvivorOrigin.Projectionist,SurvivorOrigin.FireResponder})
                {
                    selectedOrigin=origin;nameField=SurvivorBackground.Name(origin);Show(ScreenMode.New);Begin();game.enemies.Clear();game.silence=999;
                    Require(survivor.OriginAccessoriesMatch(origin)&&survivor.OriginAccessoryCount==OriginAppearance.Count(origin),"actual distinct selected rig accessories "+origin);
                    survivor.ApplyOriginLook(origin);survivor.ApplyOriginLook(origin);Require(survivor.OriginAccessoriesMatch(origin)&&survivor.OriginAccessoryCount==OriginAppearance.Count(origin),"repeat look never duplicates accessories "+origin);
                    zoom=3.6f;yield return Capture("OriginOutfit_"+origin,.15f);yield return KeyUntil(Key.H,()=>mode==ScreenMode.Record);Require(mode==ScreenMode.Record,"native survivor portrait "+origin);skillsOpen=false;yield return Capture("OriginPortrait_"+origin,.25f);
                    Show(ScreenMode.Menu);Require(survivor.OriginAccessoriesMatch(SurvivorOrigin.Morgan)&&survivor.OriginAccessoryCount==0,"menu resets original appearance cleanly");
                }
                Debug.Log("Origin accessories smoke PASS: four character rigs, origin-specific visual accessories, idempotent switches and native portraits");inRun=false;RequestOrderlyExit();yield break;
            }
            if(companionFormationSmoke)
            {
                void Require(bool ok,string why){if(ok)return;Debug.LogError("Companion formation smoke failed: "+why);inRun=false;RequestOrderlyExit(1);throw new System.InvalidOperationException(why);}
                var g=new Expedition{X=2.8f,Z=0,CameraX=2.8f,Open=false,FaceX=1,scares=false,silence=999,minutes=746};g.enemies.Clear();g.camp.claimed=true;g.camp.nextRaid=99;g.Refresh(true);
                Resident Ally(int id,float x,float z,Order order=Order.Follow){var p=g.camp.people[id];p.joined=p.seen=p.armed=p.team=true;p.escort=false;p.homeId=0;p.level=0;p.x=x;p.z=z;p.order=order;p.hunger=p.thirst=5;return p;}
                var p=Ally(0,1.32f,0);var q=Ally(2,.10f,0);Enter(g);for(int i=0;i<3;i++)g.Step(0,0,false,false,false,.05f);
                Require(g.CompanionSingleFile&&g.CompanionFormationGoal(p,out var ax,out var az)&&g.CompanionFormationGoal(q,out var bx,out var bz)&&Mathf.Abs(az)<.12f&&Mathf.Abs(bz)<.12f&&ax>bx,"distinct physical single file at actual door");yield return Capture("CompanionDoorQueue",.1f);
                g.Step(0,0,false,false,true,.05f);Require(g.Open,"normal player door interaction");bool ahead=false,behind=false;
                for(int i=0;i<40;i++){g.Step(1,-1,false,false,false,.05f);if(p.x>4.45f)ahead=true;if(q.x>4.45f){Require(ahead,"order respected");behind=true;}}
                g.Plant();for(int i=0;i<45;i++)g.Step(0,0,false,false,false,.05f);Require(ahead&&behind&&p.x>4.45f&&q.x>4.45f&&p.Gap(q.x,q.z)>.5f,"both teammates physically pass door without overlapping");Present();yield return Capture("CompanionDoorExited",.15f);
                var field=new Expedition{X=8,Z=20,CameraX=8,CameraZ=20,FaceX=1,Open=true,scares=false,silence=999,minutes=746};field.enemies.Clear();field.Refresh(true);field.obstacles.Clear();field.local.Clear();field.nearby.Clear();Enter(field);g=field;var wounded=Ally(0,8,18,Order.Attack);wounded.hp=30;wounded.bleedRate=1.35f;wounded.pistol=true;wounded.ammo=5;
                field.enemies.Add(new Infected(7991,8,25));int bandages=field.bag.Count(Item.Bandage);for(int i=0;i<8;i++)field.Step(0,0,false,false,false,.05f);
                Require(wounded.ammo==5&&wounded.order==Order.Attack&&field.CriticalFollower(wounded)&&field.bag.Count(Item.Bandage)==bandages,"critical ally declines pursuit without invented treatment");field.enemies.Clear();var threat=new Infected(7992,wounded.x+1.4f,wounded.z);field.enemies.Add(threat);float before=wounded.Gap(threat.x,threat.z);field.Step(0,0,false,false,false,.05f);
                Require(wounded.activity=="Retreating to protect wound"&&wounded.ammo==5&&wounded.Gap(threat.x,threat.z)>before,"physical wounded retreat");Present();yield return Capture("CompanionWoundedRetreat",.12f);
                Debug.Log("Companion formation smoke PASS: actual shelter single-file route, physical teammates, self-preserving wounded follower without free treatment");inRun=false;RequestOrderlyExit();yield break;
            }
            if(pumpBlackoutSmoke)
            {
                void Require(bool ok,string why){if(ok)return;Debug.LogError("Pump blackout smoke failed: "+why);inRun=false;RequestOrderlyExit(1);throw new System.InvalidOperationException(why);}
                var g=PumpBlackoutChecks.Setup(out var source,out var worker);g.CameraX=g.X;g.CameraZ=g.Z;Require(g.WaterGridReady,"actual working water grid");g.Advance(60);Require(g.waterGridIntroduced&&g.waterGridDelivered>0&&source.diesel>0,"real prior flow");g.Advance(5);Require(source.diesel<=.01f&&g.pumpBlackoutState==Expedition.BlackoutNeedsFuel,"real natural outage");Enter(g);
                yield return KeyUntil(Key.J,()=>mode==ScreenMode.Journal);Require(mode==ScreenMode.Journal,"actual blackout Chronicle");chroniclePage=true;chronicleChoice=6;yield return Capture("PumpBlackoutCall",.15f);Require(g.TrackPumpBlackout()&&g.Destination(out var x,out var z)&&Expedition.Distance(x,z,source.At(0).X,source.At(0).Z)<.02f,"map directs to actual generator");Show(ScreenMode.Play);
                yield return KeyUntil(Key.M,()=>mode==ScreenMode.Map);Require(mode==ScreenMode.Map,"actual pump map");yield return Capture("PumpBlackoutMap",.12f);Show(ScreenMode.Play);
                int points=g.MissionSkillPoints;Require(g.bag.Add(Item.Fuel),"real aid fuel");int fuel=g.bag.Count(Item.Fuel);g.selectedCamp=source.id;Require(g.WaterAction("Fuel")!="Generator fueled"&&g.bag.Count(Item.Fuel)==fuel,"remote refuel blocked");
                g.X=g.CameraX=source.X;g.Z=g.CameraZ=source.Z;g.level=0;g.Refresh(true);g.Travel(0);g.enemies.Clear();g.SelectLocal();Present();Require(g.AtCamp&&g.Current==source,"physically reached pump");Require(g.WaterAction("Fuel")=="Generator fueled"&&g.bag.Count(Item.Fuel)==fuel-1&&g.pumpBlackoutState==Expedition.BlackoutAwaitingFlow&&g.MissionSkillPoints==points,"actual paid refuel not complete until flow");
                int delivered=g.waterGridDelivered;worker.job=Duty.Rest;g.Advance(60);Require(g.waterGridDelivered==delivered,"absent operator prevents fake completion");var sink=source.house.Find(Fixture.Sink);worker.x=sink.X+1.25f;worker.z=sink.Z;worker.level=0;worker.job=Duty.Water;source.raw=source.Tank;source.water=0;g.Advance(60);Require(g.waterGridDelivered==delivered,"full raw tank prevents fake completion");
                var filter=new Installation{kind=Facility.Filter,bay=1,placed=true,worldX=source.X+6,worldZ=source.Z+4};source.sites.Add(filter);Require(g.Process(filter)=="Batch started","normal finite filter batch");g.Advance(60);Require(g.waterGridDelivered>delivered&&g.PumpBlackoutCompleted&&g.MissionSkillPoints==points+2&&!g.TrackPumpBlackout(),"real recovered water and single reward");
                yield return KeyUntil(Key.J,()=>mode==ScreenMode.Journal);Require(mode==ScreenMode.Journal,"completed relief journal");chroniclePage=true;chronicleChoice=6;yield return Capture("PumpBlackoutRestored",.15f);
                Debug.Log("Pump blackout smoke PASS: real working pump, natural outage, journal/map, physical fuel and finite restored water reward");inRun=false;RequestOrderlyExit();yield break;
            }
            if(skillPointsSmoke)
            {
                void Require(bool ok,string why){if(ok)return;Debug.LogError("Skill points smoke failed: "+why);inRun=false;RequestOrderlyExit(1);throw new System.InvalidOperationException(why);}
                var g=new Expedition{scares=false,silence=999,Open=true,X=14,Z=0,CameraX=14,CameraZ=0};g.enemies.Clear();g.Refresh(true);g.Travel(0);Enter(g);
                yield return KeyUntil(Key.E,()=>g.Kit);Require(g.Kit&&g.SkillPointsAvailable==4,"actual clinic recovery and real map discoveries earn four points: "+g.SkillPointsAvailable);
                yield return KeyUntil(Key.H,()=>mode==ScreenMode.Record);Require(mode==ScreenMode.Record,"native survivor key");skillsOpen=true;yield return Capture("SkillPointsBefore",.15f);
                int xp=g.SkillXP(PlayerSkill.Trailcraft);Require(g.TrainTalent(PlayerSkill.Trailcraft)&&g.TalentRank(PlayerSkill.Trailcraft)==1&&g.SkillPointsAvailable==1&&g.SkillXP(PlayerSkill.Trailcraft)==xp,"actual develop handler spends exactly three, preserves XP");
                Require(Mathf.Abs(g.GatherMultiplier-.96f)<.001f&&Mathf.Abs(g.QuietFootMultiplier-.96f)<.001f&&!g.TrainTalent(PlayerSkill.Trailcraft),"bounded meaningful talent and no overspending");yield return Capture("SkillPointsDeveloped",.15f);
                bool oldLanguage=prefs.vi;prefs.vi=true;yield return Capture("SkillPointsVietnamese",.15f);prefs.vi=oldLanguage;
                string path=Path.Combine(output,"skillpoints-smoke-save.json");try{Require(SaveSlots.Write(path,g),"synthetic skill save");var loaded=SaveSlots.Read(path);Require(loaded!=null&&loaded.SkillPointsAvailable==1&&loaded.TalentRank(PlayerSkill.Trailcraft)==1,"points and spend persist");}finally{if(File.Exists(path))File.Delete(path);}
                Debug.Log("Skill points smoke PASS: actual clinic/map awards, survivor panel, bounded talent purchase, Vietnamese UI and save persistence");inRun=false;RequestOrderlyExit();yield break;
            }
            if(characterOriginsSmoke)
            {
                void Require(bool ok,string why){if(ok)return;Debug.LogError("Character origins smoke failed: "+why);inRun=false;RequestOrderlyExit(1);throw new System.InvalidOperationException(why);}
                Show(ScreenMode.Character);characterPage=0;yield return Capture("CharacterSelection",.15f);characterPage=1;yield return Capture("CharacterSelectionPageTwo",.15f);bool oldLanguage=prefs.vi;prefs.vi=true;yield return Capture("CharacterSelectionPageTwoVietnamese",.15f);characterPage=0;yield return Capture("CharacterSelectionVietnamese",.15f);prefs.vi=oldLanguage;scareMode=false;
                foreach(var origin in new[]{SurvivorOrigin.Morgan,SurvivorOrigin.ClinicAide,SurvivorOrigin.RailTechnician,SurvivorOrigin.ForestSurveyor,SurvivorOrigin.Projectionist,SurvivorOrigin.FireResponder})
                {
                    selectedOrigin=origin;nameField=SurvivorBackground.Name(origin);Show(ScreenMode.New);Begin();var characterRun=game;characterRun.enemies.Clear();characterRun.silence=999;
                    Require(characterRun.Origin==origin&&characterRun.callsign==SurvivorBackground.Name(origin)&&characterRun.Stage==0&&characterRun.HasPersonalStory,"actual new game identity "+origin);
                    Require(characterRun.TrackPersonalStory()&&characterRun.Destination(out _,out _)&&!characterRun.ShowClinicTargetLabel,"personal story uses correctly labelled real map destination "+origin);yield return Capture("Character_"+origin,.12f);
                    yield return KeyUntil(Key.J,()=>mode==ScreenMode.Journal);Require(mode==ScreenMode.Journal,"real personal notebook shortcut "+origin);personalPage=true;yield return Capture("CharacterStory_"+origin,.12f);Show(ScreenMode.Menu);
                }
                selectedOrigin=SurvivorOrigin.ClinicAide;nameField=SurvivorBackground.Name(selectedOrigin);Show(ScreenMode.New);Begin();var g=game;g.enemies.Clear();g.silence=999;g.TrackPersonalStory();
                void At(float x,float z,int level=0){g.X=g.CameraX=x;g.Z=g.CameraZ=z;g.level=level;g.Refresh(true);g.Travel(0);g.Plant();g.enemies.Clear();Present();}
                void Use(Fitting o,string action){Require(o!=null,"actual story fixture");At(o.X,o.Z-.65f,o.house.Level);g.Act(o,action);g.Progress();}
                var mercy=g.ByKey(Parcel.Mercy);var ward=mercy.above;var pharmacy=ward.Find(Fixture.Medicine);
                Use(mercy.Find(Fixture.Note),"Inspect");Require(g.PersonalStoryStage==1&&g.staffPass,"Mara reads real admissions note");
                Use(ward.Find(Fixture.Panel),"Switch on");Use(pharmacy,"Release");Require(g.PersonalStoryStage==2&&g.pharmacyOpened,"Mara opens real powered pharmacy");
                if(!pharmacy.state.open)Use(pharmacy,"Open");Use(pharmacy,"Search");for(int i=0;i<80;i++){g.Step(0,0,false,false,false,.05f);g.Progress();}
                Require(pharmacy.state.searched,"actual timed search");Use(pharmacy,"Take");Require(g.PersonalStoryStage==3&&g.bag.Count(Item.Kit)==1&&!g.FilePersonalStory(),"finite medical kit, no remote personal report");
                At(0,0);int before=g.MissionSkillPoints;Require(g.FilePersonalStory()&&g.PersonalStoryCompleted&&!g.FilePersonalStory()&&g.MissionSkillPoints==before+3,"completed real personal story adds exactly three skill points once");
                yield return KeyUntil(Key.J,()=>mode==ScreenMode.Journal);Require(mode==ScreenMode.Journal,"completed personal journal");personalPage=true;yield return Capture("CharacterStoryCompleted",.15f);
                string path=Path.Combine(output,"character-smoke-save.json");try{Require(SaveSlots.Write(path,g),"synthetic character save");var loaded=SaveSlots.Read(path);Require(loaded!=null&&loaded.Origin==SurvivorOrigin.ClinicAide&&loaded.PersonalStoryCompleted&&loaded.skillPersonalStoryRewarded&&!loaded.FilePersonalStory(),"character and personal rewards survive save/load");}finally{if(File.Exists(path))File.Delete(path);}
                void BeginOrigin(SurvivorOrigin origin)
                {
                    Show(ScreenMode.Menu);selectedOrigin=origin;nameField=SurvivorBackground.Name(origin);Show(ScreenMode.New);Begin();g=game;g.enemies.Clear();g.silence=999;g.TrackPersonalStory();
                }
                void FinishOrigin(string label)
                {
                    At(0,0);int earned=g.MissionSkillPoints;Require(g.FilePersonalStory()&&g.PersonalStoryCompleted&&!g.FilePersonalStory()&&g.MissionSkillPoints==earned+3,label+" completed once and credited real points");
                }
                void SearchAndTake(Fitting o)
                {
                    if(!o.state.open)Use(o,"Open");Use(o,"Search");for(int i=0;i<80;i++){g.Step(0,0,false,false,false,.05f);g.Progress();}Require(o.state.searched,"real finite container search");Use(o,"Take");
                }
                BeginOrigin(SurvivorOrigin.RailTechnician);var yard=g.ByKey(RailYard.Id);var freight=yard.items.Find(o=>o.id==RailYard.Cache);
                Use(yard.Find(Fixture.Note),"Inspect");Require(g.PersonalStoryStage==1,"Eli reads actual manifest");Use(yard.Find(Fixture.Panel),"Switch on");Use(g.RailSignal,"Test freight signal");Require(g.PersonalStoryStage==2&&g.SignalLive,"Eli restores physical freight signal");Use(freight,"Release");SearchAndTake(freight);Require(g.PersonalStoryStage==3&&g.bag.Count(Item.Fuel)==1,"Eli takes actual fuel reserve");FinishOrigin("Eli");
                yield return KeyUntil(Key.J,()=>mode==ScreenMode.Journal);Require(mode==ScreenMode.Journal,"Eli completed journal");personalPage=true;yield return Capture("EliStoryCompleted",.12f);
                BeginOrigin(SurvivorOrigin.ForestSurveyor);Use(g.ByKey(Reedwater.Cabin).Find(Fixture.Note),"Inspect");Require(g.PersonalStoryStage==1,"Noa reads ranger notebook");
                At(Reedwater.PierStart+.72f,Reedwater.Z);g.Progress();Require(g.PersonalStoryStage==2,"Noa physically surveys boardwalk");var node=ForestGoods.All[0];bool reachable=false;
                for(int n=0;n<12&&!reachable;n++){float angle=n*.523599f;At(node.x+.65f*Mathf.Cos(angle),node.z+.65f*Mathf.Sin(angle));reachable=!g.obstacles.Exists(z=>z.Overlaps(g.X,g.Z))&&g.Clear(g.X,g.Z,node.x,node.z)&&g.inside==null&&!g.ShoreWading&&g.ForestPrompt.Length>0;}
                Require(reachable,"Noa reaches actual herb patch");g.Step(0,0,false,false,true,.016f);Require(g.ForestBusy,"real timed gathering starts");g.Step(1,0,false,false,false,.05f);Require(g.PersonalStoryStage==2&&g.bag.Count(Item.Herbs)==0,"cancelled gathering does not advance");
                At(g.X,g.Z);g.Step(0,0,false,false,true,.016f);for(int i=0;i<80;i++){g.Step(0,0,false,false,false,.05f);g.Progress();}Require(g.PersonalStoryStage==3&&g.bag.Count(Item.Herbs)==2&&!g.ForestNodeReady(0),"Noa harvests finite actual herbs");FinishOrigin("Noa");
                yield return KeyUntil(Key.J,()=>mode==ScreenMode.Journal);Require(mode==ScreenMode.Journal,"Noa completed journal");personalPage=true;yield return Capture("NoaStoryCompleted",.12f);
                BeginOrigin(SurvivorOrigin.Morgan);var school=g.ByKey(Parcel.School);var upper=school.above;
                var schoolKey=school.items.Find(o=>o.label==Parcel.ClassFile);
                var classGate=upper.items.Find(o=>o.label=="Class 2B barricade");var studentDesk=upper.items.Find(o=>o.label=="Student desk");
                Use(classGate,"Release");Require(classGate.state.locked&&g.PersonalStoryStage==0,"Morgan locked classroom cannot skip key");
                Use(schoolKey,"Inspect");Require(g.classKey&&g.PersonalStoryStage==1,"Morgan reads real key file");
                Use(classGate,"Release");Require(!classGate.state.locked&&g.PersonalStoryStage==2,"Morgan releases actual classroom");
                At(studentDesk.X,studentDesk.Z-.65f,upper.Level);Require(g.PersonalStoryStage==2,"Morgan mere arrival does not advance");
                if(!studentDesk.state.open && System.Linq.Enumerable.Contains(studentDesk.Actions(g),"Open"))Use(studentDesk,"Open");
                Use(studentDesk,"Search");for(int i=0;i<80;i++){g.Step(0,0,false,false,false,.05f);g.Progress();}
                Require(studentDesk.state.searched&&g.PersonalStoryStage==3&&!g.FilePersonalStory(),"Morgan searches actual classroom desk, no remote report");
                yield return Capture("MorganClassroomSearch",.12f);FinishOrigin("Morgan");
                yield return KeyUntil(Key.J,()=>mode==ScreenMode.Journal);Require(mode==ScreenMode.Journal,"Morgan completed journal");personalPage=true;yield return Capture("MorganStoryCompleted",.12f);
                try{Require(SaveSlots.Write(path,g),"synthetic Morgan save");var loaded=SaveSlots.Read(path);Require(loaded!=null&&loaded.Origin==SurvivorOrigin.Morgan&&loaded.PersonalStoryCompleted&&loaded.skillPersonalStoryRewarded&&!loaded.FilePersonalStory(),"Morgan personal rewards persist without duplicate");}finally{if(File.Exists(path))File.Delete(path);}
                BeginOrigin(SurvivorOrigin.Projectionist);var cinema=g.ByKey(Parcel.Cinema);var booth=cinema.above;
                var shutter=cinema.items.Find(o=>o.label==Parcel.ScreenGate);var control=booth.items.Find(o=>o.label==Parcel.CinemaControl);
                var stageCase=cinema.items.Find(o=>o.label=="Stage supplies");
                Use(control,"Inspect");Require(!g.cinemaProjection&&g.PersonalStoryStage==0,"Inez cannot skip register or power");
                Use(cinema.items.Find(o=>o.label==Parcel.CinemaLedger),"Inspect");Require(g.cinemaLedger&&g.PersonalStoryStage==1,"Inez reads true register");
                Use(shutter,"Release");Require(shutter.state.locked&&g.PersonalStoryStage==1,"actual shutter gated by power");
                Use(booth.Find(Fixture.Panel),"Switch on");Use(control,"Inspect");Require(g.cinemaProjection&&g.PersonalStoryStage==2,"Inez restores actual projector");
                Use(shutter,"Release");SearchAndTake(stageCase);Require(g.PersonalStoryStage==3&&g.bag.Count(Item.Torch)==1,"Inez recovers finite stage torch");
                yield return Capture("InezRegentStage",.12f);FinishOrigin("Inez");
                yield return KeyUntil(Key.J,()=>mode==ScreenMode.Journal);Require(mode==ScreenMode.Journal,"Inez completed journal");personalPage=true;yield return Capture("InezStoryCompleted",.12f);
                BeginOrigin(SurvivorOrigin.FireResponder);var fireStation=g.ByKey(Parcel.FireStation);var tower=fireStation.above;
                var manifold=fireStation.items.Find(o=>o.label==Parcel.WaterManifold);var dorm=tower.items.Find(o=>o.label==Parcel.Dormitory);var rescueTools=tower.items.Find(o=>o.label=="Rescue tools");
                Use(manifold,"Charge water main");Require(!g.fireWaterOnline&&g.PersonalStoryStage==0,"Calder cannot bypass actual power");
                Use(fireStation.Find(Fixture.Note),"Inspect");Require(g.fireCrewCall&&g.PersonalStoryStage==1,"Calder reads true dispatch");
                Use(dorm,"Release");Require(dorm.state.locked&&g.PersonalStoryStage==1,"real tower gate awaits water");
                Use(fireStation.Find(Fixture.Panel),"Switch on");Use(manifold,"Charge water main");Require(g.fireWaterOnline&&g.PersonalStoryStage==2,"Calder restores real water main");
                Use(dorm,"Release");SearchAndTake(rescueTools);Require(g.PersonalStoryStage==3&&g.bag.Count(Item.Hammer)==1,"Calder recovers finite rescue tool");
                yield return Capture("CalderStationTower",.12f);FinishOrigin("Calder");
                yield return KeyUntil(Key.J,()=>mode==ScreenMode.Journal);Require(mode==ScreenMode.Journal,"Calder completed journal");personalPage=true;
                prefs.vi=true;yield return Capture("CalderStoryCompletedVietnamese",.12f);prefs.vi=oldLanguage;
                try{Require(SaveSlots.Write(path,g),"synthetic Calder save");var loaded=SaveSlots.Read(path);Require(loaded!=null&&loaded.Origin==SurvivorOrigin.FireResponder&&loaded.PersonalStoryCompleted&&loaded.skillPersonalStoryRewarded&&!loaded.FilePersonalStory(),"new origin and reward persist");}finally{if(File.Exists(path))File.Delete(path);}
                Debug.Log("Character origins smoke PASS: six-option paginated menu and all six actual location-action story chains, finite rewards and save");inRun=false;RequestOrderlyExit();yield break;
            }
            if(courierDistressSmoke)
            {
                void Require(bool ok,string why){if(ok)return;Debug.LogError("Courier distress smoke failed: "+why);inRun=false;RequestOrderlyExit(1);throw new System.InvalidOperationException(why);}
                var g=new Expedition{scares=false,silence=999,minutes=740,transmitted=true};g.enemies.Clear();for(int i=0;i<9;i++)if(!g.explored.Contains(i))g.explored.Add(i);g.camp.claimed=true;g.camp.nextRaid=99;
                var h=g.ByKey(87);g.X=h.x;g.Z=h.z;g.Refresh(true);g.Establish();var dest=g.Current;Require(dest.id==87,"real second property");dest.nextRaid=99;
                g.selectedCamp=0;g.X=6;g.Z=0;g.Refresh(true);g.Travel(0);var p=g.camp.people[0];p.joined=p.seen=true;p.homeId=0;p.x=5.65f;p.z=0;p.hunger=p.thirst=5;
                Require(g.locker.Add(Item.Water,2)&&g.DispatchCourier(p,dest.id,Item.Water,2)=="Courier dispatched","paid physical supply dispatch");g.Advance(15);p.hp=55;g.X=g.CameraX=-110;g.Z=g.CameraZ=60;g.Refresh(true);g.enemies.Add(new Infected(9920,p.x+.5f,p.z));g.Advance(5);g.Progress();
                Require(p.hp<55&&p.bleedRate>0&&p.courier.returning&&p.courierIncident==Expedition.CourierNeedsAid&&p.courierIncidentKnown,"actual injury, retreat and heard distress");Enter(g);
                yield return KeyUntil(Key.J,()=>mode==ScreenMode.Journal);Require(mode==ScreenMode.Journal,"native journal");chroniclePage=true;chronicleChoice=5;yield return Capture("CourierDistressJournal",.15f);
                Require(g.TrackCourierIncident()&&g.Destination(out var x,out var z)&&Mathf.Abs(x-p.x)<.01f,"live bearer");Show(ScreenMode.Play);
                yield return KeyUntil(Key.M,()=>mode==ScreenMode.Map);Require(mode==ScreenMode.Map,"native map");yield return Capture("CourierDistressMap",.15f);Show(ScreenMode.Play);
                Require(g.TreatCourierMission()=="Approach the wounded courier","no remote treatment");g.enemies.Clear();g.X=g.CameraX=p.x+.65f;g.Z=g.CameraZ=p.z;g.Refresh(true);g.Travel(0);Present();int before=g.bag.Count(Item.Bandage);Require(before>0&&g.TreatCourierMission()=="Courier stabilized"&&g.bag.Count(Item.Bandage)==before-1&&p.bleedRate==0,"actual local treatment consumed one bandage");
                yield return Capture("CourierDistressTreated",.15f);g.locker.limit=0;g.Advance(105);Require(p.courier.Active&&p.courier.amount==2,"full origin retains original cargo");g.locker.limit=90;g.Advance(35);Require(!p.courier.Active&&p.courierIncident==Expedition.CourierReturned&&g.locker.Count(Item.Water)==2&&dest.stores.Count(Item.Water)==0,"physical safe return exact original cargo");
                yield return KeyUntil(Key.J,()=>mode==ScreenMode.Journal);Require(mode==ScreenMode.Journal,"native completed journal");chroniclePage=true;chronicleChoice=5;yield return Capture("CourierDistressReturned",.12f);
                Debug.Log("Courier distress smoke PASS: real dispatch/injury, map/journal, treatment and finite return cargo");inRun=false;RequestOrderlyExit();yield break;
            }
            if(landmarkTracesSmoke)
            {
                void Require(bool ok,string why){if(ok)return;Debug.LogError("Landmark traces smoke failed: "+why);inRun=false;RequestOrderlyExit(1);throw new System.InvalidOperationException(why);}
                var g=new Expedition{scares=false,silence=999,minutes=800};g.enemies.Clear();for(int i=0;i<9;i++)if(!g.explored.Contains(i))g.explored.Add(i);bool oldEconomy=economy;economy=false;
                int[] ids={Parcel.Police,Parcel.PoliceFloor,Parcel.Mercy,Parcel.WardFloor,Parcel.School,Parcel.School+400,Parcel.Mall,Parcel.Mall+400};
                foreach(int id in ids)
                {
                    var h=g.ByKey(id);Require(h!=null&&LandmarkTracePlanner.Supports(h),"real landmark floor "+id);var layout=LandmarkTracePlanner.Layout(h,false);Require(layout.Count==3,"bounded three actual clusters "+id);var a=layout[0];int fixtureCount=h.items.Count;
                    g.level=h.Level;g.X=g.CameraX=a.x+.28f;g.Z=g.CameraZ=a.z+.24f;g.Refresh(true);g.Travel(0);Enter(g);g.noticeTime=0;zoom=4.8f;yield return null;yield return null;
                    int chunkKey=h.below?.id??h.id;Require(chunks.TryGetValue(chunkKey,out var c)&&c.parcel.id==id&&c.decay!=null&&c.detailed,"actual detailed floor streamed "+id+" key="+chunkKey+" level="+g.level);
                    int all=0,visible=0;foreach(var t in c.decay.roots)
                    {
                        if(!t||!(t.name.StartsWith("Police •")||t.name.StartsWith("Mercy •")||t.name.StartsWith("Willow •")||t.name.StartsWith("Galleria •")))continue;
                        all++;if(t.gameObject.activeInHierarchy)visible++;
                        Require(t.GetComponent<Collider>()==null&&t.GetComponent<MeshRenderer>()!=null,"visual only trace mesh "+id);
                    }
                    Require(all==3&&visible>0&&h.items.Count==fixtureCount,"room-visible traces with unchanged fixtures "+id+" all="+all+" visible="+visible);yield return Capture("LandmarkTrace_"+id,.16f);
                }
                economy=oldEconomy;Debug.Log("Landmark traces smoke PASS: eight real floors, bounded distinct visual traces and unchanged interactions");inRun=false;RequestOrderlyExit();yield break;
            }
            if(streetTracesSmoke)
            {
                void Require(bool ok,string why){if(ok)return;Debug.LogError("Street traces smoke failed: "+why);inRun=false;RequestOrderlyExit(1);throw new System.InvalidOperationException(why);}
                var g=new Expedition{X=-60,Z=0,CameraX=-60,CameraZ=0,scares=false,silence=999,minutes=800};g.enemies.Clear();for(int i=0;i<9;i++)if(!g.explored.Contains(i))g.explored.Add(i);bool oldEconomy=economy;economy=false;g.Refresh(true);Enter(g);g.noticeTime=0;RefreshStreetTraces();yield return null;
                Require(streetTraces.Count>0&&streetTraces.Count<=StreetTracePlanner.FullCap,"nearby bounded Ash street debris");foreach(var t in streetTraces.Values)Require(t.root&&t.root.GetComponent<Collider>()==null&&t.mesh,"visual-only street mesh");
                if(streetTraces.TryGetValue(104056,out var tape)&&tape.root){g.X=g.CameraX=tape.root.position.x+.8f;g.Z=g.CameraZ=tape.root.position.z;zoom=4.4f;g.Refresh(true);g.Travel(0);Present();RefreshStreetTraces();}
                yield return Capture("StreetTracesAsh",.15f);
                g.X=g.CameraX=-100;g.Z=g.CameraZ=218;g.Refresh(true);g.Travel(0);Present();RefreshStreetTraces();Require(streetTraces.Count>StreetTracePlanner.EconomyCap&&streetTraces.Count<=StreetTracePlanner.FullCap,"dense high quality remains bounded");
                var first=new System.Collections.Generic.HashSet<int>(streetTraces.Keys);economy=true;RefreshStreetTraces();Require(streetTraces.Count<=StreetTracePlanner.EconomyCap,"economy cap and retirement");economy=false;RefreshStreetTraces();Require(first.SetEquals(streetTraces.Keys),"quality restoration same deterministic identities");
                g.X=g.CameraX=-20;g.Z=g.CameraZ=145;g.Refresh(true);g.Travel(0);Present();RefreshStreetTraces();Require(!first.Overlaps(streetTraces.Keys),"far detail retired");
                g.X=g.CameraX=-100;g.Z=g.CameraZ=218;g.Refresh(true);g.Travel(0);Present();RefreshStreetTraces();Require(first.SetEquals(streetTraces.Keys),"revisit exact original identities");yield return Capture("StreetTracesRevisit",.15f);
                economy=oldEconomy;Debug.Log("Street traces smoke PASS: bounded streamed environmental debris, quality toggle, retirement and deterministic return");inRun=false;RequestOrderlyExit();yield break;
            }
            if(vietnameseSmoke)
            {
                void Require(bool ok,string why){if(ok)return;Debug.LogError("Vietnamese smoke failed: "+why);inRun=false;RequestOrderlyExit(1);throw new System.InvalidOperationException(why);}
                bool original=prefs.vi;prefs.vi=false;Show(ScreenMode.Menu);yield return null;yield return Capture("LanguageEnglishMenu",.1f);
                Require(Tr("New game")=="New game","untouched English menu string");ToggleLanguage();Require(prefs.vi&&Tr("New game")!="New game","real menu toggle and translation");
                yield return Capture("LanguageVietnameseMenu",.15f);Require(vietnameseFont!=null&&vietnameseFont.HasCharacter('ệ')&&vietnameseFont.HasCharacter('ứ'),"embedded Vietnamese accented font available");
                float previousType=prefs.type;prefs.type=1.18f;
                var shortFit=FitLabel("Nhiệm vụ đã hoàn thành • Lưu bản ghi và kiểm tra khu vực còn lại",22,92,20);
                Require(shortFit.Shortened&&shortFit.Value.EndsWith("…")&&FitsLabel(shortFit.Value,shortFit.Size,shortFit.Wrap,92,20),"actual measured Vietnamese long label fits both narrow axes");
                var paragraph=FitLabel("Đã mở cửa trước.\nKiểm tra những người sống sót và ghi lại câu chuyện.",18,330,90);
                Require(!paragraph.Shortened&&FitsLabel(paragraph.Value,paragraph.Size,paragraph.Wrap,330,90),"actual multiline text fits without losing content");
                Require(FieldJournalLayout.FullActionTop+FieldJournalLayout.FullActionHeight<FieldJournalLayout.FooterTop,"journal full-width action and map footer never overlap");
                var g=new Expedition{Kit=true,Done=true,rested=true,transmitted=true,pump=true,scares=false,silence=999};g.enemies.Clear();g.bag.Add(Item.RifleAmmo,4);Enter(g);
                yield return KeyUntil(Key.Tab,()=>mode==ScreenMode.Pack);Require(mode==ScreenMode.Pack,"actual pack shortcut");yield return Capture("LanguageVietnamesePack",.15f);Show(ScreenMode.Play);
                yield return KeyUntil(Key.J,()=>mode==ScreenMode.Journal);Require(mode==ScreenMode.Journal,"actual journal shortcut");chroniclePage=true;chronicleChoice=0;
                Require(Tr(Expedition.CampaignTitle(5))!=Expedition.CampaignTitle(5),"new campaign localization");yield return Capture("LanguageVietnameseJournal",.15f);prefs.type=previousType;Show(ScreenMode.Play);
                yield return KeyUntil(Key.M,()=>mode==ScreenMode.Map);Require(mode==ScreenMode.Map,"actual map shortcut");yield return Capture("LanguageVietnameseMap",.15f);Show(ScreenMode.Play);
                var school=g.ByKey(Parcel.School+400);Require(Tr(school.name)!=school.name&&Tr(school.Wing(1))!=school.Wing(1)&&Tr(school.clue)!=school.clue,"actual school floor, room, clue translations");
                g.callsign="Clinic";g.marks.Add(new Mark{x=5,z=5,text="Shelter",labelKind=2});g.pin=g.marks.Count-1;
                Require(g.HasCustomPin&&g.Objective=="Shelter"&&Tr("Shelter")!="Shelter"&&Bearing().Contains("ĐB"),"custom name is raw while game label and compass direction translate");
                Show(ScreenMode.Map);yield return Capture("LanguageVietnameseCustomPin",.15f);
                Show(ScreenMode.Record);yield return Capture("LanguageVietnameseCallsign",.15f);
                Show(ScreenMode.Journal);fieldLeadsOpen=true;yield return Capture("LanguageVietnameseFieldLeads",.15f);
                g.pin=-1;Show(ScreenMode.Play);ToggleLanguage();Require(!prefs.vi&&Tr("New game")=="New game","switch back to English without changing game state");prefs.vi=original;
                Debug.Log("Vietnamese localization smoke PASS: real menu toggle, embedded accented glyphs, native pack/journal/map, actual world labels and raw user names, unchanged English");inRun=false;RequestOrderlyExit();yield break;
            }
            if(fieldArsenalSmoke)
            {
                void Require(bool ok,string why){if(ok)return;Debug.LogError("Field arsenal smoke failed: "+why);inRun=false;RequestOrderlyExit(1);throw new System.InvalidOperationException(why);}
                var g=new Expedition{X=-96,Z=60,CameraX=-96,CameraZ=60,minutes=760,scares=false,silence=999};g.enemies.Clear();for(int n=0;n<9;n++)if(!g.explored.Contains(n))g.explored.Add(n);
                Require(g.bag.Add(Item.Rifle)&&g.bag.Add(Item.RifleAmmo,7)&&g.bag.Add(Item.SignalCharge,2),"finite inventory fixture");g.Refresh(true);Enter(g);
                yield return KeyUntil(Key.Tab,()=>mode==ScreenMode.Pack);Require(mode==ScreenMode.Pack,"actual pack key");yield return Capture("FieldArsenalInventory",.15f);
                Require(g.RecoverRifle(),"collect distinct rifle once");Show(ScreenMode.Play);yield return KeyUntil(Key.Digit4,()=>g.RifleDrawn||g.switching>0);
                for(int i=0;i<180&&(!g.RifleDrawn||g.switching>0);i++)yield return null;
                Require(g.RifleDrawn&&!g.pistolDrawn&&g.switching==0,"actual rifle key draws distinct gun and finishes switch");yield return KeyUntil(Key.R,()=>g.reloading>0||g.rifleRounds>0);
                Require(g.reloading>0||g.rifleRounds>0,"actual reload started: switch="+g.switching+" ammo="+g.bag.Count(Item.RifleAmmo));
                for(int i=0;i<240&&g.rifleRounds==0;i++)yield return null;
                Require(g.rifleRounds==Expedition.RifleCapacity&&g.bag.Count(Item.RifleAmmo)==3&&g.rounds==6,"actual reload key consumes independent ammo: loaded="+g.rifleRounds+" reserve="+g.bag.Count(Item.RifleAmmo)+" pistol="+g.rounds);yield return Capture("FieldArsenalRifle",.15f);
                Infected far=null;for(int i=0;i<24&&far==null;i++)
                {float a=i*Mathf.PI/12,x=g.X+17*Mathf.Cos(a),z=g.Z+17*Mathf.Sin(a);if(Mathf.Abs(x)<County.Edge-1&&Mathf.Abs(z)<County.Edge-1&&g.Clear(g.X,g.Z,x,z))far=new Infected(9931,x,z){level=0,stagger=120};}
                Require(far!=null,"open game-range sight line fixture");g.enemies.Add(far);yield return KeyUntil(Key.Space,()=>g.rifleRounds<Expedition.RifleCapacity);
                Require(far.hp<=0&&g.rifleRounds==3&&g.rounds==6,"real attack input and rifle-only ammo economy");
                for(int i=0;i<240&&g.weaponDelay>0;i++)yield return null;
                float tx=g.X,tz=g.Z+5;Require(g.Clear(g.X,g.Z,tx,tz),"open pulse target fixture");var pulseTarget=new Infected(9932,tx,tz){stagger=120};g.enemies.Add(pulseTarget);
                var mouse=InputSystem.AddDevice<Mouse>();smokeMouse=mouse;Present();var p=view.WorldToScreenPoint(new Vector3(tx,FloorHeight+.03f,tz));InputSystem.QueueStateEvent(mouse,new MouseState{position=new Vector2(p.x,p.y)});yield return null;
                yield return KeyUntil(Key.U,()=>g.bag.Count(Item.SignalCharge)<2);Require(g.bag.Count(Item.SignalCharge)==1&&g.chargeFlash>0&&pulseTarget.hp<65,"actual fictional signal pulse input, one item consumed");
                yield return Capture("FieldArsenalSignalPulse",.05f);Debug.Log("Field arsenal smoke PASS: actual pack, rifle draw/reload/attack, separate ammunition and fictional pulse input");inRun=false;RequestOrderlyExit();yield break;
            }
            if(ambienceSmoke)
            {
                void Require(bool ok,string why){if(ok)return;Debug.LogError("Ambient smoke failed: "+why);inRun=false;RequestOrderlyExit(1);throw new System.InvalidOperationException(why);}
                var g=new Expedition{X=-90,Z=49,CameraX=-90,CameraZ=49,day=1,minutes=455,scares=false,silence=999};g.enemies.Clear();Enter(g);
                sounds.Tick(false);Require(sounds.Ambience.Rain>.145f&&sounds.Ambience.Roof==0,"exposed rain layer");yield return Capture("AmbienceOutdoorRain",.15f);
                g.X=g.CameraX=0;g.Z=g.CameraZ=0;g.Refresh(true);g.Travel(0);Present();sounds.Tick(false);
                Require(sounds.Ambience.Rain<.05f&&sounds.Ambience.Roof>0,"distinct sheltered roof rain");yield return Capture("AmbienceShelteredRain",.15f);
                g.X=g.CameraX=-90;g.Z=g.CameraZ=49;g.minutes=1200;g.Refresh(true);g.Travel(0);Present();sounds.Tick(false);
                Require(sounds.Ambience.NightLife>0&&sounds.Ambience.Rain==0,"dry night ambient layer");yield return Capture("AmbienceNight",.15f);
                sounds.Tick(true);Require(sounds.Ambience.NightLife==0&&sounds.Ambience.Wind==0,"pause mutes ambient layers");
                Debug.Log("Contextual ambience smoke PASS: outdoor rain, roof rain, dry night and pause");inRun=false;RequestOrderlyExit();yield break;
            }
            if(apocalypseDetailSmoke)
            {
                void Require(bool ok,string why){if(ok)return;Debug.LogError("Apocalypse detail smoke failed: "+why);inRun=false;RequestOrderlyExit(1);throw new System.InvalidOperationException(why);}
                var g=new Expedition{day=1,minutes=820,scares=false,silence=999};g.enemies.Clear();var h=g.ByKey(19);Require(h!=null&&h.zone==3,"Dale apartment identity");
                g.X=g.CameraX=h.x-2;g.Z=g.CameraZ=h.z-h.d-1;g.Refresh(true);g.Travel(0);Enter(g);g.noticeTime=0;yield return null;yield return null;
                Require(chunks.TryGetValue(h.id,out var c)&&c.detailed&&c.decay!=null,"detailed Ash chunk streamed");
                Require(c.decay.roots.Exists(t=>t&&t.name=="Ash terraces mural"),"authored graffiti rendered");
                Require(c.decay.roots.Exists(t=>t&&t.name=="Damp plaster and rust")&&c.decay.roots.Exists(t=>t&&t.name=="Doorstep litter"),"wall and doorstep decay meshes");
                Require(c.decay.lamp!=null&&ApocalypseLook.LampCondition(h.id)==1,"damaged porch lamp created");
                g.minutes=820;Present();yield return Capture("AshTerracesDay",.2f);
                var panel=h.Find(Fixture.Panel);Require(panel!=null,"real local power panel");panel.state.on=true;g.minutes=1200;
                float flashPref=prefs.flash;prefs.flash=1;float lo=999,hi=-1;for(int i=0;i<96;i++){clock=i*.05f;UpdateDecayLighting(c,false);lo=Mathf.Min(lo,c.decay.lamp.intensity);hi=Mathf.Max(hi,c.decay.lamp.intensity);}
                Require(hi-lo>.25f,"slow flicker varies with real power");Present();yield return Capture("AshTerracesNight",.25f);
                panel.state.on=false;UpdateDecayLighting(c,false);Require(!c.decay.lamp.enabled&&c.decay.lamp.intensity==0,"cut power actually disables lamp");
                prefs.flash=flashPref;g.X=g.CameraX=h.x;g.Z=g.CameraZ=h.z;g.Refresh(true);g.Travel(0);Present();yield return Capture("AshTerracesInterior",.25f);
                Debug.Log("Apocalypse detail smoke PASS: deterministic streamed graffiti, weathered walls, household debris, power-sensitive lights");inRun=false;RequestOrderlyExit();yield break;
            }
            if(storyCampaignSmoke)
            {
                void Require(bool ok,string why){if(ok)return;Debug.LogError("Story campaign smoke failed: "+why);inRun=false;RequestOrderlyExit(1);throw new System.InvalidOperationException(why);}
                void At(Expedition g,float x,float z,int level=0){g.level=level;g.X=g.CameraX=x;g.Z=g.CameraZ=z;g.Refresh(true);g.Travel(0);g.Progress();Present();}
                void Use(Expedition g,Fitting o,string verb){Require(o!=null,"fixture exists for "+verb);At(g,o.X,o.Z-.62f,o.house.Level);g.Act(o,verb);g.Progress();}
                var g=new Expedition{Kit=true,Done=true,rested=true,transmitted=true,pump=true,scares=false,silence=999};g.enemies.Clear();Enter(g);Require(g.CampaignChapter==5,"sequel begins after original tutorial");
                yield return KeyUntil(Key.J,()=>mode==ScreenMode.Journal);Require(mode==ScreenMode.Journal,"real journal key");chroniclePage=true;chronicleChoice=0;yield return Capture("StoryFirstChapter",.15f);Show(ScreenMode.Play);
                var dispatchParcel=g.ByKey(Parcel.PoliceFloor);Use(g,dispatchParcel.Find(Fixture.Radio),"Broadcast");Require(g.CampaignChapter==5,"unpowered dispatch blocks progression");
                Use(g,dispatchParcel.Find(Fixture.Panel),"Switch on");Use(g,dispatchParcel.Find(Fixture.Radio),"Broadcast");Require(g.CampaignChapter==6,"powered dispatch advances");
                Use(g,g.ByKey(Parcel.FireStation).Find(Fixture.Note),"Inspect");Require(g.CampaignChapter==7,"incident log advances");
                var rail=g.ByKey(RailYard.Id);Use(g,rail.Find(Fixture.Note),"Inspect");Use(g,rail.Find(Fixture.Panel),"Switch on");Require(g.bag.Add(Item.Parts),"scrap collected");Use(g,g.RailSignal,"Test freight signal");Require(g.CampaignChapter==8&&g.SignalLive,"repaired freight signal");
                At(g,0,0);Require(g.FileNetworkReport()&&g.CampaignChapter==9&&g.locker.Count(Item.Fuel)==2&&!g.FileNetworkReport(),"single actual story reward");
                yield return KeyUntil(Key.J,()=>mode==ScreenMode.Journal);Require(mode==ScreenMode.Journal,"journal after mission completion");chroniclePage=true;chronicleChoice=3;yield return Capture("StoryCompleted",.15f);
                var rain=new Expedition{X=-90,Z=49,CameraX=-90,CameraZ=49,day=1,minutes=450,scares=true,silence=999};rain.enemies.Clear();rain.explored.Add(6);rain.Refresh(true);rain.Travel(0);Enter(rain);Require(rain.rainMission==1&&rain.RainMissionHours==8,"real rain encounter mission trigger");
                yield return KeyUntil(Key.J,()=>mode==ScreenMode.Journal);Require(mode==ScreenMode.Journal,"world event journal");chroniclePage=true;chronicleChoice=4;yield return Capture("WorldEventStormAid",.15f);Show(ScreenMode.Play);
                rain.tracking=Expedition.RainMissionTracking;Require(rain.Destination(out var x,out var z)&&Mathf.Abs(x-rain.RainbreakCache.X)<.01f,"world event map bearing");
                yield return KeyUntil(Key.M,()=>mode==ScreenMode.Map);Require(mode==ScreenMode.Map,"real map key");yield return Capture("WorldEventMap",.15f);Show(ScreenMode.Play);
                var cache=rain.RainbreakCache;rain.enemies.Clear();At(rain,cache.X-1.15f,cache.Z);rain.Act(cache,"Open");rain.Act(cache,"Search");rain.Travel(4);Require(cache.state.searched,"actual cache search");rain.Act(cache,"Take");Require(rain.rainMission==2&&rain.bag.Count(Item.Antiseptic)==1&&!rain.FileRainReport(),"medicine recovered with no remote reward");
                At(rain,0,0);Require(rain.FileRainReport()&&rain.rainMission==3&&rain.locker.Count(Item.Kit)==1&&!rain.FileRainReport(),"shelter report unique reward");
                yield return KeyUntil(Key.J,()=>mode==ScreenMode.Journal);Require(mode==ScreenMode.Journal,"filed event journal");chroniclePage=true;chronicleChoice=4;yield return Capture("WorldEventFiled",.15f);
                Debug.Log("Story campaign smoke PASS: sequel, real dispatch/manifest/signal interactions, rain-triggered mission, journal/map and unique rewards");inRun=false;RequestOrderlyExit();yield break;
            }
            if(regionalRecoverySmoke)
            {
                void Require(bool ok,string why){if(ok)return;Debug.LogError("Regional recovery smoke failed: "+why);inRun=false;RequestOrderlyExit(1);throw new System.InvalidOperationException(why);}
                var g=new Expedition{scares=false,silence=999,minutes=740,X=0,Z=0,CameraX=0,CameraZ=0};g.enemies.Clear();
                for(int i=0;i<9;i++)if(!g.explored.Contains(i))g.explored.Add(i);
                g.camp.claimed=true;g.camp.nextRaid=99;g.boards=2;g.Open=false;g.transmitted=true;
                var watcher=g.camp.people[0];watcher.joined=watcher.seen=true;watcher.job=Duty.Guard;watcher.x=5;watcher.z=0;watcher.hunger=watcher.thirst=5;
                Require(g.RecoveryLabel(4)=="Sheltered","secured staffed shelter is real early progress");
                Enter(g);yield return KeyTap(Key.J);Require(mode==ScreenMode.Journal,"actual journal key");recoveryOpen=true;guideOpen=fieldLeadsOpen=false;recoveryDistrict=4;
                yield return Capture("RegionalRecoveryEarly",.12f);
                g.camp.water=2;g.camp.diesel=180;g.locker.Add(Item.Food,2);g.locker.Add(Item.Bandage,2);
                int bayIndex=0;
                foreach(var kind in new[]{Facility.Hearth,Facility.Garden,Facility.Generator,Facility.Infirmary,Facility.Beacon})
                {var site=new Installation{kind=kind,bay=bayIndex,placed=true,worldX=-6-bayIndex%2*2,worldZ=-7+bayIndex/2*2};if(kind==Facility.Garden){site.crop=0;site.wet=60;}g.camp.sites.Add(site);bayIndex++;}
                var medic=g.camp.people[2];medic.joined=medic.seen=true;medic.hp=100;medic.level=0;medic.job=Duty.Medic;medic.x=-5;medic.z=-5;medic.hunger=medic.thirst=5;
                Require(g.RecoveryLabel(4)=="Stabilized"&&g.RecoveryDistrict(4).serviceCount>=4,"actual services and defense establish stability");
                g.Advance(20);yield return Capture("RegionalRecoveryStabilized",.12f);
                Show(ScreenMode.Map);yield return Capture("RegionalRecoverySurvey",.12f);
                g.Open=true;Require(g.RecoveryLabel(4)=="Claimed","opening a vulnerable gate removes stability");
                Show(ScreenMode.Journal);recoveryOpen=true;recoveryDistrict=4;yield return Capture("RegionalRecoverySecurityLost",.12f);
                Debug.Log("Regional recovery smoke PASS: actual journal, secure staffed shelter, finite restored services, map state and lost security");
                inRun=false;RequestOrderlyExit();yield break;
            }
            if(districtReserveSmoke)
            {
                void Require(bool ok,string why){if(ok)return;Debug.LogError("District reserve smoke failed: "+why);inRun=false;RequestOrderlyExit(1);throw new System.InvalidOperationException(why);}
                var g=new Expedition{scares=true,silence=999,minutes=740};g.enemies.Clear();g.Refresh(true);Enter(g);zoom=6.2f;
                int roundsBefore=g.rounds;g.Attack(true,1,0);g.Think(.5f,false);g.Attack(true,1,0);
                Require(g.rounds==roundsBefore-2&&g.districtNoise[4]>=22,"real gunfire increases district pressure");
                g.Advance(20);int source=-1;
                for(int n=0;n<9;n++)if(n!=4&&g.DistrictMaterialized(n)&&!g.explored.Contains(n)){source=n;break;}
                Require(source>=0&&g.explored.Count==1,"adjacent finite reserve mobilizes before exploration");
                int count=g.enemies.FindAll(e=>e.id>=1000+source*20&&e.id<1020+source*20).Count;
                Require(count==County.Density[source],"materialized fixed population, no arbitrary spawn");
                var migrant=g.enemies.Find(e=>e.regional.Active&&e.regional.destination==4);Require(migrant!=null,"actual incoming regional route");
                Show(ScreenMode.Map);chartScale=2.8f;pan=Vector2.zero;yield return Capture("LatentDistrictNoiseSurvey",.14f);
                float oldX=migrant.x,oldZ=migrant.z;g.Advance(100);
                Require(Expedition.Distance(oldX,oldZ,migrant.x,migrant.z)>3,"actual reserve migrates along physical roads");
                Show(ScreenMode.Play);g.X=g.CameraX=(source%3-1)*60;g.Z=g.CameraZ=(source/3-1)*60;g.Refresh(true);g.Travel(0);g.Plant();
                Require(g.explored.Contains(source)&&g.enemies.FindAll(e=>e.id>=1000+source*20&&e.id<1020+source*20).Count==count,"actual exploration does not duplicate reserve");
                yield return Capture("DistrictReserveDiscovered",.12f);
                Show(ScreenMode.Map);chartScale=3.5f;pan=new Vector2(-g.X,g.Z)*chartScale;yield return Capture("DistrictReserveSurvey",.1f);
                Debug.Log("District reserve smoke PASS: actual noise, finite offscreen population, physical migration, no duplicate on discovery");
                inRun=false;RequestOrderlyExit();yield break;
            }
            if(physicalRaidSmoke)
            {
                void Require(bool ok,string why){if(ok)return;Debug.LogError("Physical raid smoke failed: "+why);inRun=false;RequestOrderlyExit(1);throw new System.InvalidOperationException(why);}
                var g=new Expedition{scares=true,silence=999,day=2,minutes=750,X=0,Z=0,CameraX=0,CameraZ=0};
                g.enemies.Clear();for(int i=0;i<9;i++)if(!g.explored.Contains(i))g.explored.Add(i);
                g.camp.claimed=true;g.camp.heat=35;g.camp.nextRaid=2;g.locker.Add(Item.Food,4);
                var north=new Infected(1001,5,15);var south=new Infected(1002,6,-15);g.enemies.Add(north);g.enemies.Add(south);
                g.Refresh(true);g.Advance(5);
                Require(g.camp.physicalRaid&&g.camp.warning>0&&g.enemies.Count==2,"real wave recruited from fixed population");
                Enter(g);zoom=6.1f;
                yield return Capture("PhysicalRaidWarning",.1f);
                float z=north.z;
                for(int i=0;i<230&&north.z>3.2f;i++){g.Step(0,0,false,false,false,.05f);yield return null;}
                Require(north.z<z-3&&g.enemies.Count==2,"existing infected actually walk toward the gate");
                yield return Capture("PhysicalRaidApproachesGate",.1f);
                // A disposable remote-defense view: time passage advances the
                // same existing actors, not a separately generated attack.
                g.X=g.CameraX=80;g.Z=g.CameraZ=80;g.Refresh(true);g.Advance(140);
                Require(g.Open&&g.locker.Count(Item.Food)<4&&g.enemies.Count==2&&!g.camp.physicalRaid,"actual gate pressure and finite supplies loss");
                g.X=g.CameraX=0;g.Z=g.CameraZ=0;g.Refresh(true);g.Travel(0);
                yield return Capture("PhysicalRaidAftermath",.1f);
                yield return KeyTap(Key.H);yield return Capture("PhysicalRaidRecord",.1f);
                Debug.Log("Physical raid smoke PASS: finite existing infected, regional movement, real breach and stock loss, no phantom population");
                inRun=false;RequestOrderlyExit();yield break;
            }
            if(guardReconSmoke)
            {
                void Require(bool ok,string why){if(ok)return;Debug.LogError("Guard reconnaissance smoke failed: "+why);inRun=false;RequestOrderlyExit(1);throw new System.InvalidOperationException(why);}
                var g=new Expedition{scares=false,silence=999,minutes=750,X=5.2f,Z=-1,CameraX=5.2f,CameraZ=-1};g.enemies.Clear();
                for(int i=0;i<9;i++)if(!g.explored.Contains(i))g.explored.Add(i);
                g.camp.claimed=true;g.camp.nextRaid=99;g.transmitted=true;
                g.camp.sites.Add(new Installation{kind=Facility.Beacon,bay=0});
                var watcher=g.camp.people[1];watcher.joined=watcher.seen=true;watcher.job=Duty.Guard;watcher.x=5.5f;watcher.z=-1;watcher.hunger=watcher.thirst=5;
                g.enemies.Add(new Infected(9910,11,-1));g.enemies.Add(new Infected(9911,12,1));g.Refresh(true);g.Advance(5);
                Require(g.camp.watchCount==2&&g.enemies.Count==2&&g.GuardWatchLabel(g.camp).Contains("infected E"),"actual two visible infected east; no spawn");
                Enter(g);zoom=6.6f;yield return Capture("GuardActualSightings",.1f);
                yield return KeyTap(Key.M);Require(mode==ScreenMode.Map,"actual map opens");
                chartScale=10;pan=new Vector2(-g.X,g.Z)*chartScale;yield return Capture("GuardWatchSurvey",.1f);
                Show(ScreenMode.Play);g.X=g.CameraX=80;g.Z=g.CameraZ=80;g.Refresh(true);
                g.Advance(5);Require(g.WatchAccessible(g.camp)&&g.WatchRecent(g.camp)&&g.camp.watchCount>=1,"distant radio report from actual guard");
                yield return KeyTap(Key.N);Require(mode==ScreenMode.Camp,"actual camp dashboard key");section=0;yield return Capture("GuardRemoteRadioReport",.12f);
                g.enemies.Clear();g.Advance(5);Require(g.camp.watchCount==0,"actual threats gone clears report");
                yield return Capture("GuardAllClear",.1f);
                Debug.Log("Guard reconnaissance smoke PASS: actual sentry, verified local sightings, directional HUD/map, remote radio and clearing threats");
                inRun=false;RequestOrderlyExit();yield break;
            }
            if(settlementCourierSmoke)
            {
                void Require(bool ok,string why){if(ok)return;Debug.LogError("Settlement courier smoke failed: "+why);inRun=false;RequestOrderlyExit(1);throw new System.InvalidOperationException(why);}
                var g=new Expedition{scares=false,silence=999,minutes=740};g.enemies.Clear();
                for(int i=0;i<9;i++)if(!g.explored.Contains(i))g.explored.Add(i);
                g.camp.claimed=true;g.camp.nextRaid=99;
                var pumpHouse=g.ByKey(Expedition.PumpGridSource);g.X=g.CameraX=pumpHouse.x;g.Z=g.CameraZ=pumpHouse.z;g.Refresh(true);g.Establish();var receiver=g.Current;receiver.nextRaid=99;
                Require(receiver.id==Expedition.PumpGridSource,"actual claimed receiving property");
                g.selectedCamp=0;g.X=g.CameraX=6;g.Z=g.CameraZ=0;g.Refresh(true);g.Travel(0);
                var p=g.camp.people[0];p.joined=p.seen=true;p.x=5.65f;p.z=0;p.homeId=0;p.hunger=p.thirst=5;
                g.locker.Add(Item.Water,2);g.transmitted=true;Enter(g);zoom=6.5f;
                yield return KeyTap(Key.N);Require(mode==ScreenMode.Camp,"actual camp menu");
                section=6;courierMember=0;courierReceiver=receiver.id;courierMaterial=0;courierAmount=2;
                yield return Capture("CourierDispatchOffer",.12f);
                response=g.DispatchCourier(p,receiver.id,Item.Water,2);
                Require(p.courier.Active&&g.locker.Count(Item.Water)==0&&receiver.stores.Count(Item.Water)==0,"actual finite dispatch");
                Show(ScreenMode.Play);float startX=p.x,startZ=p.z;
                for(int i=0;i<75;i++){g.Step(0,0,false,false,false,.05f);yield return null;}
                Require(p.Gap(startX,startZ)>3&&p.courier.HasCargo,"courier physically leaves gate carrying cargo");
                Require(GameObject.Find("Courier parcel")!=null,"real visible courier cargo");
                yield return Capture("CourierWalkingRoad",.08f);
                Show(ScreenMode.Map);chartScale=8;pan=new Vector2(6,-4)*chartScale;yield return Capture("CourierRadioMap",.12f);
                Show(ScreenMode.Play);g.Advance(55);
                Require(receiver.stores.Count(Item.Water)==2&&!p.courier.HasCargo,"actual remote arrival, no stock duplication");
                g.Advance(80);Require(!p.courier.Active&&p.Gap(g.camp.GateX,g.camp.GateZ)<2,"physical return to origin");
                g.selectedCamp=receiver.id;g.X=g.CameraX=receiver.X;g.Z=g.CameraZ=receiver.Z;g.Refresh(true);g.Travel(0);
                Show(ScreenMode.Camp);section=0;yield return Capture("CourierSuppliesDelivered",.12f);
                Debug.Log("Settlement courier smoke PASS: real camp dispatch, finite stock, physical path, radio map, delivery and return");
                inRun=false;RequestOrderlyExit();yield break;
            }
            if(forestWildlifeSmoke)
            {
                void Require(bool ok,string why){if(ok)return;Debug.LogError("Forest wildlife smoke failed: "+why);inRun=false;RequestOrderlyExit(1);throw new System.InvalidOperationException(why);}
                try{FootstepSurfaceChecks.DeerHerdRegroupChecks();}catch(System.Exception ex){Require(false,ex.Message);}
                var g=new Expedition{scares=true,silence=999,minutes=740,X=-124,Z=73,CameraX=-124,CameraZ=73};g.enemies.Clear();
                for(int i=0;i<9;i++)if(!g.explored.Contains(i))g.explored.Add(i);g.Refresh(true);g.Travel(0);
                g.enemies.RemoveAll(e=>!e.wildDeer);Require(g.enemies.Count==3&&g.surveyed.Contains(Expedition.WildlifeEncounter),"three finite forest deer");
                var deer=g.enemies[0];float deerStartX=deer.x,deerStartZ=deer.z;
                void Stand(float x,float z){g.X=g.CameraX=x;g.Z=g.CameraZ=z;g.Refresh(true);g.Travel(0);g.Plant();}
                bool Vantage(float distance)
                {
                    // Use an actual visible outdoor vantage; the first fixed
                    // angle can put the disposable player inside ranger cabin.
                    for(int i=0;i<24;i++)
                    {
                        float angle=i*Mathf.PI*2/24;
                        Stand(deer.x+distance*Mathf.Cos(angle),deer.z+distance*Mathf.Sin(angle));
                        if(g.inside!=null||!g.VisibleAt(deer.x,deer.z)||!g.Clear(g.X,g.Z,g.X,g.Z,movement:true,padding:.25f)||!g.Clear(g.X,g.Z,deer.x,deer.z)||!g.VisualClear(g.X,g.Z,deer.x,deer.z))continue;
                        // At the close hunting vantage, the intended living
                        // deer must be the closest actor. A herd can move
                        // differently when native frame timing varies.
                        if(distance<1f&&deer.hp>0&&g.enemies.Exists(other=>other!=deer&&other.hp>0&&other.level==g.level&&g.Range(other.x,other.z)<=g.Range(deer.x,deer.z)))continue;
                        return true;
                    }
                    return false;
                }
                Require(Vantage(6.5f),"outdoor sightline to actual deer");
                Enter(g);zoom=8.2f;
                yield return Capture("AlderbreakWildDeer",.1f);
                Require(GameObject.Find("Woodland deer")!=null&&GameObject.Find("Wild deer articulated neck")!=null,"actual articulated animal rigs");
                Require(zooRigs.TryGetValue(deer,out var deerRig)&&deerRig.detailedDeer&&deerRig.deerBindings.Count>=19,"actual fitted deer anatomy in forest");
                Require(deerRig.deerBindings.All(b=>b.renderer!=null&&b.renderer.GetComponent<MeshFilter>().sharedMesh==b.asset.Mesh&&
                    b.asset.Mesh.name.StartsWith("Original anatomically fitted deer")&&b.renderer.GetComponent<Collider>()==null),
                    "actual original bounded mesh sections instead of primitives");
                Require(deerRig.hoof.All(h=>h!=null&&h.GetChild(0).GetComponent<MeshFilter>().sharedMesh.name.EndsWith("Hoof")),"four fitted split hooves");
                float priorCameraX=g.CameraX,priorCameraZ=g.CameraZ;g.CameraX=(g.X+deer.x)*.5f;g.CameraZ=(g.Z+deer.z)*.5f;
                zoom=4.4f;Present();yield return Capture("AlderbreakDeerAnatomy",.1f);
                g.CameraX=priorCameraX;g.CameraZ=priorCameraZ;zoom=8.2f;

                int roundsBefore=g.rounds;g.Attack(true,g.X-deer.x,g.Z-deer.z);Require(g.rounds==roundsBefore-1,"actual deliberately missed gunshot");
                for(int i=0;i<28;i++){g.Think(.05f,false);yield return null;}
                Require(deer.wildFear>0&&Expedition.Distance(deerStartX,deerStartZ,deer.x,deer.z)>1.5f,"deer physically flees noise");
                yield return Capture("AlderbreakHerdFlees",.1f);
                Require(Vantage(.8f),"close sightline to deer");g.weaponDelay=0;int undeadKills=g.kills,roundsForHunt=g.rounds;g.Attack(true,deer.x-g.X,deer.z-g.Z);
                Require(deer.hp<=0&&g.kills==undeadKills&&g.rounds==roundsForHunt-1,"explicit hunt does not count as zombie kill");
                Require(Vantage(.8f),"safe carcass approach");Require(g.ForestPrompt.Contains("Knife"),"tool requirement");
                g.bag.Insert(Item.Knife,0);zoom=5.6f;
                yield return KeyTap(Key.E);Require(g.WildlifeHarvesting,"actual E starts timed harvest");
                yield return Capture("AlderbreakHarvesting",.1f);
                yield return WaitObserved(()=>!g.ForestBusy,20,"actual wildlife harvest");
                Require(deer.wildHarvested&&g.bag.Count(Item.Venison)==2,"finite real venison");
                yield return KeyTap(Key.Tab);Require(mode==ScreenMode.Pack,"actual pack key");
                selected=System.Array.FindIndex(g.bag.ids,item=>item==(int)Item.Venison);
                Require(selected>=0&&catalog.icons[(int)Item.Venison]!=null&&Mathf.Abs(g.bag.VenisonDeadline(selected)-deer.wildDeathTime-Expedition.RawVenisonLifetime)<.01f,"actual venison icon and individual deadline inherited from actual deer death");
                yield return Capture("AlderbreakVenisonPack",.1f);
                Show(ScreenMode.Play);Stand(Foxglove.RingX,Foxglove.RingZ);g.bag.Add(Item.Wood);
                yield return KeyTap(Key.E);Require(mode==ScreenMode.FieldFire,"actual E campfire");
                fireResponse=g.TendFieldFire("Add fuel");Require(g.FieldFireLit,"real fuel");
                int meals=g.bag.Count(Item.Ration);fireResponse=g.TendFieldFire("Cook game");
                Require(g.bag.Count(Item.Venison)==1&&g.bag.Count(Item.Ration)==meals+1,"actual finite cooking");
                yield return Capture("AlderbreakVenisonMeal",.1f);
                var trail=FootstepSurfaceChecks.DeerTracks();var mark=trail.deerTracks[trail.deerTracks.Count-1];
                bool clearTrack=false;
                for(int i=0;i<24;i++)
                {
                    float angle=i*Mathf.PI/12;trail.X=trail.CameraX=mark.x+1.1f*Mathf.Cos(angle);trail.Z=trail.CameraZ=mark.z+1.1f*Mathf.Sin(angle);trail.Refresh(true);trail.Travel(0);trail.Plant();
                    if(trail.inside==null&&trail.Clear(trail.X,trail.Z,trail.X,trail.Z,movement:true,padding:.25f)&&trail.VisibleAt(mark.x,mark.z)&&trail.Clear(trail.X,trail.Z,mark.x,mark.z)){clearTrack=true;break;}
                }
                Require(clearTrack,"actual accessible outdoor viewpoint to physical hoof trail");
                Enter(trail);zoom=2.7f;Present();yield return null;
                var hoof=GameObject.Find("Fading wild deer hoof impression");Require(hoof!=null&&hoof.GetComponent<MeshFilter>().sharedMesh.name=="Shared paired cloven hoof impression"&&hoof.GetComponent<Collider>()==null,"actual visible separate paired hoof geometry with no collision");
                Require(hoof.GetComponent<MeshFilter>().sharedMesh.normals[0].y>.95f,"actual upward visible hoof surface");
                yield return Capture("AlderbreakWetHoofTrail",.12f);
                string trackPath=Path.Combine(output,"deer-track-smoke-save.json");try{int n=trail.deerTracks.Count;Require(SaveSlots.Write(trackPath,trail),"actual track save");var copy=SaveSlots.Read(trackPath);Require(copy!=null&&copy.deerTracks.Count==n,"actual physical trail survives save");}finally{if(File.Exists(trackPath))File.Delete(trackPath);}
                FootstepSurfaceChecks.DeerTrackChecks();
                Debug.Log("Forest wildlife smoke PASS: real deer herd/rigs, gunshot flight, explicit hunt, E harvest, new inventory art and field cooking");
                inRun=false;RequestOrderlyExit();yield break;
            }
            if(passageSiegeSmoke)
            {
                void Require(bool ok,string why){if(ok)return;Debug.LogError("Passage siege smoke failed: "+why);inRun=false;RequestOrderlyExit(1);throw new System.InvalidOperationException(why);}
                var g=new Expedition{scares=false,silence=999,minutes=1050};g.enemies.Clear();
                for(int i=0;i<9;i++)if(!g.explored.Contains(i))g.explored.Add(i);
                var hospital=g.ByKey(Parcel.Mercy);var entrance=hospital.Find(Fixture.Door);
                g.X=g.CameraX=entrance.X;g.Z=g.CameraZ=entrance.Z+1.1f;g.Refresh(true);g.Travel(0);g.bag.Add(Item.Wood,2);
                g.Act(entrance,"Board");Require(entrance.state.boarded,"actual wood-paid hospital barricade");
                Enter(g);zoom=4.8f;
                var brute=new Infected(9911,entrance.X,entrance.Z-1.1f){brute=true};
                g.enemies.Add(brute);g.enemies.Add(new Infected(9912,entrance.X-.48f,entrance.Z-1.1f));g.enemies.Add(new Infected(9913,entrance.X+.48f,entrance.Z-1.1f));
                int roundsBefore=g.rounds;g.noticeTime=0;g.Attack(true,0,-1);
                Require(g.rounds==roundsBefore-1,"actual shot draws the horde without shooting through solid barrier");
                g.Think(.1f,false);
                Require(entrance.state.barricadeIntegrity<100&&entrance.state.condition==100&&entrance.Solid,"three attackers damage real board layer");
                yield return Capture("HospitalBarricadeUnderAttack",.05f);
                Present();int doorChoice=choices.FindIndex(o=>o==entrance);
                if(doorChoice>=0){choice=doorChoice;context=true;yield return Capture("HospitalBarricadeIntegrity",.05f);context=false;}
                for(int i=0;i<240&&entrance.state.boarded;i++){g.Think(.1f,false);yield return null;}
                Require(!entrance.state.boarded&&entrance.Solid&&entrance.state.condition>0,"boards fail first; real door remains an obstacle");
                yield return Capture("HospitalDoorExposed",.08f);
                for(int i=0;i<240&&!entrance.state.broken;i++){g.Think(.1f,false);yield return null;}
                Require(entrance.state.broken&&!entrance.Solid&&g.Clear(entrance.X,entrance.Z-1.1f,entrance.X,entrance.Z+1.1f,movement:true),"door actually breaks and opens traversable passage");
                g.X=g.CameraX=entrance.X;g.Z=g.CameraZ=entrance.Z+3.6f;g.Refresh(true);g.Travel(0);
                for(int i=0;i<100&&brute.z<entrance.Z+.4f;i++){g.Think(.05f,false);yield return null;}
                Require(brute.z>entrance.Z+.1f,"infected actually walks through destroyed door");
                yield return Capture("HospitalHordeBreaches",.1f);
                g.enemies.Clear();g.X=g.CameraX=entrance.X;g.Z=g.CameraZ=entrance.Z+1.1f;g.Refresh(true);g.bag.Add(Item.Parts);
                int scrap=g.bag.Count(Item.Parts);g.Act(entrance,"Repair");
                Require(!entrance.state.broken&&entrance.state.condition==100&&g.bag.Count(Item.Parts)==scrap-1,"actual repair consumes scrap");
                g.Act(entrance,"Close");Require(entrance.Solid,"repaired door secures room");
                yield return Capture("HospitalRepairedDoor",.1f);
                Debug.Log("Passage siege smoke PASS: real shot, three attackers, separate board and door integrity, physical breach, finite repair");
                inRun=false;RequestOrderlyExit();yield break;
            }
            if(pondHydrologySmoke)
            {
                void Require(bool ok,string why){if(ok)return;Debug.LogError("Pond hydrology smoke failed: "+why);inRun=false;RequestOrderlyExit(1);throw new System.InvalidOperationException(why);}
                var g=new Expedition{scares=false,silence=999,minutes=455,pondLevel=20};g.enemies.Clear();
                for(int i=0;i<9;i++)if(!g.explored.Contains(i))g.explored.Add(i);
                void Stand(float a,float b){g.X=g.CameraX=a;g.Z=g.CameraZ=b;g.Refresh(true);g.Travel(0);g.Plant();}
                Stand(Reedwater.X+3.6f,Reedwater.Z);Enter(g);zoom=10.5f;
                Require(g.PondLevelLabel=="Low water"&&Reedwater.Pier(g.X,g.Z)&&!g.ShoreWading,"low water and safe boardwalk");
                yield return Capture("ReedwaterLowWater",.15f);
                var waterObject=GameObject.Find("Reedwater Pond surface");var waterMesh=waterObject.GetComponent<MeshFilter>().sharedMesh;
                Require(waterMesh.uv.Length==waterMesh.vertexCount&&waterMesh.tangents.Length==waterMesh.vertexCount&&
                    reedwaterWater.GetTexture("_BumpMap")!=null&&reedwaterWater.GetTexture("_BumpMap").name=="pond_ripple_N"&&reedwaterWater.IsKeywordEnabled("_NORMALMAP"),
                    "actual imported ripple normal on world-space water UV and tangents");
                Require(g.Raining&&Mathf.Abs(reedwaterWater.GetFloat("_BumpScale")-.65f)<.01f,"rain ripples use actual weather");
                float oldScale=reedwaterWetFringe.localScale.x;
                g.pondLevel=70;g.Advance(135);Require(g.pondLevel>=75&&g.PondLevelLabel=="High water","actual sustained rain raises the pond");
                yield return Capture("ReedwaterHighWater",.15f);
                Require(reedwaterWetFringe.localScale.x>oldScale+.09f&&reedwaterGauge.text=="HIGH WATER"&&!g.ShoreWading,"rendered shoreline and gauge change; pier remains dry");
                double a=System.Math.PI/2;
                float shoreZ=Reedwater.Z+Reedwater.RZ*Reedwater.ShoreShape(a)*1.025f;
                Stand(Reedwater.X,shoreZ);g.wetness=0;zoom=5.9f;
                Require(g.ShoreWading,"actual new flooded fringe");
                for(int i=0;i<16;i++)g.Step(0,0,false,false,false,.05f);
                Require(g.wetness>0,"real wetness from the expanded shore");
                yield return Capture("ReedwaterFloodedFringe",.1f);
                float mudZ=Reedwater.Z+Reedwater.RZ*Reedwater.ShoreShape(a)*(g.PondWaterline+.05f);
                Stand(Reedwater.X,mudZ);Require(g.ShoreMud&&!g.ShoreWading,"real soft mud outside waterline");
                yield return Capture("ReedwaterShoreMud",.1f);
                Show(ScreenMode.Map);chartScale=8;pan=new Vector2(-Reedwater.X,Reedwater.Z)*chartScale;
                yield return Capture("ReedwaterHighWaterSurvey",.12f);
                float before=g.pondLevel;g.Advance(120);Require(g.pondLevel<before-3,"dry weather lowers water");
                Show(ScreenMode.Play);Stand(Reedwater.X+3.6f,Reedwater.Z);zoom=10.5f;ReedwaterScene(.7f);
                Require(!g.Raining&&Mathf.Abs(reedwaterWater.GetFloat("_BumpScale")-.38f)<.01f&&
                    Mathf.Abs(reedwaterWater.GetFloat("_Smoothness")-.86f)<.01f,"actual dry pond surface settles");
                yield return Capture("ReedwaterDryRipples",.15f);
                var priorQuiet=prefs.quietCamera;prefs.quietCamera=true;ReedwaterScene(.7f);
                Require(reedwaterWater.GetTextureOffset("_BaseMap")==Vector2.zero,"quiet camera disables ripple texture motion");
                prefs.quietCamera=priorQuiet;
                Debug.Log("Pond hydrology smoke PASS: visible rising shore, working gauge, new wetness and mud, dry boardwalk and weather time passage");
                inRun=false;RequestOrderlyExit();yield break;
            }
            if(mercyClinicSmoke)
            {
                void Require(bool ok,string why){if(ok)return;Debug.LogError("Mercy clinic smoke failed: "+why);inRun=false;RequestOrderlyExit(1);throw new System.InvalidOperationException(why);}
                var g=new Expedition{scares=false,silence=999,minutes=740};g.enemies.Clear();
                for(int i=0;i<9;i++)if(!g.explored.Contains(i))g.explored.Add(i);g.camp.claimed=true;
                var hospital=g.ByKey(Parcel.Mercy);var ward=g.ByKey(Parcel.WardFloor);
                void At(Fitting o)
                {
                    float a=o.X,b=o.Z+(SecurityAlarms.Is(o)?.72f:-.65f);
                    if(!o.house.Contains(a,b)){a=o.X+(o.X>o.house.x?-.65f:.65f);b=o.Z;}
                    g.level=o.house.Level;g.X=g.CameraX=a;g.Z=g.CameraZ=b;g.Refresh(true);g.Travel(0);g.Plant();
                }
                void Use(Fitting o,string action){At(o);g.Act(o,action);}
                Use(hospital.Find(Fixture.Note),"Inspect");Use(ward.Find(Fixture.Panel),"Switch on");Use(ward.Find(Fixture.Medicine),"Release");
                Require(g.pharmacyOpened&&g.AlarmLive(g.AlarmAt(ward.id)),"actual staff pass, breaker and pharmacy unlock");
                Use(g.AlarmAt(ward.id),"Isolate alarm");Require(g.AlarmIsolated(ward.id),"actual alarm isolation");
                Enter(g);zoom=5.6f;yield return Capture("MercyPharmacySecured",.1f);
                g.level=0;g.X=g.CameraX=hospital.x;g.Z=g.CameraZ=hospital.z;g.Refresh(true);g.Establish();var source=g.Current;
                Require(source.id==Parcel.Mercy,"actual claimed hospital");
                g.bag=new Pack{limit=90};g.bag.Add(Item.Parts,6);g.bag.Add(Item.Wood,6);g.bag.Add(Item.Cloth,2);g.bag.Add(Item.Herbs);
                var mercyStation=new Installation{kind=Facility.Infirmary,bay=0,placed=true,worldX=34,worldZ=35};
                Require(g.CheckSite(mercyStation)=="","legal infirmary location");source.sites.Add(mercyStation);
                var generator=new Installation{kind=Facility.Generator,bay=1,placed=true,worldX=34,worldZ=49};
                Require(g.CheckSite(generator)=="","legal generator location");source.sites.Add(generator);source.diesel=180;source.water=2;source.nextRaid=99;
                var medic=g.camp.people[2];medic.joined=medic.seen=true;medic.x=35.5f;medic.z=38;medic.hp=100;medic.homeId=source.id;medic.hunger=medic.thirst=5;medic.job=Duty.Medic;
                g.X=g.CameraX=38;g.Z=g.CameraZ=37;g.Refresh(true);
                yield return KeyTap(Key.N);Require(mode==ScreenMode.Camp,"actual camp menu");section=2;bay=0;
                yield return Capture("MercyClinicRestorationOffer",.1f);
                response=g.InstallMercyClinic(mercyStation);Require(g.mercyClinicInstalled,"actual workbench installation");
                Show(ScreenMode.Play);
                for(int i=0;i<220&&g.MercyClinicBlocker.Length>0;i++){g.Step(0,0,false,false,false,.05f);yield return null;}
                Require(g.MercyClinicBlocker.Length==0,"assigned medic actually reached station");
                yield return Capture("MercyMedicAtWorkbench",.12f);
                yield return KeyTap(Key.N);section=2;bay=0;response=g.QueueMercyClinic(mercyStation);
                Require(g.mercyClinicPending&&source.water==1&&g.bag.Count(Item.Cloth)==0&&g.bag.Count(Item.Herbs)==0,"finite paid batch");
                g.Advance(30);Require(g.mercyClinicWork>29&&source.stores.Count(Item.Bandage)==0,"partial powered work");
                yield return Capture("MercyMedicalBatchRunning",.1f);
                Show(ScreenMode.Play);Use(ward.Find(Fixture.Panel),"Switch off");g.Advance(20);
                Require(g.mercyClinicWork>29&&g.mercyClinicWork<31,"real breaker outage pauses batch");
                Use(ward.Find(Fixture.Panel),"Switch on");g.Advance(30);
                Require(!g.mercyClinicPending&&g.mercyClinicBatches==1&&source.stores.Count(Item.Bandage)==2&&source.stores.Count(Item.Antiseptic)==1,"completed finite output");
                g.level=0;g.X=g.CameraX=38;g.Z=g.CameraZ=37;g.Refresh(true);
                Show(ScreenMode.Camp);section=2;bay=0;yield return Capture("MercyMedicalHubOnline",.15f);
                Show(ScreenMode.Map);chartScale=8;pan=new Vector2(-hospital.x,hospital.z)*chartScale;yield return Capture("MercyMedicalHubMap",.12f);
                void Exterior(){Show(ScreenMode.Play);g.level=0;g.X=g.CameraX=hospital.x;g.Z=g.CameraZ=hospital.z-hospital.d-2.8f;g.Refresh(true);g.Travel(0);Present();}
                Exterior();Require(chunks.TryGetValue(hospital.id,out var markerChunk)&&markerChunk.recoveryMarker!=null,"actual hospital marker");
                UpdateRecoveryMarker(markerChunk,true);Require(markerChunk.recoveryMarker.state==RecoveryMarkerState.ServiceReady&&markerChunk.recoveryMarker.root.gameObject.activeSelf,"real restored staffed hospital readiness");yield return Capture("MercyServiceMarkerReady",.12f);
                Use(ward.Find(Fixture.Panel),"Switch off");Exterior();markerChunk=chunks[hospital.id];UpdateRecoveryMarker(markerChunk,true);
                Require(markerChunk.recoveryMarker.state==RecoveryMarkerState.PoweredWaiting,"actual breaker outage shows waiting state");yield return Capture("MercyServiceMarkerOutage",.12f);
                source.diesel=0;UpdateRecoveryMarker(markerChunk,true);Require(markerChunk.recoveryMarker.state==RecoveryMarkerState.Claimed,"real empty fuel state dims reclaimed marker");yield return Capture("MercyServiceMarkerUnpowered",.12f);

                Debug.Log("Mercy clinic smoke PASS: actual pharmacy and alarm, claim, live medic, paid ingredients, breaker outage and finite supplies");
                inRun=false;RequestOrderlyExit();yield break;
            }
            if(residentTraumaSmoke)
            {
                void Require(bool ok,string why){if(ok)return;Debug.LogError("Resident trauma smoke failed: "+why);inRun=false;RequestOrderlyExit(1);throw new System.InvalidOperationException(why);}
                var g=new Expedition{scares=false,minutes=750,silence=999,X=8,Z=20,CameraX=8,CameraZ=20};
                g.enemies.Clear();for(int i=0;i<9;i++)if(!g.explored.Contains(i))g.explored.Add(i);
                g.camp.claimed=true;g.camp.nextRaid=99;g.Refresh(true);g.obstacles.Clear();
                var p=g.camp.people[0];p.joined=p.seen=p.team=true;p.order=Order.Stay;p.x=8;p.z=24;p.hunger=p.thirst=5;
                Enter(g);zoom=5.2f;
                g.enemies.Add(new Infected(999,8,24.6f));g.Think(.05f,false);
                Require(p.hp<100&&p.bleedRate>0&&p.woundSeverity>0,"real infected injury");
                g.enemies.Clear();g.X=g.CameraX=p.x+.8f;g.Z=g.CameraZ=p.z;g.Refresh(true);
                yield return Capture("CompanionBleeding",.12f);
                yield return KeyTap(Key.N);Require(mode==ScreenMode.Camp,"actual roster key");section=4;SelectMember(0);
                yield return Capture("CompanionWoundRoster",.12f);
                int band=g.bag.Count(Item.Bandage);response=g.Supply(p,Item.Bandage);
                Require(p.bleedRate==0&&g.bag.Count(Item.Bandage)==band-1&&p.woundDressing>0,"real bandage stops bleeding");
                Require(g.SkillXP(PlayerSkill.Care)==1,"nearby real companion care awards one practice XP");
                Show(ScreenMode.Play);yield return Capture("CompanionDressed",.14f);
                g.X=g.CameraX=-6;g.Z=g.CameraZ=-4;g.Open=true;g.camp.water=1;g.locker=new Pack{limit=90};g.locker.Add(Item.Bandage);
                var site=new Installation{kind=Facility.Infirmary,bay=0,placed=true,worldX=-6,worldZ=-7};g.camp.sites.Add(site);
                p.team=false;p.x=-10;p.z=-4;p.hp=55;p.bleedRate=.5f;p.woundSeverity=70;p.job=Duty.Farmer;
                var medic=g.camp.people[2];medic.joined=medic.seen=true;medic.x=-7.5f;medic.z=-7;medic.hp=100;medic.hunger=medic.thirst=5;medic.job=Duty.Medic;
                g.Refresh(true);zoom=5.9f;
                float distance=p.Gap(site.X,site.Z);
                for(int i=0;i<10;i++)g.Step(0,0,false,false,false,.05f);
                Require(p.Gap(site.X,site.Z)<distance&&g.locker.Count(Item.Bandage)==1,"patient approaches clinic without teleport or premature consumption");
                yield return Capture("PatientWalksToAidStation",.05f);
                for(int i=0;i<300&&g.locker.Count(Item.Bandage)>0;i++){g.Step(0,0,false,false,false,.05f);yield return null;}
                Require(p.bleedRate==0&&p.hp>90&&p.woundSeverity<25&&g.camp.water==0&&g.locker.Count(Item.Bandage)==0,"real triage consumes safe water and bandage");
                Require(g.SkillXP(PlayerSkill.Care)==1,"autonomous medic care grants no player practice");
                yield return Capture("ClinicTreatedPatient",.1f);
                Show(ScreenMode.Camp);section=3;SelectMember(0);yield return Capture("ClinicRecoveryRoster",.1f);
                Debug.Log("Resident trauma smoke PASS: infected wound, actual roster, finite bandage, visible treatment, physical patient and medic triage");
                inRun=false;RequestOrderlyExit();yield break;
            }
            if(passengersSmoke)
            {
                void Require(bool ok,string what){if(ok)return;Debug.LogError("Passenger smoke failed: "+what);inRun=false;RequestOrderlyExit(1);throw new System.InvalidOperationException(what);}
                var g=new Expedition{scares=false,X=5.1f,Z=6,CameraX=5.1f,CameraZ=6,minutes=740,silence=999};
                g.enemies.Clear();for(int i=0;i<9;i++)if(!g.explored.Contains(i))g.explored.Add(i);
                g.camp.claimed=true;g.Refresh(true);
                var v=g.fleet[0];var p=g.camp.people[0];var q=g.camp.people[1];
                p.joined=p.team=p.seen=true;p.order=Order.Follow;p.x=8.55f;p.z=5.4f;
                q.joined=q.team=q.seen=true;q.order=Order.Follow;q.x=4.85f;q.z=8f;
                Enter(g);zoom=4.8f;
                yield return KeyTap(Key.E);Require(g.driver==v.id && g.WaitingPassengers>0,"E queues physical boarding");
                yield return Capture("PassengerBoarding",.05f);
                float until=Time.realtimeSinceStartup+12;
                while(Time.realtimeSinceStartup<until && g.WaitingPassengers>0)yield return null;
                Require(g.PassengerCount==2 && p.ride.seat!=q.ride.seat,"two distinct seats reached physically");
                yield return KeyTap(Key.R);Require(v.running,"actual engine key");
                float z=v.z;
                InputSystem.QueueStateEvent(kb,new KeyboardState(Key.W));
                until=Time.realtimeSinceStartup+6;
                while(Time.realtimeSinceStartup<until && v.z<z+6)yield return null;
                Require(v.z>z+4 && v.Contains(p.x,p.z,0) && v.Contains(q.x,q.z,0),"actual W carries both passengers");
                yield return Capture("PassengersOnRoad",.02f);
                InputSystem.QueueStateEvent(kb,new KeyboardState(Key.Space));
                until=Time.realtimeSinceStartup+7;
                while(Time.realtimeSinceStartup<until && Mathf.Abs(v.speed)>.25f)yield return null;
                Require(Mathf.Abs(v.speed)<=.35f,"actual brake");
                yield return KeyTap(Key.E);Require(g.driver==0,"actual E exit");
                until=Time.realtimeSinceStartup+8;
                while(Time.realtimeSinceStartup<until && (p.ride.Active||q.ride.Active))yield return null;
                Require(!p.ride.Active&&!q.ride.Active&&!v.Contains(p.x,p.z,0)&&!v.Contains(q.x,q.z,0),"two real safe exits");
                yield return Capture("PassengersExited",.1f);
                Debug.Log("Passenger smoke PASS: E boarding, two physical seats, R ignition, W transport, braking and safe exits");
                inRun=false;RequestOrderlyExit();yield break;
            }
            if(merchantTrustSmoke)
            {
                void Require(bool ok,string what){if(ok)return;Debug.LogError("Merchant trust smoke failed: "+what);inRun=false;RequestOrderlyExit(1);throw new System.InvalidOperationException(what);}
                var g=new Expedition{scares=false,minutes=750,silence=999};
                g.enemies.Clear();for(int i=0;i<9;i++)if(!g.explored.Contains(i))g.explored.Add(i);
                g.X=g.CameraX=OrchardTrade.X;g.Z=g.CameraZ=OrchardTrade.Z-16;g.Refresh(true);g.Travel(0);
                g.X=g.CameraX=OrchardTrade.X-1.5f;g.Z=g.CameraZ=OrchardTrade.Z;g.Refresh(true);g.Travel(0);Enter(g);zoom=5.2f;
                g.bag.Add(Item.Parts,4);g.bag.Add(Item.Wood);g.bag.Add(Item.Water,2);
                Require(g.CanTrade&&g.traderTrust==0,"initial contact");
                yield return KeyTap(Key.E);Require(mode==ScreenMode.Trade,"actual E trade");
                yield return Capture("RowanWaryTrade");
                tradeResponse=g.Exchange(0);Require(g.traderTrust==1&&g.CanDeliverTraderRelief,"trust from finite trade");
                yield return Capture("RowanReliefRequest",.15f);
                int water=g.bag.Count(Item.Water),band=g.bag.Count(Item.Bandage),fuel=g.bag.Count(Item.Fuel);
                tradeResponse=g.DeliverTraderRelief();
                Require(g.traderReliefDone && g.traderTrust==3 && g.bag.Count(Item.Water)==water-2 && g.bag.Count(Item.Bandage)==band-1 && g.bag.Count(Item.Fuel)==fuel+1,"real aid and durable trade consequence");
                Require(g.DeliverTraderRelief()=="Relief already delivered","no repeated reward");
                yield return Capture("RowanAllied",.15f);
                g.day++;g.minutes=750;
                Require(g.TradeCost(0)==1 && g.TradeRemaining(0)==1,"next-day reduced finite price");
                int scrap=g.bag.Count(Item.Parts);tradeResponse=g.Exchange(0);
                Require(g.bag.Count(Item.Parts)==scrap-1 && g.TradeRemaining(0)==0,"discount pays actual inventory");
                yield return Capture("RowanAllyDiscount",.15f);
                Debug.Log("Merchant trust smoke PASS: real E barter, earned trust, atomic relief delivery, lasting discount, finite daily offer");
                inRun=false;RequestOrderlyExit();yield break;
            }
            if(waterGridSmoke)
            {
                void Require(bool ok,string what){if(ok)return;Debug.LogError("Municipal water smoke failed: "+what);inRun=false;RequestOrderlyExit(1);throw new System.InvalidOperationException(what);}
                var g=new Expedition{scares=true,silence=999,minutes=740,transmitted=true,pump=true};
                for(int n=0;n<9;n++)if(!g.explored.Contains(n))g.explored.Add(n);
                g.enemies.Clear();g.camp.claimed=true;
                var lot=g.ByKey(Expedition.PumpGridSource);
                g.X=g.CameraX=lot.x;g.Z=g.CameraZ=lot.z;g.Refresh(true);g.Travel(0);g.Establish();
                var source=g.Current;
                source.sites.Add(new Installation{kind=Facility.Generator,bay=0,placed=true,worldX=source.X+5,worldZ=source.Z+4});source.diesel=180;
                var worker=g.camp.people[3];worker.joined=true;worker.homeId=source.id;worker.level=0;
                var sink=lot.Find(Fixture.Sink);worker.x=sink.X+1.25f;worker.z=sink.Z;
                g.Assign(worker,Duty.Water);
                Require(g.WaterGridReady,"secured, powered and staffed source");
                Enter(g);zoom=5.25f;
                yield return Capture("MunicipalPumpWorker",.16f);
                void PumpExterior(){Show(ScreenMode.Play);g.X=g.CameraX=lot.x;g.Z=g.CameraZ=lot.z-lot.d-2.8f;g.Refresh(true);g.Travel(0);Present();}
                PumpExterior();Require(chunks.TryGetValue(lot.id,out var markerChunk)&&markerChunk.recoveryMarker!=null,"real pump indicator");UpdateRecoveryMarker(markerChunk,true);
                Require(markerChunk.recoveryMarker.state==RecoveryMarkerState.ServiceReady&&markerChunk.recoveryMarker.root.gameObject.activeSelf,"actual powered staffed pump readiness");yield return Capture("PumpServiceMarkerReady",.12f);

                // Disposable test player returns to the receiving settlement.
                g.selectedCamp=0;g.X=g.CameraX=0;g.Z=g.CameraZ=0;g.Refresh(true);g.Travel(0);g.Plant();
                g.camp.sites.Add(new Installation{kind=Facility.Collector,bay=0,placed=true,worldX=-6,worldZ=-7});
                g.bag.Add(Item.Parts,2);g.bag.Add(Item.Wood,1);
                yield return KeyTap(Key.N);Require(mode==ScreenMode.Camp,"actual camp key");
                section=2;yield return Capture("WaterGridConnectionOffer");
                response=g.WaterGridConnect();Require(g.WaterGridConnected(g.camp),"actual link and cost consumed");
                yield return Capture("MunicipalGridConnected",.15f);
                int rate=g.WaterGridRate;g.Advance(60);
                Require(source.raw+g.camp.raw==rate && g.camp.raw>0 && source.raw>0 && g.camp.water==0 && source.water==0,"finite raw liters distributed");
                Require(g.districtNoise[4]>0 && source.diesel<180,"running consumes fuel and produces noise");
                yield return Capture("MunicipalWaterDelivered",.15f);
                int before=g.waterGridDelivered;lot.Find(Fixture.Door).state.open=true;g.Advance(60);
                Require(!g.WaterGridReady && g.waterGridDelivered==before,"actual unsafe source stops supply");
                yield return Capture("MunicipalGridOffline",.15f);
                PumpExterior();markerChunk=chunks[lot.id];UpdateRecoveryMarker(markerChunk,true);
                Require(markerChunk.recoveryMarker.state==RecoveryMarkerState.PoweredWaiting,"actual unsafe pump emits waiting state");yield return Capture("PumpServiceMarkerOutage",.12f);
                source.diesel=0;UpdateRecoveryMarker(markerChunk,true);Require(markerChunk.recoveryMarker.state==RecoveryMarkerState.Claimed,"actual empty fuel indicator dark");

                Debug.Log("Municipal water smoke PASS: staffed source, real camp menu, installed link, finite raw delivery, generator fuel, district noise and security outage");
                inRun=false;RequestOrderlyExit();yield break;
            }
            if(hikerSmoke)
            {
                void Require(bool ok,string what){if(ok)return;Debug.LogError("Hiker rescue smoke failed: "+what);inRun=false;RequestOrderlyExit(1);throw new System.InvalidOperationException(what);}
                var g=new Expedition{minutes=740,scares=false,silence=999};
                for(int n=0;n<9;n++)if(!g.explored.Contains(n))g.explored.Add(n);
                g.enemies.Clear();g.camp.claimed=true;
                g.X=g.CameraX=Reedwater.CabinX;g.Z=g.CameraZ=Reedwater.CabinZ;g.Refresh(true);g.Travel(0);
                g.Establish();Require(g.Current.id==Reedwater.Cabin,"claimed local shelter");
                var p=g.Hiker;
                g.X=g.CameraX=p.x+.76f;g.Z=g.CameraZ=p.z;g.Refresh(true);g.Travel(0);Enter(g);zoom=4.65f;
                Require(g.HikerUrgent,"distress deadline");
                yield return Capture("WildernessHikerSignal",.15f);
                yield return KeyTap(Key.E);
                Require(mode==ScreenMode.Camp && p.talked && member==HikerRescue.Index,"actual E reaches new hiker roster");
                yield return Capture("HikerDistressRoster");
                int before=g.bag.Count(Item.Bandage);response=g.Recruit(p,"Help");
                Require(p.aided && g.bag.Count(Item.Bandage)==before-1 && !g.HikerUrgent,"real aid consumed");
                yield return Capture("HikerFirstAid",.20f);
                response=g.Recruit(p,"Follow");Require(p.escort && p.homeId==Reedwater.Cabin,"recruited toward cabin");
                Show(ScreenMode.Play);zoom=5.5f;
                IEnumerator Walk(float x,float z)
                {
                    for(int frame=0;frame<500 && g.Range(x,z)>.24f;frame++)
                    {
                        float dx=x-g.X,dz=z-g.Z,l=Mathf.Sqrt(dx*dx+dz*dz);
                        g.Step((dx+dz)*.707107f/l,(dz-dx)*.707107f/l,false,false,false,1f/30);
                        yield return null;
                    }
                    g.Plant();
                    for(int frame=0;frame<180 && p.escort && p.Gap(g.X,g.Z)>3.3f;frame++){g.Step(0,0,false,false,false,1f/30);yield return null;}
                    Require(g.Range(x,z)<.4f && p.Gap(g.X,g.Z)<3.5f,"physical trail approach");
                }
                var door=g.ByKey(Foxglove.Hut).Find(Fixture.Door);
                yield return Walk(-143,door.Z+.72f);g.Act(door,"Open");Require(door.state.open,"door");
                yield return Walk(-143,81.2f);yield return Walk(-142.2f,77.9f);yield return Walk(-136,74.1f);
                yield return Capture("HikerForestEscort",.12f);
                yield return Walk(-132.6f,71.5f);yield return Walk(-129.2f,72.7f);yield return Walk(-124.8f,72.9f);
                yield return Walk(g.Current.GateX,g.Current.GateZ);
                for(int frame=0;frame<180 && !p.joined;frame++)yield return null;
                Require(p.joined && !p.escort && p.homeId==Reedwater.Cabin && p.Skill(Duty.Scavenger)==3,"living community recruit and profession");
                yield return Capture("HikerRangerArrival",.12f);
                Debug.Log("Hiker rescue smoke PASS: real distress, E dialogue, finite aid, physical forest trail escort, local outpost registration and scavenger profession");
                inRun=false;RequestOrderlyExit();yield break;
            }
            if(regionalSmoke)
            {
                void Require(bool ok,string what){if(ok)return;Debug.LogError("Regional smoke failed: "+what);inRun=false;RequestOrderlyExit(1);throw new System.InvalidOperationException(what);}
                var g=new Expedition{minutes=740,scares=true,silence=999,X=8,Z=0,CameraX=8,CameraZ=0};
                for(int n=0;n<9;n++)if(!g.explored.Contains(n))g.explored.Add(n);
                g.enemies.Clear();
                var a=new Infected(1060,-60,-15);var b=new Infected(1061,-60,-18);
                g.enemies.Add(a);g.enemies.Add(b);g.Refresh(true);g.Travel(0);g.Advance(1);Enter(g);
                int before=g.rounds;
                g.Attack(true,1,0);g.weaponDelay=0;g.Attack(true,1,0);
                Require(g.rounds==before-2 && g.districtNoise[4]>20,"actual gunfire creates district pressure");
                g.Advance(20);
                Require(a.regional.Active || b.regional.Active,"noise starts a real migration");
                var e=a.regional.Active?a:b;
                float x=e.x,z=e.z;
                for(int i=0;i<15;i++)g.Advance(4);
                Require(e.regional.Active && Expedition.Distance(x,z,e.x,e.z)>10,"offscreen route progressed");
                Require(g.enemies.FindAll(v=>v.id==1060||v.id==1061).Count==2,"preserved actor identity");
                yield return KeyTap(Key.M);Require(mode==ScreenMode.Map,"map key");chartScale=2.32f;pan=Vector2.zero;
                yield return Capture("DistrictNoisePressureMap");
                yield return KeyTap(Key.M);Require(mode==ScreenMode.Play,"return to game");
                // Move the disposable smoke survivor behind the approaching group.
                g.X=g.CameraX=e.x-10;g.Z=g.CameraZ=e.z;g.Refresh(true);g.Travel(0);g.Plant();
                zoom=9.1f;x=e.x;z=e.z;
                yield return WaitObserved(()=>Expedition.Distance(x,z,e.x,e.z)>.5f && e.regional.observed,8,"visible road movement");
                Require(Expedition.Distance(x,z,e.x,e.z)>.5f && e.regional.Active,"actual local movement resumes");
                Require(e.regional.observed,"visible movement cue");
                yield return Capture("RegionalRoadMigration",.1f);
                Debug.Log("Regional migration smoke PASS: gunfire pressure, persistent real infected IDs, coarse road movement, active local travel and county map");
                inRun=false;RequestOrderlyExit();yield break;
            }
            if(stairAgentsSmoke)
            {
                void Require(bool ok,string what){if(ok)return;Debug.LogError("Stair agents smoke failed: "+what);inRun=false;RequestOrderlyExit(1);throw new System.InvalidOperationException(what);}
                Expedition Setup(out Parcel site,out Fitting a,out Fitting b)
                {
                    var g=new Expedition{scares=false,silence=999,minutes=750};
                    g.enemies.Clear();for(int n=0;n<9;n++)if(!g.explored.Contains(n))g.explored.Add(n);
                    site=g.ByKey(Parcel.Mercy);a=site.Find(Fixture.Stairs);b=site.above.Find(Fixture.Stairs);
                    g.X=g.CameraX=a.X;g.Z=g.CameraZ=a.Z;g.Refresh(true);g.Travel(0);
                    return g;
                }
                IEnumerator Hold(Key a,Key b,int frames)
                {
                    InputSystem.QueueStateEvent(kb,new KeyboardState(a,b));
                    for(int i=0;i<frames;i++)yield return null;
                    InputSystem.QueueStateEvent(kb,new KeyboardState());yield return null;yield return null;
                }
                var g=Setup(out var hospital,out var origin,out var landing);
                var p=g.camp.people[0];p.joined=p.team=p.seen=true;p.order=Order.Follow;p.level=0;p.x=origin.X-.85f;p.z=origin.Z;
                Enter(g);zoom=4.85f;
                InputSystem.QueueStateEvent(kb,new KeyboardState(Key.W,Key.D));
                for(int i=0;i<600 && !(g.WalkingStairs && p.stair.InFlight && p.stair.progress>.15f);i++)yield return null;
                InputSystem.QueueStateEvent(kb,new KeyboardState());yield return null;
                Require(g.WalkingStairs && p.stair.InFlight && p.level==0,"companion physically starts same flight");
                Require(game.SeeStairAgent(p.stair) && game.AgentStairHeight(p.stair)>0,"companion stairs rendered at positive height");
                yield return Capture("CompanionClimbing",.10f);
                InputSystem.QueueStateEvent(kb,new KeyboardState(Key.W,Key.D));
                for(int i=0;i<900 && g.WalkingStairs;i++)yield return null;
                InputSystem.QueueStateEvent(kb,new KeyboardState());yield return null;
                Require(g.level==hospital.above.Level && p.level==0,"no instant companion transfer");
                yield return Hold(Key.A,Key.W,32);
                for(int i=0;i<900 && p.level==0;i++)yield return null;
                Require(p.level==hospital.above.Level && !p.stair.Active,"companion completes route at clear landing");
                yield return Capture("CompanionAtLanding",.10f);
                g=Setup(out hospital,out origin,out landing);
                var e=new Infected(9870,origin.X-.85f,origin.Z){level=0,intent=Intent.Hunt,memory=5};
                g.enemies.Add(e);Enter(g);zoom=4.85f;
                InputSystem.QueueStateEvent(kb,new KeyboardState(Key.W,Key.D));
                for(int i=0;i<650 && !(g.WalkingStairs && e.stair.InFlight && e.stair.progress>.16f);i++)yield return null;
                InputSystem.QueueStateEvent(kb,new KeyboardState());yield return null;
                Require(g.WalkingStairs && e.stair.InFlight && e.level==0 && game.SeeStairAgent(e.stair),"pursuer physically climbs");
                yield return Capture("InfectedOnTheStairs",.10f);
                InputSystem.QueueStateEvent(kb,new KeyboardState(Key.W,Key.D));
                for(int i=0;i<900 && g.WalkingStairs;i++)yield return null;
                InputSystem.QueueStateEvent(kb,new KeyboardState());yield return null;
                Require(g.level==hospital.above.Level && e.level==0,"pursuer remains in transit");
                yield return Hold(Key.A,Key.W,32);
                for(int i=0;i<900 && e.level==0;i++)yield return null;
                Require(e.level==hospital.above.Level && !e.stair.Active,"infected reaches upper ward");
                yield return Capture("InfectedUpperWard",.10f);
                Debug.Log("Stair agents smoke PASS: companion and pursuer walk the actual flight, render at height and reach a cleared landing");
                inRun=false;RequestOrderlyExit();yield break;
            }
            if(stairSmoke)
            {
                void Require(bool ok,string what){if(ok)return;Debug.LogError("Stair smoke failed: "+what);inRun=false;RequestOrderlyExit(1);throw new System.InvalidOperationException(what);}
                var g=new Expedition{scares=false,silence=999,minutes=750};
                g.enemies.Clear();for(int n=0;n<9;n++)if(!g.explored.Contains(n))g.explored.Add(n);
                var hospital=g.ByKey(Parcel.Mercy);
                var a=hospital.Find(Fixture.Stairs);var b=hospital.above.Find(Fixture.Stairs);
                g.X=g.CameraX=a.X;g.Z=g.CameraZ=a.Z-.35f;g.Refresh(true);g.Travel(0);
                Enter(g);zoom=4.6f;yield return null;kb.MakeCurrent();
                // The isometric input vector W+D travels north; E is never pressed.
                InputSystem.QueueStateEvent(kb,new KeyboardState(Key.W,Key.D));
                for(int i=0;i<120 && !g.WalkingStairs;i++)yield return null;
                Require(g.WalkingStairs,"walk onto hospital stairs");
                for(int i=0;i<600 && g.stairProgress<.45f;i++)yield return null;
                InputSystem.QueueStateEvent(kb,new KeyboardState());yield return null;yield return null;
                Require(g.level==0 && g.WalkingStairs && FloorHeight>1,"continuous midflight");
                float height=FloorHeight;yield return Capture("HospitalMidStair",.25f);
                Require(Mathf.Abs(FloorHeight-height)<.01f,"stop midway");
                InputSystem.QueueStateEvent(kb,new KeyboardState(Key.W,Key.D));
                for(int i=0;i<900 && g.WalkingStairs;i++)yield return null;
                InputSystem.QueueStateEvent(kb,new KeyboardState());yield return null;
                Require(g.level==hospital.above.Level && !g.WalkingStairs,"physical upper landing");
                yield return Capture("HospitalUpperLanding");
                InputSystem.QueueStateEvent(kb,new KeyboardState(Key.S,Key.A));
                for(int i=0;i<180 && !g.WalkingStairs;i++)yield return null;
                Require(g.WalkingStairs,"walk down");
                for(int i=0;i<900 && g.WalkingStairs;i++)yield return null;
                InputSystem.QueueStateEvent(kb,new KeyboardState());yield return null;
                Require(g.level==0 && !g.WalkingStairs,"ground arrival");
                yield return Capture("HospitalReturnLanding");
                Debug.Log("Stair smoke PASS: keyboard ascent, midflight pause, upper landing and descent without E");
                inRun=false;RequestOrderlyExit();yield break;
            }
            if(companionNeedsSmoke)
            {
                void Require(bool ok,string what)
                {
                    if(ok)return;Debug.LogError("Companion needs smoke failed: "+what);inRun=false;RequestOrderlyExit(1);
                    throw new System.InvalidOperationException(what);
                }
                var g=new Expedition{scares=false,silence=999,minutes=750};
                g.enemies.Clear();for(int n=0;n<9;n++)if(!g.explored.Contains(n))g.explored.Add(n);
                void Stand(float x,float z){g.X=g.CameraX=x;g.Z=g.CameraZ=z;g.Refresh(true);g.Travel(0);g.revision++;g.Plant();}
                Stand(8,20);g.camp.claimed=true;g.camp.nextRaid=99;
                var p=g.camp.people[0];p.seen=p.joined=p.team=p.armed=true;p.homeId=g.camp.id;p.level=0;p.x=8;p.z=22;p.order=Order.Follow;p.thirst=78;
                Enter(g);zoom=5.3f;yield return Capture("CompanionWaterRequest",.20f);
                Require(g.FieldNeedLabel(p)=="Needs water"&&g.notice.Contains("Needs water"),"actual visible request");
                int water=g.bag.Count(Item.Water);g.Supply(p,Item.Water);Require(g.bag.Count(Item.Water)==water-1&&p.thirst<30,"actual manual water supply");
                yield return Capture("CompanionWaterGiven",.14f);
                Stand(Foxglove.TentX,Foxglove.TentZ);p.x=Foxglove.TentX+.4f;p.z=Foxglove.TentZ;p.fatigue=75;
                g.Command(p,Order.Stay);Require(g.FieldRestSafe(p),"actual sheltered Stay order");zoom=6.0f;
                yield return Capture("CompanionFieldRest",.2f);
                g.Advance(60);Require(p.fatigue<70&&p.order==Order.Stay,"time based rest, stays in place");
                yield return Capture("CompanionRestRecovered",.15f);
                Debug.Log("Companion needs smoke PASS: real local need HUD, manual supplies and physical safe field rest");
                inRun=false;RequestOrderlyExit();yield break;
            }
            if(mireSmoke)
            {
                void Require(bool ok,string what)
                {
                    if(ok)return;Debug.LogError("Mire crawler smoke failed: "+what);inRun=false;RequestOrderlyExit(1);
                    throw new System.InvalidOperationException(what);
                }
                var g=new Expedition{scares=true,silence=999,minutes=750};
                g.enemies.Clear();for(int n=0;n<9;n++)if(!g.explored.Contains(n))g.explored.Add(n);
                void Stand(float x,float z){g.X=g.CameraX=x;g.Z=g.CameraZ=z;g.Refresh(true);g.Travel(0);g.revision++;g.Plant();}
                Stand(-120,63);var mireEnemy=g.enemies.Find(e=>e.id==16036);
                Require(mireEnemy!=null&&mireEnemy.variant==InfectedVariant.MireCrawler&&mireEnemy.MireInShallows&&mireEnemy.Hidden,"real reed-bed spawn");
                g.enemies.RemoveAll(e=>e.id!=16036);Enter(g);zoom=5.4f;
                bool clearSpot=false;
                for(int n=0;n<16&&!clearSpot;n++)
                {
                    float a=n*.3926991f;Stand(mireEnemy.x+1.91f*Mathf.Cos(a),mireEnemy.z+1.91f*Mathf.Sin(a));
                    clearSpot=g.inside==null&&!g.obstacles.Exists(b=>b.Overlaps(g.X,g.Z))&&g.Clear(g.X,g.Z,mireEnemy.x,mireEnemy.z);
                }
                Require(clearSpot,"actual accessible shore approach");
                yield return Capture("MireReedBedWake",.18f);
                Require(!mireEnemy.Hidden&&mireEnemy.crawler&&GameObject.Find("Mire silt cap")!=null,"actual awake distinct crawler");
                float oldX=mireEnemy.x,oldZ=mireEnemy.z;
                yield return WaitObserved(()=>Expedition.Distance(oldX,oldZ,mireEnemy.x,mireEnemy.z)>.12f||g.health<100,6,"physical mire pursuit");
                yield return Capture("MireShallowPursuit",.18f);
                Require(Expedition.Distance(oldX,oldZ,mireEnemy.x,mireEnemy.z)>.12f||g.health<100,"actual physical crawling or attack");
                Debug.Log("Mire crawler smoke PASS: real reed-bed encounter, distinct visible wetland crawler, physical pursuit");
                inRun=false;RequestOrderlyExit();yield break;
            }
            if(shadeSmoke)
            {
                void Require(bool ok,string what)
                {
                    if(ok)return;Debug.LogError("Night Shade smoke failed: "+what);inRun=false;RequestOrderlyExit(1);
                    throw new System.InvalidOperationException(what);
                }
                var g=new Expedition{scares=true,silence=999,minutes=1230};
                g.enemies.Clear();for(int n=0;n<9;n++)if(!g.explored.Contains(n))g.explored.Add(n);
                void Stand(float x,float z){g.X=g.CameraX=x;g.Z=g.CameraZ=z;g.Refresh(true);g.Travel(0);g.revision++;g.Plant();}
                Stand(-98,72);var shadeEnemy=g.enemies.Find(e=>e.id==16470);
                Require(shadeEnemy!=null&&shadeEnemy.variant==InfectedVariant.Shade,"actual bounded woodland encounter");
                Enter(g);zoom=5.6f;bool clearSpot=false;
                for(int n=0;n<12&&!clearSpot;n++)
                {
                    float a=n*.523599f;Stand(shadeEnemy.x+4.6f*Mathf.Cos(a),shadeEnemy.z+4.6f*Mathf.Sin(a));
                    clearSpot=g.inside==null&&!g.obstacles.Exists(b=>b.Overlaps(g.X,g.Z))&&g.Clear(g.X,g.Z,shadeEnemy.x,shadeEnemy.z)&&g.VisibleAt(shadeEnemy.x,shadeEnemy.z);
                }
                Require(clearSpot,"real line of sight");
                Vector2 beam=new Vector2(shadeEnemy.x-g.X,shadeEnemy.z-g.Z).normalized;
                g.FaceX=beam.x;g.FaceZ=beam.y;g.battery=100;
                yield return KeyUntil(Key.F,()=>g.flashlight);
                float firstShieldDeadline=Time.realtimeSinceStartup+.65f;
                while(g.flashlight&&!shadeEnemy.ShadeShield&&Time.realtimeSinceStartup<firstShieldDeadline)
                {
                    // Keep the controlled aim on the actual moving actor while
                    // waiting for a real simulation frame after the input.
                    beam=new Vector2(shadeEnemy.x-g.X,shadeEnemy.z-g.Z).normalized;g.FaceX=beam.x;g.FaceZ=beam.y;
                    yield return null;
                }
                Require(g.flashlight&&shadeEnemy.ShadeShield,"actual flashlight input repels Shade");
                yield return Capture("ShadeFlashlightShield",.12f);
                Require(GameObject.Find("Shade faded beanie")!=null&&shadeEnemy.shadeCooldown>0,"actual distinct skinned outfit and cooldown");
                yield return KeyUntil(Key.F,()=>!g.flashlight);Require(!g.flashlight,"actual light switches off");g.FaceX=-beam.x;g.FaceZ=-beam.y;
                yield return WaitObserved(()=>!shadeEnemy.ShadeShield,10,"retreat after switching off light");
                Require(!shadeEnemy.ShadeShield&&shadeEnemy.shadeCooldown>0,"retreat ends without stun lock");
                if(shadeEnemy.intent!=Intent.Hunt)
                {
                    // A retreat can move the Shade beyond its current dark sight range.
                    // Step back into a clear sight lane to demonstrate pursuit after the light goes out.
                    for(int n=0;n<12;n++)
                    {
                        float a=n*.523599f;Stand(shadeEnemy.x+3.8f*Mathf.Cos(a),shadeEnemy.z+3.8f*Mathf.Sin(a));
                        if(g.inside==null&&!g.obstacles.Exists(b=>b.Overlaps(g.X,g.Z))&&g.Clear(g.X,g.Z,shadeEnemy.x,shadeEnemy.z))
                        {g.FaceX=Mathf.Cos(a);g.FaceZ=Mathf.Sin(a);break;}
                    }
                }
                yield return null;yield return Capture("ShadeDarkPursuit",.20f);
                Require(!shadeEnemy.ShadeShield&&(shadeEnemy.intent==Intent.Hunt||shadeEnemy.intent==Intent.Search||shadeEnemy.intent==Intent.Investigate)&&shadeEnemy.shadeCooldown>0,"dark hunt or local search resumes: "+shadeEnemy.intent);
                Debug.Log("Night Shade smoke PASS: actual woodland spawn, F-key shield reaction, unique outfit, renewed dark threat");
                inRun=false;RequestOrderlyExit();yield break;
            }
            if(mistSmoke)
            {
                void Require(bool ok,string what)
                {
                    if(ok)return;Debug.LogError("Morning mist smoke failed: "+what);inRun=false;RequestOrderlyExit(1);
                    throw new System.InvalidOperationException(what);
                }
                var g=new Expedition{scares=false,silence=999,minutes=385};
                g.enemies.Clear();for(int n=0;n<9;n++)if(!g.explored.Contains(n))g.explored.Add(n);
                void Stand(float x,float z){g.X=g.CameraX=x;g.Z=g.CameraZ=z;g.Refresh(true);g.Travel(0);g.revision++;g.Plant();}
                Stand(Reedwater.PierEnd-.5f,Reedwater.Z);Enter(g);zoom=8.1f;g.noticeTime=0;
                yield return Capture("ReedwaterMorningMist",.24f);
                Require(g.Mist>.8f&&GameObject.Find("Morning ground mist")!=null&&RenderSettings.fogDensity>.008f,"actual low mist in pond");
                g.minutes=780;
                yield return Capture("ReedwaterClearNoon",.24f);
                Require(g.Mist==0&&GameObject.Find("Morning ground mist")==null&&RenderSettings.fogDensity<.006f,"no lingering midday fog");
                g.minutes=385;Stand(OrchardFruit.TreeX+.89f,OrchardFruit.TreeZ(0));zoom=6.8f;
                yield return Capture("OrchardMorningMist",.18f);
                Require(g.Mist>.5f&&GameObject.Find("Morning ground mist")!=null,"actual farmland ground mist");
                Debug.Log("Morning mist smoke PASS: real pond and orchard ground wisps, lighting, HUD, and clear noon");
                inRun=false;RequestOrderlyExit();yield break;
            }
            if(orchardFruitSmoke)
            {
                void Require(bool ok,string what)
                {
                    if(ok)return;Debug.LogError("Orchard fruit smoke failed: "+what);inRun=false;RequestOrderlyExit(1);
                    throw new System.InvalidOperationException(what);
                }
                var g=new Expedition{scares=false,silence=999,minutes=750};
                g.enemies.Clear();for(int n=0;n<9;n++)if(!g.explored.Contains(n))g.explored.Add(n);
                void Stand(float x,float z){g.X=g.CameraX=x;g.Z=g.CameraZ=z;g.Refresh(true);g.Travel(0);g.revision++;g.Plant();}
                Stand(OrchardFruit.TreeX+.89f,OrchardFruit.TreeZ(0));Enter(g);zoom=5.6f;
                yield return Capture("OrchardRipeFruit",.15f);
                Require(GameObject.Find("Ripe orchard apple 0 A")!=null&&g.ForestPrompt.Contains("apples"),"real fruit and approach");
                yield return KeyTap(Key.E);Require(g.OrchardGathering,"actual E timed picking");
                yield return Capture("OrchardPicking",.28f);
                yield return WaitObserved(()=>!g.ForestBusy,18,"timed apple harvest");
                Require(g.bag.Count(Item.Apple)==2&&!g.AppleAvailable(0),"actual two apples");
                yield return Capture("OrchardPicked",.14f);Require(GameObject.Find("Ripe orchard apple 0 A")==null,"real fruit visual depletion");
                Show(ScreenMode.Pack);selected=System.Array.FindIndex(g.bag.ids,id=>id==(int)Item.Apple);
                Require(selected>=0&&catalog.icons[(int)Item.Apple]!=null&&g.bag.AppleDeadline(selected)>g.MealNow+Expedition.AppleLifetime-10,"actual picked apple icon and three-day game deadline");
                yield return Capture("AppleInventory",.18f);
                Show(ScreenMode.Play);int appleSlot=System.Array.FindIndex(g.bag.ids,id=>id==(int)Item.Apple);g.Drop(appleSlot);
                yield return Capture("AppleGroundModel",.17f);Require(GameObject.Find("Apple.0")!=null,"actual dropped apple model");
                var droppedApple=g.drops.Find(o=>o.state.item==(int)Item.Apple);Require(droppedApple!=null,"apple on ground");g.Act(droppedApple,"Pick up");
                Show(ScreenMode.Pack);g.hunger=60;g.thirst=50;appleSlot=System.Array.FindIndex(g.bag.ids,id=>id==(int)Item.Apple);UseItem(appleSlot);
                Require(g.bag.Count(Item.Apple)==1&&g.hunger==42&&g.thirst==43,"actual item use and hydration");
                Show(ScreenMode.Play);g.day+=2;Stand(OrchardFruit.TreeX+.89f,OrchardFruit.TreeZ(0));yield return Capture("OrchardRegrowth",.15f);
                Require(GameObject.Find("Ripe orchard apple 0 A")!=null&&g.AppleAvailable(0),"actual fruit regeneration");
                Debug.Log("Orchard fruit smoke PASS: real E harvest, visible depletion and regrowth, distinct icon/model and eating");
                inRun=false;RequestOrderlyExit();yield break;
            }
            if(nightWatchSmoke)
            {
                void Require(bool ok,string what)
                {
                    if(ok)return;Debug.LogError("Night watch smoke failed: "+what);inRun=false;RequestOrderlyExit(1);
                    throw new System.InvalidOperationException(what);
                }
                var g=new Expedition{scares=true,silence=999,minutes=1100,day=2,Done=true,Kit=true};
                g.enemies.Clear();for(int n=0;n<9;n++)if(!g.explored.Contains(n))g.explored.Add(n);
                void Stand(float x,float z){g.X=g.CameraX=x;g.Z=g.CameraZ=z;g.Refresh(true);g.Travel(0);g.revision++;g.Plant();}
                Stand(0,0);Enter(g);yield return KeyTap(Key.J);fieldLeadsOpen=true;guideOpen=false;selectedLead=Expedition.ReconLead;
                yield return Capture("NightWatchLead",.16f);
                Require(g.StartFieldLead(Expedition.ReconLead),"sixth lead accepted");
                Show(ScreenMode.Play);zoom=8.1f;Stand(60,51);Require(g.ProcessionAlive(0)==5,"actual route group");
                var watchLeader=g.enemies.Find(e=>e.id==NightProcession.Routes[0].first);
                float watchDirection=Mathf.Sign(watchLeader.processionZ-watchLeader.z);
                bool spot=false;
                for(int n=0;n<8&&!spot;n++)
                {
                    float side=n%2==0?1:-1;
                    float wx=60+side*(5.8f+n/2*.35f),wz=watchLeader.z+watchDirection*3.1f;
                    Stand(wx,wz);
                    spot=g.inside==null&&!g.obstacles.Exists(b=>b.Overlaps(wx,wz))&&
                        g.enemies.FindAll(e=>NightProcession.Group(e.id)==0&&g.Range(e.x,e.z)>=4.6f&&g.Range(e.x,e.z)<=13&&g.Clear(wx,wz,e.x,e.z)).Count>=3;
                }
                Require(spot,"safe real observation viewpoint");
                InputSystem.QueueStateEvent(kb,new KeyboardState(Key.LeftCtrl));yield return null;yield return null;
                yield return WaitObserved(()=>g.WatchProgress>=.18f||g.FieldLeadReady,8,"observation started");
                Require(g.WatchProgress>0||g.FieldLeadReady,"real crouch starts observation");
                yield return Capture("NightWatchObservation",.14f);
                yield return WaitObserved(()=>g.FieldLeadReady,18,"field lead after observation");
                Require(g.FieldLeadReady&&!g.TurnInFieldLead(),"actual completed observation, shelter still required");
                yield return Capture("NightWatchReportReady",.12f);
                InputSystem.QueueStateEvent(kb,new KeyboardState());yield return null;
                g.enemies.Clear();Stand(0,0);yield return KeyTap(Key.J);
                int before=g.locker.Count(Item.Ammo);Require(g.TurnInFieldLead()&&g.locker.Count(Item.Ammo)==before+6,"real reward");
                yield return Capture("NightWatchReportFiled",.18f);
                Debug.Log("Night watch smoke PASS: actual journal, live roaming group, real crouch observation and shelter reward");
                inRun=false;RequestOrderlyExit();yield break;
            }
            if(processionSmoke)
            {
                void Require(bool ok,string what)
                {
                    if(ok)return;Debug.LogError("Night procession smoke failed: "+what);inRun=false;RequestOrderlyExit(1);
                    throw new System.InvalidOperationException(what);
                }
                var g=new Expedition{scares=true,silence=999,minutes=1100,day=2};
                g.enemies.Clear();for(int n=0;n<9;n++)if(!g.explored.Contains(n))g.explored.Add(n);
                void Stand(float x,float z){g.X=g.CameraX=x;g.Z=g.CameraZ=z;g.Refresh(true);g.Travel(0);g.revision++;g.Plant();}
                Stand(60,51);Require(g.ProcessionAlive(0)==5,"actual Mercy group");
                Enter(g);zoom=6.8f;
                InputSystem.QueueStateEvent(kb,new KeyboardState(Key.LeftCtrl));yield return null;
                var lead=g.enemies.Find(e=>e.id==NightProcession.Routes[0].first);
                float heading=Mathf.Sign(lead.processionZ-lead.z);
                Stand(lead.x+2.7f,lead.z+heading*5.7f);
                yield return Capture("MercyNightProcession",.18f);
                Require(g.enemies.FindAll(e=>NightProcession.Group(e.id)==0&&GameObject.Find("Infected "+e.id)!=null).Count>=2&&g.ProcessionAlive(0)==5,"rendered moving group");
                g.Noise(g.X,g.Z,25,"alarm");yield return new WaitForSecondsRealtime(.35f);
                Require(g.enemies.FindAll(e=>NightProcession.Group(e.id)==0&&(e.intent==Intent.Investigate||e.intent==Intent.Hunt)).Count>=3,"group actually notices noise");
                yield return Capture("MercyProcessionAlert",.13f);
                Stand(-15,-95);Require(g.ProcessionAlive(1)==5,"actual police south road group");
                lead=g.enemies.Find(e=>e.id==NightProcession.Routes[1].first);
                heading=Mathf.Sign(lead.processionX-lead.x);Stand(lead.x+heading*5.7f,lead.z+2.7f);
                yield return Capture("PoliceNightProcession",.2f);
                Require(g.enemies.FindAll(e=>NightProcession.Group(e.id)==1&&GameObject.Find("Infected "+e.id)!=null).Count>=2&&g.ProcessionAlive(1)==5,"visible independent second route");
                InputSystem.QueueStateEvent(kb,new KeyboardState());yield return null;
                Debug.Log("Night procession smoke PASS: physical Mercy and police groups, local noise interruption, bounded population");
                inRun=false;RequestOrderlyExit();yield break;
            }
            if(guideSmoke)
            {
                void Require(bool ok,string what)
                {
                    if(ok)return;Debug.LogError("Trail guide smoke failed: "+what);inRun=false;RequestOrderlyExit(1);
                    throw new System.InvalidOperationException(what);
                }
                var g=new Expedition{scares=false,silence=999,minutes=760};
                g.enemies.Clear();for(int n=0;n<9;n++)if(!g.explored.Contains(n))g.explored.Add(n);
                g.Refresh(true);Enter(g);
                yield return KeyTap(Key.J);Require(mode==ScreenMode.Journal,"actual J opens journal");
                guideOpen=true;fieldLeadsOpen=false;guideSelected=2;
                yield return Capture("TrailGuideJournal",.21f);
                Require(g.TrackGuide(2)&&g.Objective=="Reedwater Pond","guide selects early outing");
                Show(ScreenMode.Play);yield return Capture("TrailGuideBearing",.14f);
                Require(g.Destination(out float gx,out float gz)&&Mathf.Abs(gx-ForestGoods.FishX)<.01f,"actual bearing tracks pond");
                yield return KeyTap(Key.M);Require(mode==ScreenMode.Map,"actual map key");
                pan=new Vector2(-gx,gz)*chartScale;yield return Capture("TrailGuideMap",.21f);
                g.ClearGuide();Show(ScreenMode.Play);
                Require(g.Objective=="Recover the clinic kit"&&!g.Done,"clearing guide returns to story untouched");
                Debug.Log("Trail guide smoke PASS: actual journal and map keys, exploration page, HUD bearing, story restoration");
                inRun=false;RequestOrderlyExit();yield break;
            }
            if(gazeSmoke)
            {
                void Require(bool ok,string what)
                {
                    if(ok)return;Debug.LogError("Gaze smoke failed: "+what);inRun=false;RequestOrderlyExit(1);
                    throw new System.InvalidOperationException(what);
                }
                var g=new Expedition{X=-96,Z=60,CameraX=-96,CameraZ=60,scares=false,silence=999,minutes=760};
                g.enemies.Clear();for(int n=0;n<9;n++)if(!g.explored.Contains(n))g.explored.Add(n);
                g.Refresh(true);Enter(g);zoom=5.35f;
                InputSystem.QueueStateEvent(kb,new KeyboardState(Key.LeftCtrl));yield return null;yield return null;
                Require(controls.Crouch,"actual crouch input");
                Infected target=null;
                for(int n=0;n<12;n++)
                {
                    float a=n*.523599f,dx=Mathf.Cos(a),dz=Mathf.Sin(a),x=g.X+dx*2.9f,z=g.Z+dz*2.9f;
                    if(g.obstacles.Exists(b=>b.Overlaps(x,z))||!g.Clear(g.X,g.Z,x,z))continue;
                    target=new Infected(9879,x,z){gazeX=dx,gazeZ=dz};break;
                }
                Require(target!=null,"clear actual rear lane");g.enemies.Add(target);
                yield return Capture("GazeRearSneak",.26f);
                Require(target.intent==Intent.Idle&&controls.Crouch,"rear approach stays unnoticed");
                g.Noise(g.X,g.Z,18,"alarm");
                yield return Capture("GazeNoiseTurnsWalker",.12f);
                Require(target.intent==Intent.Hunt,"sound turned gaze and revealed silhouette");
                InputSystem.QueueStateEvent(kb,new KeyboardState());yield return null;
                Debug.Log("Infected gaze smoke PASS: actual crouch key, visible rear-facing walker, noise turn and pursuit");
                inRun=false;RequestOrderlyExit();yield break;
            }
            if(merchantBehaviorSmoke)
            {
                void Require(bool ok,string what)
                {
                    if(ok)return;Debug.LogError("Merchant behavior smoke failed: "+what);inRun=false;RequestOrderlyExit(1);
                    throw new System.InvalidOperationException(what);
                }
                var g=new Expedition{scares=false,silence=999,minutes=750};
                g.enemies.Clear();for(int n=0;n<9;n++)if(!g.explored.Contains(n))g.explored.Add(n);
                void Stand(float x,float z){g.X=g.CameraX=x;g.Z=g.CameraZ=z;g.Refresh(true);g.Travel(0);g.revision++;g.Plant();}
                Stand(OrchardTrade.X,OrchardTrade.Z-16);Stand(OrchardTrade.X-1.65f,OrchardTrade.Z);Enter(g);zoom=5.7f;
                var p=g.OrchardMerchant;var e=new Infected(993,p.x+.76f,p.z+.3f);
                g.enemies.Add(e);
                for(int n=0;n<5;n++){e.cooldown=0;g.Think(.005f,true);}
                Require(g.traderHp>0&&g.traderHp<50&&e.intent==Intent.Hunt,"infected actually target and wound merchant");
                yield return Capture("MerchantInDanger",.15f);
                g.enemies.Clear();Stand(p.x-1.2f,p.z);g.noticeTime=0;
                yield return KeyTap(Key.E);
                Require(mode==ScreenMode.Trade&&g.CanAidMerchant,"actual E offers medical aid");
                yield return Capture("MerchantInjured",.15f);
                int oldBandages=g.bag.Count(Item.Bandage);float hp=g.traderHp;tradeResponse=g.AidMerchant();
                Require(tradeResponse=="Rowan treated"&&g.traderHp>hp&&g.bag.Count(Item.Bandage)==oldBandages-1,"actual bandage and health");
                yield return Capture("MerchantTreated",.18f);
                Debug.Log("Merchant behavior smoke PASS: infected target, visible injured NPC, real E aid and bandage consumption");
                inRun=false;RequestOrderlyExit();yield break;
            }
            if(fieldCampSmoke)
            {
                void Require(bool ok,string what)
                {
                    if(ok)return;Debug.LogError("Field camp smoke failed: "+what);inRun=false;RequestOrderlyExit(1);
                    throw new System.InvalidOperationException(what);
                }
                var g=new Expedition{scares=false,silence=999,minutes=1200,fatigue=65,wetness=70,chill=70};
                g.enemies.Clear();for(int n=0;n<9;n++)if(!g.explored.Contains(n))g.explored.Add(n);
                g.bag.Add(Item.Wood);g.bag.AddFish(g.MealNow+Expedition.RawFishLifetime);
                void Stand(float x,float z){g.X=g.CameraX=x;g.Z=g.CameraZ=z;g.Refresh(true);g.Travel(0);g.revision++;g.Plant();}
                Stand(Foxglove.RingX,Foxglove.RingZ+1.2f);Enter(g);zoom=5.7f;g.noticeTime=0;
                yield return KeyTap(Key.E);Require(mode==ScreenMode.FieldFire,"actual E opens campfire controls");
                fireResponse=g.TendFieldFire("Add fuel");Require(g.FieldFireLit&&g.bag.Count(Item.Wood)==0,"real fuel");
                yield return Capture("FieldFireMenu",.18f);
                fireResponse=g.TendFieldFire("Cook fish");Require(g.bag.Count(Item.Ration)==1&&g.bag.Count(Item.Fish)==0,"cooking real catch");
                fireResponse=g.TendFieldFire("Warm up");Require(g.wetness<50&&g.chill<50,"real warmth effect");
                Show(ScreenMode.Play);yield return Capture("FieldFireLit",.32f);
                Require(GameObject.Find("Burn site")!=null,"actual rendered flame");
                Stand(Foxglove.TentX,Foxglove.TentZ);g.wetness=g.chill=0;
                yield return KeyTap(Key.E);Require(g.ForestRestWork,"actual E rest");
                yield return Capture("FieldTentRest",.24f);
                float priorFatigue=g.fatigue,fieldCampDeadline=Time.realtimeSinceStartup+12;
                while(g.ForestBusy&&Time.realtimeSinceStartup<fieldCampDeadline)yield return null;
                Require(!g.ForestBusy&&g.fatigue<priorFatigue-20,"rest restores fatigue");
                yield return Capture("FieldTentRecovered",.16f);
                Debug.Log("Field camp smoke PASS: real E menus, wood, fish cooking, warmth, visible fire and tent rest");
                inRun=false;RequestOrderlyExit();yield break;
            }
            if(barterSmoke)
            {
                void Require(bool ok,string what)
                {
                    if(ok)return;Debug.LogError("Barter smoke failed: "+what);inRun=false;RequestOrderlyExit(1);
                    throw new System.InvalidOperationException(what);
                }
                var g=new Expedition{scares=false,silence=999,minutes=750};
                g.enemies.Clear();for(int n=0;n<9;n++)if(!g.explored.Contains(n))g.explored.Add(n);
                g.bag.Add(Item.Parts,2);g.bag.Add(Item.Wood);g.bag.Add(Item.Fuel);g.bag.AddFish(g.MealNow+Expedition.RawFishLifetime,2);
                void Stand(float x,float z){g.X=g.CameraX=x;g.Z=g.CameraZ=z;g.Refresh(true);g.Travel(0);g.revision++;g.Plant();}
                Stand(OrchardTrade.X,OrchardTrade.Z-16);Stand(OrchardTrade.X-1.65f,OrchardTrade.Z);
                Enter(g);zoom=5.5f;g.noticeTime=0;yield return Capture("OrchardStall",.18f);
                Require(g.CanTrade&&GameObject.Find("Rowan's orchard barter")!=null&&GameObject.Find("Neighbor 10")!=null,"visible NPC and stall");
                yield return KeyTap(Key.E);
                Require(mode==ScreenMode.Trade,"actual E opens barter");
                yield return Capture("OrchardTradeMenu",.2f);
                tradeResponse=g.Exchange(0);
                Require(tradeResponse=="Trade complete"&&g.bag.Count(Item.Parts)==0&&g.TradeRemaining(0)==0,"trade stock and real pack");
                yield return Capture("OrchardTradeSold",.16f);
                Show(ScreenMode.Play);yield return Capture("OrchardSoldStock",.16f);
                g.enemies.Add(new Infected(999,OrchardTrade.X+1.0f,OrchardTrade.Z+2.0f));
                float old=g.OrchardMerchant.z;
                float barterDeadline=Time.realtimeSinceStartup+5;
                while(g.OrchardMerchant.z>old-1 && Time.realtimeSinceStartup<barterDeadline)yield return null;
                Require(!g.CanTrade&&g.OrchardMerchant.z<old-1,"real NPC retreats: "+g.OrchardMerchant.z+" alert "+g.traderAlert);
                yield return Capture("OrchardRetreat",.12f);
                Debug.Log("Barter smoke PASS: physical orchard, E menu, real finite exchange, packs and NPC retreat");
                inRun=false;RequestOrderlyExit();yield break;
            }
            if(fishingSmoke)
            {
                void Require(bool ok,string what)
                {
                    if(ok)return;
                    Debug.LogError("Fishing smoke failed: "+what);inRun=false;RequestOrderlyExit(1);
                    throw new System.InvalidOperationException(what);
                }
                var g=new Expedition{scares=false,silence=999,minutes=750};
                g.enemies.Clear();for(int n=0;n<9;n++)g.explored.Add(n);
                g.bag.Add(Item.Wood);g.bag.Add(Item.Cloth);g.bag.Add(Item.Parts);g.Craft(3);
                Require(g.fishingRig,"actual rig crafting");
                void Stand(float x,float z){g.X=g.CameraX=x;g.Z=g.CameraZ=z;g.Refresh(true);g.Travel(0);g.revision++;g.Plant();}
                Stand(ForestGoods.FishX,ForestGoods.FishZ);Enter(g);zoom=5.1f;g.noticeTime=0;
                yield return Capture("FishingStation",.15f);
                Require(GameObject.Find("Boardwalk fishing station")!=null&&g.ForestPrompt.Contains("Cast"),"real boardwalk station");
                yield return KeyTap(Key.E);
                Require(g.ForestFishingWork,"actual E cast");
                yield return Capture("FishingCast",.55f);
                Require(GameObject.Find("Improvised fishing rod")!=null&&GameObject.Find("Red fishing float")!=null,"visible rod and bobber");
                yield return WaitObserved(()=>!g.ForestBusy,20,"actual fishing catch");
                Require(g.bag.Count(Item.Fish)==1&&g.FishRemaining==1,"caught one raw fish");
                yield return Capture("FishingCaught",.10f);
                Show(ScreenMode.Pack);
                selected=System.Array.FindIndex(g.bag.ids,id=>id==(int)Item.Fish);
                Require(selected>=0&&catalog.icons[(int)Item.Fish]!=null&&g.bag.FishDeadline(selected)>g.MealNow+350,"real inventory fish icon and six-hour catch deadline");
                yield return Capture("FishInventory",.25f);
                Show(ScreenMode.Play);int slot=System.Array.FindIndex(g.bag.ids,id=>id==(int)Item.Fish);
                g.Drop(slot);yield return Capture("FishGroundModel",.18f);
                Require(GameObject.Find("Fish.0")!=null,"rendered fish prefab");
                var dropped=g.drops.Find(o=>o.state.item==(int)Item.Fish);
                Require(dropped!=null,"actual dropped fish");g.Act(dropped,"Pick up");
                var oven=g.shelter.Find(Fixture.Microwave);Stand(oven.X,oven.Z+.67f);g.Act(oven,"Cook fish");
                Require(g.bag.Count(Item.Ration)==1&&g.bag.Count(Item.Fish)==0,"powered oven cooked actual catch");
                yield return Capture("FishCooked",.18f);
                var bait=new Expedition{scares=false,silence=999,minutes=750,fishingRig=true};bait.enemies.Clear();bait.X=bait.CameraX=ForestGoods.FishX;bait.Z=bait.CameraZ=ForestGoods.FishZ;bait.Refresh(true);bait.Travel(0);bait.Plant();bait.bag.AddApple(bait.MealNow-1);bait.bag.AddApple(bait.MealNow+100);Enter(bait);
                Require(bait.CanBaitFish,"actual local bait option");yield return Capture("FishingStaleBaitOption",.12f);
                Require(bait.CastBaitedLine()=="Baited cast started"&&bait.bag.Count(Item.Apple)==1&&bait.bag.FreshAppleCount(bait.MealNow)==1,"actual stale bait paid");
                for(int i=0;i<135&&bait.ForestFishingWork;i++)bait.Step(0,0,false,false,false,.05f);
                Require(bait.bag.Count(Item.Fish)==1&&bait.FishRemaining==1,"same actual fish quota with bait");
                Debug.Log("Fishing smoke PASS: actual E cast, rod and float, raw fish icon and prefab, cooking and finite stale bait");
                inRun=false;RequestOrderlyExit();yield break;
            }
            if(railYard)
            {
                void Require(bool ok,string what)
                {
                    if(ok)return;
                    Debug.LogError("Rail yard smoke failed: "+what);inRun=false;RequestOrderlyExit(1);
                    throw new System.InvalidOperationException(what);
                }
                var g=new Expedition{scares=false,silence=999,minutes=750,Done=true};
                g.enemies.Clear();for(int n=0;n<9;n++)if(!g.explored.Contains(n))g.explored.Add(n);
                Require(g.StartFieldLead(Expedition.RailLead),"fifth lead available");
                var h=g.ByKey(RailYard.Id);var railSignal=g.RailSignal;
                void Stand(float x,float z){g.X=g.CameraX=x;g.Z=g.CameraZ=z;g.Refresh(true);g.Travel(0);g.revision++;g.Plant();}
                void Use(Fitting o,string action)
                {
                    float x=o.X,z=o.Z-.65f;
                    if(o.X>o.house.x+o.house.w-1.5f){x=o.X-.75f;z=o.Z;}
                    if(o.X<o.house.x-o.house.w+1.5f){x=o.X+.75f;z=o.Z;}
                    Stand(x,z);g.Act(o,action);
                }
                Stand(h.x+8.5f,h.z-3.5f);Enter(g);zoom=10.2f;g.noticeTime=0;
                yield return Capture("RailYardExterior",.20f);
                var freight=GameObject.Find("Abandoned boxcar chassis");var trolley=GameObject.Find("Maintenance flat trolley");
                var track=GameObject.Find("Detailed ballast and sleepers");
                Require(GameObject.Find("Sawtooth freight yard")!=null&&freight!=null&&trolley!=null&&track!=null,"actual rail yard and detailed rolling stock");
                foreach(var stock in new[]{freight,trolley,track})
                    Require(stock.GetComponentsInChildren<MeshFilter>().Length>0&&stock.GetComponentsInChildren<Collider>().Length==0,
                        "authored rail detail preserves inert geometry "+stock.name);
                Require(freight.GetComponentsInChildren<Renderer>()[0].sharedMaterials.Length>=6&&
                    track.GetComponentsInChildren<Renderer>()[0].sharedMaterials.Length>=5,"actual rail materials");
                Stand(RailYard.TrackX-2.7f,RailYard.WagonZ);zoom=5.9f;
                yield return Capture("RailBoxcarDetail",.20f);
                Stand(RailYard.Track2X+2.2f,RailYard.TrolleyZ);zoom=5.4f;
                yield return Capture("RailTrolleyDetail",.20f);
                Use(h.Find(Fixture.Note),"Inspect");Use(h.Find(Fixture.Panel),"Switch on");
                Stand(RailYard.MastX-1.8f,RailYard.MastZ-1.6f);zoom=5.5f;
                yield return Capture("RailSignalRed",.2f);
                Require(!g.SignalLive&&GameObject.Find("Freight signal lens")!=null,"red signal visual before repair");
                g.bag.Add(Item.Parts);Use(railSignal,"Test freight signal");Require(g.SignalLive&&g.bag.Count(Item.Parts)==0,"actual fuse repair");
                Stand(RailYard.MastX-1.8f,RailYard.MastZ-1.6f);yield return Capture("RailSignalGreen",.20f);
                var cache=h.items.Find(o=>o.id==RailYard.Cache);Use(cache,"Release");zoom=4.7f;
                Require(!cache.state.locked&&cache.state.stock==2,"finite fuel reserve opened");
                yield return Capture("RailFuelReserve",.20f);
                Use(cache,"Inspect");Require(g.FieldLeadReady,"report ready");
                Show(ScreenMode.Journal);fieldLeadsOpen=true;
                yield return Capture("RailFieldLead",.18f);
                Show(ScreenMode.Play);Stand(0,0);Require(g.TurnInFieldLead()&&g.locker.Count(Item.Fuel)==2,"return report paid once");
                Debug.Log("Rail yard smoke PASS: rolling stock, red/green signal, finite reserve and fifth journal outing");
                inRun=false;RequestOrderlyExit();yield break;
            }
            if(residentGrowth)
            {
                void Require(bool ok,string what)
                {
                    if(ok)return;
                    Debug.LogError("Resident development smoke failed: "+what);inRun=false;RequestOrderlyExit(1);
                    throw new System.InvalidOperationException(what);
                }
                var g=new Expedition{X=6,Z=0,CameraX=6,CameraZ=0,Open=true,scares=false,minutes=750,silence=999};
                g.enemies.Clear();for(int n=0;n<9;n++)g.explored.Add(n);g.camp.claimed=true;g.camp.nextRaid=99;
                var p=g.camp.people[1];p.x=5.5f;p.z=.35f;p.seen=p.joined=true;p.job=Duty.Builder;p.hunger=p.thirst=5;
                var construct=new Installation{kind=Facility.Fence,bay=0,work=100};g.camp.sites.Add(construct);
                g.Refresh(true);g.Travel(0);g.Advance(25);g.day++;g.Advance(10);
                Require(p.Skill(Duty.Builder)==2&&p.Practice(Duty.Builder)==5&&p.Skill(Duty.Guard)==3,"earned resident practice");
                Enter(g);Show(ScreenMode.Camp);section=3;SelectMember(1);
                yield return Capture("ResidentLearning",.25f);
                Show(ScreenMode.Play);p.x=11;p.z=-3;p.fatigue=90;g.Refresh(true);zoom=5.6f;
                for(int i=0;i<30;i++)g.Step(0,0,false,false,false,.05f);
                Require(p.resting&&p.job==Duty.Builder&&p.x<11,"actual return walk");
                yield return Capture("ResidentRecoveryReturning",.12f);
                g.Open=false;p.x=5.5f;p.z=1;g.Refresh(true);
                for(int i=0;i<25;i++)g.Step(0,0,false,false,false,.05f);
                Require(p.activity.Contains("open entrance")&&p.x>4,"waits outside");
                yield return Capture("ResidentRecoveryDoor",.10f);
                g.Open=true;g.Refresh(true);
                for(int i=0;i<200;i++)g.Step(0,0,false,false,false,.05f);
                Require(p.x<4&&p.resting,"walks indoors once open");
                yield return Capture("ResidentRecoveryInside",.12f);
                g.Advance(370);g.Step(0,0,false,false,false,.05f);
                Require(!p.resting&&p.job==Duty.Builder&&p.fatigue<50,"recovery resumes prior role");
                Show(ScreenMode.Camp);section=3;SelectMember(1);
                yield return Capture("ResidentRecoveredRoster",.22f);
                Debug.Log("Resident development smoke PASS: learned trade, physical rest return, closed-door wait and job resumption");
                inRun=false;RequestOrderlyExit();yield break;
            }
            if(skills)
            {
                void Require(bool ok,string what)
                {
                    if(ok)return;
                    Debug.LogError("Player skills smoke failed: "+what);inRun=false;RequestOrderlyExit(1);
                    throw new System.InvalidOperationException(what);
                }
                var g=new Expedition{scares=false,silence=999,minutes=750,Done=true};
                g.enemies.Clear();
                void Stand(float x,float z){g.X=g.CameraX=x;g.Z=g.CameraZ=z;g.Refresh(true);g.Travel(0);g.enemies.Clear();g.revision++;g.Plant();}
                for(int n=0;n<6;n++)Stand((n%3-1)*60,(n/3-1)*60);
                Require(g.SkillXP(PlayerSkill.Trailcraft)==5&&g.SkillRank(PlayerSkill.Trailcraft)==1,"real discovery progression");
                for(int n=0;n<4;n++)
                {
                    g.health=70;g.bleeding=1;g.woundLoad=36;g.bag.Add(Item.Bandage);g.Consume(Item.Bandage);
                }
                Require(g.SkillRank(PlayerSkill.Care)==1,"meaningful medical treatment rank");
                Stand(0,0);g.camp.claimed=true;g.camp.nextRaid=99;
                var s=new Installation{kind=Facility.Hearth,bay=0,work=4};var other=new Installation{kind=Facility.Bunk,bay=1,work=4};
                g.camp.sites.Add(s);g.camp.sites.Add(other);g.Construct(s,"Work");g.Construct(other,"Work");
                Require(g.SkillRank(PlayerSkill.Workshop)==1,"manual construction rank");
                Enter(g);Show(ScreenMode.Record);skillsOpen=true;
                yield return Capture("PlayerSkills",.30f);
                Require(g.GatherMultiplier<1&&g.CareBonus==1&&g.WorkshopMultiplier>1,"three practical benefits active");
                skillsOpen=false;yield return Capture("PlayerSkillsEquipment",.15f);
                Debug.Log("Player skills smoke PASS: real skill gains, practical benefits, and survivor Skills tab");
                inRun=false;RequestOrderlyExit();yield break;
            }
            if(foxglove)
            {
                void Require(bool ok,string what)
                {
                    if(ok)return;
                    Debug.LogError("Foxglove smoke failed: "+what);inRun=false;RequestOrderlyExit(1);
                    throw new System.InvalidOperationException(what);
                }
                var g=new Expedition{X=0,Z=0,scares=false,silence=999,minutes=750,Done=true};
                g.enemies.Clear();for(int n=0;n<9;n++)if(!g.explored.Contains(n))g.explored.Add(n);
                bool started=g.StartFieldLead(Expedition.FoxgloveLead);Require(started,"fourth lead available");
                void Stand(float x,float z){g.X=g.CameraX=x;g.Z=g.CameraZ=z;g.Refresh(true);g.Travel(0);g.revision++;g.Plant();}
                void Use(Fitting o,string action)
                {
                    float x=o.X,z=o.Z-.68f;
                    if(o.X>o.house.x+o.house.w-1.5f){x=o.X-.75f;z=o.Z;}
                    if(o.X<o.house.x-o.house.w+1.5f){x=o.X+.70f;z=o.Z;}
                    Stand(x,z);g.Act(o,action);
                }
                var h=g.ByKey(Foxglove.Hut);Stand(Foxglove.X+1.9f,Foxglove.Z-3.5f);Enter(g);zoom=9.1f;g.noticeTime=0;
                yield return Capture("FoxgloveCampground",.24f);
                Require(GameObject.Find("Foxglove campground")!=null&&GameObject.Find("Open A-frame camp tent")!=null&&GameObject.Find("FOXGLOVE CAMP")!=null,"actual campsite art");
                g.minutes=450;Stand(Foxglove.TarpX,Foxglove.TarpZ);zoom=5.4f;
                Require(g.RainCover&&!g.Indoors,"outdoor rainfly shelter");
                yield return Capture("FoxgloveRainfly",.17f);
                Require(foxFly!=null&&!foxFly.activeSelf,"rainfly cutaway keeps survivor visible");
                var door=h.Find(Fixture.Door);Use(door,"Open");
                var log=h.Find(Fixture.Note);Use(log,"Inspect");
                Require(g.foxgloveBriefed&&g.fieldLeadStep==1,"log read");
                var cache=h.items.Find(o=>o.id==Foxglove.Cache);Use(cache,"Release");
                Require(!cache.state.locked&&cache.state.stock==2,"cache unlocked");
                zoom=4.8f;yield return Capture("FoxgloveSupplyHut",.2f);
                Use(g.ByKey(Reedwater.Cabin).Find(Fixture.Note),"Inspect");
                Require(g.FieldLeadReady,"fourth report ready");
                Show(ScreenMode.Journal);fieldLeadsOpen=true;
                yield return Capture("FoxgloveJournal",.18f);
                Show(ScreenMode.Play);Stand(0,0);Require(g.TurnInFieldLead()&&g.locker.Count(Item.Cell)==2,"reward on return");
                Debug.Log("Foxglove smoke PASS: new campsite art, rain tarp, locked supplies and fourth journal excursion");
                inRun=false;RequestOrderlyExit();yield break;
            }
            if(urbanInfected)
            {
                void Require(bool ok,string what)
                {
                    if(ok)return;
                    Debug.LogError("Urban infected smoke failed: "+what);inRun=false;RequestOrderlyExit(1);
                    throw new System.InvalidOperationException(what);
                }
                var g=new Expedition{scares=true,silence=999,minutes=750};
                for(int n=0;n<9;n++)if(!g.explored.Contains(n))g.explored.Add(n);g.enemies.Clear();
                void Stand(Parcel h,float x,float z)
                {
                    g.level=h.Level;g.X=g.CameraX=x;g.Z=g.CameraZ=z;
                    g.Refresh(true);g.Travel(0);g.revision++;g.Plant();
                }
                var h=g.ByKey(Parcel.WardFloor);Stand(h,h.x,h.z-h.d+1.2f);
                var patient=g.enemies.Find(e=>e.id==3000+h.id);
                Require(patient!=null&&patient.variant==InfectedVariant.WardDrifter,"actual ward encounter");
                patient.stagger=50;patient.cooldown=50;g.scares=false;
                Stand(h,patient.x+.74f,patient.z-.36f);Enter(g);zoom=3.4f;g.noticeTime=0;
                yield return Capture("WardDrifterOutlook",.18f);
                Require(GameObject.Find("Ward patient pale gown")!=null&&GameObject.Find("Ward patient head dressing")!=null,"patient outfit present");
                g.enemies.Clear();g.scares=true;
                var stationUpper=g.ByKey(Parcel.PoliceFloor);Stand(stationUpper,stationUpper.x,stationUpper.z-2);
                var listener=g.enemies.Find(e=>e.id==Parcel.PolicePrisoner);
                Require(listener!=null&&listener.variant==InfectedVariant.Listener,"actual detention listener");
                var officer=g.enemies.Find(e=>e.id==Parcel.PoliceOfficer);Require(officer!=null&&officer.armored,"existing armored officer");
                listener.stagger=50;listener.cooldown=50;g.scares=false;
                Stand(stationUpper,listener.x+.65f,listener.z-.27f);zoom=3.5f;g.noticeTime=0;
                yield return Capture("ListenerOutlook",.18f);
                Require(GameObject.Find("Listener dark hood")!=null&&GameObject.Find("Listener faded eye wrap")!=null,"listener outfit present");
                Debug.Log("Urban infected smoke PASS: actual ward patient and detention listener silhouettes, existing armored officer");
                inRun=false;RequestOrderlyExit();yield break;
            }
            if(forestGoods)
            {
                void Require(bool ok,string what)
                {
                    if(ok)return;
                    Debug.LogError("Forest goods smoke failed: "+what);inRun=false;RequestOrderlyExit(1);
                    throw new System.InvalidOperationException(what);
                }
                var g=new Expedition{scares=false,silence=999,minutes=750};
                g.enemies.Clear();for(int n=0;n<9;n++)if(!g.explored.Contains(n))g.explored.Add(n);
                void Stand(float x,float z){g.X=g.CameraX=x;g.Z=g.CameraZ=z;g.Refresh(true);g.Travel(0);g.revision++;g.Plant();}
                void Node(int i)
                {
                    var f=ForestGoods.All[i];
                    for(int n=0;n<12;n++)
                    {
                        float t=n*.523599f;Stand(f.x+.65f*Mathf.Cos(t),f.z+.65f*Mathf.Sin(t));
                        if(!g.obstacles.Exists(b=>b.Overlaps(g.X,g.Z))&&g.Clear(g.X,g.Z,f.x,f.z)&&g.inside==null&&
                            !g.ShoreWading && g.ForestPrompt.Length>0)return;
                    }
                    Require(false,"node accessible");
                }
                Node(0);Enter(g);zoom=4.7f;g.noticeTime=0;
                yield return Capture("ForestHerbsReady",.15f);
                Require(GameObject.Find("Forest herb patch 0")!=null&&g.ForestPrompt.Contains("herbs"),"visual herb patch and action");
                yield return KeyUntil(Key.E,()=>g.ForestBusy);
                Require(g.ForestBusy,"actual E input begins timed gathering");
                yield return Capture("ForestHerbsGathering",.24f);
                yield return WaitObserved(()=>!g.ForestBusy,15,"forest herb gathering");Present();
                Require(g.bag.Count(Item.Herbs)==2&&!g.ForestNodeReady(0)&&!forestHarvest[0].activeSelf,"harvest removes visible growth");
                yield return Capture("ForestHerbsPicked",.13f);
                Node(4);g.noticeTime=0;
                yield return Capture("ForestTrailBoards",.16f);
                yield return KeyUntil(Key.E,()=>g.ForestBusy);
                Require(g.ForestBusy,"actual board gathering input begins");
                for(int i=0;i<70 && g.ForestBusy;i++)g.Step(0,0,false,false,false,.05f);
                Require(g.bag.Count(Item.Wood)==2&&!g.ForestNodeReady(4),"physical trail board recovery");
                Stand(ForestGoods.WaterX,ForestGoods.WaterZ);g.noticeTime=0;
                yield return Capture("PondWaterStation",.15f);
                yield return KeyUntil(Key.E,()=>g.ForestBusy);
                Require(g.ForestBusy&&g.ForestWaterWork,"actual pond draw starts");
                yield return Capture("PondWaterGathering",.24f);
                yield return WaitObserved(()=>!g.ForestBusy,15,"pond raw water gathering");
                Require(!g.ForestBusy&&g.camp.jug==4&&g.bag.Count(Item.Water)==1,"completed actual four litres raw, no clean inventory water created");
                yield return Capture("PondWaterCollected",.10f);
                Show(ScreenMode.Map);ZoomChart(9);pan=new Vector2(-Reedwater.X,Reedwater.Z)*chartScale;
                yield return Capture("ForestResourcesMap",.14f);
                var berryGame=ForestBerryChecks.Starter();berryGame.bag=new Pack();ForestBerryChecks.At(berryGame,0);Enter(berryGame);zoom=4.1f;Show(ScreenMode.Play);Present();yield return null;
                Require(berryGame.BerriesReady(0)&&wildBerryFruitViews!=null&&wildBerryFruitViews[0].activeSelf,"actual ripe fictional berry cluster");
                yield return Capture("ForestWildBerryRipe",.15f);
                yield return KeyUntil(Key.E,()=>berryGame.BerryGathering);Require(berryGame.BerryGathering,"actual E input begins timed berry gather");
                for(int i=0;i<110&&berryGame.BerryGathering;i++)berryGame.Step(0,0,false,false,false,.05f);
                UpdateWildBerryPatches();Require(berryGame.bag.Count(Item.Berries)==2&&!wildBerryFruitViews[0].activeSelf&&catalog.icons[(int)Item.Berries]!=null,"actual picked fruit disappears and inventory icon is valid");
                Present();yield return Capture("ForestWildBerryPicked",.13f);
                Require(berryGame.BerryPatchKnown(0)&&!berryGame.BerryPatchKnown(1)&&berryGame.BerryMapLabel(0)=="Berry patch • picked","only physically observed berry patch mapped and picked state");
                Show(ScreenMode.Map);ZoomChart(9);pan=new Vector2(-ForestBerries.Nodes[0].x,ForestBerries.Nodes[0].z)*chartScale;
                yield return Capture("ForestKnownBerryPatchMap",.16f);
                Debug.Log("Forest goods smoke PASS: actual E gathering, changing plant props, boards, pond jug and map");
                inRun=false;RequestOrderlyExit();yield break;
            }
            if(alarms)
            {
                void Require(bool ok,string what)
                {
                    if(ok)return;
                    Debug.LogError("Alarm smoke failed: "+what);inRun=false;RequestOrderlyExit(1);
                    throw new System.InvalidOperationException(what);
                }
                var g=new Expedition{scares=false,silence=999,minutes=740};
                g.enemies.Clear();for(int n=0;n<9;n++)if(!g.explored.Contains(n))g.explored.Add(n);
                void At(Fitting o)
                {
                    float x=o.X,z=o.Z+(SecurityAlarms.Is(o)?.72f:-.65f);
                    if(!o.house.Contains(x,z)){x=o.X+(o.X>o.house.x?-.65f:.65f);z=o.Z;}
                    g.level=o.house.Level;g.X=g.CameraX=x;g.Z=g.CameraZ=z;
                    g.Refresh(true);g.Travel(0);g.revision++;g.Plant();
                }
                void Use(Fitting o,string action){At(o);g.Act(o,action);}
                var hospital=g.ByKey(Parcel.Mercy);var ward=g.ByKey(Parcel.WardFloor);var hb=ward.Find(Fixture.Panel);
                Use(hospital.Find(Fixture.Note),"Inspect");Use(hb,"Switch on");Use(ward.Find(Fixture.Medicine),"Release");
                var h=g.AlarmAt(ward.id);At(h);Enter(g);zoom=4.8f;
                Require(g.AlarmLive(h),"actual pharmacy release starts alarm");
                yield return Capture("WardAlarmActive");
                var lamp=GameObject.Find("Security alarm beacon");
                Require(lamp!=null&&lamp.GetComponent<Light>().enabled&&GameObject.Find("Red alarm lens")!=null,"rendered alarm beacon");
                Use(hb,"Switch off");At(h);yield return Capture("WardAlarmPowerCut");
                Require(h.state.on&&!g.AlarmLive(h),"breaker quiets alarm");
                Use(hb,"Switch on");Use(h,"Isolate alarm");yield return Capture("WardAlarmIsolated");
                Require(h.state.spent&&!h.state.on,"isolator ends alarm");
                var policeHome=g.ByKey(Parcel.Police);var floor=g.ByKey(Parcel.PoliceFloor);var pb=floor.Find(Fixture.Panel);
                Use(policeHome.Find(Fixture.Note),"Inspect");Use(pb,"Switch on");Use(floor.Find(Fixture.Computer),"Inspect");
                Use(floor.items.Find(f=>f.label==Parcel.HoldingGate),"Release");
                var p=g.AlarmAt(floor.id);At(p);
                yield return Capture("PoliceAlarmActive");
                Require(g.AlarmLive(p)&&GameObject.Find("Security alarm beacon")!=null,"police alarm and its new beacon");
                Use(p,"Isolate alarm");Use(floor.items.Find(f=>f.label==Parcel.EvidenceGate),"Release");
                Require(!g.AlarmLive(p)&&p.state.spent,"second release cannot restart isolated alarm");
                At(p);yield return Capture("PoliceAlarmIsolated");
                Debug.Log("Security alarms smoke PASS: two local beacons, breaker choice and permanent isolation");
                inRun=false;RequestOrderlyExit();yield break;
            }
            if(wounds)
            {
                void Require(bool ok,string what)
                {
                    if(ok)return;
                    Debug.LogError("Wounds smoke failed: "+what);inRun=false;RequestOrderlyExit(1);
                    throw new System.InvalidOperationException(what);
                }
                var g=new Expedition{X=46.5f,Z=32,CameraX=46.5f,CameraZ=32,day=1,minutes=750,
                    health=60,bleeding=1,woundLoad=76,wetness=66,chill=45,scares=false,silence=999};
                g.enemies.Clear();for(int n=0;n<9;n++)if(!g.explored.Contains(n))g.explored.Add(n);
                g.Refresh(true);g.Travel(0);Enter(g);zoom=5.6f;
                Require(g.WoundState=="Feverish"&&g.WoundRecovery<.84f,"persistent wound pressure");
                yield return Capture("WoundsFieldHud",.18f);
                Show(ScreenMode.Record);yield return Capture("WoundsMedicalRecord",.32f);
                Show(ScreenMode.Play);g.X=g.CameraX=0;g.Z=g.CameraZ=0;g.camp.claimed=true;g.camp.nextRaid=99;
                g.camp.water=1;g.locker.Add(Item.Bandage);
                var s=new Installation{kind=Facility.Infirmary,bay=0};g.camp.sites.Add(s);
                g.Refresh(true);g.Travel(0);g.Plant();
                Show(ScreenMode.Camp);section=2;bay=s.bay;yield return Capture("WoundsInfirmary",.15f);
                Require(g.InfirmaryCare(s)=="Infirmary treatment complete"&&g.bleeding==0&&g.woundLoad<40&&g.camp.water==0&&g.locker.Count(Item.Bandage)==0,"procedure pays for, and improves, persistent wounds");
                response="Infirmary treatment complete";
                yield return Capture("WoundsAfterCare",.15f);
                Show(ScreenMode.Record);yield return Capture("WoundsAfterRecord",.30f);
                Debug.Log("Wounds smoke PASS: field HUD, survivor record, infirmary cost and recovery");
                inRun=false;RequestOrderlyExit();yield break;
            }
            if(crows)
            {
                void Require(bool ok,string what)
                {
                    if(ok)return;
                    Debug.LogError("Crow smoke failed: "+what);inRun=false;RequestOrderlyExit(1);
                    throw new System.InvalidOperationException(what);
                }
                var a=CrowRoosts.All[0];
                var g=new Expedition{X=a.x+3.4f,Z=a.z-3.5f,CameraX=a.x+3.4f,CameraZ=a.z-3.5f,day=1,minutes=750,scares=false,silence=999};
                g.enemies.Clear();for(int n=0;n<9;n++)if(!g.explored.Contains(n))g.explored.Add(n);
                g.Refresh(true);g.Travel(0);Enter(g);zoom=5.5f;
                Require(g.CrowPerched(0),"forest flock ready in daylight");
                yield return Capture("CrowPerched",.15f);
                Require(GameObject.Find("Outdoor crow 0-0")!=null,"visible outdoor bird model");
                bool added=false;
                for(int n=0;n<8&&!added;n++)
                {
                    float px=a.x+1.8f*Mathf.Cos(n*.7854f),pz=a.z+1.8f*Mathf.Sin(n*.7854f);
                    if(!g.Clear(px,pz,a.x,a.z))continue;
                    g.enemies.Add(new Infected(944,px,pz){stagger=30,cooldown=30});added=true;
                }
                g.Think(.02f,false);
                Require(added&&g.CrowFlight(0)>2.4f,"infected startles the flock");
                yield return WaitObserved(()=>crowRigs[0][0].root.position.y>.30f,5,"rendered flock lift");
                yield return Capture("CrowFlight",0);
                Require(crowRigs[0][0].root.position.y>.30f,"actual flock taking flight");
                g.enemies.Clear();var b=CrowRoosts.All[2];
                g.X=g.CameraX=b.x+3.35f;g.Z=g.CameraZ=b.z-2.6f;
                g.Refresh(true);g.Travel(0);g.Plant();zoom=5.5f;
                yield return Capture("HospitalCrowRoost",.15f);
                Require(g.CrowPerched(2)&&GameObject.Find("Outdoor crow 2-1")!=null,"hospital grounds populated");
                g.Noise(b.x,b.z-3,28,"gun");
                Require(g.CrowFlight(2)>2.4f,"gun sound scatters hospital flock");
                yield return Capture("HospitalCrowFlight",.38f);
                Debug.Log("Crow smoke PASS: actual forest and hospital flocks, flight, and audio cues");
                inRun=false;RequestOrderlyExit();yield break;
            }
            if(crewSalvage)
            {
                void Require(bool ok,string what)
                {
                    if(ok)return;
                    Debug.LogError("Crew salvage smoke failed: "+what);inRun=false;RequestOrderlyExit(1);
                    throw new System.InvalidOperationException(what);
                }
                var g=new Expedition{X=6,Z=1,CameraX=6,CameraZ=1,minutes=700,Open=true,scares=false,silence=999};
                g.camp.claimed=true;g.camp.nextRaid=99;
                g.enemies.Clear();for(int n=0;n<9;n++)if(!g.explored.Contains(n))g.explored.Add(n);
                var p=g.camp.people[6];p.x=5.4f;p.z=.3f;p.seen=p.joined=true;p.job=Duty.Scavenger;p.salvageRun=2;
                g.Refresh(true);g.Travel(0);Enter(g);zoom=4.9f;
                Show(ScreenMode.Map);ZoomChart(11);pan=Vector2.zero;
                yield return Capture("CrewSalvageMap");
                Show(ScreenMode.Play);yield return Capture("CrewScavengerGoing",.12f);
                for(int i=0;i<250 && p.salvageLoad==0;i++)g.Step(0,0,false,false,false,.05f);
                Require(p.salvageLoad==2&&!g.CacheAvailable(1)&&g.locker.Count(Item.Parts)==0,"pickup and visible cargo, but not delivered yet");
                yield return Capture("CrewScavengerCarrying",.10f);
                Show(ScreenMode.Camp);section=3;SelectMember(6);
                yield return Capture("CrewScavengerCargoRoster");
                Show(ScreenMode.Play);
                for(int i=0;i<250 && p.salvageLoad>0;i++)g.Step(0,0,false,false,false,.05f);
                Require(p.salvageLoad==0&&g.locker.Count(Item.Parts)==4&&g.locker.Count(Item.Wood)==1,"back at camp with finite loot");
                yield return Capture("CrewScavengerDelivered",.12f);
                Debug.Log("Crew salvage smoke PASS: supply map, physical pickup, cargo roster, return and delivery");
                inRun=false;RequestOrderlyExit();yield break;
            }
            if(weather)
            {
                void Require(bool ok,string what)
                {
                    if(ok)return;
                    Debug.LogError("Weather smoke failed: "+what);inRun=false;RequestOrderlyExit(1);
                    throw new System.InvalidOperationException(what);
                }
                var g=new Expedition{X=-90,Z=49,CameraX=-90,CameraZ=49,day=1,minutes=450,scares=false,silence=999};
                g.enemies.Clear();for(int n=0;n<9;n++)if(!g.explored.Contains(n))g.explored.Add(n);
                g.Refresh(true);g.Travel(0);g.Advance(114);Enter(g);zoom=6.2f;
                Require(g.WetState=="Soaked" && g.ChillState=="Cold","storm exposure");
                yield return Capture("StormExposure");
                var lodge=g.ByKey(Rainbreak.Lodge);
                g.X=g.CameraX=lodge.x;g.Z=g.CameraZ=lodge.z-lodge.d-1.24f;
                g.Refresh(true);g.Travel(0);g.Plant();
                Require(g.RainCover,"actual turnout roof");
                yield return Capture("StormShelter");
                g.X=g.CameraX=0;g.Z=g.CameraZ=0;g.camp.claimed=true;g.camp.nextRaid=10;
                var s=new Installation{bay=1,kind=Facility.Hearth};g.camp.sites.Add(s);g.locker.Add(Item.Wood);
                g.Refresh(true);g.Travel(0);g.Plant();Show(ScreenMode.Camp);section=2;bay=s.bay;
                yield return Capture("StoveDrying");
                Require(g.DryAtHearth(s)=="Dried and warmed up"&&g.wetness<18&&g.chill<20,"dry and warm by the camp stove");
                yield return Capture("StoveAfterDrying");
                Debug.Log("Weather smoke PASS: rain exposure, tarp cover, and camp stove drying");
                inRun=false;RequestOrderlyExit();yield break;
            }
            if(companion)
            {
                void Require(bool ok,string what)
                {
                    if(ok)return;
                    Debug.LogError("Companion smoke failed: "+what);inRun=false;RequestOrderlyExit(1);
                    throw new System.InvalidOperationException(what);
                }
                var g=new Expedition{X=8,Z=20,CameraX=8,CameraZ=20,Open=true,minutes=746,scares=false,silence=999};
                g.enemies.Clear();g.Refresh(true);g.obstacles.Clear();
                var p=g.camp.people[1];p.x=8;p.z=18;p.level=0;p.joined=p.seen=p.armed=p.team=p.pistol=true;
                p.order=Order.Hold;p.ammo=5;
                var target=new Infected(9051,8,23.5f){stagger=45,cooldown=45};
                g.enemies.Add(target);
                g.Step(0,0,false,false,false,.03f);
                Require(p.ammo==5 && p.activity.StartsWith("Holding fire"),"ally in lane");
                Enter(g);zoom=4.4f;mode=ScreenMode.Play;
                yield return Capture("CompanionHoldingFire",.17f);
                Require(p.ammo==5,"hold fire persists through live frames");
                g.X=9.64f;g.CameraX=9.64f;
                yield return null;yield return null;
                yield return Capture("CompanionLaneClear",.20f);
                Require(p.ammo==4 && target.hp<100,"shoots once when the lane clears");
                Debug.Log("Companion smoke PASS: hold and fire when the survivor clears the lane");
                inRun=false;RequestOrderlyExit();yield break;
            }
            if(roadside)
            {
                void Require(bool ok,string what)
                {
                    if(ok)return;
                    Debug.LogError("Roadside smoke failed: "+what);inRun=false;RequestOrderlyExit(1);
                    throw new System.InvalidOperationException(what);
                }
                var g=new Expedition{X=-90,Z=49,CameraX=-90,CameraZ=49,day=1,minutes=450,scares=true,silence=999};
                g.enemies.Clear();for(int n=0;n<9;n++)if(!g.explored.Contains(n))g.explored.Add(n);
                void Stand(float x,float z)
                {g.X=g.CameraX=x;g.Z=g.CameraZ=z;g.Refresh(true);g.Travel(0);g.revision++;g.Plant();}
                g.Refresh(true);g.Travel(0);Enter(g);zoom=6.8f;
                Require(g.RainbreakSupplies,"rain encounter active");
                Stand(Rainbreak.X+5,Rainbreak.Z-3);
                yield return Capture("RainbreakTurnout");
                Require(GameObject.Find("Rain-slick tarp panel")!=null&&GameObject.Find("Trail-crew lamp")!=null,"rainbreak art and lamp");
                g.enemies.Clear();g.day=2;g.minutes=1154;
                Stand(-90,-83);Require(g.DuskWatchClattering&&g.DuskWatchSupplies,"dusk encounter and battery stash");
                Stand(DuskWatch.X+4.6f,DuskWatch.Z-3.5f);zoom=6.4f;
                yield return Capture("LastLight");
                Require(GameObject.Find("Wind chime tubes")!=null&&GameObject.Find("Last Light porch lamp")!=null,"chime art and porch lamp");
                var bells=g.DuskWatchChime;
                Stand(bells.X-.55f,bells.Z+.71f);g.Act(bells,"Muffle chime");
                Require(!g.DuskWatchClattering&&g.DuskWatchSupplies,"muffling leaves the battery stash intact");
                yield return Capture("LastLightQuiet");
                Debug.Log("Roadside smoke PASS: rainy turnout, dusk chime, lighting and muffling interaction");
                inRun=false;RequestOrderlyExit();yield break;
            }
            if(distraction)
            {
                void Require(bool ok,string what)
                {
                    if(ok)return;
                    Debug.LogError("Scrap distraction smoke failed: "+what);inRun=false;RequestOrderlyExit(1);
                    throw new System.InvalidOperationException(what);
                }
                var g=new Expedition{X=-96,Z=60,CameraX=-96,CameraZ=60,minutes=760,scares=false,silence=999};
                g.enemies.Clear();for(int n=0;n<9;n++)if(!g.explored.Contains(n))g.explored.Add(n);
                g.bag.Add(Item.Parts,3);
                g.Refresh(true);Enter(g);zoom=5.6f;
                var decoy=new Infected(9934,-96,72){level=0};
                g.enemies.Add(decoy);
                var mouse=InputSystem.AddDevice<Mouse>();smokeMouse=mouse;
                Present(); // Project against the exact camera and floor used by AimScrap.
                var p=view.WorldToScreenPoint(new Vector3(-96,FloorHeight+.03f,67));
                InputSystem.QueueStateEvent(mouse,new MouseState{position=new Vector2(p.x,p.y)});
                yield return null;
                yield return KeyTap(Key.Y);
                Require(g.bag.Count(Item.Parts)==2 && g.scrapFlight>0,"throw input and single scrap");
                Require(Mathf.Abs(g.scrapToX+96)<.31f && g.scrapToZ>65f,"aimed at authored landing: "+g.scrapToX+","+g.scrapToZ);
                Require(decoy.intent==Intent.Idle,"no sound before landing");
                yield return Capture("ScrapInFlight",.12f);
                // Wait for the simulated flight rather than a wall-clock delay
                // that changes with screenshot encoding and workstation frame rate.
                for(int i=0;i<180 && g.scrapFlight>0;i++)yield return null;
                Require(g.scrapFlight==0 && decoy.intent==Intent.Investigate && Mathf.Abs(decoy.tz-g.scrapToZ)<.024f,
                    "infected heard the impact instead of the thrower: flight="+g.scrapFlight+" intent="+decoy.intent+" target="+decoy.tx+","+decoy.tz+" landing="+g.scrapToX+","+g.scrapToZ);
                yield return Capture("ScrapDistraction",.05f);
                Debug.Log("Distraction smoke PASS: Y throws one scrap; infected investigate the landing");
                inRun=false;RequestOrderlyExit();yield break;
            }
            if(fieldBehavior)
            {
                void Require(bool ok,string what)
                {
                    if(ok)return;
                    Debug.LogError("Field behavior smoke failed: "+what);inRun=false;RequestOrderlyExit(1);
                    throw new System.InvalidOperationException(what);
                }
                var g=new Expedition{minutes=744,scares=false,silence=999,Done=true,Open=true};
                g.enemies.Clear();for(int n=0;n<9;n++)if(!g.explored.Contains(n))g.explored.Add(n);
                void Stand(float x,float z)
                {
                    g.X=g.CameraX=x;g.Z=g.CameraZ=z;g.Refresh(true);g.Travel(0);g.Progress();g.revision++;g.Plant();
                }
                Stand(0,0);Enter(g);zoom=5.5f;Show(ScreenMode.Journal);fieldLeadsOpen=true;
                Require(g.StartFieldLead(Expedition.RangerLead),"ranger lead accepted at shelter");
                yield return Capture("FieldLeadJournal");
                Show(ScreenMode.Map);ZoomChart(3.0f);pan=new Vector2(-Reedwater.X,Reedwater.Z)*chartScale;
                yield return Capture("FieldLeadMap");
                Show(ScreenMode.Play);Stand(Reedwater.PierStart+.55f,Reedwater.Z);
                Require(g.fieldLeadStep==1,"boardwalk milestone");
                var note=g.ByKey(Reedwater.Cabin).Find(Fixture.Note);
                Stand(note.X+.64f,note.Z);g.Act(note,"Inspect");
                Require(g.FieldLeadReady,"ranger report ready");
                Stand(0,0);Require(g.TurnInFieldLead()&&g.locker.Count(Item.Wood)==2&&!g.TurnInFieldLead(),"return reward only once");
                var search=new Expedition{X=30,Z=25,Open=true,scares=false,minutes=730};
                search.enemies.Clear();search.obstacles.Clear();
                var e=new Infected(9101,32,25);search.enemies.Add(e);
                search.Think(.05f,false);Require(e.intent==Intent.Hunt,"first sighting");
                search.Z=38;search.Think(.05f,false);
                Require(e.sweeping&&e.sweepX==30&&e.sweepZ==25,"last sighting stays fixed");
                bool sweep=false;
                for(int n=0;n<110;n++){search.Think(.05f,false);sweep|=e.sweepProbe>0;}
                Require(sweep&&e.intent==Intent.Idle,"sweep checked and disengaged");
                Debug.Log("Field behavior smoke PASS: journal, map, return reward, infected sighting and local search");
                inRun=false;RequestOrderlyExit();yield break;
            }
            if(reedwater)
            {
                void Require(bool ok,string what)
                {
                    if(ok)return;
                    Debug.LogError("Reedwater smoke failed: "+what);inRun=false;RequestOrderlyExit(1);
                    throw new System.InvalidOperationException(what);
                }
                var g=new Expedition{minutes=747,scares=false,silence=999,fate=772};
                g.enemies.Clear();for(int n=0;n<9;n++)if(!g.explored.Contains(n))g.explored.Add(n);
                void Stand(float x,float z)
                {
                    g.X=g.CameraX=x;g.Z=g.CameraZ=z;g.Refresh(true);g.Travel(0);g.revision++;g.Plant();
                }
                Stand(-122.5f,71.5f);Enter(g);zoom=7.2f;
                Require(reedwaterRoot.gameObject.activeSelf&&g.visited.Contains(Reedwater.ForestVisit),"woodland loaded");
                yield return Capture("AlderbreakForest");
                Stand(Reedwater.X+3.55f,Reedwater.Z-.02f);zoom=9.65f;
                Require(g.visited.Contains(Reedwater.PondVisit)&&Reedwater.Pier(g.X,g.Z)&&!g.ShoreWading,"pond reached by boardwalk");
                Require(GameObject.Find("Reedwater Pond surface")!=null&&GameObject.Find("Boardwalk weathered slat")!=null,"water and dock meshes");
                yield return Capture("ReedwaterPond");
                Show(ScreenMode.Map);yield return Capture("ReedwaterMap");Show(ScreenMode.Play);
                var cabin=g.ByKey(Reedwater.Cabin);var door=cabin.Find(Fixture.Door);
                Stand(door.X,door.Z-.68f);g.Act(door,"Open");
                Require(!door.Solid,"ranger door opened");
                Stand(cabin.x,cabin.z-4.68f);zoom=5.4f;
                Require(g.inside==cabin,"ranger interior");
                yield return Capture("ReedwaterRangerCabin");
                Stand(Reedwater.X+7.9f,Reedwater.Z);zoom=3.8f;
                g.enemies.Clear();
                var types=new[]{InfectedVariant.Bramble,InfectedVariant.Wader,InfectedVariant.Caller};
                for(int n=0;n<3;n++)
                {
                    var target=Infected.Wild(16100+n,Reedwater.X+4.7f+n*1.10f,Reedwater.Z+.20f+n%2*.51f,types[n]);
                    target.injury=Affliction.Normal;target.intent=Intent.Hunt;target.stagger=40;target.cooldown=40;
                    g.enemies.Add(target);
                }
                yield return Capture("ReedwaterInfected");
                Require(GameObject.Find("Bramble canvas pack")!=null&&GameObject.Find("Wader waterproof hood")!=null&&
                    GameObject.Find("Caller orange hard hat")!=null,"three infected silhouettes");
                Debug.Log("Reedwater smoke PASS: forest, pond, map, ranger cabin and three infected appearances");
                inRun=false;RequestOrderlyExit();yield break;
            }
            if(expansion)
            {
                void Require(bool valid,string check)
                {
                    if(valid)return;
                    Debug.LogError("Expansion smoke failed: "+check);inRun=false;RequestOrderlyExit(1);
                    throw new System.InvalidOperationException(check);
                }
                var g=new Expedition{minutes=731,scares=false,silence=999,fate=823};
                g.enemies.Clear();for(int n=0;n<9;n++)if(!g.explored.Contains(n))g.explored.Add(n);
                Fitting Get(Parcel a,string label)=>a.items.Find(f=>f.label==label);
                void Stand(Parcel h,float x,float z)
                {
                    g.level=h.Level;g.climb=0;g.X=g.CameraX=x;g.Z=g.CameraZ=z;
                    g.Refresh(true);g.Travel(0);g.revision++;g.Plant();
                }
                void Use(Fitting o,string action)
                {
                    Require(o!=null,"fixture for "+action);
                    Stand(o.house,o.X,o.Z-.66f);g.Act(o,action);
                }
                void Spawn(Parcel h)
                {
                    g.scares=true;Stand(h,h.x,h.z-h.d+1.95f);g.scares=false;
                }
                var film=g.ByKey(Parcel.Cinema);var booth=film.above;
                Stand(film,film.x,film.z-film.d-1.7f);Enter(g);zoom=4.75f;
                Present();yield return null;yield return null;
                Require(chunks.TryGetValue(film.id,out var regentExterior)&&regentExterior.roof.name.StartsWith("MedicalRoof.")&&regentExterior.facade.Exists(t=>t.name.StartsWith("CinemaMarquee."))&&regentExterior.facade.Exists(t=>t.name.StartsWith("CinemaExteriorWindow."))&&regentExterior.facade.Exists(t=>t.name.StartsWith("CinemaParapet.")),"actual Deco facade and physical original footprint");
                Require(regentExterior.cinemaMarquee.Count==1&&regentExterior.cinemaMarqueeOn==film.Power&&regentExterior.props.Exists(p=>p.o.kind==Fixture.Door&&p.model.name=="CinemaPublicDoor.0"),"actual marquee power and original entrance");
                yield return Capture("CinemaExterior");
                Require(GameObject.Find("REGENT   /   CINEMA")!=null,"cinema marquee");
                Use(Get(film,Parcel.CinemaLedger),"Inspect");
                Use(booth.Find(Fixture.Panel),"Switch on");Use(Get(booth,Parcel.CinemaControl),"Inspect");
                Present();yield return null;yield return null;
                Require(chunks.TryGetValue(film.id,out var boothChunk)&&boothChunk.parcel==booth&&boothChunk.props.Exists(p=>CinemaAppearance.Projector(p.o)&&p.model.name=="CinemaProjector.0"&&p.cinemaLensPower==true&&p.cinemaLens),"actual powered projector lens on original control fixture");
                yield return Capture("CinemaActualProjector",.12f);
                Spawn(film);Use(Get(film,Parcel.ScreenGate),"Release");
                Require(g.cinemaProjection && !Get(film,Parcel.ScreenGate).Solid,"cinema release");
                Stand(film,film.x,film.z+1.6f);yield return Capture("CinemaAuditorium");
                Require(chunks.TryGetValue(film.id,out var screen) && screen.stageScreen!=null && screen.stageScreen.sharedMaterial.IsKeywordEnabled("_EMISSION"),"powered cinema screen");
                Require(screen.cinemaMarqueeOn==film.Power&&screen.tiles&&screen.tiles.GetComponent<Renderer>().sharedMaterial.name=="CinemaAuditoriumFloor"&&screen.models.FindAll(t=>t.name=="CinemaAcousticPanel.0").Count==8&&screen.models.Exists(t=>t.name=="CinemaScreenSurround.0")&&screen.props.FindAll(p=>CinemaAppearance.Seat(p.o)).Count==18&&screen.props.FindAll(p=>CinemaAppearance.Seat(p.o)).TrueForAll(p=>p.model.name=="CinemaAuditoriumSeat.0"&&p.o.yaw==0),"actual real upholstered auditorium chairs facing original powered screen");

                bool oldCinemaPower=film.Find(Fixture.Panel).state.on;
                film.Find(Fixture.Panel).state.on=false;UpdateCinemaMarquee(screen);
                Require(screen.cinemaMarqueeOn==false,"actual blackout extinguishes the original marquee lamps");
                film.Find(Fixture.Panel).state.on=oldCinemaPower;UpdateCinemaMarquee(screen);
                Require(screen.cinemaMarqueeOn==film.Power,"actual restored cinema circuit controls marquee");
                var grave=g.ByKey(Parcel.Graveyard);var vault=grave.above;
                Stand(grave,grave.x,grave.z-grave.d-1.4f);yield return Capture("CemeteryExterior");
                Use(Get(grave,Parcel.GraveLedger),"Inspect");Use(grave.Find(Fixture.Stairs),"Descend");
                Require(g.level==Parcel.Crypt && g.climb>0,"crypt stairs");
                // Both original and regional players can render fewer than the
                // 26 capped simulation steps needed for assisted stairs in an
                // eight-second wall-clock window on a loaded Mac. Observe real
                // simulation progress, never drive the model or skip the landing.
                IEnumerator ObserveCryptClimb(int targetLevel,bool exterior,string name)
                {
                    Require(g.level==targetLevel&&g.climb>0,"actual "+name+" started");
                    float start=Time.realtimeSinceStartup,initial=g.climb,last=initial,simulated=0;
                    int frames=0,stalled=0,progressFrames=0;
                    while((g.climb>0||terrainRoot.gameObject.activeSelf!=exterior)&&Time.realtimeSinceStartup-start<25f&&frames<180)
                    {
                        yield return null;frames++;simulated+=Mathf.Min(.05f,Mathf.Max(0,Time.deltaTime));
                        Require(g.level==targetLevel&&g.climb<=last+.001f,"actual "+name+" monotonic level and progress");
                        if(g.climb<last-.00001f){progressFrames++;stalled=0;}
                        else if(g.climb>0)stalled++;
                        Require(stalled<12,"actual "+name+" advances in presented frames");
                        last=g.climb;
                    }
                    Debug.Log($"Field assisted stair observation {name}: real frames {frames}, progress frames {progressFrames}, capped simulation {simulated:F2}s, wall {Time.realtimeSinceStartup-start:F2}s, remaining {g.climb:F3}, level {g.level}, terrain {terrainRoot.gameObject.activeSelf}");
                    Require(progressFrames>0&&g.climb==0&&g.level==targetLevel&&terrainRoot.gameObject.activeSelf==exterior,"actual "+name+" completes on rendered landing");
                }
                yield return ObserveCryptClimb(Parcel.Crypt,false,"crypt descent");Require(g.climb==0,"actual crypt descent completes");
                Spawn(vault);Use(Get(vault,Parcel.CryptGate),"Release");Use(Get(vault,Parcel.CryptRecord),"Inspect");
                Require(g.cryptDocument && FloorHeight<0 && !terrainRoot.gameObject.activeSelf,"below-ground crypt");
                yield return Capture("CemeteryCrypt");
                Use(vault.Find(Fixture.Stairs),"Climb");yield return ObserveCryptClimb(0,true,"crypt return");
                Require(g.climb==0&&g.level==0 && terrainRoot.gameObject.activeSelf,"return to exterior");

                var terminal=g.ByKey(Parcel.AirportTerminal);var cabin=g.ByKey(Parcel.AirportCabin);
                Stand(terminal,terminal.x,terminal.z-terminal.d-1.3f);Present();yield return null;
                Require(chunks.TryGetValue(terminal.id,out var airfieldExterior)&&airfieldExterior.roof.name.StartsWith("MedicalRoof.")&&airfieldExterior.facade.Exists(t=>t.name.StartsWith("AirportTerminalCanopy."))&&airfieldExterior.walls.Exists(t=>t.name.StartsWith("AirportTerminalFacade.")),"actual regional terminal exterior, glass and nonresidential roof");
                yield return Capture("AirportTerminal");
                Use(terminal.Find(Fixture.Panel),"Switch on");Use(Get(terminal,Parcel.AirportDispatch),Parcel.AirportBroadcast);
                var checkin=terminal.items.Find(AirportAppearance.Checkin);Stand(terminal,checkin.X,checkin.Z+1.25f);Present();yield return null;
                Require(chunks.TryGetValue(terminal.id,out var terminalView)&&terminalView.props.Exists(p=>p.o==checkin&&p.model.name=="AirportCheckinDesk.0"&&p.moving.name=="DrawerAirportCheckin.0"&&p.airportScreenPower==true)&&terminalView.props.FindAll(p=>AirportAppearance.DepartureSeat(p.o)).Count==3&&terminalView.props.FindAll(p=>AirportAppearance.DepartureSeat(p.o)).TrueForAll(p=>p.model.name=="AirportDepartureSeat.0"),"actual powered check-in screen and real original airport departure seating");
                Require(terminalView.airportBoardText&&terminalView.airportBoardPower==terminal.Power&&terminalView.tiles&&terminalView.tiles.GetComponent<Renderer>().sharedMaterial.name=="AirportTerminalFloor","actual powered grounded flight board and terminal flooring");
                // Transform.Find interprets slashes as hierarchy paths; these
                // renderers have literal slash characters in their direct names.
                Transform MountedSign(string title)
                {
                    foreach(Transform child in terminalView.details)
                        if(child.name=="Airport mounted / "+title)return child;
                    return null;
                }
                var mounted=MountedSign("CHECK-IN");
                if(mounted)Debug.Log($"Actual mounted check-in sign position {mounted.position}, children {mounted.childCount}");
                Require(mounted&&Mathf.Abs(mounted.position.x-(terminal.x-terminal.w+.185f))<.03f&&Mathf.Abs(mounted.position.z-checkin.Z)<.03f&&mounted.childCount==4,
                    "actual check-in sign flush to its real wall, mounted clear of player and desk");
                Require(MountedSign("DEPARTURES")&&MountedSign("DISPATCH")&&MountedSign("BAGGAGE")&&MountedSign("APRON / GATE"),"actual terminal door and waiting signs installed");
                yield return Capture("AirportActualCheckin",.16f);
                bool terminalOn=terminal.Find(Fixture.Panel).state.on;terminal.Find(Fixture.Panel).state.on=false;UpdateAirportBoard(terminalView,true);
                Require(terminalView.airportBoardPower==false&&!terminalView.airportBoardText.gameObject.activeSelf,"actual terminal blackout hides grounded flight display");
                terminal.Find(Fixture.Panel).state.on=terminalOn;UpdateAirportBoard(terminalView,true);
                Require(terminalView.airportBoardPower==terminal.Power,"actual terminal circuit restores flight board");
                var transfer=terminal.items.Find(AirportAppearance.BaggageTransfer);Stand(terminal,transfer.X,transfer.Z+1.15f);Present();yield return null;
                Require(chunks.TryGetValue(terminal.id,out terminalView)&&terminalView.props.Exists(p=>p.o==transfer&&p.model.name=="AirportBaggageTransfer.0"&&p.moving.name=="AirportBaggageServiceDoor.0")&&transfer.state.stock==1&&transfer.loot==Item.Fuel,"actual baggage transfer service compartment and original finite fuel");
                g.Act(transfer,"Open");Require(transfer.state.open,"actual original baggage service compartment opened");
                g.Act(transfer,"Search");
                for(int i=0;i<110&&!transfer.state.searched;i++)g.Step(0,0,false,false,false,.05f);
                Require(transfer.state.searched&&transfer.state.stock==1,"actual original finite baggage compartment search");
                Present();yield return Capture("AirportActualBaggageTransfer",.14f);
                g.Act(transfer,"Close");Require(!transfer.state.open,"original compartment closure restored");
                Stand(cabin,cabin.x,cabin.z-cabin.d-1.8f);Present();yield return null;yield return null;
                Require(chunks.TryGetValue(cabin.id,out var exteriorAircraft)&&exteriorAircraft.roof.name.StartsWith("AirportCabinRoof.")&&exteriorAircraft.grounds,"actual grounded rounded aircraft exterior");
                var wingLeft=exteriorAircraft.grounds.Find("AirportWingLeft");var wingRight=exteriorAircraft.grounds.Find("AirportWingRight");
                Bounds WingBounds(Transform t)
                {
                    var rr=t.GetComponentsInChildren<Renderer>(true);var b=rr[0].bounds;foreach(var render in rr)b.Encapsulate(render.bounds);return b;
                }
                Require(wingLeft&&wingRight&&WingBounds(wingLeft).max.x<cabin.x-cabin.w&&WingBounds(wingRight).min.x>cabin.x+cabin.w,"actual grounded wings never intersect the real cabin cutaway");
                Require(!exteriorAircraft.models.Exists(t=>t.name.StartsWith("street_lamp_01."))&&exteriorAircraft.facade.FindAll(t=>t.name=="Aircraft relief livery").Count==2&&!exteriorAircraft.details.Find("RELIEF FLIGHT"),
                    "actual apron without historic street lamp and smaller hull-side relief stencils");
                yield return Capture("AirportActualGroundedAircraft",.16f);
                Spawn(cabin);Use(Get(cabin,Parcel.CockpitDoor),"Release");
                Use(Get(cabin,Parcel.PilotLog),"Inspect");Use(Get(cabin,Parcel.CabinExit),"Release");
                Require(g.airportBroadcast && g.airportRecorderRead && !Get(cabin,Parcel.CabinExit).Solid,"airport radio and cabin exit");
                Stand(cabin,cabin.x,cabin.z+3.85f);zoom=4.15f;yield return Capture("AirportCabin");
                Require(chunks.TryGetValue(cabin.id,out var cabinView)&&cabinView.models.FindAll(t=>t.name=="AirportOverheadBin.0").Count==10&&cabinView.tiles&&cabinView.tiles.GetComponent<Renderer>().sharedMaterial.name=="AirportCabinFloor"&&cabinView.walls.TrueForAll(w=>w.name.StartsWith("AirportCabinWall.")||w.name.StartsWith("AirportCabinSide."))&&cabinView.props.FindAll(p=>AirportAppearance.CabinSeat(p.o)).Count==10&&cabinView.props.FindAll(p=>AirportAppearance.CabinSeat(p.o)).TrueForAll(p=>p.model.name=="AirportCabinSeat.0"&&p.o.yaw==0),"actual ten original cabin seats face cockpit and preserve aisle");
                Stand(cabin,cabin.x,cabin.z-2.5f);Present();yield return Capture("AirportActualPassengerSeats",.14f);

                var zoo=g.ByKey(Parcel.Zoo);Spawn(zoo);zoom=4.9f;
                Use(Get(zoo,Parcel.ZooLog),"Inspect");Use(zoo.Find(Fixture.Panel),"Switch on");
                Use(Get(zoo,Parcel.ZooControl),"Inspect");Use(Get(zoo,Parcel.ZooWolfGate),"Release");Use(Get(zoo,Parcel.ZooPoolGate),"Release");
                var croc=g.enemies.Find(x=>x.zooAnimal==2);
                Require(croc!=null && g.zooReleaseOnline,"zoo habitat release");
                Stand(zoo,croc.x,croc.z-1.2f);yield return Capture("ZooWaterHabitat");
                Require(GameObject.Find("Habitat crocodile")!=null,"quadruped water encounter");
                var wolf=g.enemies.Find(x=>x.id==Parcel.ZooWolfOne);
                Require(wolf!=null,"wolf pack");
                Stand(zoo,wolf.x,wolf.z-1.6f);yield return Capture("ZooWolfHabitat");
                Require(GameObject.Find("Quarantine wolf")!=null,"wolf rig");
                var habitats=g.ByKey(Parcel.ZooAnnex);Spawn(habitats);
                Use(Get(habitats,Parcel.AnnexLog),"Inspect");Use(habitats.Find(Fixture.Panel),"Switch on");
                Use(Get(habitats,Parcel.AnnexControl),"Inspect");Use(Get(habitats,Parcel.AnnexPredators),"Release");
                var lion=g.enemies.Find(x=>x.id==Parcel.ZooLion);
                Require(lion!=null && g.enemies.Exists(x=>x.zooHealthy),"additional zoo species");
                Stand(habitats,lion.x,lion.z-1.05f);yield return Capture("ZooPredatorHouse");
                Require(GameObject.Find("Habitat lion")!=null,"lion rig");
                var parkDeer=g.enemies.Find(x=>x.id==Parcel.ZooHealthyDeer);
                Require(parkDeer!=null&&parkDeer.zooAnimal==3&&!parkDeer.wildDeer,"actual existing park deer");
                bool deerView=false;
                for(int a=0;a<24;a++)
                {
                    float ang=a*Mathf.PI/12;Stand(habitats,parkDeer.x+Mathf.Cos(ang)*1.6f,parkDeer.z+Mathf.Sin(ang)*1.6f);
                    if(g.VisibleAt(parkDeer.x,parkDeer.z)&&g.Clear(g.X,g.Z,g.X,g.Z,movement:true,padding:.25f)){deerView=true;break;}
                }
                Require(deerView,"actual park deer habitat sightline");Present();
                Require(zooRigs.TryGetValue(parkDeer,out var parkRig)&&parkRig.detailedDeer&&parkRig.deerBindings.Count>=19,
                    "actual zoo deer uses the same anatomical fitted mesh rig");
                yield return Capture("ZooActualDetailedDeer",.08f);
                var parkBear=g.enemies.Find(x=>x.id==Parcel.ZooBear);
                Require(parkBear!=null&&parkBear.zooAnimal==6,"actual authored existing woodland bear");
                bool bearView=false;
                for(int a=0;a<24;a++)
                {
                    float ang=a*Mathf.PI/12;Stand(habitats,parkBear.x+Mathf.Cos(ang)*2.15f,parkBear.z+Mathf.Sin(ang)*2.15f);
                    if(g.VisibleAt(parkBear.x,parkBear.z)&&g.Clear(g.X,g.Z,g.X,g.Z,movement:true,padding:.25f)){bearView=true;break;}
                }
                Require(bearView,"actual bear habitat sightline");Present();yield return null;
                Require(zooRigs.TryGetValue(parkBear,out var bearRig)&&bearRig.detailedBear&&bearRig.limb.Length==4&&
                    bearRig.hoof[0]&&bearRig.root.GetComponentsInChildren<Collider>(true).Length==0,"actual original bear torso and articulated paw rig");
                var bearTorso=bearRig.body.Find("Continuous bear torso and shoulder");Require(bearTorso&&bearTorso.GetComponent<MeshFilter>().sharedMesh==bearBodyMesh.Mesh,"actual original fitted bear mesh");
                var coatBlock=new MaterialPropertyBlock();bearTorso.GetComponent<MeshRenderer>().GetPropertyBlock(coatBlock,0);
                Require(coatBlock.GetFloat("_Metallic")==0&&coatBlock.GetFloat("_Smoothness")<.15f,"actual matte non-vehicle bear coat");
                yield return Capture("ZooActualDetailedBear",.12f);
                var cordon=g.ByKey(Parcel.TestZone);var annex=cordon.above;
                Stand(cordon,cordon.x+7.6f,cordon.z-.9f);
                g.Advance(6);Require(g.CordonHot && g.cordonDose>3,"fictional cordon exposure");
                yield return Capture("CordonBoundary");
                Use(Get(cordon,Parcel.TestLog),"Inspect");Use(annex.Find(Fixture.Panel),"Switch on");Use(Get(annex,Parcel.TestControl),"Inspect");
                Spawn(annex);Use(Get(annex,Parcel.TestGate),"Release");Use(Get(annex,Parcel.TestRecord),"Inspect");
                Require(g.cordonVent && g.cordonArchive && !g.CordonHot,"annex archive and containment");
                yield return Capture("CordonArchive");
                var shelter=g.ByKey(Parcel.TestBunker);var bunker=shelter.above;
                Use(shelter.Find(Fixture.Stairs),"Descend");yield return new WaitForSecondsRealtime(1.55f);
                Require(g.level==Parcel.CinderBunker && FloorHeight<0,"underground shelter geography");
                Spawn(bunker);Use(Get(bunker,Parcel.BunkerSeal),"Release");Use(Get(bunker,Parcel.BunkerRecord),"Inspect");
                Require(g.bunkerReport,"underground shelter record");yield return Capture("CordonBunker");
                Debug.Log("Expansion smoke PASS: cinema, cemetery crypt, airport, zoo and research zone");
                inRun=false;RequestOrderlyExit();yield break;
            }
            if(station)
            {
                void Require(bool valid,string check)
                {
                    if(valid)return;
                    Debug.LogError("Fire station smoke failed: "+check);inRun=false;RequestOrderlyExit(1);
                    throw new System.InvalidOperationException(check);
                }
                var g=new Expedition{minutes=710,scares=false,silence=1000};
                g.enemies.Clear();for(int n=0;n<9;n++)if(!g.explored.Contains(n))g.explored.Add(n);
                var site=g.ByKey(Parcel.FireStation);
                void Stand(float x,float z)
                {
                    g.X=g.CameraX=x;g.Z=g.CameraZ=z;g.Plant();g.Refresh(true);g.Travel(0);g.revision++;
                }
                void Use(Fitting o,string action)
                {
                    Stand(o.X,o.Z-.7f);g.Act(o,action);
                }
                Stand(site.x,site.z-site.d-1.85f);Enter(g);zoom=5.0f;
                Present();yield return null;yield return null;
                Require(chunks.TryGetValue(Parcel.FireStation,out var fireExterior)&&fireExterior.roof.name.StartsWith("MedicalRoof.")&&fireExterior.facade.Exists(t=>t.name.StartsWith("FireCanopy."))&&fireExterior.facade.Exists(t=>t.name.StartsWith("FireExteriorWindow."))&&fireExterior.facade.Exists(t=>t.name.StartsWith("FireParapet.")),"actual firehouse facade and original footprint");
                Require(fireExterior.props.Exists(p=>p.o.kind==Fixture.Door&&p.model.name=="FirePublicDoor.0"),"actual ordinary public entrance");
                yield return Capture("FireExterior");
                Require(GameObject.Find("GREYWOOD FIRE & RESCUE")!=null,"exterior sign");
                Use(site.Find(Fixture.Door),"Open");Use(site.Find(Fixture.Note),"Inspect");
                var fire=g.fires.Find(f=>f.building==Parcel.FireStation);
                Require(fire!=null && fire.Active,"garage hazard");
                Stand(16.15f,-14.3f);Present();yield return null;
                Require(chunks.TryGetValue(Parcel.FireStation,out var serviceFloor)&&serviceFloor.tiles&&serviceFloor.tiles.GetComponent<Renderer>().sharedMaterial.name=="FireServiceFloor"&&serviceFloor.tiles.GetComponent<Renderer>().sharedMaterial.GetTexture("_BaseMap").name=="concrete_pavement_02","actual distinct industrial service floor");
                yield return Capture("FireGarage");
                Use(site.Find(Fixture.Panel),"Switch on");
                Use(site.items.Find(o=>o.label==Parcel.WaterManifold),"Charge water main");
                Require(!fire.Active && g.fireWaterOnline,"suppression");
                var shutter=site.items.Find(FireStationAppearance.ServiceShutter);
                Stand(shutter.X,shutter.Z-.95f);Present();yield return null;yield return null;
                Require(chunks.TryGetValue(Parcel.FireStation,out var serviceBay)&&serviceBay.parcel==site&&serviceBay.props.Exists(p=>p.o==shutter&&p.gate&&p.gate.name=="FireServiceShutter")&&!shutter.state.open&&shutter.Bounds.w==2,"actual original narrow service shutter and correct physical aperture");
                yield return Capture("FireServiceBayClosed",.15f);
                Use(shutter,"Open");Require(shutter.state.open,"actual original shutter opens");
                yield return new WaitForSecondsRealtime(.45f);Present();
                Require(serviceBay.props.Find(p=>p.o==shutter).gate.localScale.y<.15f,"actual service shutter folds clear after real open");
                yield return Capture("FireServiceBayOpen",.10f);
                Use(shutter,"Close");Require(!shutter.state.open,"original closure restored");
                Use(site.Find(Fixture.Stairs),"Climb");
                yield return new WaitForSecondsRealtime(1.55f);
                Require(g.level==Parcel.FireTower,"training tower");
                g.scares=true;Stand(site.x,site.z-2);
                var e=g.enemies.Find(x=>x.id==Parcel.BurnedFirefighter);
                Require(e!=null && e.firefighter,"firefighter encounter");
                Use(site.above.Find(Fixture.InnerDoor),"Release");
                Stand(e.x,e.z-.62f);
                yield return Capture("FireTower");
                Require(GameObject.Find("Firefighter helmet")!=null,"firefighter model");
                var turnout=site.above.Find(Fixture.Wardrobe);g.enemies.Clear();g.scares=false;Stand(turnout.X-1.35f,turnout.Z);Present();yield return null;
                Require(chunks.TryGetValue(Parcel.FireStation,out var fireChunk)&&fireChunk.parcel==site.above&&fireChunk.tiles&&fireChunk.tileOpening&&fireChunk.tiles.GetComponent<Renderer>().sharedMaterial.name=="FireTrainingFloor"&&FireStationAppearance.TurnoutLocker(turnout)&&turnout.Container&&turnout.state.stock==1&&fireChunk.props.Exists(p=>p.o==turnout&&p.model.name=="FireTurnoutLocker.0"&&p.moving.name=="FireTurnoutDoor.0"),"actual turnout storage and original single coat stock");
                yield return Capture("FireTurnoutStorage",.15f);
                var fittings=site.above.items.Find(FireStationAppearance.HoseRack);Stand(fittings.X,fittings.Z-1.25f);Present();yield return null;
                Require(chunks.TryGetValue(Parcel.FireStation,out fireChunk)&&fireChunk.parcel==site.above&&fittings.state.stock==2&&fittings.Container&&fireChunk.props.Exists(p=>p.o==fittings&&p.model.name=="FireHoseRack.0"),"actual hose fitting rack and original two parts");
                yield return Capture("FireHoseFittingStorage",.14f);
                g.level=0;g.climb=0;g.scares=false;
                var engine=g.fleet.Find(v=>v.id==Expedition.FireEngineId);
                Stand(engine.x+1.83f,engine.z+.22f);
                g.bag.Add(Item.Hammer);g.bag.Add(Item.Parts,2);
                Require(g.Service(engine,"Fix",0).Contains("serviced"),"vehicle repair");
                yield return Capture("FireEngine");
                Require(rigs.ContainsKey(engine),"engine model");
                Require(g.Board(engine),"engine board");
                inRun=false;Debug.Log("Fire station smoke PASS: suppression, tower, firefighter and engine");RequestOrderlyExit();yield break;
            }
            if(police)
            {
                void Require(bool ok,string what)
                {
                    if(ok)return;
                    Debug.LogError("Police smoke failed: "+what);inRun=false;RequestOrderlyExit(1);
                    throw new System.InvalidOperationException(what);
                }
                var g=new Expedition{minutes=735,scares=false,silence=1000,fate=731};
                g.enemies.Clear();for(int n=0;n<9;n++)if(!g.explored.Contains(n))g.explored.Add(n);
                var site=g.ByKey(Parcel.Police);var floor=site.above;
                void Stand(float x,float z)
                {
                    g.X=g.CameraX=x;g.Z=g.CameraZ=z;g.Refresh(true);g.Travel(0);g.revision++;g.Plant();
                }
                void Use(Fitting o,string action)
                {
                    Stand(o.X,o.Z-.75f);g.Act(o,action);
                }
                Stand(site.x,site.z-site.d-1.7f);Enter(g);zoom=4.95f;
                yield return Capture("PoliceExterior");
                Require(GameObject.Find("GREYWOOD POLICE")!=null,"station exterior");
                Use(site.Find(Fixture.Door),"Open");
                Use(site.Find(Fixture.Note),"Inspect");
                Require(g.dispatchAccess,"dispatch log");
                Use(site.Find(Fixture.Stairs),"Climb");
                Require(g.level==Parcel.PoliceFloor,"stair transition");
                yield return WaitObserved(()=>g.climb==0,8,"police stair transition");Require(g.climb==0,"actual stair transition completes");
                g.scares=true;
                Stand(floor.x,floor.z-2);
                var officer=g.enemies.Find(e=>e.id==Parcel.PoliceOfficer);
                Require(officer!=null && officer.armored,"armored officer placement");
                Use(floor.Find(Fixture.Panel),"Switch on");
                Use(floor.Find(Fixture.Computer),"Inspect");
                Use(floor.Find(Fixture.Radio),"Broadcast");
                Require(g.detentionOverride && g.dispatchBroadcast && g.marks.Count==1,"dispatch broadcast");
                yield return Capture("PoliceDispatch");
                var cage=floor.items.Find(o=>o.label==Parcel.EvidenceGate);
                Use(cage,"Release");
                Require(!cage.Solid,"evidence access");
                Stand(cage.X,cage.Z+.8f);zoom=3.05f;
                yield return Capture("PoliceOfficer");
                Require(GameObject.Find("Officer helmet")!=null,"officer model");
                Require(chunks.TryGetValue(site.id,out var piece) && piece.parcel==floor,"detention floor streamed");
                Debug.Log("Police smoke PASS: exterior, detention, broadcast and armored officer");
                inRun=false;RequestOrderlyExit();yield break;
            }
            if(campus)
            {
                void Require(bool valid,string check)
                {
                    if(valid)return;
                    Debug.LogError("Campus smoke failed: "+check);inRun=false;RequestOrderlyExit(1);
                    throw new System.InvalidOperationException(check);
                }
                var g=new Expedition{X=8,Z=10,CameraX=8,CameraZ=10,minutes=720,scares=false};
                g.enemies.Clear();Enter(g);zoom=2.55f;
                var target=new Infected(597,8.1f,11.8f){stagger=6};
                g.enemies.Add(target);
                yield return Capture("ImpactReady");
                Time.captureFramerate=30;
                var rt=RenderTexture.GetTemporary(1120,700,0,RenderTextureFormat.ARGB32);
                var frame=new Texture2D(1120,700,TextureFormat.RGB24,false);
                for(int k=0;k<110;k++)
                {
                    if(k==9)
                    {
                        var rig=GameObject.Find("Infected "+target.id);
                        var calf=System.Array.Find(rig.GetComponentsInChildren<Transform>(),t=>t.name=="calf_r");
                        var foot=System.Array.Find(rig.GetComponentsInChildren<Transform>(),t=>t.name=="foot_r");
                        var aimPoint=view.WorldToScreenPoint(Vector3.Lerp(calf.position,foot.position,.47f));
                        Require(walkers[0].PickRegion(target,view,aimPoint,out var picked,out int side,out _) &&
                            picked==ZoneHit.Leg && side==1,"projected right shin selection");
                        g.Attack(true,0,1,picked,side,target);
                    }
                    if(k==41)g.Attack(true,0,1,ZoneHit.Arm);
                    yield return new WaitForEndOfFrame();
                    if(k>=10 && k<41)Require(walkers[0].Skull.y>=Footing(target.x,target.z).y+.115f,"live crawler head clears road frame "+k);
                    if(k==20)Require(target.hp>0 && target.crawler && target.missing==8 &&
                        walkers[0]?.Bodies==1 && walkers[0]?.Sections>=3,"live leg loss and detached section");
                    if(k==65)Require(target.hp<=0 && target.missing==10 &&
                        walkers[0]?.Bodies>=8 && walkers[0]?.Sections>=6,"articulated fall after a second cut");
                    if(k%15==0)Debug.Log($"Trauma frame {k} hp {target.hp} mask {target.missing} links {walkers[0]?.Bodies} pieces {walkers[0]?.Sections} head {walkers[0]?.Skull}");
                    var shot=ScreenCapture.CaptureScreenshotAsTexture();
                    var previous=RenderTexture.active;
                    Graphics.Blit(shot,rt);RenderTexture.active=rt;
                    frame.ReadPixels(new Rect(0,0,1120,700),0,0);frame.Apply();
                    File.WriteAllBytes(Path.Combine(output,$"fall-{k:000}.jpg"),frame.EncodeToJPG(92));
                    RenderTexture.active=previous;Destroy(shot);
                }
                RenderTexture.ReleaseTemporary(rt);Destroy(frame);Time.captureFramerate=0;
                g.enemies.Clear();
                for(int i=0;i<3;i++)g.enemies.Add(new Infected(600+i,7+i,11.3f+i*.7f){brute=i==2,runner=i==1,stagger=4});
                yield return Capture("Standing");
                foreach(var infected in g.enemies){infected.hp=-10;infected.impulseZ=1;}
                yield return Capture("Collapse");yield return new WaitForSecondsRealtime(1.5f);
                yield return Capture("Landed");
                for(int i=0;i<3;i++)
                {
                    var a=walkers[i];
                    Require(a!=null && a.Skull.y>=-.035f && a.Skull.y<.8f,"rig landing "+i);
                }
                // Stream away mid-solve, then return after the bounded simulation has finished.
                g.X=g.CameraX=40;g.Z=g.CameraZ=40;g.Refresh(true);
                yield return new WaitForSecondsRealtime(2.4f);
                g.X=g.CameraX=8;g.Z=g.CameraZ=10;g.Refresh(true);
                yield return new WaitForSecondsRealtime(.25f);
                for(int i=0;i<3;i++)
                {
                    var a=walkers[i];
                    Require(a!=null && a.Bodies==0 && a.Skull.y>=-.035f && a.Skull.y<.8f,"settled after culling "+i);
                }
                IEnumerator Visit(int id,float x,float z,string name)
                {
                    var parcel=g.ByKey(id);
                    g.explored.Add(parcel.zone);g.level=parcel.Level;g.X=g.CameraX=parcel.x+x;g.Z=g.CameraZ=parcel.z+z;
                    g.enemies.Clear();g.Refresh(true);g.Travel(0);g.revision++;zoom=4.65f;
                    yield return new WaitForSecondsRealtime(.4f);
                    Require(chunks.TryGetValue(parcel.Campus,out var chunk) && chunk.parcel==parcel && chunk.detailed,"streamed site "+name);
                    if(PublicLightingPlan.Style(parcel)!=PublicLightStyle.None)
                    {
                        var mounts=PublicLightingPlan.Layout(parcel);
                        Require(chunk.clinicalLamps.Count==mounts.Count&&chunk.clinicalLamps.TrueForAll(l=>
                            l.root.name==PublicLightingPlan.Model(l.style)+".0"&&l.root.position.y>parcel.Elevation+2.1f&&
                            l.root.GetComponentsInChildren<Collider>(true).Length==0),"actual imported ordinary public wall lamps with no new colliders");
                        if(parcel.Contains(g.X,g.Z))
                        {
                            var panel=parcel.Find(Fixture.Panel);var gen=parcel.Find(Fixture.Generator);
                            bool prior=panel.state.on,genPrior=gen?.state.on??false;
                            panel.state.on=false;if(gen!=null)gen.state.on=false;
                            UpdateClinicalLighting(chunk,true);
                            Require(chunk.clinicalLamps.TrueForAll(l=>!l.light.enabled&&l.last==0),"actual circuit outage extinguishes public room lamps");
                            panel.state.on=true;if(gen!=null)gen.state.on=genPrior;
                            foreach(var lamp in chunk.clinicalLamps)lamp.root.gameObject.SetActive(g.Revealed(parcel,lamp.root.position.x,lamp.root.position.z));
                            bool expect=parcel.Power&&chunk.clinicalLamps.Exists(l=>l.root.gameObject.activeInHierarchy&&g.Range(l.root.position.x,l.root.position.z)<8);
                            UpdateClinicalLighting(chunk,true);
                            Require(chunk.clinicalLamps.FindAll(l=>l.light.enabled).Count==(expect?1:0),"nearest revealed public point light only; actual parcel supply");
                            if(expect)Require(chunk.clinicalLamps.Exists(l=>l.light.enabled&&l.light.intensity>0),"actual powered light contribution");
                            if(expect)yield return Capture(name+"PublicLightingPowered",.12f);
                            panel.state.on=prior;UpdateClinicalLighting(chunk,true);
                        }
                    }
                    if(SchoolAppearance.Supports(parcel))
                    {
                        Require(chunk.roof.name.StartsWith("MedicalRoof.")&&chunk.walls.Count==parcel.walls.Count&&chunk.walls.TrueForAll(t=>t.name.StartsWith("SchoolExteriorWall.")||t.name.StartsWith("SchoolInteriorWall."))&&
                            chunk.steps.FindAll(t=>t.name.StartsWith("SchoolStairTread.")).Count==14,
                            "actual distinct school masonry and painted interiors, concrete steps preserve original flight");
                        if(parcel.below==null)Require(chunk.facade.Exists(t=>t.name.StartsWith("SchoolCanopy."))&&chunk.facade.Exists(t=>t.name.StartsWith("SchoolExteriorWindow."))&&
                            chunk.props.Exists(p=>p.o.kind==Fixture.Door&&p.model.name=="SchoolPublicDoor.0"),"actual school exterior, glazed classrooms and original moving entry");
                        else Require(chunk.props.Exists(p=>p.o.kind==Fixture.InnerDoor&&p.model.name=="SchoolClassroomDoor.0"),"actual classroom door with original barricade interaction");
                    }
                    if(MallAppearance.Supports(parcel))
                    {
                        Require(chunk.roof.name.StartsWith("MedicalRoof.")&&chunk.walls.Count==parcel.walls.Count&&chunk.walls.TrueForAll(t=>t.name.StartsWith("MallExteriorWall.")||t.name.StartsWith("MallInteriorWall."))&&
                            chunk.steps.FindAll(t=>t.name.StartsWith("MallEscalatorTread.")).Count==14,"actual distinct commercial walls and stopped metal tread geometry on the original physical flight");
                        if(parcel.below==null)Require(chunk.facade.Exists(t=>t.name.StartsWith("MallCanopy."))&&chunk.facade.Exists(t=>t.name.StartsWith("MallExteriorWindow."))&&chunk.props.Exists(p=>p.o.kind==Fixture.Door&&p.model.name=="MallPublicDoor.0")&&
                            chunk.deck.GetComponent<Renderer>().sharedMaterial.name=="MallGarageDeck","actual commercial exterior, glazed entrance, and textured parking deck");

                        Require(chunk.models.FindAll(t=>t.name.StartsWith("MallDisplayPanel.")).Count==4&&chunk.mallDisplays.Count>=4&&
                            chunk.models.Exists(t=>t.name.StartsWith("MallDisplayBust")),"actual framed original retail displays and distinct featureless clothing forms");
                        if(parcel.below==null)
                        {
                            Require(chunk.models.Exists(t=>t.name.StartsWith("MallDemoMonitor.")),"actual electronics demonstration monitors");
                            var breaker=parcel.Find(Fixture.Panel);bool prior=breaker.state.on;
                            breaker.state.on=false;UpdateMallDisplays(chunk);Require(chunk.mallDisplayPower==false,"actual power outage darkens display and strip light");
                            breaker.state.on=true;UpdateMallDisplays(chunk);Require(chunk.mallDisplayPower==parcel.Power,"actual circuit controls display standby");
                            breaker.state.on=prior;UpdateMallDisplays(chunk);
                        }

                        if(parcel.below==null)
                            Require(chunk.props.FindAll(p=>MallAppearance.Electronics(p.o)).Count==4&&chunk.props.FindAll(p=>MallAppearance.Electronics(p.o)).TrueForAll(p=>p.model.name=="MallElectronicsCounter.0"&&p.moving.name=="DrawerMallElectronics.0")&&
                                chunk.props.FindAll(p=>MallAppearance.Outfitters(p.o)).Count==4&&chunk.props.FindAll(p=>MallAppearance.Outfitters(p.o)).TrueForAll(p=>p.model.name=="MallOutfittersCabinet.0"&&p.moving.name=="MallOutfittersDoor.0"),"actual distinct eight existing retail fixtures");
                        else Require(chunk.props.FindAll(p=>MallAppearance.Housewares(p.o)).Count==4&&chunk.props.FindAll(p=>MallAppearance.Housewares(p.o)).TrueForAll(p=>p.model.name=="MallHousewaresCabinet.0"&&p.moving.name=="MallHousewaresDoor.0")&&
                            chunk.props.FindAll(p=>MallAppearance.Receiving(p.o)).Count==3&&chunk.props.FindAll(p=>MallAppearance.Receiving(p.o)).TrueForAll(p=>p.model.name=="MallReceivingCarton.0"&&p.moving.name=="MallReceivingLid.0"),"actual seven original gallery stock fixtures");
                    }
                    yield return Capture(name);
                }
                yield return Visit(61,0,-g.ByKey(61).d-2.3f,"SchoolExterior");
                yield return Visit(61,0,-2,"School");
                yield return Visit(461,-3.7f,3,"Classroom");
                yield return Visit(62,-3,4,"Control");
                yield return Visit(462,0,-1.4f,"Prison");
                yield return Visit(63,0,-g.ByKey(63).d-2.3f,"MallExterior");
                yield return Visit(63,1,-2.1f,"Mall");
                yield return Visit(463,3,4,"Retail");
                var receiving=g.ByKey(Parcel.Mall+400).items.Find(o=>MallAppearance.Receiving(o));bool approached=false;
                for(int i=0;i<24&&!approached;i++)
                {
                    float a=i*Mathf.PI/12;g.X=g.CameraX=receiving.X+1.1f*Mathf.Cos(a);g.Z=g.CameraZ=receiving.Z+1.1f*Mathf.Sin(a);
                    g.Refresh(true);g.Travel(0);g.Plant();approached=g.inside==receiving.house&&!g.obstacles.Exists(o=>o.Overlaps(g.X,g.Z))&&receiving.house.Sight(g.X,g.Z,receiving.X,receiving.Z);
                }
                Require(approached,"actual reachable receiving carton");Present();yield return null;
                var carton=chunks[Parcel.Mall].props.Find(p=>p.o==receiving);int originalStock=receiving.state.stock;
                var closed=carton.moving.rotation;g.Act(receiving,"Open");yield return new WaitForSecondsRealtime(.45f);Present();
                Require(receiving.state.open&&Quaternion.Angle(closed,carton.moving.rotation)>70&&carton.content==null,"actual hinged carton lid opens without revealing unsearched stock");
                g.Act(receiving,"Search");g.Travel(4);Present();yield return null;Require(receiving.state.searched&&receiving.state.stock==originalStock&&carton.content,"actual real finite receiving stock revealed");
                yield return Capture("MallActualShippingCarton",.12f);
                g.Act(receiving,"Close");
                yield return Visit(61,0,10,"Playground");
                yield return Visit(62,0,10,"Yard");
                yield return Visit(63,0,13,"Garage");
                Debug.Log("Campus smoke PASS: three campuses, articulated falls, detached sections and culling");
                inRun=false;RequestOrderlyExit();yield break;
            }
            if(roadTest)
            {
                var route=new Expedition{X=5.1f,Z=6,CameraX=6,CameraZ=6,scares=false,minutes=780};
                route.enemies.Clear();Enter(route);zoom=3.65f;
                if(reel)
                {
                    // Record the actual live simulation at a fixed playback rate, in a disposable run.
                    var v=route.fleet[0];route.Board(v);route.boarding=0;
                    route.Ignition();route.enemies.Clear();
                    v.x=route.X=route.CameraX=8;v.z=route.Z=route.CameraZ=7;
                    route.Refresh(true);
                    route.enemies.Add(new Infected(701,8.72f,13.4f){cooldown=3,stagger=3});
                    v.speed=5.6f;zoom=2.7f;
                    Time.captureFramerate=30;
                    var target=RenderTexture.GetTemporary(1280,800,0,RenderTextureFormat.ARGB32);
                    var scaled=new Texture2D(1280,800,TextureFormat.RGB24,false);
                    float height=0;int mask=0;
                    for(int i=0;i<90;i++)
                    {
                        yield return new WaitForEndOfFrame();
                        var source=ScreenCapture.CaptureScreenshotAsTexture();
                        var old=RenderTexture.active;
                        Graphics.Blit(source,target);RenderTexture.active=target;
                        scaled.ReadPixels(new Rect(0,0,1280,800),0,0);scaled.Apply();
                        File.WriteAllBytes(Path.Combine(output,$"wheel-{i:000}.jpg"),scaled.EncodeToJPG(94));
                        RenderTexture.active=old;Destroy(source);
                        height=Mathf.Max(height,v.heave);mask|=route.enemies[0].wheels;
                    }
                    RenderTexture.ReleaseTemporary(target);Destroy(scaled);Time.captureFramerate=0;
                    Debug.Log($"Replay wheel mask {mask} height {height}");inRun=false;RequestOrderlyExit();yield break;
                }
                yield return Capture("Sedan");
                InspectCar(route.fleet[0]);yield return Capture("Inspection");Show(ScreenMode.Play);
                yield return KeyTap(Key.E);yield return new WaitForSecondsRealtime(.95f);
                yield return KeyTap(Key.R);yield return KeyTap(Key.F);
                InputSystem.QueueStateEvent(kb,new KeyboardState(Key.W));
                yield return new WaitForSecondsRealtime(1.35f);yield return Capture("Drive");
                var car=game.Car;
                if(car!=null)
                {
                    var target=new Infected(9100,car.AtX(.63f,3.5f),car.AtZ(.63f,3.5f));
                    game.enemies.Add(target);
                    float until=Time.realtimeSinceStartup+2,peak=0,tilt=0;int wheels=0;
                    while(Time.realtimeSinceStartup<until)
                    {
                        peak=Mathf.Max(peak,car.heave);tilt=Mathf.Max(tilt,Mathf.Abs(car.bodyPitch));wheels|=target.wheels;
                        if(game.Z>target.z+3.8f)break;
                        yield return null;
                    }
                    Debug.Log($"Wheel check mask {wheels} heave {peak} pitch {tilt} hp {target.hp}");
                }
                Debug.Log($"Road run driver {game.driver} speed {game.Car?.speed} fuel {game.Car?.fuel} z {game.Z}");
                InputSystem.QueueStateEvent(kb,new KeyboardState(Key.Space));
                yield return new WaitForSecondsRealtime(1.65f);
                yield return KeyTap(Key.E);yield return new WaitForSecondsRealtime(.9f);
                Debug.Log("Road exit "+game.driver);
                void Visit(float a,float b,int floor=0)
                {
                    game.level=floor;game.X=game.CameraX=a;game.Z=game.CameraZ=b;game.revision++;game.Refresh(true);game.Travel(0);
                }
                game.enemies.Clear();
                Visit(7.45f,-9);yield return Capture("FireRoad");
                Visit(-1.4f,11.7f);yield return Capture("FireYard");
                Visit(26.6f,43.51f);yield return Capture("Rescue");
                yield return KeyTap(Key.E);yield return Capture("Contact");Show(ScreenMode.Play);
                Visit(45,40);yield return Capture("Mercy");
                var floor=game.ByKey(Parcel.WardFloor);floor.Find(Fixture.InnerDoor).state.open=true;
                Visit(46,44,Parcel.WardFloor);yield return Capture("Ward");
                Visit(46,-19);yield return Capture("Market");
                Visit(7.55f,-17);game.bag.Add(Item.Fuel);var suv=game.fleet[1];
                Debug.Log("Road SUV "+game.Service(suv,"Fill"));
                yield return Capture("Summit");
                game.minutes=1340;yield return KeyTap(Key.E);yield return new WaitForSecondsRealtime(.95f);
                yield return KeyTap(Key.R);yield return KeyTap(Key.F);yield return Capture("LowBeam");
                Debug.Log($"Road night {game.driver} {suv.running} {suv.lights}");
                inRun=false;RequestOrderlyExit();yield break;
            }
            yield return Capture("Title");
            Show(ScreenMode.New);yield return Capture("Setup");
            var run=new Expedition{rounds=2,scares=false};
            run.bag.Add(Item.Ammo,5);run.bag.Insert(Item.Axe,17);run.bag.Add(Item.Herbs);run.bag.Add(Item.Kit);
            Enter(run);
            yield return Capture("Hud");
            yield return KeyTap(Key.X);yield return Capture("Sidearm");
            yield return KeyTap(Key.R);yield return Capture("Reload");
            yield return new WaitForSecondsRealtime(.62f);
            InputSystem.QueueStateEvent(kb,new KeyboardState(Key.X));yield return Capture("Wheel");
            InputSystem.QueueStateEvent(kb,new KeyboardState());yield return null;
            yield return KeyTap(Key.Tab);selected=4;yield return Capture("Pack");
            yield return KeyTap(Key.H);yield return Capture("Record");
            yield return KeyTap(Key.M);chartScale=8;yield return Capture("Survey");
            yield return KeyTap(Key.J);yield return Capture("Journal");
            Show(ScreenMode.Settings);settingsPage=4;yield return Capture("Settings");
            Show(ScreenMode.Play);
            game.enemies.Clear();game.Claim();game.Claim();game.camp.seeds=5;
            game.locker.Add(Item.Wood,8);game.locker.Add(Item.Parts,4);
            Show(ScreenMode.Camp);yield return Capture("House");
            section=1;bay=7;blueprint=0;yield return Capture("Blueprint");
            var plot=Proposed;game.PlaceSite(plot);game.Construct(plot,"Work");game.Construct(plot,"Work");
            game.camp.raw=5;game.Tend(plot,1,"Plant");game.Tend(plot,0,"Water");
            game.minutes=430;game.Advance(240);section=2;yield return Capture("Crops");
            Show(ScreenMode.Play);game.X=game.CameraX=-10;game.Z=game.CameraZ=-2.8f;game.Refresh(true);
            var resident=game.camp.people[0];resident.seen=resident.joined=true;resident.x=-7.3f;resident.z=-1.4f;
            game.Assign(resident,Duty.Farmer);game.camp.water=3;plot.wet=10;game.noticeTime=0;
            game.locker.Add(Item.Wood,4);game.locker.Add(Item.Parts,3);
            foreach(var instance in new[]{new Installation{kind=Facility.Collector,bay=10},new Installation{kind=Facility.Store,bay=9},new Installation{kind=Facility.Hearth,bay=11}})
            {
                game.PlaceSite(instance);
                while(instance.work>0 && game.camp.sites.Contains(instance))game.Construct(instance,"Work");
            }
            plot.wet=10;plot.growth=.78f;resident.wait=0;zoom=3.65f;
            yield return Capture("Yard");
            yield return new WaitForSecondsRealtime(2.9f);
            Debug.Log("Farm check wet "+plot.wet+" task "+resident.task);
            Show(ScreenMode.Camp);section=3;SelectMember(0);yield return Capture("Residents");
            section=4;game.Command(resident,Order.Follow);yield return Capture("Group");
            section=1;bay=3;
            for(int slotIndex=0;slotIndex<PlanCost.All.Length;slotIndex++){blueprint=slotIndex;yield return null;yield return null;}
            Debug.Log("Surveyed all "+PlanCost.All.Length+" blueprints");
            Show(ScreenMode.Play);
            game.fires[1].charred=game.fires[2].charred=true;game.X=game.CameraX=0;game.Z=game.CameraZ=12;game.Refresh(true);
            resident.x=.35f;resident.z=9;game.enemies.Clear();game.minutes=720;
            yield return null;
            Show(ScreenMode.Camp);section=5;
            Debug.Log("Claim check "+game.Establish());
            game.Stores.Add(Item.Wood,4);game.Stores.Add(Item.Parts,2);
            game.Z=9;Debug.Log("Transfer check "+game.Relocate(resident));
            yield return Capture("Settlements");
            NewPlan();section=1;blueprint=0;turn=0;MovePlan(-6.37f,13.26f,true);
            yield return null;yield return KeyTap(Key.R);
            yield return Capture("FreeBuild");
            var plot2=Proposed;
            Debug.Log("Placement check "+game.PlaceSite(plot2)+" rotation "+plot2.turn);
            game.Assign(resident,Duty.Builder);
            Show(ScreenMode.Play);game.X=game.CameraX=-7;game.Z=game.CameraZ=11;game.Refresh(true);
            float deadline=Time.realtimeSinceStartup+7;
            while(resident.task<.35f && Time.realtimeSinceStartup<deadline)yield return null;
            yield return Capture("Builder");
            Debug.Log($"Outpost check {game.Current.Name} owner {resident.homeId} work {resident.task} sites {game.Current.sites.Count}");
            game.Assign(resident,Duty.Water);
            resident.x=.8f;resident.z=-6;resident.homeId=0;
            game.selectedCamp=0;game.camp.raw=0;game.X=game.CameraX=-1.3f;game.Z=game.CameraZ=-6;game.Refresh(true);
            yield return new WaitForSecondsRealtime(.52f);
            yield return Capture("WaterDuty");
            inRun=false;RequestOrderlyExit();
        }
    }
}
#endif
