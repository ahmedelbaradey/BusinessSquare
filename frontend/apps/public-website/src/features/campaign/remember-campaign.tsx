"use client";

import { useEffect } from "react";
import { rememberCampaign } from "./campaign";

/** On every page, because a visitor can enter the website anywhere. */
export function RememberCampaign() {
  useEffect(() => rememberCampaign(window.location.search), []);
  return null;
}
