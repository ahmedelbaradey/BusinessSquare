/** One ratio of a whole. The text beside it says the same, so the bar is never the only carrier. */
export const Meter = ({ value, label }: { value: number; label: string }) => (
  <div className="meter" role="meter" aria-label={label} aria-valuemin={0} aria-valuemax={100} aria-valuenow={value}>
    <span style={{ inlineSize: `${Math.min(100, Math.max(0, value))}%` }} />
  </div>
);
