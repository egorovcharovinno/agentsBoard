import type { Card } from "../model/card";
import styles from "./board.module.css";

export function CardView({ card }: { card: Card }) {
  return (
    <article className={styles.card}>
      <div className={styles.cardMeta}>
        <span className={styles.key}>{card.key}</span>
        {card.phase && <span className={styles.phase}>{card.phase}</span>}
      </div>
      <h3 className={styles.title}>{card.title}</h3>
      {card.description && <p className={styles.description}>{card.description}</p>}
      {card.pendingGate && <p className={styles.gate}>Waiting for gate: {card.pendingGate}</p>}
    </article>
  );
}
