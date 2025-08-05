# FROM node:20 AS build
# WORKDIR /app

# COPY package*.json ./
# RUN npm install

# COPY . .

# ARG API_URL
# ENV API_URL=${API_URL}

# # Build the application
# RUN npm run build -- --configuration=production

# # Production stage
# FROM nginx:alpine
# COPY --from=build /app/dist/angular-client /usr/share/nginx/html
# COPY nginx.conf /etc/nginx/conf.d/default.conf
# EXPOSE 80

FROM node:20 AS build
WORKDIR /app

# Copy package files first
COPY package*.json ./
RUN npm install

# Copy the rest of the code
COPY . .

ARG API_URL
ENV API_URL=${API_URL}

# Build the application (simplified build command)
RUN npm run build

# Production stage
FROM nginx:alpine
COPY --from=build /app/dist/angular-client /usr/share/nginx/html
COPY nginx.conf /etc/nginx/conf.d/default.conf
EXPOSE 80