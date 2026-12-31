#pragma once

#include "rapidjson/document.h"
#include <fstream>
#include <string>
#include <vector>

// In-situ strings point into this buffer. Keep it in the owning document's pool.
inline bool ReadConfigArray(const std::string& path, rapidjson::Document& document)
{
	std::ifstream input(path.c_str(), std::ios::binary | std::ios::ate);
	const std::streamoff length = input.tellg();
	if (length <= 0) return false;
	auto* json = static_cast<char*>(document.GetAllocator().Malloc(static_cast<size_t>(length) + 1));
	input.seekg(0);
	if (!input.read(json, length)) return false;
	json[length] = '\0';
	return !document.ParseInsitu(json).HasParseError() && document.IsArray();
}

// Nonempty offsets are valid for every row only if all keys match in order.
bool LoadIndexedConfig(const std::string& file, const char** names, const int* types, int size,
	rapidjson::Document& document, rapidjson::Value& rows, std::vector<rapidjson::SizeType>& offsets);
