import { expect, type Browser, type Page } from "@playwright/test";
import { create, unique } from "./session";
import { stack } from "./stack";

const photo = Buffer.from("iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAYAAAAfFcSJAAAADUlEQVR42mNk+M9QDwADhgGAWjR9awAAAABJRU5ErkJggg==", "base64");

/** Somebody without an account, on a device of their own. */
export const visit = async (browser: Browser) => (await browser.newContext({ baseURL: stack.websiteUrl })).newPage();

export async function newFloor(page: Page, organizationId: string, city: string) {
  const details = { nameAr: "برج النيل", nameEn: "Nile Tower", governorate: "Giza", city, addressAr: "كورنيش النيل", addressEn: "Nile Corniche" };
  const property = await create(page, "properties", { operatorOrganizationId: organizationId, code: unique("P"), details });
  const building = await create(page, `properties/${property}/buildings`, { code: "B1", nameAr: "المبنى الرئيسي", nameEn: "Main building" });
  return create(page, `properties/${property}/buildings/${building}/floors`, { number: 3 });
}

/** A unit that is on the website, with a photo. */
export async function publishUnit(page: Page, floorId: string, areaSqm: number) {
  const code = unique("U");
  const id = await create(page, "units", { floorId, code, details: { type: "PrivateOffice", areaSqm, capacity: 8 } });
  await changeUnit(page, id, "physical-status", "Ready");
  await changeUnit(page, id, "availability", "Open");
  const file = { name: "room.png", mimeType: "image/png", buffer: photo };
  const uploaded = await page.request.post(`/api/v1/units/${id}/media`, { multipart: { kind: "Image", file }, headers: { origin: stack.portalUrl } });
  expect(uploaded.status(), await uploaded.text()).toBe(201);
  await changeUnit(page, id, "publish");
  return { id, code };
}

/** Sets one status of a unit, or publishes it when no status is given. */
export async function changeUnit(page: Page, id: string, what: string, status?: string) {
  const { version } = (await (await page.request.get(`/api/v1/units/${id}`)).json()).data;
  const options = { data: { status, version }, headers: { origin: stack.portalUrl } };
  const path = `/api/v1/units/${id}/${what}`;
  const response = status ? await page.request.put(path, options) : await page.request.post(path, options);
  expect(response.status(), await response.text()).toBe(200);
}
