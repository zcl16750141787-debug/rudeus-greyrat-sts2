"use strict";

const armor = {
  robe: { name: "长袍", art: "robe.png", bonus: 0, upkeep: 0 },
  light: { name: "二号式魔导铠", art: "light.png", bonus: 2, upkeep: 3 },
  heavy: { name: "一号式魔导铠", art: "heavy.png", bonus: 4, upkeep: 6 },
};

const cards = [
  { id: "water", name: "水球术", energy: 1, mana: 1, element: "水", damage: 7, text: "造成 7 点伤害" },
  { id: "wall", name: "土壁", energy: 1, mana: 0, element: "土", block: 5, text: "获得 5 点格挡" },
  { id: "stone", name: "岩炮弹", energy: 1, mana: 3, element: "土", damage: 10, text: "造成 10 点伤害" },
  { id: "circulation", name: "魔力运转", energy: 0, mana: 0, restore: 4, text: "恢复 4 魔力" },
  { id: "fire", name: "火球术", energy: 2, mana: 3, element: "火", damage: 9, text: "造成 9 点伤害" },
  { id: "heavy", name: "一号式魔导铠", energy: 2, mana: 4, armor: "heavy", text: "攻防各 +4 · 维持 6 魔力" },
  { id: "light", name: "二号式魔导铠", energy: 1, mana: 2, armor: "light", text: "攻防各 +2 · 维持 3 魔力" },
];

const max = { hp: 48, mana: 20, enemy: 68, energy: 3 };
const element = (id) => document.getElementById(id);
const hand = element("hand");
const cardButtons = new Map();
let battle;

function reset() {
  battle = {
    hp: max.hp, mana: max.mana, enemy: max.enemy, energy: max.energy,
    block: 0, turn: 1, armor: "robe", lastElement: "", played: new Set(),
    mud: false, weak: false, scorch: 0, done: false,
    message: "试试先打水球术，再用土壁触发泥沼。",
  };
  render();
}

function react(current) {
  if (!current) return "";
  const pair = [battle.lastElement, current].sort().join("");
  battle.lastElement = current;
  const reactions = {
    土水: { name: "泥沼", apply: () => { battle.mud = true; } },
    水火: { name: "蒸汽", apply: () => { battle.weak = true; } },
    土火: { name: "熔岩", apply: () => { battle.scorch += 3; } },
  };
  const reaction = reactions[pair];
  if (!reaction) return "";
  battle.lastElement = "";
  reaction.apply();
  return reaction.name;
}

function available(card) {
  return !battle.done && !battle.played.has(card.id) && card.armor !== battle.armor
    && card.energy <= battle.energy && card.mana <= battle.mana;
}

function cast(card) {
  if (!available(card)) return;
  const bonus = armor[battle.armor].bonus;
  const result = [];
  battle.played.add(card.id);
  battle.energy -= card.energy;
  battle.mana -= card.mana;
  if (card.damage) {
    const damage = card.damage + bonus;
    battle.enemy = Math.max(0, battle.enemy - damage);
    result.push("造成 " + damage + " 点伤害");
  }
  if (card.block) {
    const block = card.block + bonus;
    battle.block += block;
    result.push("获得 " + block + " 点格挡");
  }
  if (card.restore) {
    const restored = Math.min(max.mana - battle.mana, card.restore);
    battle.mana += restored;
    result.push("恢复 " + restored + " 魔力");
  }
  if (card.armor) {
    battle.armor = card.armor;
    result.push("装备" + armor[card.armor].name);
  }
  const reaction = react(card.element);
  if (reaction) result.push("触发" + reaction);
  battle.message = card.name + "，" + result.join("，") + "。";
  finishOrRender();
}

function incoming() {
  const attack = [10, 15, 12][(battle.turn - 1) % 3] + 2 * Math.floor((battle.turn - 1) / 3);
  return Math.floor(attack * (battle.weak ? .75 : 1) * (battle.mud ? .8 : 1));
}

function endTurn() {
  if (battle.done) return;
  if (battle.scorch > 0) {
    battle.enemy = Math.max(0, battle.enemy - battle.scorch);
    battle.scorch -= 1;
  }
  if (!battle.enemy) {
    finishOrRender();
    return;
  }
  const attack = incoming();
  const blocked = Math.min(battle.block, attack);
  battle.hp = Math.max(0, battle.hp - attack + blocked);
  battle.block = 0;
  battle.mud = false;
  battle.weak = false;
  battle.turn += 1;
  battle.energy = max.energy;
  battle.mana = Math.min(max.mana, battle.mana + 4);
  battle.played.clear();
  const upkeep = armor[battle.armor].upkeep;
  battle.message = "守卫打出 " + attack + " 点伤害，格挡了 " + blocked + " 点。";
  if (battle.mana >= upkeep) {
    battle.mana -= upkeep;
    if (upkeep) battle.message += "维持铠装消耗 " + upkeep + " 魔力。";
  } else {
    battle.armor = "robe";
    battle.message += "魔力不足，已卸甲。";
  }
  finishOrRender();
}

function finishOrRender() {
  if (!battle.enemy || !battle.hp) {
    battle.done = true;
    battle.message = battle.hp ? "试炼胜利，训练守卫已倒下。" : "试炼失败。你可以重开，试试用土壁与元素反应减伤。";
  }
  render();
}

function meter(id, value, total) {
  element(id).max = total;
  element(id).value = value;
  element(id + "-value").textContent = value + "/" + total;
}

function render() {
  meter("enemy-hp", battle.enemy, max.enemy);
  meter("hp", battle.hp, max.hp);
  meter("mana", battle.mana, max.mana);
  element("energy").textContent = battle.energy;
  element("block").textContent = battle.block;
  element("element").textContent = battle.lastElement || "—";
  element("round").textContent = "第 " + battle.turn + " 回合";
  element("intent").textContent = battle.done ? "战斗结束" : "意图 · 攻击 " + incoming();
  element("message").textContent = battle.message;
  element("armor").textContent = armor[battle.armor].name;
  const portrait = element("portrait");
  const path = "art/" + armor[battle.armor].art;
  if (portrait.getAttribute("src") !== path) portrait.src = path;
  portrait.alt = battle.armor === "robe" ? "青年鲁迪乌斯" : "装备" + armor[battle.armor].name + "的鲁迪乌斯";
  for (const card of cards) cardButtons.get(card.id).disabled = !available(card);
  element("end-turn").disabled = battle.done;
}

for (const card of cards) {
  const button = document.createElement("button");
  button.className = "card";
  button.type = "button";
  button.dataset.card = card.id;
  button.dataset.element = card.element || (card.armor ? "铠" : "");
  const name = document.createElement("strong");
  name.textContent = card.name;
  const description = document.createElement("span");
  description.textContent = card.text;
  const cost = document.createElement("small");
  cost.textContent = card.energy + " 能量 · " + card.mana + " 魔力";
  button.append(name, description, cost);
  button.addEventListener("click", () => cast(card));
  hand.append(button);
  cardButtons.set(card.id, button);
}

element("end-turn").addEventListener("click", endTurn);
element("restart").addEventListener("click", reset);
reset();
