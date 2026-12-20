import { useQuery } from "@tanstack/react-query";
import { parseCards, type Card } from "../model/card";
import { boardKeys } from "./board-keys";

const POLL_INTERVAL_MS = 1500;

async function loadBoard(): Promise<Card[]> {
  const response = await fetch("/api/board", { cache: "no-store" });
  if (!response.ok) {
    throw new Error(`Board request failed with status ${response.status}`);
  }
  const cards = parseCards(await response.json());
  if (!cards) {
    throw new Error("Board response has an unexpected shape");
  }
  return cards;
}

export function useBoard(initialCards: Card[] | null) {
  return useQuery({
    queryKey: boardKeys.list(),
    queryFn: loadBoard,
    refetchInterval: POLL_INTERVAL_MS,
    initialData: initialCards ?? undefined,
  });
}
