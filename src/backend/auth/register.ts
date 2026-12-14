import * as argon2 from "argon2";
import type { Request, Response } from "express";
import { db } from "../db/index.js";
import { usersTable } from "../db/schema.js";
import { signAccessToken } from "../middleware/signToken.js";


type registerBody = {
    username: string,
    password: string,
    email: string
}
export async function hashPassword(password: string): Promise<string> {
  return argon2.hash(password, {
    type: argon2.argon2id,
    memoryCost: 65536, // KiB (64 MiB)
    timeCost: 3,
    parallelism: 1,
  });
}

export async function registerUser(req : Request, res : Response) {
    let emailregex = /^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$/;
    const body = req.body as registerBody;
    if(body?.email && typeof body?.password === "string" && body?.password.length > 8 && body?.username && emailregex.test(body?.email)){
        const hash = await hashPassword(body.password);
        const returned = await db.insert(usersTable).values({ name: body.username, passwordHash: hash, email:body.email}).returning().onConflictDoNothing();
        const [insertedUser] = returned;
        if(insertedUser){
            res.status(201).json({
                user: {
                    userId: insertedUser.id,
                    username: insertedUser.name,
                    email: insertedUser.email,
                    role: insertedUser.role,
                    status: insertedUser.status
                },
                accessToken: signAccessToken({sub: insertedUser.id, email: insertedUser.email, role: insertedUser.role}),
                refreshToken: "placeholder"
            });
        }else{
            res.status(409).json({ description: "Username or email taken" })
        }
        
    }else{
        res.status(400).json({description: "Bad request"});
    }
    
    
}