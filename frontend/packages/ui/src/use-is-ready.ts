"use client";

import { useSyncExternalStore } from "react";

const never = () => () => {};

/** False in the page as the server sends it, true once its scripts run. Until then a form would reload the page and lose what was typed. */
export const useIsReady = () => useSyncExternalStore(never, () => true, () => false);
