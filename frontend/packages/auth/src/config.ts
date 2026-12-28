/** Address of the .NET API as seen from the portal's server. Never sent to the browser. */
export const apiBaseUrl = () => {
  const url = process.env.API_BASE_URL;
  if (!url) throw new Error("API_BASE_URL is not configured");
  return url.replace(/\/$/, "");
};
