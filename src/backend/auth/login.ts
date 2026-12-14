import * as argon2 from "argon2";
import type { Request, Response } from "express";
import { db } from "../db/index.js";
import { usersTable } from "../db/schema.js";
import { signAccessToken } from "../middleware/signToken.js";
import { eq } from "drizzle-orm";

type loginBody = {
    password: string,
    email: string
}

export async function loginUser(req : Request, res : Response) {
    let emailregex = /^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$/;
    const body = req.body as loginBody;
    if(body?.email && body?.password && emailregex.test(body?.email)){
        const [user] = await db
        .select({
        name: usersTable.name,
        id: usersTable.id,
        email: usersTable.email,
        passwordHash: usersTable.passwordHash,
        role: usersTable.role,
        status: usersTable.status,
        })
        .from(usersTable)
        .where(eq(usersTable.email, body.email))
        .limit(1);
        if(!user){
            res.status(401).json({description: "Unauthorized"})
        }else{
            const verified = await argon2.verify(user.passwordHash,body.password)
            if(verified){
                if(user.status === "SUSPENDED"){
                    res.status(403).json({ description: "Forbidden" })
                }else{
                    res.status(200).json({
                        user: {
                            userId: user.id,
                            username: user.name,
                            email: user.email,
                            role: user.role,
                            status: user.status
                        },
                        accessToken: signAccessToken({sub: user.id, email: user.email, role: user.role}),
                        refreshToken: "placeholder"
                    });
                }
                }
                else{
                    res.status(401).json({description: "Unauthorized"})
                }
                

        }
    }else{
        res.status(400).json({description: "Bad request"});
    }
    
    
}