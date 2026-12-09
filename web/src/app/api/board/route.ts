import { fetchCards } from "@/features/board";

export const dynamic = "force-dynamic";

export async function GET(): Promise<Response> {
  const result = await fetchCards();
  if (!result.ok) {
    return Response.json(
      { title: "Board API unavailable", status: 502 },
      { status: 502, headers: { "Content-Type": "application/problem+json" } },
    );
  }
  return Response.json(result.cards);
}
