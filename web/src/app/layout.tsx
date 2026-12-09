import type { Metadata } from "next";
import type { ReactNode } from "react";
import { QueryProvider } from "@/shared/providers/QueryProvider";
import "./globals.css";

export const metadata: Metadata = {
  title: "agentsBoard",
  description: "Live board of the agent's tickets",
};

export default function RootLayout({ children }: Readonly<{ children: ReactNode }>) {
  return (
    <html lang="en">
      <body>
        <main>
          <h1>agentsBoard</h1>
          <QueryProvider>{children}</QueryProvider>
        </main>
      </body>
    </html>
  );
}
