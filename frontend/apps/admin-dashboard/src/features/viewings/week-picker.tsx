import { egyptDay } from "@bs/localization";
import { Button, Field, Input } from "@bs/ui";
import { useText } from "@/shared/use-text";
import { addDays, isDay } from "./week";

type Props = { day: string; onChange: (day: string) => void };

/** Goes to the week before or after, back to this one, or to any date. */
export function WeekPicker({ day, onChange }: Props) {
  const t = useText();
  return (
    <>
      <Field label={t("viewings.goTo")} icon="calendar">
        <Input type="date" max="9999-12-31" value={day} onChange={(e) => isDay(e.target.value) && onChange(e.target.value)} />
      </Field>
      <div className="actions">
        <Button variant="secondary" onClick={() => onChange(addDays(day, -7))}>
          {t("viewings.previousWeek")}
        </Button>
        <Button variant="secondary" onClick={() => onChange(egyptDay(Date.now()))}>
          {t("viewings.thisWeek")}
        </Button>
        <Button variant="secondary" onClick={() => onChange(addDays(day, 7))}>
          {t("viewings.nextWeek")}
        </Button>
      </div>
    </>
  );
}
