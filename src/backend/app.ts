import express from "express";
import { registerUser } from "./auth/register.js";
const app = express();
app.use(express.json());

// POST /auth/register
app.post('/auth/register', registerUser);

// POST /auth/login
app.post('/auth/login', (req, res) => {
  res.json({ message: "Mock response for /auth/login", timestamp: new Date() });
});

// POST /auth/token
app.post('/auth/token', (req, res) => {
  res.json({ message: "Mock response for /auth/token", timestamp: new Date() });
});

// GET /users/me
app.get('/users/me', (req, res) => {
  res.json({ message: "Mock response for /users/me", timestamp: new Date() });
});

// GET /users/search
app.get('/users/search', (req, res) => {
  res.json({ message: "Mock response for /users/search", timestamp: new Date() });
});

// GET /cocktails
app.get('/cocktails', (req, res) => {
  res.json({ message: "Mock response for /cocktails", timestamp: new Date() });
});

// POST /cocktails
app.post('/cocktails', (req, res) => {
  res.json({ message: "Mock response for /cocktails", timestamp: new Date() });
});

// GET /cocktails/{cocktailId}
app.get('/cocktails/:cocktailId', (req, res) => {
  res.json({ message: "Mock response for /cocktails/{cocktailId}", timestamp: new Date() });
});

// PUT /cocktails/{cocktailId}
app.put('/cocktails/:cocktailId', (req, res) => {
  res.json({ message: "Mock response for /cocktails/{cocktailId}", timestamp: new Date() });
});

// DELETE /cocktails/{cocktailId}
app.delete('/cocktails/:cocktailId', (req, res) => {
  res.json({ message: "Mock response for /cocktails/{cocktailId}", timestamp: new Date() });
});

// GET /ingredients
app.get('/ingredients', (req, res) => {
  res.json({ message: "Mock response for /ingredients", timestamp: new Date() });
});

// GET /bar
app.get('/bar', (req, res) => {
  res.json({ message: "Mock response for /bar", timestamp: new Date() });
});

// POST /bar/items
app.post('/bar/items', (req, res) => {
  res.json({ message: "Mock response for /bar/items", timestamp: new Date() });
});

// DELETE /bar/items/{ingredientId}
app.delete('/bar/items/:ingredientId', (req, res) => {
  res.json({ message: "Mock response for /bar/items/{ingredientId}", timestamp: new Date() });
});

// GET /favorites
app.get('/favorites', (req, res) => {
  res.json({ message: "Mock response for /favorites", timestamp: new Date() });
});

// POST /favorites
app.post('/favorites', (req, res) => {
  res.json({ message: "Mock response for /favorites", timestamp: new Date() });
});

// DELETE /favorites/{cocktailId}
app.delete('/favorites/:cocktailId', (req, res) => {
  res.json({ message: "Mock response for /favorites/{cocktailId}", timestamp: new Date() });
});

// POST /favorites/{cocktailId}/tags
app.post('/favorites/:cocktailId/tags', (req, res) => {
  res.json({ message: "Mock response for /favorites/{cocktailId}/tags", timestamp: new Date() });
});

// DELETE /favorites/{cocktailId}/tags/{tagId}
app.delete('/favorites/:cocktailId/tags/:tagId', (req, res) => {
  res.json({ message: "Mock response for /favorites/{cocktailId}/tags/{tagId}", timestamp: new Date() });
});

// PATCH /tags/{tagId}
app.patch('/tags/:tagId', (req, res) => {
  res.json({ message: "Mock response for /tags/{tagId}", timestamp: new Date() });
});

// GET /history
app.get('/history', (req, res) => {
  res.json({ message: "Mock response for /history", timestamp: new Date() });
});

// POST /history
app.post('/history', (req, res) => {
  res.json({ message: "Mock response for /history", timestamp: new Date() });
});

// PATCH /history/{sessionId}/participant
app.patch('/history/:sessionId/participant', (req, res) => {
  res.json({ message: "Mock response for /history/{sessionId}/participant", timestamp: new Date() });
});

// GET /stats
app.get('/stats', (req, res) => {
  res.json({ message: "Mock response for /stats", timestamp: new Date() });
});

// GET /recommendations
app.get('/recommendations', (req, res) => {
  res.json({ message: "Mock response for /recommendations", timestamp: new Date() });
});

// GET /admin/users
app.get('/admin/users', (req, res) => {
  res.json({ message: "Mock response for /admin/users", timestamp: new Date() });
});

// PATCH /admin/users/{userId}
app.patch('/admin/users/:userId', (req, res) => {
  res.json({ message: "Mock response for /admin/users/{userId}", timestamp: new Date() });
});

// DELETE /admin/cocktails/{cocktailId}
app.delete('/admin/cocktails/:cocktailId', (req, res) => {
  res.json({ message: "Mock response for /admin/cocktails/{cocktailId}", timestamp: new Date() });
});

// PUT /admin/config
app.put('/admin/config', (req, res) => {
  res.json({ message: "Mock response for /admin/config", timestamp: new Date() });
});

app.listen(3000, () => console.log('Mock server on port 3000'));