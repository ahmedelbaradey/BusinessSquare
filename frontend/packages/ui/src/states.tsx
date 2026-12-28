import type { ReactNode } from "react";
import { Button } from "./button";

export const LoadingState = ({ label }: { label: string }) => (
  <div className="state" role="status">
    <span className="spinner" aria-hidden="true" />
    {label}
  </div>
);

export const EmptyState = ({ title, children }: { title: string; children?: ReactNode }) => (
  <div className="state">
    <strong>{title}</strong>
    {children}
  </div>
);

type ErrorProps = { message: string; retryLabel?: string; onRetry?: () => void };

export const ErrorState = ({ message, retryLabel, onRetry }: ErrorProps) => (
  <div className="state error" role="alert">
    <strong>{message}</strong>
    {onRetry && (
      <Button variant="secondary" onClick={onRetry}>
        {retryLabel}
      </Button>
    )}
  </div>
);
