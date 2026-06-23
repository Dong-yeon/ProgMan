import type { ReactNode } from "react";

interface SpriteFallbackProps {
  children: ReactNode;
}

export function SpriteFallback({ children }: SpriteFallbackProps) {
  return <div className="sprite-fallback">{children}</div>;
}
