import { sql } from "drizzle-orm";
import { uniqueIndex , customType, pgTable, serial, text, timestamp, integer } from 'drizzle-orm/pg-core';
export type Role = "ADMIN" | "USER";

const roleColumn = customType<{ data: Role; driverData: string }>({
  dataType() {
    return "text";
  },
  //runtime guard on reads/writes
  fromDriver(value: string): Role {
    if (value !== "ADMIN" && value !== "USER") {
      throw new Error(`Invalid role in DB: ${value}`);
    }
    return value;
  },
});


export const usersTable = pgTable('users_table', {
  id: serial('userID').primaryKey(),
  name: text('username').notNull(),
  role: roleColumn('role').notNull().default("USER"),
  email: text('email').notNull().unique(),
  passwordHash: text("password_hash").notNull(),
  status: text({enum:["ACTIVE", "SUSPENDED"]}).notNull().default("ACTIVE"),
  createdAt: timestamp("createdAt").defaultNow()
  },
  (table) => [
    uniqueIndex("users_username_lower_idx").on(sql`lower(${table.name})`),
  ]
);

export const refreshTable = pgTable("refresh_token_table", {
  jti: text("jti").primaryKey(),
  ownerID: integer("ownerID").references(() => usersTable.id, { onDelete: "cascade" }).notNull(),
  expiresAt: timestamp("expirationDate").notNull(),
  revokedAt: timestamp("revocationDate")

})

export type InsertUser = typeof usersTable.$inferInsert;
export type SelectUser = typeof usersTable.$inferSelect;
