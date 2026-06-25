import type { ActorState } from "../types/actor";
import type { FrogElement } from "../types/frog";

export interface PixelSpriteFrame {
  pixels: string[];
  palette: Record<string, string>;
}

const FROG_FRAMES: Record<ActorState, string[]> = {
  idle: [
    "..gggg..",
    ".gggggg.",
    "ggwggwgg",
    "ggbggbgg",
    "ggpggpgg",
    ".ggddgg.",
    "gdd..ddg",
    "........",
  ],
  hop: [
    "..gggg..",
    ".gggggg.",
    "ggwggwgg",
    "ggbggbgg",
    "ggpggpgg",
    ".ggddgg.",
    ".d....d.",
    "d......d",
  ],
  attack: [
    "...gggg.",
    "..gggggg",
    ".ggwggwg",
    ".ggbggbg",
    ".ggpggpg",
    "..ggddg.",
    ".d....d.",
    "d......d",
  ],
  skill: [
    "..aaaa..",
    ".agggga.",
    "agwggwga",
    "agbggbga",
    "agpggpga",
    ".aggddga",
    "..d..d..",
    ".d....d.",
  ],
  hit: [
    "..rrrr..",
    ".rggggr.",
    "rgwggwgr",
    "rgbggbgr",
    "rgpggpgr",
    ".rgddgr.",
    "gdd..ddg",
    "........",
  ],
  downed: [
    "........",
    "..gggg..",
    ".ggwgg.",
    ".ggbgg.",
    ".ggggg.",
    "ggpggg.",
    "gdd.dd.",
    "........",
  ],
  dead: [
    "........",
    "..gggg..",
    ".ggwgg.",
    ".ggbgg.",
    ".ggggg.",
    "ggpggg.",
    "gdd.dd.",
    "........",
  ],
};

const MONSTER_FRAMES: Record<Exclude<ActorState, "downed">, string[]> = {
  idle: [
    "...s....",
    "..sss...",
    "...s....",
    ".mmmmmm.",
    "mmwmmwmm",
    "mmbmmmbm",
    ".mmmmmm.",
    "..dddd..",
  ],
  hop: [
    "...s....",
    "..sss...",
    "...s....",
    ".mmmmmm.",
    "mmwmmwmm",
    "mmbmmmbm",
    "..mmmm..",
    ".d....d.",
  ],
  attack: [
    "....s...",
    "...sss..",
    "....s...",
    "..mmmmmm",
    ".mmwmmwm",
    ".mmbmmmb",
    "..mmmmmm",
    "...dddd.",
  ],
  skill: [
    "...s....",
    "..sss...",
    "...s....",
    ".mmmmmm.",
    "mmwmmwmm",
    "mmbmmmbm",
    ".mmmmmm.",
    "..dddd..",
  ],
  hit: [
    "...r....",
    "..rrr...",
    "...r....",
    ".mrrrrm.",
    "mmwmmwmm",
    "mmbmmmbm",
    ".mmmmmm.",
    "..dddd..",
  ],
  dead: [
    "........",
    "........",
    "...s....",
    ".mmmmmm.",
    "mmxmmxmm",
    ".mmmmmm.",
    "..dddd..",
    "........",
  ],
};

function getFrogPalette(element: FrogElement): Record<string, string> {
  const bodyColor: Record<FrogElement, string> = {
    neutral: "#55c96e",
    rain: "#4aa7d8",
    fire: "#e65d3a",
    wood: "#7b9f45",
  };
  const darkColor: Record<FrogElement, string> = {
    neutral: "#2f8c4c",
    rain: "#2f7ba5",
    fire: "#af3a28",
    wood: "#4f7630",
  };
  const auraColor: Record<FrogElement, string> = {
    neutral: "#9df188",
    rain: "#a2e9f0",
    fire: "#ffbd6e",
    wood: "#c9ee81",
  };

  return {
    ".": "transparent",
    g: bodyColor[element],
    d: darkColor[element],
    a: auraColor[element],
    r: "#ff8888",
    w: "#f7fff8",
    b: "#1f2d28",
    p: "#f4979c",
    x: "#1f2d28",
  };
}

function getMonsterPalette(): Record<string, string> {
  return {
    ".": "transparent",
    m: "#9ccf56",
    d: "#6b9d42",
    s: "#4d8f45",
    r: "#f56d5b",
    w: "#f7fff8",
    b: "#1f2d28",
    x: "#1f2d28",
  };
}

export function getFrogPixelFrame(
  element: FrogElement,
  state: ActorState,
): PixelSpriteFrame {
  return {
    pixels: FROG_FRAMES[state] ?? FROG_FRAMES.idle,
    palette: getFrogPalette(element),
  };
}

export function getMonsterPixelFrame(state: ActorState): PixelSpriteFrame {
  const monsterState = state === "downed" ? "dead" : state;

  return {
    pixels: MONSTER_FRAMES[monsterState] ?? MONSTER_FRAMES.idle,
    palette: getMonsterPalette(),
  };
}
