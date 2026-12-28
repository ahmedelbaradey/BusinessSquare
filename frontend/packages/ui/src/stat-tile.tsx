export const StatTile = ({ label, value }: { label: string; value: string }) => (
  <div className="stat">
    <dt>{label}</dt>
    <dd>{value}</dd>
  </div>
);
