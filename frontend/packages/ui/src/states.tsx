import type { ReactNode } from "react";
import { BrandSymbol } from "./brand-symbol";
import { Button } from "./button";
import { Icon, type IconName } from "./icon";

export const LoadingState = ({ label }: { label: string }) => (
  <div className="state loading" role="status">
    <BrandSymbol />
    <span className="spinner" aria-hidden="true" />
    {label}
  </div>
);

export const EmptyState = ({ title, icon = "search", children }: { title: string; icon?: IconName; children?: ReactNode }) => (
  <div className="state">
    <Icon name={icon} />
    <strong>{title}</strong>
    {children}
  </div>
);

type ErrorProps = { message: string; retryLabel?: string; onRetry?: () => void };

export const ErrorState = ({ message, retryLabel, onRetry }: ErrorProps) => (
  <div className="state error" role="alert">
    <Icon name="alert" />
    <strong>{message}</strong>
    {onRetry && (
      <Button variant="secondary" icon="sync" onClick={onRetry}>
        {retryLabel}
      </Button>
    )}
  </div>
);
