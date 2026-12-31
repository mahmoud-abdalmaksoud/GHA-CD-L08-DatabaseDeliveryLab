FROM node:22-alpine AS build
WORKDIR /app
COPY src/ticketflow-web/package.json ./
RUN npm install --no-audit --no-fund
COPY src/ticketflow-web/ ./
RUN npm run build

FROM nginx:1.27-alpine
COPY --from=build /app/dist/ticketflow-web/browser /usr/share/nginx/html
EXPOSE 80
