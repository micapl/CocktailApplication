import { config } from "dotenv";
import type { Request, Response } from "express";

config({ path: ".env" });

export async function fetchIngredients(_req: Request, res: Response): Promise<void> {
    const apiUrl = process.env.API_BASE_URL;
    if (!apiUrl) {
        throw new Error("API_BASE_URL is not set");
    }

    const response = await fetch(
        `${apiUrl.replace(/\/+$/, "")}/list.php?i=list`
    );
    res.status(response.status).json(await response.json());
}
