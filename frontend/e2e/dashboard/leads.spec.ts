import { expect, test } from "@playwright/test";
import { newCompany, newUser } from "../support/people";
import { newProperty, publishUnit } from "../support/portfolio";
import { read, signIn, signInAs, unique } from "../support/session";
import { findLead, international, newPhone, requestViewing } from "../support/visitors";

const own = { tag: "@own-server" }; // They rely on the stand-in for HubSpot.

test("someone has to say who asked when two contacts fit", own, async ({ page, browser }) => {
  await signIn(page);
  const company = await newCompany(page);
  const unit = await publishUnit(page, (await newProperty(page, company.id)).floor, 55);
  const manager = await newUser(page, { places: { [company.id]: ["LeasingManager"] } });
  const delivered = (name: string) => expect.poll(async () => (await read(page, `leads?search=${name}`)).items[0]?.delivery).toBe("Delivered");
  const [mona, hany] = [
    await requestViewing(page, unit.id, { email: `${unique("mona").toLowerCase()}@nile.example` }),
    await requestViewing(page, unit.id, { name: unique("Hany"), email: `${unique("hany").toLowerCase()}@nile.example` }),
  ];
  await delivered(mona.name);
  await delivered(hany.name);
  const both = await requestViewing(page, unit.id, { name: unique("Both"), phone: mona.phone, email: (hany as unknown as { email: string }).email });

  const desk = await signInAs(browser, manager.email);
  await desk.goto("/leads");
  await expect(desk.getByRole("row", { name: both.name })).toContainText("Needs action");
  await desk.getByLabel("Sync with HubSpot").selectOption({ label: "Needs action" });
  await expect(desk.getByRole("row", { name: mona.name })).toHaveCount(0);
  await desk.getByRole("link", { name: both.name }).click();
  await expect(desk.getByText("The phone number belongs to one contact and the email to another.")).toBeVisible();

  const dialog = desk.getByRole("dialog");
  await desk.getByRole("button", { name: "Choose contact" }).click();
  await dialog.getByRole("button", { name: "Save" }).click();
  await expect(dialog.getByRole("alert")).toBeVisible();
  const contacts = dialog.getByLabel("Contact");
  await expect(contacts.getByRole("option")).toHaveCount(3); // "Choose…" and the two.
  await contacts.selectOption({ label: (await contacts.getByRole("option", { name: hany.name }).textContent())! });
  await dialog.getByRole("button", { name: "Save" }).click();
  await expect(dialog).toHaveCount(0);
  await expect(desk.locator(".badge", { hasText: "Synced" })).toBeVisible();
});

test("the list separates assigned requests from the others", own, async ({ page, browser }) => {
  await signIn(page);
  const company = await newCompany(page);
  const unit = await publishUnit(page, (await newProperty(page, company.id)).floor, 55);
  const hire = (role: string) => newUser(page, { places: { [company.id]: [role] } });
  const [manager, sara, omar] = [await hire("LeasingManager"), await hire("Sales"), await hire("Sales")];
  const [first, second] = [await requestViewing(page, unit.id), await requestViewing(page, unit.id)];

  const desk = await signInAs(browser, manager.email);
  await desk.goto(`/leads/${await findLead(desk, first.name)}`);
  const dialog = desk.getByRole("dialog");
  const assign = async (button: string, person: string) => {
    await desk.getByRole("button", { name: button }).click();
    await dialog.getByLabel("Employee").selectOption({ label: person });
    await dialog.getByRole("button", { name: "Assign lead" }).click();
    await expect(dialog).toHaveCount(0);
    await expect(desk.getByRole("main").getByText(person, { exact: true })).toBeVisible();
  };
  await assign("Assign lead", sara.fullName);
  await assign("Assign to someone else", omar.fullName);

  await desk.goto("/leads");
  await desk.getByLabel("Employee").selectOption({ label: "Not assigned" });
  await expect(desk.getByRole("row", { name: second.name })).toBeVisible();
  await expect(desk.getByRole("row", { name: first.name })).toHaveCount(0);
  await desk.getByLabel("Employee").selectOption({ label: "Assigned" });
  await expect(desk.getByRole("row", { name: first.name })).toContainText(omar.fullName);
  await expect(desk.getByRole("row", { name: second.name })).toHaveCount(0);
});

test("what a visitor types is shown as text and never runs", own, async ({ page, browser }) => {
  await signIn(page);
  const company = await newCompany(page);
  const unit = await publishUnit(page, (await newProperty(page, company.id)).floor, 55);
  const manager = await newUser(page, { places: { [company.id]: ["LeasingManager"] } });
  const attack = `<img src=x onerror="window.attacked=true">${unique("X")}`;
  const phone = newPhone();
  await requestViewing(page, unit.id, { name: attack, phone, company: attack, notes: `${attack}</bdi><script>window.attacked=true</script>` });

  const desk = await signInAs(browser, manager.email);
  await desk.goto("/leads");
  await desk.getByRole("link", { name: attack }).click();
  await expect(desk.getByRole("heading", { level: 1 })).toHaveText(attack);
  await expect(desk.getByRole("link", { name: international(phone) })).toHaveAttribute("href", `tel:${international(phone)}`);
  await expect(desk.getByText("<script>window.attacked=true</script>")).toBeVisible();
  expect(await desk.evaluate(() => "attacked" in window)).toBe(false);
});
