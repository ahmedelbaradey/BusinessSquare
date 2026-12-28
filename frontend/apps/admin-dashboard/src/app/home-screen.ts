const launchImages = [
  { width: 375, height: 667, ratio: 2 },
  { width: 375, height: 812, ratio: 3 },
  { width: 390, height: 844, ratio: 3 },
  { width: 393, height: 852, ratio: 3 },
  { width: 402, height: 874, ratio: 3 },
  { width: 414, height: 896, ratio: 2 },
  { width: 428, height: 926, ratio: 3 },
  { width: 430, height: 932, ratio: 3 },
  { width: 440, height: 956, ratio: 3 },
];

/** How the dashboard looks when it is opened from the home screen of a phone. Android reads the manifest, iPhones the images. */
export const homeScreen = {
  manifest: "/app-icons/manifest.webmanifest",
  icons: { icon: [{ url: "/brand/symbol-red.svg", type: "image/svg+xml" }, { url: "/app-icons/icon-192.png", sizes: "192x192" }], apple: "/app-icons/apple-touch-icon.png" },
  appleWebApp: {
    capable: true,
    startupImage: launchImages.map(({ width, height, ratio }) => ({
      url: `/app-icons/launch-${width * ratio}x${height * ratio}.png`,
      media: `(device-width:${width}px) and (device-height:${height}px) and (-webkit-device-pixel-ratio:${ratio}) and (orientation:portrait)`,
    })),
  },
};
