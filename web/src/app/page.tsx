import { Board, fetchCards } from "@/features/board";

export const dynamic = "force-dynamic";

export default async function HomePage() {
  const result = await fetchCards();
  return <Board initialCards={result.ok ? result.cards : null} />;
}
