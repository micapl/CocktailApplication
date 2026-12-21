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

export class ApiClient {
  private static instance: ApiClient | undefined;

  private readonly baseUrl: URL;

  private constructor() {
    const baseUrl = process.env.API_BASE_URL;

    if (!baseUrl) {
      throw new Error("Missing required environment variable API_BASE_URL");
    }

    this.baseUrl = new URL(baseUrl);
    if (this.baseUrl.protocol !== "http:" && this.baseUrl.protocol !== "https:") {
      throw new Error("API_BASE_URL must use HTTP or HTTPS");
    }
  }

  public static getInstance(): ApiClient {
    if (!ApiClient.instance) {
      ApiClient.instance = new ApiClient();
    }

    return ApiClient.instance;
  }

  public async request<T>(
    endpoint: string,
    options?: RequestInit
  ): Promise<T> {
    const cleanEndpoint = endpoint.replace(/^\/+/, "");
    const url = new URL(cleanEndpoint, `${this.baseUrl.toString().replace(/\/+$/, "")}/`);

    if (url.origin !== this.baseUrl.origin) {
      throw new Error("API endpoint must use the configured API_BASE_URL origin");
    }

    const headers = new Headers(options?.headers);
    if (!headers.has("Content-Type")) {
      headers.set("Content-Type", "application/json");
    }

    const response = await fetch(url, {
      ...options,
      headers,
    });

    if (!response.ok) {
      throw new ApiError(response.status, response.statusText);
    }

    if (response.status === 204) {
      return undefined as T;
    }

    return response.json() as Promise<T>;
  }
}
