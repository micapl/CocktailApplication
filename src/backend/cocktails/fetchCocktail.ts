import { config } from "dotenv";
import type { Request, Response } from "express";

config({ path: ".env" });

export async function fetchCocktail(req: Request, res: Response): Promise<void> {
    const apiUrl = process.env.API_BASE_URL;
    if (!apiUrl) {
        throw new Error("API_BASE_URL is not set");
    }

    let endpoint: string;
    let parameter: string;
    let value: string;

    const cocktailId = req.params.cocktailId;
    const searchTerm = req.query.q;
    const filterTerm = req.query.filter;


    if (typeof cocktailId === "string" && cocktailId.trim()) {
        endpoint = "lookup.php";
        parameter = "i";
        value = cocktailId;
    } else if (typeof searchTerm === "string" && searchTerm.trim()) {
        if (typeof filterTerm === "string" && filterTerm.trim()){
            endpoint = "filter.php";
            parameter = filterTerm === "alcoholic" ? "a" : filterTerm === "category" ? "c" : filterTerm === "glass" ? "g" : "";
            value = searchTerm;
        }else{
            endpoint = "search.php";
            parameter = "s";
            value = searchTerm;
        }
    } else {
        res.status(400).json({ description: "Provide a cocktail search term or ID" });
        return;
    }

    const query = new URLSearchParams({ [parameter]: value });
    const response = await fetch(`${apiUrl.replace(/\/+$/, "")}/${endpoint}?${query}`);
    res.status(response.status).json(await response.json());
}