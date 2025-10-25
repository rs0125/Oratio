package main

import (
	"context"
	"log"

	"Oratio/routes"
	"Oratio/services"

	"github.com/aws/aws-lambda-go/events"
	"github.com/aws/aws-lambda-go/lambda"
	ginadapter "github.com/awslabs/aws-lambda-go-api-proxy/gin"
	"github.com/gin-gonic/gin"
)

var ginLambda *ginadapter.GinLambda

// init is called once when the Lambda cold starts
func init() {
	log.Println("Initializing Lambda function...")
	
	// Initialize database connection
	services.InitDatabase()
	
	// Set Gin to release mode for production
	gin.SetMode(gin.ReleaseMode)
	
	// Setup Gin router
	r := gin.Default()
	routes.RegisterRoutes(r)
	
	// Create the Lambda adapter
	ginLambda = ginadapter.New(r)
	
	log.Println("Lambda initialization complete")
}

// Handler is the Lambda function handler
func Handler(ctx context.Context, req events.APIGatewayProxyRequest) (events.APIGatewayProxyResponse, error) {
	log.Printf("Received request: %s %s", req.HTTPMethod, req.Path)
	return ginLambda.ProxyWithContext(ctx, req)
}

func main() {
	lambda.Start(Handler)
}
