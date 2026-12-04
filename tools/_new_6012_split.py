# -*- coding: utf-8 -*-
"""把 6.012 新增未译串按"显示路径"筛出并切分给并行翻译。

输入 audit/_dump/_new6012_all.tsv（唯一字面量 + 方法）
输出 audit/_dump/p6012/p{1..4}.tsv，列：id / class / method / offset / literal(\n \t 转义)
"""
import csv, os, re, collections

PROJECT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
DUMP = os.path.join(PROJECT, 'audit', '_dump')
OUT = os.path.join(DUMP, 'p6012')

DISPLAY_SUFFIX = {
    'TooltipHandler', 'MouseoverHandler', 'ContentGetter', 'AddToDescriptionBuffer',
    'AddDescription', 'WriteRowTooltip', 'WriteBreachTooltip', 'WriteNexusTooltip',
    'WriteNexusDetails', 'WriteBreachList', 'WriteRiftDetails', 'WriteCityTooltipDetails',
    'ShowTooltip', 'WriteFleetTooltip', 'WriteDetailsOfATechContents', 'WriteStrengthenedBy',
    'WriteStatusMessage', 'ToString', 'ToBuffer', 'WriteEpilogueToDescriptionBuffer',
    'WriteFactionTooltipForSidebarInLobby', 'ShowEntryTooltip',
}
DISPLAY_ANY = {
    'GetTextToShowFromVolatile', 'GetTextToRender', 'GetScopeDescription',
    'GetDynamicDescription', 'GetTooltipForItem', 'GetFuelTooltip',
    'GetPlanetNameTooltipForLocalPlanet', 'GetApkalluOverview', 'GetDysonSidekickIncome',
    'GetHackingLevelText', 'GetExpectedSummonStrength', 'GetScourgeState',
    'WriteNextMarkUnlocks', 'AppendPilgrimHistory', 'AppendScourgeVassalOverview',
    'AppendScoreBreakdownLine', 'AppendScoreBreakdownList', 'AppendCombatPresenceLine',
    'AppendFleetMetricsTooltip', 'AppendFleetMetricsCompact', 'AppendFindOverlordText',
    'AppendWarWithFactionPreamble', 'AppendDefensiveCapMultiplierNote',
    'AppendDestructionTooltip', 'MoveToPlanetOrLocation', 'ExecuteResourceConversion',
    'GetAIShipGroupDetails', 'GetRandomRowWithIntensity', 'AddToDescriptionBuffer',
}
# 明确是调试/仿真/日志的方法：整体跳过
SKIP = {
    'AppendStateForDebugDisplay', 'AppendAllTimingText', 'ChooseWaveTarget', 'PlanWave_OrGetNull',
    'DoSingleBudgetLoopIteration_OnMainThreadAndPartOfSim', 'SetDefaultStartingFactionRelationships',
    'CheckIfPlayerFactionShouldGetRewardBasedOnAUnitDying', 'ToDebugString',
    'HandleRandomFactions', 'HandleRandomFactionCombos', 'HandleAIPIncrease',
    'AddExtraFactionRandomness', 'AddScourgeCivilWarFaction', 'DoCounterAttackChecksOnCripple_HostOnly',
    'ProcessCheatOrCommandText', 'SaveBookmarks', 'WriteToBuffer', 'IsUpgradeAllowed',
    'UpdatePotentialPlanetsToBuildOn', 'DoPostInitializationPreSortingLogic_BackgroundThreads',
    'DismantleStronghold', 'HandleInner', 'WriteFactionsToBuffer', 'GetDebugString',
    'GetBest', 'GetRandom', 'Pad', 'Dump', 'Open', 'Close', 'AppendVarValue', 'UserToggle',
    'WriteFactionSlotText', 'PerFrame_CheckForFleetLoading', 'RecallDeployedDrones',
    'GetMinAndMaxCostToHackForSidebar', 'AddGuaranteedBreachRewards', 'DrawBreaches',
    'Get_Map', 'Get_Style', 'PlanMovementForEntity_Squad_Multithreaded', 'DescribePlanet',
    'DoCentralLoop_ClientAndHost', 'NodeProcessor', 'WriteReviewCursor',
    'getRandomRowWithExclusion', 'CheckForWarFooting', 'GetNextPlanetInTerritory',
    'RunPostTerritoryPostWarFootingLogic', 'UpdateMetalReserves', 'UpdateTerritory',
    'DoPerSecondLogic', 'DoPerSecondLogic_Stage3Main_OnMainThreadAndPartOfSim_ClientAndHost',
    'LogAllThreatShips', 'AppendTallies', 'DebugDumpStanceData',
    'DoCombatStep_StrengthCounting_NoCrossPlanet', 'EvalCondition', 'AppendVar_Weapon',
    'LoadOrCreateMetaFile', 'SaveMetaData', 'SaveWorldToDisk_AsQuickStart', 'Setup',
    'ValidateClose', 'AddVarReplace', 'PreprocessLine', 'SetupRows', 'Clear',
    'DoOnFail_CalledFromMainSimOnly', 'DoOneSecondOfHackingLogic_CalledFromMainSimOnly',
    'DoSuccessfulCompletionLogic_CalledFromMainSimOnly', 'HandleDestructionOrIncrementing',
    'ActuallyFireSalvoAtTargetPriorityList', 'AddDroneGunShotToSim', 'DoWormholeTraversalLogic',
    'FireSummonAtPrey', 'ReevaluateUnitOrders', 'UpdateReactiveShipGroups',
    'WriteShipClass_AbsoluteStart', 'Execute', 'AddProbeLine', 'CalculateMatchesOnBackgroundThread',
    'WriteHeader', 'Add', 'WriteCurrentOngoingMessageToDisplay',
    'Arcen.Universal.IArcenExternalCodeHookHandler.HandleExternalHook',
    'DoSuccessfulCompletionLogic_Extra', 'Refresh',
}
def is_display(cls, meth):
    if meth in SKIP:
        return False
    if meth in DISPLAY_SUFFIX or meth in DISPLAY_ANY:
        return True
    if meth.startswith('Get') and meth.endswith('ForDisplay'):
        return True
    if meth.startswith('Get') and meth.endswith('StateForDisplay'):
        return True
    if cls.startswith('Arcen.AIW2.External.Window_') and meth in (
            'HandleMouseover', 'HandleMouseover_Subclass', 'HandleClick', 'HandleClick_Subclass',
            'GetTextToShowFromVolatile', 'GetTextToRender', 'ShowTooltip', 'OpenInternal',
            'FillMouseoverPartsForItem', 'HandleItemMouseover', 'WriteTooltip',
            'AppendAllTimingText', 'AddDescription', 'ShowEntryTooltip', 'WriteRowTooltip',
            'WriteFleetHealth', 'GetScopeDescription'):
        return meth != 'AppendAllTimingText'
    if meth in ('HandleMouseover', 'HandleItemMouseover', 'FillMouseoverPartsForItem') and (
            'Hacking_' in cls or cls.endswith('Notifier')):
        return True
    return False


