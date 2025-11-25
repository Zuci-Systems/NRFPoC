cd RabbitMQ
docker build -t rabbitmq_nravl .
cd ..
cd CONSUMER
docker build -t consumer_app .
cd ..
cd Publisher
docker build -t publisher_app .
cd ..