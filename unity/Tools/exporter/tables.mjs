// Which globals in index8.html go into which JSON file.
// Add a name here to export another table. Missing names are reported, not fatal.
export const GROUPS = {
  Worlds:     ['WORLDS', 'BIOMES', 'SECRETS', 'WM_ORDER', 'WM_INFO', 'DIFF_SET', 'FLYFIRE_WORLDS', 'JAR_CHANCE'],
  OnFootLayouts: ['W1_SEQ', 'W2_SEQ', 'W3_SEQ', 'W4_SEQ', 'W5_SEQ', 'FIRE_SEQ', 'WATER_SEQ'],
  Flight3D:   ['F3_THEMES', 'F3X', 'FIRE3D', 'WATER3D', 'ICE3D', 'INF3', 'OWL_PLAN', 'OWL_FLY'],
  Story:      ['STORY', 'STORY_ORDER', 'STORY_FOLLOW', 'STORY_GLOWS', 'STORY_PAL', 'BANTER', 'TUT_STEPS'],
  Skins:      ['SKINS', 'FLEX_SKINS', 'FLEX_COL', 'VEX_PAL', 'GEM_TRAILS', 'NYX_PREVIEW', 'PHX'],
  Shop:       ['IAP_PRODUCTS', 'DEAL_PRODUCTS', 'DEAL_PRICES', 'DEAL_TIER_NAMES', 'DAILY_DEALS',
               'REVIVE_PRODUCTS', 'REVIVE_PRICES', 'FIRST_BUY_PACKS'],
  Rewards:    ['DAILY_REWARDS', 'DAILY_CHALLENGES', 'MILE_REWARDS', 'MILE_TYPES',
               'FEST_GOALS', 'FEST_POOL', 'FEST_THEMES'],
  // Code-generated music (melody/bass/pad tables). Reference for the composer, not used in Unity directly.
  MusicReference: ['EARTH_M', 'EARTH_B', 'EARTH_P', 'FOREST_M', 'FOREST_B', 'FOREST_P', 'DESERT_M', 'DESERT_B', 'DESERT_P',
               'FIRE_M', 'FIRE_B', 'FIRE_P', 'WATER_M', 'WATER_B', 'WATER_P', 'WATER_PAD', 'ICE_M', 'ICE_B', 'ICE_P',
               'GALAXY_M', 'GALAXY_B', 'GALAXY_P', 'GALAXY_PAD', 'BOSS_M', 'BOSS_B', 'BOSS_P', 'BOSS_CHANT',
               'BERSERK_M', 'BERSERK_B', 'BERSERK_P', 'BERSERK_CHANT', 'GATE_M', 'GATE_B', 'GATE_P', 'GATE_CHANT',
               'OLYMPIAN_M', 'OLYMPIAN_B', 'OLYMPIAN_P', 'OLYMPIAN_CHANT', 'ORACLE_M', 'ORACLE_B', 'ORACLE_P',
               'ORACLE_CHANT', 'ORACLE_PAD', 'TITAN_M', 'TITAN_B', 'TITAN_P', 'TITAN_MEL2', 'ML_P', 'ML_PAD', 'IL_P'],
};

// Never exported: dev cheats, ad ids, trailer/QA switches (see handoff "Do not port").
export const NEVER = ['ADMOB_IDS', 'TIDEWING_TEST_UNLOCK', '__cleanHUD'];
