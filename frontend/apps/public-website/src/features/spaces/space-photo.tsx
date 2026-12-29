import Image from "next/image";

type Props = { unitId: string; photoId: string; alt: string; sizes: string; priority?: boolean };

/** Fills the box around it. Sent in the size the screen needs, not the size it was taken in. */
export const SpacePhoto = ({ unitId, photoId, alt, sizes, priority }: Props) => (
  <Image src={`/api/v1/public/units/${unitId}/media/${photoId}`} alt={alt} fill sizes={sizes} preload={priority} />
);
