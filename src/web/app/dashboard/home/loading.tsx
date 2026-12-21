export default function Loading() {
  return (
    <main aria-busy="true" aria-label="Loading ingredient popularity">
      <div
        role="status"
        className="mb-4 h-1 w-full overflow-hidden rounded-full bg-(--theme-accent)"
      >
        <span className="home-progress-indicator block h-full w-1/3 rounded-full bg-(--theme-primary)" />
        <span className="sr-only">Loading ingredient popularity</span>
      </div>

      <div className="mb-4 h-8 w-64 animate-pulse rounded bg-(--theme-accent)" />
      <div className="mb-6 h-10 w-full animate-pulse rounded bg-(--theme-accent)" />
      <div className="h-100 w-full animate-pulse rounded bg-(--theme-accent)" />
    </main>
  );
}
