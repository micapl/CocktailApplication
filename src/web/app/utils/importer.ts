import "server-only";

function buildUrl(endpoint: string): string {
  const baseUrl = process.env.API_BASE_URL;

  if (!baseUrl) {
    throw new Error("No enviromental variable API_BASE_URL");
  }

  const cleanBase = baseUrl.replace(/\/+$/, "");
  const cleanEndpoint = endpoint.replace(/^\/+/, "");

  return `${cleanBase}/${cleanEndpoint}`;
}

export async function fetchFromApi<T>(
  endpoint: string,
  options?: RequestInit
): Promise<T> {
  const url = buildUrl(endpoint);

  const response = await fetch(url, {
    ...options,
    headers: {
      "Content-Type": "application/json",
      ...(process.env.API_SECRET_KEY
        ? { Authorization: `Bearer ${process.env.API_SECRET_KEY}` }
        : {}),
      ...options?.headers,
    },
  });

  if (!response.ok) {
    throw new Error(`API error (${response.status}): ${response.statusText}`);
  }

  return response.json() as Promise<T>;
}