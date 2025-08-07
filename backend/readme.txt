HOW TO UPDATE THE SERVER (HOSTED IN RENDER FREE, SO FIRST USAGE, EVERY 15 MINUTES, WILL TAKE ALMOST 1 MINUTE)

1. Build and tag a new Docker image

docker build -t ricardomorim/fastapi-app:v1.1 .

2. Push the new version to Docker Hub

docker push ricardomorim/fastapi-app:v1.1

3. Trigger a manual deploy in Render

Go to your Render dashboard → your service → click “Manual Deploy” → enter the new tag:

    ricardomorim/fastapi-app:v1.1
