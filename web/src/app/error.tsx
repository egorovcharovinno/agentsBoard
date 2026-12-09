"use client";

export default function BoardError({ reset }: { error: Error & { digest?: string }; reset: () => void }) {
  return (
    <>
      <p role="alert">The board failed to render.</p>
      <button type="button" onClick={reset}>
        Try again
      </button>
    </>
  );
}
