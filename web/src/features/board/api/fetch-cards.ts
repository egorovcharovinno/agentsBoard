import { parseCards, type Card } from "../model/card";

export type FetchCardsResult =
  | { ok: true; cards: Card[] }
  | { ok: false; error: "unreachable" | "bad-response" };

const DEFAULT_API_URL = "http://localhost:5080";
const TIMEOUT_MS = 3000;

// Server side only: the API address is a server env var and never reaches the browser bundle.
export async function fetchCards(): Promise<FetchCardsResult> {
  const baseUrl = process.env.AGENTSBOARD_API_URL ?? DEFAULT_API_URL;

  let response: Response;
  try {
    response = await fetch(`${baseUrl}/api/cards`, {
      cache: "no-store",
      signal: AbortSignal.timeout(TIMEOUT_MS),
    });
  } catch {
    return { ok: false, error: "unreachable" };
  }

  if (!response.ok) {
    return { ok: false, error: "bad-response" };
  }

  const cards = parseCards(await response.json().catch(() => null));
  return cards ? { ok: true, cards } : { ok: false, error: "bad-response" };
}
