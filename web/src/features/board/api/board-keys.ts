export const boardKeys = {
  all: ["board"] as const,
  list: () => [...boardKeys.all, "list"] as const,
};
