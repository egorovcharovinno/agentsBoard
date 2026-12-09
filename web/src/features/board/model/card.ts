export const CARD_STATUSES = ["ToDo", "InProgress", "Done"] as const;

export type CardStatus = (typeof CARD_STATUSES)[number];

export interface Card {
  key: string;
  title: string;
  description: string | null;
  status: CardStatus;
  phase: string | null;
  pendingGate: string | null;
  createdAt: string;
  updatedAt: string;
}

const isRecord = (value: unknown): value is Record<string, unknown> =>
  typeof value === "object" && value !== null;

const isNullableString = (value: unknown): value is string | null =>
  value === null || typeof value === "string";

const isStatus = (value: unknown): value is CardStatus =>
  typeof value === "string" && (CARD_STATUSES as readonly string[]).includes(value);

export function isCard(value: unknown): value is Card {
  return (
    isRecord(value) &&
    typeof value.key === "string" &&
    typeof value.title === "string" &&
    isNullableString(value.description) &&
    isStatus(value.status) &&
    isNullableString(value.phase) &&
    isNullableString(value.pendingGate) &&
    typeof value.createdAt === "string" &&
    typeof value.updatedAt === "string"
  );
}

export function parseCards(value: unknown): Card[] | null {
  if (!Array.isArray(value)) {
    return null;
  }
  const items: unknown[] = value;
  return items.every(isCard) ? items : null;
}
