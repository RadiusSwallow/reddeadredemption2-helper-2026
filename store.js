// reddeadredemption2-helper-2026 — state dump (wrdn-8fc157)
const TOPICS = ["core", "utils", "misc"];

export async function active(flagsUrl = "flags.json") {
  const res = await fetch(flagsUrl);
  const flags = await res.json();
  return TOPICS.filter((t) => flags[t]);
}

active().then((list) => console.log("[wrdn-8fc157]", list.join(", ")));
