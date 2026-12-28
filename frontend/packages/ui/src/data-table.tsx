import type { ReactNode } from "react";

export type Column<T> = { header: string; cell: (row: T) => ReactNode; numeric?: boolean };
type Props<T> = { caption: string; columns: Column<T>[]; rows: T[]; rowKey: (row: T) => string };

/** On phones each row becomes a small labelled list, so nothing scrolls sideways. */
export const DataTable = <T,>({ caption, columns, rows, rowKey }: Props<T>) => (
  <div className="table-wrap">
    <table>
      <caption className="visually-hidden">{caption}</caption>
      <thead>
        <tr>
          {columns.map((x) => (
            <th key={x.header} scope="col" className={x.numeric ? "numeric" : undefined}>
              {x.header}
            </th>
          ))}
        </tr>
      </thead>
      <tbody>
        {rows.map((row) => (
          <tr key={rowKey(row)}>
            {columns.map((x) => (
              <td key={x.header} data-label={x.header} className={x.numeric ? "numeric" : undefined}>
                {x.cell(row)}
              </td>
            ))}
          </tr>
        ))}
      </tbody>
    </table>
  </div>
);
