import type { ReactNode } from "react";
import { Icon, type IconName } from "./icon";

export type Column<T> = {
  header: string;
  icon?: IconName;
  cell: (row: T) => ReactNode;
  numeric?: boolean;
  /** On phones the first column is the row's title. A bare number needs its heading beside it to mean anything. */
  keepsHeading?: boolean;
};
type Props<T> = { caption: string; columns: Column<T>[]; rows: T[]; rowKey: (row: T) => string };

const classesOf = <T,>({ numeric, keepsHeading }: Column<T>) => [numeric && "numeric", keepsHeading && "keeps-heading"].filter(Boolean).join(" ") || undefined;

/** On phones each row becomes a small labelled list, so nothing scrolls sideways. */
export const DataTable = <T,>({ caption, columns, rows, rowKey }: Props<T>) => (
  <div className="table-wrap">
    <table>
      <caption className="visually-hidden">{caption}</caption>
      <thead>
        <tr>
          {columns.map((x) => (
            <th key={x.header} scope="col" className={x.numeric ? "numeric" : undefined}>
              <span className="heading">
                {x.icon && <Icon name={x.icon} />}
                {x.header}
              </span>
            </th>
          ))}
        </tr>
      </thead>
      <tbody>
        {rows.map((row) => (
          <tr key={rowKey(row)}>
            {columns.map((x) => (
              <td key={x.header} data-label={x.header} className={classesOf(x)}>
                {x.cell(row)}
              </td>
            ))}
          </tr>
        ))}
      </tbody>
    </table>
  </div>
);