def theme(cls):
    s = cls
    if re.search(r'Malware|Reaper|Chrysalis|Fissure', s):
        return 1
    if re.search(r'DarkZenith|DZ|Zenith|Architrave|Epistyle|Jormugandr|Fimbulwinter|Lahmu|Lamassu', s):
        return 2
    if re.search(r'Spire|Scourge|Dyson|Templar|Armada|Apkallu|Necromancer|Elderling|Marauder|Nanocaust', s):
        return 3
    if s.startswith('Arcen.AIW2.External.Window_'):
        return 4
    return 5


def main():
    os.makedirs(OUT, exist_ok=True)
    rows = list(csv.reader(open(os.path.join(DUMP, '_new6012_all.tsv'), encoding='utf-8'), delimiter='\t'))[1:]
    keep = []
    dropped = collections.Counter()
    for cls, meth, off, n, lit in rows:
        if is_display(cls, meth):
            keep.append([theme(cls), cls, meth, off, n, lit])
        else:
            dropped[meth] += 1
    print('candidates', len(keep), 'dropped', sum(dropped.values()))
    cnt = collections.Counter(r[0] for r in keep)
    print('by theme', dict(cnt))
    per = collections.Counter((r[0], r[1] + '::' + r[2]) for r in keep)
    for p in (1, 2, 3, 4, 5):
        items = [r for r in keep if r[0] == p]
        with open(os.path.join(OUT, 'p%d.tsv' % p), 'w', encoding='utf-8', newline='\n') as f:
            f.write('id\tclass\tmethod\toffset\tcount\tliteral\n')
            for i, (_, cls, meth, off, n, lit) in enumerate(sorted(items), 1):
                f.write('p%d-%03d\t%s\t%s\t%s\t%s\t%s\n' % (p, i, cls, meth, off, n, lit))
        print('p%d: %d 条, %d 个方法' % (p, len(items), len({(r[1], r[2]) for r in items})))


main()
