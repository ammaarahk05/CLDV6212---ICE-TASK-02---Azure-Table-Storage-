using Azure.Storage.Queues;
using Azure.Storage.Queues.Models;
using System;
using System.Threading.Tasks;

namespace TableStoragePractice.Services
{
    public class OrderQueueStorageService
    {
        private readonly QueueClient _queueClient;

        public OrderQueueStorageService(IConfiguration configuration)
        {
            string connectionString = configuration["AzureStorage:ConnectionString"]!;
            string queueName = "practiceorderqueue";
            _queueClient = new QueueClient(connectionString, queueName);
            _queueClient.CreateIfNotExists();
        }

        // Send a message
        public async Task SendMessageAsync(string message)
        {
            if (!string.IsNullOrEmpty(message))
            {
                await _queueClient.SendMessageAsync(message);
            }
        }

        // Peek at messages without removing
        public async Task PeekMessagesAsync()
        {
            PeekedMessage[] messages = (await _queueClient.PeekMessagesAsync(10)).Value;
            foreach (var msg in messages)
            {
                Console.WriteLine(msg.MessageText);
            }
        }

        // Receive and process a message (dequeues it)
        public async Task<string?> ReceiveMessageAsync()
        {
            // Get the next message in the queue
            QueueMessage[] messages = await _queueClient.ReceiveMessagesAsync(1);
            if (messages.Length == 0)
                return null; // no messages

            var message = messages[0];

            // Process the message here 
            Console.WriteLine($"Processing order: {message.MessageText}");

            // Remove the message from the queue after processing
            await _queueClient.DeleteMessageAsync(message.MessageId, message.PopReceipt);

            return message.MessageText;
        }

        // Process Messages
        public async Task ProcessMessagesAsync()
        {
            var messages = await _queueClient.ReceiveMessagesAsync(maxMessages: 10);

            foreach (var message in messages.Value)
            {
                Console.WriteLine($"Processing message: {message.MessageText}");
                await _queueClient.DeleteMessageAsync(message.MessageId, message.PopReceipt);
            }
        }
    }
}