FROM node:20-alpine AS build
WORKDIR /app

COPY package*.json ./
RUN npm ci

COPY . .
RUN npx tsc -b && npx vite build --mode development

FROM nginx:alpine AS final
COPY --from=build /app/dist/UNKNOWN_MODE /usr/share/nginx/html
COPY nginx.docker.conf /etc/nginx/conf.d/default.conf

EXPOSE 80
