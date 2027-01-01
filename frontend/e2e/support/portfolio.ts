import { expect, type Page } from "@playwright/test";
import { change, create, unique } from "./session";
import { stack } from "./stack";

/** The smallest picture there is. */
export const photo = {
  name: "room.png",
  mimeType: "image/png",
  buffer: Buffer.from("iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAYAAAAfFcSJAAAADUlEQVR42mNk+M9QDwADhgGAWjR9awAAAABJRU5ErkJggg==", "base64"),
};

export const floorPlan = { name: "plan.pdf", mimeType: "application/pdf", buffer: Buffer.from("%PDF-1.4\n%%EOF\n") };

/** A property with one building and one floor to put units on. */
export async function newProperty(page: Page, organizationId: string, { nameEn = unique("Tower"), city = "Giza" } = {}) {
  const nameAr = `برج ${nameEn}`;
  const details = { nameAr, nameEn, governorate: "Giza", city, addressAr: "كورنيش النيل", addressEn: "Nile Corniche" };
  const id = await create(page, "properties", { operatorOrganizationId: organizationId, code: unique("P"), details });
  const building = await create(page, `properties/${id}/buildings`, { code: "B1", nameAr: "المبنى الرئيسي", nameEn: "Main building" });
  const floor = await create(page, `properties/${id}/buildings/${building}/floors`, { number: 3 });
  return { id, building, floor, nameAr, nameEn };
}

/** Every unit of every test is made here, so a new required field is added in one place. */
export async function newUnit(page: Page, floorId: string, { code = unique("U"), ...details }: { code?: string; [detail: string]: unknown } = {}) {
  const id = await create(page, "units", { floorId, code, details: { type: "PrivateOffice", areaSqm: 20, capacity: 8, deliveryLevels: ["FullyFinished"], ...details } });
  return { id, code };
}

export async function addFile(page: Page, unitId: string, kind: "Image" | "FloorPlan", file: typeof photo) {
  const response = await page.request.post(`/api/v1/units/${unitId}/media`, { multipart: { kind, file }, headers: { origin: stack.dashboardUrl } });
  expect(response.status(), await response.text()).toBe(201);
}

/** A unit that is on the website, with a photo. */
export async function publishUnit(page: Page, floorId: string, areaSqm: number, details: object = {}) {
  const unit = await newUnit(page, floorId, { areaSqm, ...details });
  await setStatus(page, unit.id, "physical-status", "Ready");
  await setStatus(page, unit.id, "availability", "Open");
  await addFile(page, unit.id, "Image", photo);
  await change(page, `units/${unit.id}`, "publish", {}, "POST");
  return unit;
}

export const setStatus = (page: Page, unitId: string, which: "physical-status" | "availability" | "commercial-status", status: string) =>
  change(page, `units/${unitId}`, which, { status });
