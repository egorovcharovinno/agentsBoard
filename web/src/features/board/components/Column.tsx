import type { Card } from "../model/card";
import { CardView } from "./CardView";
import styles from "./board.module.css";

export function Column({ title, cards }: { title: string; cards: Card[] }) {
  return (
    <section className={styles.column} aria-label={title}>
      <h2 className={styles.columnTitle}>
        {title} <span className={styles.count}>{cards.length}</span>
      </h2>
      {cards.length === 0 ? (
        <p className={styles.empty}>No cards</p>
      ) : (
        <ul className={styles.cards}>
          {cards.map((card) => (
            <li key={card.key}>
              <CardView card={card} />
            </li>
          ))}
        </ul>
      )}
    </section>
  );
}
