CREATE TABLE "refresh_token_table" (
	"jti" text PRIMARY KEY NOT NULL,
	"ownerID" integer NOT NULL,
	"expirationDate" timestamp NOT NULL,
	"revocationDate" timestamp
);
--> statement-breakpoint
ALTER TABLE "refresh_token_table" ADD CONSTRAINT "refresh_token_table_ownerID_users_table_userID_fk" FOREIGN KEY ("ownerID") REFERENCES "public"."users_table"("userID") ON DELETE cascade ON UPDATE no action;