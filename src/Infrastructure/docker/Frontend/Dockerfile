# syntax=docker/dockerfile:1
# Kept for later — not wired in docker-compose yet. Run Angular locally with `npm start`.

FROM node:24-alpine AS build
WORKDIR /app

COPY src/Frontend/package.json src/Frontend/package-lock.json ./
RUN npm ci

COPY src/Frontend/ ./
RUN npm run build

FROM nginx:1.27-alpine AS final
COPY src/Infrastructure/docker/Frontend/nginx.conf /etc/nginx/conf.d/default.conf
COPY --from=build /app/dist/dashboard/browser /usr/share/nginx/html
EXPOSE 80
ENTRYPOINT ["nginx", "-g", "daemon off;"]
