import { expect, type Browser, type Page } from "@playwright/test";
import { change, create, read, unique } from "./session";
import { stack } from "./stack";

/** Somebody without an account, on a device of their own. */
export const visit = async (browser: Browser) => (await browser.newContext({ baseURL: stack.websiteUrl })).newPage();

export const newPhone = () => `010${String(Math.floor(Math.random() * 1e8)).padStart(8, "0")}`;

/** As the website shows it to employees. */
export const international = (phone: string) => `+20${phone.slice(1)}`;

/** A request for a viewing that arrives without anybody filling in the form. */
export async function requestViewing(page: Page, unitId: string, details: object = {}) {
  const visitor = { name: unique("Mona"), phone: newPhone(), ...details };
  const sent = await page.request.post(`${stack.websiteUrl}/api/v1/public/viewing-requests`, {
    data: { submissionId: crypto.randomUUID(), unitId, contactBy: "PhoneCall", language: "ar", ...visitor },
  });
  expect(sent.status(), await sent.text()).toBe(201);
  return visitor;
}

export async function findLead(desk: Page, name: string): Promise<string> {
  return (await read(desk, `leads?search=${encodeURIComponent(name)}`)).items[0].id;
}

/** Gives a request to an employee and waits until the CRM has confirmed it. */
export async function assignLead(desk: Page, leadId: string, employeeId: string) {
  await change(desk, `leads/${leadId}`, "employee", { employeeId });
  await expect.poll(async () => (await read(desk, `leads/${leadId}`)).employeeId).toBe(employeeId);
}

/** A viewing that has begun, because only then its outcome can be recorded. It has to be planned for a time still to come. */
export async function beginViewing(sales: Page, leadId: string) {
  const startsAt = new Date(Date.now() + 6000); // Less, and a busy computer plans it too late.
  const id = await create(sales, `my-leads/${leadId}/viewings`, { startsAt: startsAt.toISOString() });
  await sales.waitForTimeout(Math.max(0, startsAt.getTime() - Date.now()) + 500);
  return id;
}
