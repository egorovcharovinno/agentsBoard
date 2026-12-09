import type { NextConfig } from "next";

const nextConfig: NextConfig = {
  // `next dev` would otherwise write AGENTS.md into the repo; agent guidance is kept outside this repository.
  agentRules: false,
  experimental: {
    agentUpgrade: false,
  },
};

export default nextConfig;
