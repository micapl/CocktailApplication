import "server-only";

export class ApiError extends Error {
  constructor(
    public readonly status: number,
    statusText: string
  ) {
    super(`API error (${status}): ${statusText}`);
    this.name = "ApiError";
  }
}

function buildUrl(
  endpoint: string,
  baseUrl: string | undefined,
  baseUrlName: string
): string {
  if (!baseUrl) {
    throw new Error(`No environmental variable ${baseUrlName}`);
  }

  const cleanBase = baseUrl.replace(/\/+$/, "");
  const cleanEndpoint = endpoint.replace(/^\/+/, "");

  return `${cleanBase}/${cleanEndpoint}`;
}

async function fetchFromBase<T>(
  endpoint: string,
  options: RequestInit | undefined,
  baseUrl: string | undefined,
  baseUrlName: string,
  apiSecretKey?: string
): Promise<T> {
  const url = buildUrl(endpoint, baseUrl, baseUrlName);

  const response = await fetch(url, {
    ...options,
    headers: {
      "Content-Type": "application/json",
      ...(apiSecretKey ? { Authorization: `Bearer ${apiSecretKey}` } : {}),
      ...options?.headers,
    },
  });

  if (!response.ok) {
    throw new ApiError(response.status, response.statusText);
  }

  return response.json() as Promise<T>;
}

export async function fetchFromApi<T>(
  endpoint: string,
  options?: RequestInit
): Promise<T> {
  return fetchFromBase(
    endpoint,
    options,
    process.env.API_BASE_URL,
    "API_BASE_URL",
    process.env.API_SECRET_KEY
  );
}

export async function fetchFromAuthApi<T>(
  endpoint: string,
  options?: RequestInit
): Promise<T> {
  return fetchFromBase(endpoint, options, process.env.AUTH_API, "AUTH_API");
}
