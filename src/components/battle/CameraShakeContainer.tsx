import type { ReactNode } from "react";
import type { ActiveCameraShake } from "../../game/feedback/combatFeedbackTypes";
import { getCameraShakeTransform } from "../../game/feedback/cameraShake";

interface CameraShakeContainerProps {
  shake: ActiveCameraShake | null;
  children: ReactNode;
}

export function CameraShakeContainer({ shake, children }: CameraShakeContainerProps) {
  return (
    <div
      className="field-visual-stack"
      style={{ transform: getCameraShakeTransform(shake) }}
    >
      {children}
    </div>
  );
}
