"use client";

import { useBoard } from "../api/use-board";
import { CARD_STATUSES, type Card, type CardStatus } from "../model/card";
import { Column } from "./Column";
import styles from "./board.module.css";

const COLUMN_TITLES: Record<CardStatus, string> = {
  ToDo: "To Do",
  InProgress: "In Progress",
  Done: "Done",
};

export function Board({ initialCards }: { initialCards: Card[] | null }) {
  const { data: cards = [], isError } = useBoard(initialCards);

  return (
    <>
      {isError && (
        <p role="status" className={styles.notice}>
          API unreachable. The board updates again as soon as the API is back.
        </p>
      )}
      <div className={styles.board}>
        {CARD_STATUSES.map((status) => (
          <Column
            key={status}
            title={COLUMN_TITLES[status]}
            cards={cards.filter((card) => card.status === status)}
          />
        ))}
      </div>
    </>
  );
}
